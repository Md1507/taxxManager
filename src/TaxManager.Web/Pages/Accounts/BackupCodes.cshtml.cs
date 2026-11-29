using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using TaxManager.Web.Accounts;

namespace TaxManager.Web.Pages.Accounts;

[EnableRateLimiting("account-entry")]
public sealed class BackupCodesModel(BackupCodes codes, UserManager<LocalUser> users, SignInManager<LocalUser> signIn,
    AccountCredential credential, GoogleAccountConfirmation google, GoogleSignIn googleSettings) : PageModel
{
    [BindProperty, StringLength(128)] public string? Password { get; set; }
    [BindProperty] public bool ConfirmReplace { get; set; }
    public int Count { get; private set; }
    public string[]? NewCodes { get; private set; }
    public bool HasPassword { get; private set; }
    public bool GoogleConfirmed { get; private set; }
    public bool GoogleEnabled => googleSettings.Enabled;
    public async Task OnGetAsync() => await ReadAsync();
    public async Task<IActionResult> OnPostGoogleAsync()
    {
        if (!GoogleEnabled) return NotFound();
        return await google.StartAsync((await users.GetUserAsync(User))!, "codes", Url);
    }
    public Task<IActionResult> OnPostAsync() => ChangeAsync(false);
    public Task<IActionResult> OnPostRevokeAsync() => ChangeAsync(true);
    private async Task<IActionResult> ChangeAsync(bool revoke)
    {
        var password = Password;
        Password = null;
        if (ModelState.TryGetValue(nameof(Password), out var field)) field.RawValue = field.AttemptedValue = null;
        await ReadAsync();
        if (!HasPassword && !GoogleConfirmed) { ModelState.Clear(); ModelState.AddModelError(string.Empty, "Xác nhận lại bằng Google để quản lý mã dự phòng."); return Page(); }
        if (Count > 0 && !ConfirmReplace) ModelState.AddModelError(nameof(ConfirmReplace), "Đánh dấu xác nhận vô hiệu hóa các mã cũ.");
        if (!ModelState.IsValid) return Page();
        var user = (await users.GetUserAsync(User))!;
        if (!await credential.ConfirmAsync(user, password, "codes"))
        {
            ModelState.AddModelError(HasPassword ? nameof(Password) : string.Empty, "Chưa xác nhận được tài khoản. Kiểm tra mật khẩu hoặc xác nhận lại Google.");
            return Page();
        }
        if (revoke)
        {
            if (await codes.RevokeAsync(user)) { await signIn.RefreshSignInAsync(user); return RedirectToPage(); }
        }
        else
        {
            NewCodes = await codes.GenerateAsync(user);
            if (NewCodes is not null) { await signIn.RefreshSignInAsync(user); Count = NewCodes.Length; return Page(); }
        }
        ModelState.AddModelError(string.Empty, "Chưa thay đổi được mã dự phòng. Thử lại.");
        await ReadAsync();
        return Page();
    }
    private async Task ReadAsync()
    {
        var user = (await users.GetUserAsync(User))!;
        Count = await codes.CountAsync(user);
        HasPassword = await users.HasPasswordAsync(user);
        GoogleConfirmed = !HasPassword && await google.IsConfirmedAsync(user, "codes");
    }
}
