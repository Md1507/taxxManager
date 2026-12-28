using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaxManager.Web.Accounts;

namespace TaxManager.Web.Pages.Accounts;

public sealed class IndexModel(SignInManager<LocalUser> signIn, LocalDataUse dataUse,
    UserManager<LocalUser> users, EmailRecovery recovery) : PageModel
{
    public DataUseAcceptance? Acceptance { get; private set; }
    public bool TwoFactorEnabled { get; private set; }
    public bool HasPassword { get; private set; }
    public RecoveryEmailState EmailState { get; private set; } = new(null, null);
    public async Task OnGetAsync()
    {
        Acceptance = await dataUse.ReadAsync(User);
        EmailState = await recovery.ReadAsync((await users.GetUserAsync(User))!);
        var user = (await users.GetUserAsync(User))!;
        TwoFactorEnabled = await users.GetTwoFactorEnabledAsync(user);
        HasPassword = await users.HasPasswordAsync(user);
    }
    public async Task<IActionResult> OnPostLogoutAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user is not null && !(await users.UpdateSecurityStampAsync(user)).Succeeded)
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        await signIn.SignOutAsync();
        return RedirectToPage("/Accounts/Login");
    }
}
