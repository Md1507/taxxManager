using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using TaxManager.Web.Accounts;

namespace TaxManager.Web.Pages.Accounts;

[AllowAnonymous, EnableRateLimiting("account-entry")]
public sealed class TwoFactorLoginModel(SignInManager<LocalUser> signIn, UserManager<LocalUser> users,
    TwoFactorChallenges challenges, LocalAccountStores stores, LocalIdentityDb registry, BackupCodes codes, AccountDeletion deletion) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Nhập mã xác thực."), StringLength(64)] public string? Code { get; set; }
    [BindProperty(SupportsGet = true)] public bool Recovery { get; set; }
    public async Task<IActionResult> OnGetAsync()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/Accounts/Index");
        return await PendingAsync() is null ? await ExpiredAsync() : Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/Accounts/Index");
        var candidate = await signIn.GetTwoFactorAuthenticationUserAsync();
        if (candidate is null) return await ExpiredAsync();
        var gate = stores.Gate(candidate.Id);
        await gate.WaitAsync(HttpContext.RequestAborted);
        try
        {
            registry.ChangeTracker.Clear();
            var user = await PendingAsync();
            if (user is null) return await ExpiredAsync();
            var challenge = challenges.Read(HttpContext, user)!;
            var code = Code?.Replace(" ", "").Replace("-", "") ?? "";
            Code = null;
            if (ModelState.TryGetValue(nameof(Code), out var field)) field.RawValue = field.AttemptedValue = null;
            if (!ModelState.IsValid) return Page();
            await using var tx = await registry.Database.BeginTransactionAsync();
            var valid = Recovery ? await codes.RedeemForSignInAsync(user, code) :
                await users.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, code);
            if (!valid)
            {
                await users.AccessFailedAsync(user);
                await tx.CommitAsync();
                ModelState.AddModelError(nameof(Code), "Mã chưa đúng hoặc đã dùng. Lấy mã mới rồi thử lại; nếu đã thử nhiều lần, chờ 5 phút.");
                return Page();
            }
            if (!(await users.ResetAccessFailedCountAsync(user)).Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Chưa xác nhận được đăng nhập. Thử lại.");
                return Page();
            }
            await tx.CommitAsync();
            if (!challenges.Take(HttpContext, user)) return await ExpiredAsync();
            await HttpContext.SignOutAsync(IdentityConstants.TwoFactorUserIdScheme);
            await signIn.SignInWithClaimsAsync(user, isPersistent: false, [new Claim("amr", "mfa")]);
            return LocalRedirect(challenge.Destination);
        }
        finally { gate.Release(); }
    }
    public async Task<IActionResult> OnPostCancelAsync() => await ExpiredAsync();
    private async Task<LocalUser?> PendingAsync()
    {
        var user = await signIn.GetTwoFactorAuthenticationUserAsync();
        return user is not null && challenges.Read(HttpContext, user) is not null && await users.GetTwoFactorEnabledAsync(user) &&
            !await users.IsLockedOutAsync(user) && await signIn.CanSignInAsync(user) && !await deletion.IsPendingAsync(user) ? user : null;
    }
    private async Task<IActionResult> ExpiredAsync()
    {
        challenges.Clear(HttpContext);
        await HttpContext.SignOutAsync(IdentityConstants.TwoFactorUserIdScheme);
        return RedirectToPage("/Accounts/Login");
    }
}
