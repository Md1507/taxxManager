using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using TaxManager.Web.Accounts;

namespace TaxManager.Web.Pages.Accounts;

[AllowAnonymous, EnableRateLimiting("account-entry"), RequestSizeLimit(65536)]
public sealed class PasskeyLoginModel(PasskeySettings settings, PasskeyAccounts passkeys) : PageModel
{
    [BindProperty, StringLength(50000)] public string? CredentialJson { get; set; }
    [BindProperty(SupportsGet = true), StringLength(2048)] public string? ReturnUrl { get; set; }
    public bool Available => settings.Matches(HttpContext);
    public string? Origin => settings.Origin;
    public IActionResult OnGet() => !settings.Enabled ? NotFound() : User.Identity?.IsAuthenticated == true ? RedirectToPage("/Accounts/Index") : Page();
    public IActionResult OnPost()
    {
        if (!settings.Enabled) return NotFound();
        ModelState.AddModelError(string.Empty, "Trình duyệt cần bật JavaScript để dùng passkey. Bạn vẫn có thể dùng mật khẩu hoặc Google.");
        return Page();
    }
    public async Task<IActionResult> OnPostOptionsAsync()
    {
        if (!settings.Enabled) return NotFound();
        if (!settings.MatchesPost(HttpContext) || User.Identity?.IsAuthenticated == true) return Failure();
        return Content(await passkeys.BeginLoginAsync(HttpContext), "application/json");
    }
    public async Task<IActionResult> OnPostCompleteAsync()
    {
        if (!settings.Enabled) return NotFound();
        if (!settings.MatchesPost(HttpContext) || User.Identity?.IsAuthenticated == true || !ModelState.IsValid ||
            string.IsNullOrWhiteSpace(CredentialJson) || !await passkeys.LoginAsync(HttpContext, CredentialJson)) return Failure();
        return new JsonResult(new { redirect = LocalDataUse.Destination(ReturnUrl, Url) });
    }
    private static JsonResult Failure() => new(new { error = "Chưa đăng nhập được bằng passkey. Thử lại hoặc dùng mật khẩu, Google hay mã dự phòng." }) { StatusCode = StatusCodes.Status400BadRequest };
}
