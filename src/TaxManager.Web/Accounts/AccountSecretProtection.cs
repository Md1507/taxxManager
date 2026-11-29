using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using TaxManager.Data.Protection;
using TaxManager.Web.Demo;

namespace TaxManager.Web.Accounts;

// A durable synthetic key protects TOTP seeds; the host's ephemeral cookie keys must not protect durable secrets.
public sealed class AccountSecretProtection : IDisposable
{
    private readonly FileKeyRing keys;
    private static readonly Guid Scope = new("7ac0c8e1-51fd-41eb-b924-e0e0667129f0");
    public AccountSecretProtection(SyntheticDatabase shared, IWebHostEnvironment environment) => keys = FileKeyRing.Load(
        Path.Combine(shared.RootPath, "synthetic-key.json"), environment.ContentRootPath, Path.Combine(shared.RootPath, "accounts"));
    public string Protect(string user, string value) => "totp1:" + Convert.ToBase64String(keys.Protect(Encoding.UTF8.GetBytes(value), Context(user)));
    public string Unprotect(string user, string value)
    {
        if (!value.StartsWith("totp1:", StringComparison.Ordinal)) throw new InvalidDataException("Invalid authenticator secret envelope.");
        return Encoding.UTF8.GetString(keys.Unprotect(Convert.FromBase64String(value[6..]), Context(user)));
    }
    private static ProtectionContext Context(string user) => new(Scope, Guid.Parse(user), "LocalIdentity", user, "AuthenticatorKey.v1");
    public void Dispose() => keys.Dispose();
}

public sealed class ProtectedLocalUserStore(LocalIdentityDb db, IdentityErrorDescriber errors, AccountSecretProtection protection)
    : UserStore<LocalUser, IdentityRole, LocalIdentityDb>(db, errors)
{
    public override Task SetAuthenticatorKeyAsync(LocalUser user, string key, CancellationToken cancellationToken) =>
        base.SetAuthenticatorKeyAsync(user, protection.Protect(user.Id, key), cancellationToken);
    public override async Task<string?> GetAuthenticatorKeyAsync(LocalUser user, CancellationToken cancellationToken)
    {
        var value = await base.GetAuthenticatorKeyAsync(user, cancellationToken);
        return value is null ? null : protection.Unprotect(user.Id, value);
    }
}
