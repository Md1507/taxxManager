using Microsoft.AspNetCore.Identity;

namespace TaxManager.Web.Accounts;

public sealed class AccountCredential(UserManager<LocalUser> users, SignInManager<LocalUser> signIn, GoogleAccountConfirmation google)
{
    public async Task<bool> ConfirmAsync(LocalUser user, string? password, string purpose)
    {
        if (await users.HasPasswordAsync(user))
            return password is { Length: > 0 and <= 128 } && (await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true)).Succeeded;
        if (!await google.IsConfirmedAsync(user, purpose)) return false;
        await google.ConsumeAsync(user, purpose);
        return true;
    }
}
