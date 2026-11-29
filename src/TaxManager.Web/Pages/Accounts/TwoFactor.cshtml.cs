using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using QRCoder;
using TaxManager.Web.Accounts;

namespace TaxManager.Web.Pages.Accounts;

[EnableRateLimiting("account-entry")]
public sealed class TwoFactorModel(UserManager<LocalUser> users, SignInManager<LocalUser> signIn, BackupCodes codes,
    LocalIdentityDb registry, TimeProvider clock) : PageModel
{
    private const string Provider = ReplayResistantAuthenticator.Provider;
    private sealed record Setup(string Stamp, DateTimeOffset Expires, bool Verified);
    [BindProperty, StringLength(128)] public string? Password { get; set; }
    [BindProperty, StringLength(64)] public string? Code { get; set; }
    [BindProperty] public bool ConfirmReplace { get; set; }
    [BindProperty] public bool ConfirmSaved { get; set; }
    public bool Enabled { get; private set; }
    public bool HasPassword { get; private set; }
    public bool Verified { get; private set; }
    public bool ShowSetup { get; private set; }
    public int ExistingCodes { get; private set; }
    public string? Key { get; private set; }
    public string? QrImage { get; private set; }
    public string[]? NewCodes { get; private set; }
    public async Task OnGetAsync() => await ReadAsync();
    public async Task<IActionResult> OnPostStartAsync()
    {
        var password = Take(nameof(Password));
        ModelState.Clear();
        var user = await ReadAsync();
        if (Enabled || !HasPassword) return Page();
        if (ExistingCodes > 0 && !ConfirmReplace) return Error(nameof(ConfirmReplace), "Xác nhận thay bộ mã dự phòng cũ khi thiết lập 2FA.");
        if (password is not { Length: > 0 and <= 128 } || !(await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true)).Succeeded)
            return Error(nameof(Password), "Chưa xác nhận được mật khẩu. Nếu đã thử nhiều lần, chờ 5 phút rồi thử lại.");
        await using var tx = await registry.Database.BeginTransactionAsync();
        if (!(await users.ResetAuthenticatorKeyAsync(user)).Succeeded ||
            !(await users.RemoveAuthenticationTokenAsync(user, Provider, ReplayResistantAuthenticator.LastStep)).Succeeded ||
            !(await SaveSetup(user, false)).Succeeded) return Error(string.Empty, "Chưa bắt đầu được. Thử lại.");
        await tx.CommitAsync();
        await signIn.RefreshSignInAsync(user);
        Verified = false;
        await ShowSecretAsync(user);
        return Page();
    }
    public async Task<IActionResult> OnPostVerifyAsync()
    {
        var code = Take(nameof(Code))?.Replace(" ", "").Replace("-", "") ?? "";
        Take(nameof(Password));
        ModelState.Clear();
        var user = await ReadAsync();
        var pending = await PendingAsync(user);
        if (Enabled || pending is null || pending.Verified) return Error(string.Empty, "Phiên thiết lập đã hết hạn. Bắt đầu lại.");
        if (await users.IsLockedOutAsync(user) || !await users.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, code))
        {
            if (!await users.IsLockedOutAsync(user)) await users.AccessFailedAsync(user);
            await ShowSecretAsync(user);
            return Error(nameof(Code), "Mã chưa đúng hoặc đã dùng. Lấy mã mới trong ứng dụng rồi thử lại.");
        }
        // Generating codes rotates the security stamp. The setup proof binds the new stamp afterwards.
        NewCodes = await codes.GenerateAsync(user);
        if (NewCodes is null || !(await SaveSetup(user, true)).Succeeded) return Error(string.Empty, "Chưa cấp được mã dự phòng. Bắt đầu lại.");
        await signIn.RefreshSignInAsync(user);
        Verified = true;
        return Page();
    }
    public async Task<IActionResult> OnPostEnableAsync()
    {
        Take(nameof(Password)); Take(nameof(Code)); ModelState.Clear();
        var user = await ReadAsync();
        if (Enabled) return RedirectToPage();
        var pending = await PendingAsync(user);
        if (pending?.Verified != true || await users.IsLockedOutAsync(user)) return Error(string.Empty, "Phiên thiết lập đã hết hạn. Bắt đầu lại.");
        if (!ConfirmSaved) return Error(nameof(ConfirmSaved), "Xác nhận đã lưu mã dự phòng trước khi bật 2FA.");
        await using var tx = await registry.Database.BeginTransactionAsync();
        if (!(await users.SetTwoFactorEnabledAsync(user, true)).Succeeded || !(await users.RemoveAuthenticationTokenAsync(user, Provider, "Setup")).Succeeded)
            return Error(string.Empty, "Chưa bật được xác thực hai bước. Thử lại.");
        await tx.CommitAsync();
        await signIn.RefreshSignInAsync(user);
        return RedirectToPage();
    }
    public async Task<IActionResult> OnPostDisableAsync()
    {
        var password = Take(nameof(Password));
        var code = Take(nameof(Code))?.Replace(" ", "").Replace("-", "") ?? "";
        ModelState.Clear();
        var user = await ReadAsync();
        if (!Enabled || !HasPassword) return RedirectToPage();
        if (password is not { Length: > 0 and <= 128 } || !(await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true)).Succeeded)
            return Error(nameof(Password), "Chưa xác nhận được mật khẩu. Nếu đã thử nhiều lần, chờ 5 phút rồi thử lại.");
        await using var tx = await registry.Database.BeginTransactionAsync();
        if (!await users.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, code))
        {
            await users.AccessFailedAsync(user); await tx.CommitAsync();
            return Error(nameof(Code), "Mã chưa đúng hoặc đã dùng. Lấy mã mới trong ứng dụng rồi thử lại.");
        }
        if (!(await users.SetTwoFactorEnabledAsync(user, false)).Succeeded ||
            !(await users.RemoveAuthenticationTokenAsync(user, "[AspNetUserStore]", "AuthenticatorKey")).Succeeded ||
            !(await users.RemoveAuthenticationTokenAsync(user, Provider, ReplayResistantAuthenticator.LastStep)).Succeeded ||
            !(await users.RemoveAuthenticationTokenAsync(user, Provider, "Setup")).Succeeded) return Error(string.Empty, "Chưa tắt được 2FA. Thử lại.");
        await tx.CommitAsync();
        await signIn.RefreshSignInAsync(user);
        return RedirectToPage();
    }
    public async Task<IActionResult> OnPostCancelAsync()
    {
        var user = await ReadAsync();
        if (!Enabled)
        {
            await using var tx = await registry.Database.BeginTransactionAsync();
            if (!(await users.RemoveAuthenticationTokenAsync(user, Provider, "Setup")).Succeeded ||
                !(await users.RemoveAuthenticationTokenAsync(user, "[AspNetUserStore]", "AuthenticatorKey")).Succeeded ||
                !(await users.RemoveAuthenticationTokenAsync(user, Provider, ReplayResistantAuthenticator.LastStep)).Succeeded ||
                !(await users.UpdateSecurityStampAsync(user)).Succeeded) return Error(string.Empty, "Chưa hủy được thiết lập. Thử lại.");
            await tx.CommitAsync();
            await signIn.RefreshSignInAsync(user);
        }
        return RedirectToPage();
    }
    private async Task<LocalUser> ReadAsync()
    {
        var user = (await users.GetUserAsync(User))!;
        Enabled = await users.GetTwoFactorEnabledAsync(user);
        HasPassword = await users.HasPasswordAsync(user);
        ExistingCodes = await codes.CountAsync(user);
        Verified = !Enabled && (await PendingAsync(user))?.Verified == true;
        return user;
    }
    private async Task<Setup?> PendingAsync(LocalUser user)
    {
        var value = await users.GetAuthenticationTokenAsync(user, Provider, "Setup");
        var setup = value is null ? null : JsonSerializer.Deserialize<Setup>(value) ?? throw new InvalidDataException("Invalid authenticator setup state.");
        return setup is not null && setup.Stamp == user.SecurityStamp && setup.Expires > clock.GetUtcNow() ? setup : null;
    }
    private Task<IdentityResult> SaveSetup(LocalUser user, bool verified) => users.SetAuthenticationTokenAsync(user, Provider, "Setup",
        JsonSerializer.Serialize(new Setup(user.SecurityStamp!, clock.GetUtcNow().AddMinutes(10), verified)));
    private async Task ShowSecretAsync(LocalUser user)
    {
        Key = await users.GetAuthenticatorKeyAsync(user) ?? throw new InvalidDataException("Missing authenticator key.");
        var uri = $"otpauth://totp/TaxManager:{Uri.EscapeDataString(user.UserName!)}?secret={Key}&issuer=TaxManager&algorithm=SHA1&digits=6&period=30";
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(uri, QRCodeGenerator.ECCLevel.Q);
        using var qr = new PngByteQRCode(data);
        QrImage = "data:image/png;base64," + Convert.ToBase64String(qr.GetGraphic(5));
        ShowSetup = true;
    }
    private string? Take(string key)
    {
        var value = key == nameof(Password) ? Password : Code;
        if (key == nameof(Password)) Password = null; else Code = null;
        if (ModelState.TryGetValue(key, out var field)) field.RawValue = field.AttemptedValue = null;
        return value;
    }
    private PageResult Error(string key, string text) { ModelState.AddModelError(key, text); return Page(); }
}
