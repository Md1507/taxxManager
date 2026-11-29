using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace TaxManager.Web.Accounts;

public sealed class PasskeyAccounts(UserManager<LocalUser> users, SignInManager<LocalUser> signIn,
    LocalIdentityDb registry, LocalAccountStores stores, AccountDeletion deletion, PasskeyCeremonies ceremonies)
{
    public const int Limit = 8;
    public async Task<string?> BeginAddAsync(HttpContext context, LocalUser user)
    {
        if (await users.IsLockedOutAsync(user) || await deletion.IsPendingAsync(user) || (await users.GetPasskeysAsync(user)).Count >= Limit) return null;
        var options = await signIn.MakePasskeyCreationOptionsAsync(new() { Id = user.Id, Name = user.UserName!, DisplayName = user.UserName! });
        ceremonies.Issue(context, "add", user, options);
        return options;
    }
    public async Task<bool> CompleteAddAsync(HttpContext context, LocalUser user, string credential, string name)
    {
        var ceremony = ceremonies.Take(context, "add", credential);
        if (ceremony?.User != user.Id || ceremony.Stamp != user.SecurityStamp || await users.IsLockedOutAsync(user) ||
            await deletion.IsPendingAsync(user) || (await users.GetPasskeysAsync(user)).Count >= Limit) return false;
        try
        {
            var result = await signIn.PerformPasskeyAttestationAsync(credential);
            if (!result.Succeeded || result.UserEntity.Id != user.Id) return false;
            result.Passkey.Name = name.Trim();
            return (await users.AddOrUpdatePasskeyAsync(user, result.Passkey)).Succeeded;
        }
        catch (InvalidOperationException) { return false; } // Missing/expired framework ceremony cookie.
    }
    public async Task<string> BeginLoginAsync(HttpContext context)
    {
        var options = await signIn.MakePasskeyRequestOptionsAsync(null);
        ceremonies.Issue(context, "login", null, options);
        return options;
    }
    public async Task<bool> LoginAsync(HttpContext context, string credential)
    {
        if (ceremonies.Take(context, "login", credential) is null) return false;
        byte[] id;
        try
        {
            using var json = JsonDocument.Parse(credential);
            id = WebEncoders.Base64UrlDecode(json.RootElement.GetProperty("id").GetString()!);
            if (id.Length is 0 or > 1023) return false;
        }
        catch (Exception ex) when (ex is JsonException or FormatException or InvalidOperationException or KeyNotFoundException or ArgumentException) { return false; }
        var candidate = await users.FindByPasskeyIdAsync(id);
        if (candidate is null) return false;
        var gate = stores.Gate(candidate.Id);
        await gate.WaitAsync(context.RequestAborted);
        try
        {
            registry.ChangeTracker.Clear();
            var user = await users.FindByIdAsync(candidate.Id);
            if (user is null || await users.IsLockedOutAsync(user) || !await signIn.CanSignInAsync(user) || await deletion.IsPendingAsync(user)) return false;
            var result = await signIn.PerformPasskeyAssertionAsync(credential);
            if (!result.Succeeded || result.User.Id != user.Id || !(await users.AddOrUpdatePasskeyAsync(user, result.Passkey)).Succeeded) return false;
            await signIn.SignInAsync(user, isPersistent: false, authenticationMethod: "passkey");
            return true;
        }
        catch (InvalidOperationException) { return false; }
        finally { gate.Release(); }
    }
}
