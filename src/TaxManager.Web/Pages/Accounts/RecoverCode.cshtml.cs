using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using TaxManager.Web.Accounts;

namespace TaxManager.Web.Pages.Accounts;

[AllowAnonymous, EnableRateLimiting("account-entry")]
public sealed class RecoverCodeModel(BackupCodes codes, SignInManager<LocalUser> signIn) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Nhập tên đăng nhập."), StringLength(64)] public string? Username { get; set; }
    [BindProperty, Required(ErrorMessage = "Nhập một mã dự phòng chưa dùng."), StringLength(64)] public string? RecoveryCode { get; set; }
    [BindProperty, Required(ErrorMessage = "Nhập mật khẩu mới."), StringLength(128, MinimumLength = 8, ErrorMessage = "Dùng mật khẩu từ 8 đến 128 ký tự.")] public string? Password { get; set; }
    [BindProperty, Required(ErrorMessage = "Nhập lại mật khẩu mới."), Compare(nameof(Password), ErrorMessage = "Hai mật khẩu chưa khớp.")] public string? ConfirmPassword { get; set; }
    public IActionResult OnGet() => User.Identity?.IsAuthenticated == true ? RedirectToPage("/Accounts/Index") : Page();
    public async Task<IActionResult> OnPostAsync(CancellationToken token)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/Accounts/Index");
        var password = Password;
        var code = RecoveryCode;
        Password = ConfirmPassword = RecoveryCode = null;
        foreach (var key in new[] { nameof(Password), nameof(ConfirmPassword), nameof(RecoveryCode) })
            if (ModelState.TryGetValue(key, out var field)) field.RawValue = field.AttemptedValue = null;
        if (!ModelState.IsValid) return Page();
        if (await codes.RecoverAsync(Username!, code!, password!, token))
        {
            await signIn.SignOutAsync();
            return RedirectToPage("/Accounts/Login", new { reset = true });
        }
        ModelState.AddModelError(nameof(RecoveryCode), "Chưa khôi phục được tài khoản. Kiểm tra tên và mã chưa dùng; nếu đã thử nhiều lần, chờ 5 phút rồi thử lại.");
        return Page();
    }
}
