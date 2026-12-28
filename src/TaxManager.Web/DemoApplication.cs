using System.Net;
using Microsoft.AspNetCore.DataProtection;
using TaxManager.Web.Demo;
using TaxManager.Web.MonthlySalary;
using TaxManager.Web.Backup;
using Microsoft.AspNetCore.Antiforgery;
using TaxManager.Web.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace TaxManager.Web;

public static class DemoApplication
{
    public static WebApplication Build(string[] args, string? environment = null, int port = 5088, string? contentRoot = null,
        Action<IServiceCollection>? configureServices = null)
    {
        var current = Directory.GetCurrentDirectory();
        var candidate = Path.Combine(current, "src", "TaxManager.Web");
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ApplicationName = typeof(DemoApplication).Assembly.FullName,
            EnvironmentName = environment,
            ContentRootPath = contentRoot ?? (Directory.Exists(Path.Combine(current, "wwwroot")) ? current :
                Directory.Exists(Path.Combine(candidate, "wwwroot")) ? candidate : AppContext.BaseDirectory)
        });
        if (!builder.Environment.IsDevelopment() || builder.Configuration["SyntheticDemo"] != "true")
            throw new InvalidOperationException("Chỉ chạy demo Development với SyntheticDemo=true.");
        var accounts = new AccountMode(builder.Configuration["SyntheticAccounts"] == "true");
        builder.Services.AddSingleton(accounts);
        builder.WebHost.UseUrls($"{(accounts.Enabled ? "https" : "http")}://127.0.0.1:{port}");
        builder.Logging.ClearProviders();
        // Hosting.Diagnostics includes the full request target in its messages;
        // recovery links carry one-time credentials in the query string.
        builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.None);
        builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton(_ => new SyntheticDatabase(Directory.GetCurrentDirectory(), builder.Configuration["SyntheticStore"]));
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddSingleton<BackupStore>();
        builder.Services.AddSingleton<BackupWorkspaces>();
        builder.Services.AddScoped<SelectedDatabase>();
        builder.Services.AddSingleton<IAntiforgeryAdditionalDataProvider, WorkspaceAntiforgery>();
        builder.Services.AddScoped<ISalaryCalculator>(services => new SalaryCalculator(services.GetRequiredService<SelectedDatabase>().Database));
        builder.Services.AddRazorPages();
        if (accounts.Enabled) builder.Services.AddLocalAccounts(builder.Configuration);
        configureServices?.Invoke(builder.Services);
        var app = builder.Build();
        if (accounts.Enabled)
        {
            using var scope = app.Services.CreateScope();
            LocalIdentitySchema.Initialize(scope.ServiceProvider.GetRequiredService<LocalIdentityDb>(),
                scope.ServiceProvider.GetRequiredService<LocalAccountStores>().IdentityExisted);
        }
        app.Use(async (context, next) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            context.Response.Headers.XContentTypeOptions = "nosniff";
            context.Response.Headers.ContentSecurityPolicy = "default-src 'self'; img-src 'self' data:; object-src 'none'; base-uri 'none'; frame-ancestors 'none'";
            if (context.Connection.RemoteIpAddress is not { } remote || !IPAddress.IsLoopback(remote) ||
                !(context.Request.Host.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
                  context.Request.Host.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return;
            }
            if (accounts.Enabled && !context.Request.IsHttps)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }
            if (!accounts.Enabled && context.Request.Path.StartsWithSegments("/tai-khoan"))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }
            await next();
        });
        app.UseStaticFiles();
        app.UseRouting();
        if (accounts.Enabled)
        {
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRateLimiter();
            app.Use(async (context, next) =>
            {
                if (context.User.Identity?.IsAuthenticated != true) { await next(); return; }
                var id = context.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var gate = context.RequestServices.GetRequiredService<LocalAccountStores>().Gate(id);
                await gate.WaitAsync(context.RequestAborted);
                try
                {
                    // Xác thực diễn ra trước khi chờ; kiểm lại phiên bằng dữ liệu mới sau khi lấy gate.
                    var registry = context.RequestServices.GetRequiredService<LocalIdentityDb>();
                    var user = await registry.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Id == id, context.RequestAborted);
                    var signIn = context.RequestServices.GetRequiredService<SignInManager<LocalUser>>();
                    var ticket = await context.AuthenticateAsync(IdentityConstants.ApplicationScheme);
                    if (user is null || !ticket.Succeeded || ticket.Properties?.ExpiresUtc is not { } expires ||
                        expires <= context.RequestServices.GetRequiredService<TimeProvider>().GetUtcNow() ||
                        !await signIn.ValidateSecurityStampAsync(user, context.User.FindFirstValue(signIn.Options.ClaimsIdentity.SecurityStampClaimType)))
                    {
                        await signIn.SignOutAsync();
                        context.Response.Headers.CacheControl = "no-store";
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return;
                    }
                    var deleting = await registry.UserClaims.AsNoTracking().AnyAsync(claim => claim.UserId == id &&
                        claim.ClaimType == AccountDeletion.ClaimType, context.RequestAborted);
                    var deletionPage = context.Request.Path.Equals("/tai-khoan/xoa", StringComparison.OrdinalIgnoreCase);
                    var logout = context.Request.Path.Equals("/tai-khoan", StringComparison.OrdinalIgnoreCase) &&
                        context.Request.Query["handler"] == "Logout" && HttpMethods.IsPost(context.Request.Method);
                    if (deleting && !deletionPage && !logout)
                    {
                        context.Response.Headers.CacheControl = "no-store";
                        if (HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method))
                            context.Response.Redirect("/tai-khoan/xoa");
                        else context.Response.StatusCode = StatusCodes.Status409Conflict;
                        return;
                    }
                    await next();
                }
                finally { gate.Release(); }
            });
        }
        app.Use(async (context, next) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            if (accounts.Enabled && context.Request.Path.StartsWithSegments("/tai-khoan"))
            {
                await next();
                return;
            }
            if (accounts.Enabled && await context.RequestServices.GetRequiredService<LocalDataUse>().ReadAsync(context.User) is null)
            {
                if (HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method))
                    context.Response.Redirect("/tai-khoan/du-lieu-thu?returnUrl=" +
                        Uri.EscapeDataString(context.Request.PathBase + context.Request.Path + context.Request.QueryString));
                else
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Cần xác nhận phạm vi dữ liệu thử tại /tai-khoan/du-lieu-thu trước khi dùng hồ sơ.");
                }
                return;
            }
            SelectedDatabase workspace;
            try { workspace = context.RequestServices.GetRequiredService<SelectedDatabase>(); }
            catch (Exception ex) when (accounts.Enabled && BackupFailure.IsExpected(ex))
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("Chưa mở được kho tài khoản. Giữ nguyên kho và khóa, không tạo kho thay thế.");
                return;
            }
            await workspace.State.Gate.WaitAsync(context.RequestAborted);
            try { await next(); }
            finally { workspace.State.Gate.Release(); }
        });
        app.MapRazorPages();
        return app;
    }
}
