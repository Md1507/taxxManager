using Microsoft.AspNetCore.Identity;

namespace TaxManager.Web.Accounts;

public sealed record PasskeySettings(bool Enabled, string? Origin = null)
{
    public bool Matches(HttpContext context) => Enabled && context.Request.IsHttps &&
        string.Equals(context.Request.Scheme + "://" + context.Request.Host, Origin, StringComparison.OrdinalIgnoreCase);
    public bool MatchesPost(HttpContext context) => Matches(context) && context.Request.Headers.Origin is [var origin] &&
        string.Equals(origin, Origin, StringComparison.OrdinalIgnoreCase);
}

internal static class PasskeyServices
{
    public static void AddLocalPasskeys(this IServiceCollection services, IConfiguration configuration)
    {
        var enabled = configuration.GetValue<bool>("Authentication:Passkey:Enabled");
        var origin = configuration["Authentication:Passkey:Origin"];
        if (enabled && (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
            uri.Host != "localhost" || uri.AbsolutePath != "/" || uri.Query.Length != 0 || uri.Fragment.Length != 0 || uri.UserInfo.Length != 0))
            throw new InvalidOperationException("Passkey cần Origin HTTPS localhost cố định, không có đường dẫn hoặc query.");
        var settings = new PasskeySettings(enabled, enabled ? new Uri(origin!).GetLeftPart(UriPartial.Authority) : null);
        services.AddSingleton(settings);
        services.Configure<IdentityPasskeyOptions>(options =>
        {
            options.ServerDomain = "localhost";
            options.UserVerificationRequirement = "required";
            options.ResidentKeyRequirement = "required";
            options.AuthenticatorTimeout = TimeSpan.FromMinutes(2);
            options.ValidateOrigin = context => ValueTask.FromResult(settings.MatchesPost(context.HttpContext) &&
                !context.CrossOrigin && context.TopOrigin is null && context.Origin == settings.Origin);
        });
        services.Configure<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>(IdentityConstants.TwoFactorUserIdScheme, options =>
        {
            options.Cookie.Name = "__Host-taxmanager.auth-state";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.Path = "/";
            options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
            options.SlidingExpiration = false;
        });
    }
}
