using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using TaxManager.Web.Accounts;

namespace TaxManager.Web.Pages.Accounts;

[EnableRateLimiting("account-entry"), RequestSizeLimit(65536)]
public sealed class PasskeysModel(PasskeySettings settings, PasskeyAccounts passkeys, UserManager<LocalUser> users,
    SignInManager<LocalUser> signIn, AccountCredential credential, GoogleAccountConfirmation google, GoogleSignIn googleSettings,
    LocalIdentityDb registry) : PageModel
{
    [BindProperty, StringLength(128)] public string? Password { get; set; }
    [BindProperty, StringLength(64, ErrorMessage = "Tên passkey tối đa 64 ký tự.")]
    public string? Name { get; set; }
    [BindProperty, StringLength(50000)] public string? CredentialJson { get; set; }
    [BindProperty, StringLength(1400)] public string? CredentialId { get; set; }
    public IList<UserPasskeyInfo> Keys { get; private set; } = [];
    public bool HasPassword { get; private set; }
    public bool GoogleConfirmed { get; private set; }
    public bool GoogleEnabled => googleSettings.Enabled;
    public bool Available => settings.Matches(HttpContext);
    public string? Origin => settings.Origin;
    public bool Saved { get; private set; }
    public async Task<IActionResult> OnGetAsync(bool saved = false)
    {
        if (!settings.Enabled) return NotFound();
        Saved = saved;
        await ReadAsync();
        return Page();
    }
    public async Task<IActionResult> OnPostGoogleAsync()
    {
        if (!settings.Enabled || !GoogleEnabled) return NotFound();
        return await google.StartAsync((await users.GetUserAsync(User))!, "passkeys", Url);
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!settings.Enabled) return NotFound();
        ClearPassword();
        ModelState.Clear();
        ModelState.AddModelError(string.Empty, "Trình duyệt cần bật JavaScript để tạo passkey. Bạn vẫn có thể dùng mật khẩu hoặc Google.");
        await ReadAsync();
        return Page();
    }
    public async Task<IActionResult> OnPostOptionsAsync()
    {
        if (!settings.Enabled) return NotFound();
        if (!settings.MatchesPost(HttpContext)) return Failure("Mở đúng địa chỉ HTTPS đã cấu hình cho passkey.");
        var password = ClearPassword();
        if (!ModelState.IsValid) return Failure("Tên passkey tối đa 64 ký tự.");
        var user = (await users.GetUserAsync(User))!;
        if (!await credential.ConfirmAsync(user, password, "passkeys")) return Failure("Chưa xác nhận được tài khoản. Kiểm tra mật khẩu hoặc xác nhận lại Google.");
        var options = await passkeys.BeginAddAsync(HttpContext, user);
        return options is null ? Failure("Chưa tạo được passkey. Mỗi tài khoản giữ tối đa 8 passkey.") : Content(options, "application/json");
    }
    public async Task<IActionResult> OnPostCompleteAsync()
    {
        if (!settings.Enabled) return NotFound();
        ClearPassword();
        if (!settings.MatchesPost(HttpContext) || !ModelState.IsValid || string.IsNullOrWhiteSpace(CredentialJson))
            return Failure("Chưa nhận được passkey hợp lệ. Bắt đầu lại từ nút Thêm passkey.");
        var user = (await users.GetUserAsync(User))!;
        if (!await passkeys.CompleteAddAsync(HttpContext, user, CredentialJson, string.IsNullOrWhiteSpace(Name) ? "Passkey" : Name)) return Failure("Chưa lưu được passkey hoặc phiên xác nhận đã hết hạn. Thử lại.");
        return new JsonResult(new { redirect = Url.Page("/Accounts/Passkeys", new { saved = true }) });
    }
    public async Task<IActionResult> OnPostRemoveAsync()
    {
        if (!settings.Enabled) return NotFound();
        var password = ClearPassword();
        ModelState.Clear();
        await ReadAsync();
        var user = (await users.GetUserAsync(User))!;
        if (!await credential.ConfirmAsync(user, password, "passkeys")) return Error("Chưa xác nhận được tài khoản. Kiểm tra mật khẩu hoặc xác nhận lại Google.");
        byte[] id;
        try { id = WebEncoders.Base64UrlDecode(CredentialId ?? ""); } catch (FormatException) { return Error("Passkey không còn trong tài khoản."); }
        if (id.Length is 0 or > 1023 || await users.GetPasskeyAsync(user, id) is null) return Error("Passkey không còn trong tài khoản.");
        await using var tx = await registry.Database.BeginTransactionAsync();
        if (!(await users.RemovePasskeyAsync(user, id)).Succeeded || !(await users.UpdateSecurityStampAsync(user)).Succeeded)
            return Error("Chưa gỡ được passkey. Thử lại.");
        await tx.CommitAsync();
        await signIn.RefreshSignInAsync(user);
        return RedirectToPage();
    }
    private async Task ReadAsync()
    {
        var user = (await users.GetUserAsync(User))!;
        Keys = await users.GetPasskeysAsync(user);
        HasPassword = await users.HasPasswordAsync(user);
        GoogleConfirmed = !HasPassword && await google.IsConfirmedAsync(user, "passkeys");
    }
    private string? ClearPassword()
    {
        var value = Password;
        Password = null;
        if (ModelState.TryGetValue(nameof(Password), out var state)) state.RawValue = state.AttemptedValue = null;
        return value;
    }
    private PageResult Error(string text) { ModelState.AddModelError(string.Empty, text); return Page(); }
    private static JsonResult Failure(string text) => new(new { error = text }) { StatusCode = StatusCodes.Status400BadRequest };
}
