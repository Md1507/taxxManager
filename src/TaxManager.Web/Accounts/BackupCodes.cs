using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;

namespace TaxManager.Web.Accounts;

// High-entropy recovery secrets, independent of Identity's two-factor codes. Only hashes are durable.
public sealed class BackupCodes(UserManager<LocalUser> users, LocalIdentityDb registry, LocalAccountStores stores,
    AccountDeletion deletion)
{
    private const string Provider = "TaxManager.BackupCodes.v1";
    private const string Key = "Hashes";
    public async Task<int> CountAsync(LocalUser user) => (await ReadAsync(user)).Length;
    // Caller holds the account gate and a transaction after validating a password sign-in challenge.
    public async Task<bool> RedeemForSignInAsync(LocalUser user, string code)
    {
        var hashes = await ReadAsync(user);
        var candidate = Convert.FromHexString(Hash(user.Id, code));
        var match = hashes.FirstOrDefault(hash => CryptographicOperations.FixedTimeEquals(Convert.FromHexString(hash), candidate));
        return match is not null && (await users.SetAuthenticationTokenAsync(user, Provider, Key,
            JsonSerializer.Serialize(hashes.Where(hash => hash != match)))).Succeeded;
    }
    // Authenticated handlers hold the account gate and have confirmed a current credential.
    public async Task<string[]?> GenerateAsync(LocalUser user)
    {
        if (await users.IsLockedOutAsync(user) || await deletion.IsPendingAsync(user)) return null;
        var codes = Enumerable.Range(0, 10).Select(_ => Convert.ToHexString(RandomNumberGenerator.GetBytes(16)))
            .Select(raw => string.Join("-", Enumerable.Range(0, 4).Select(index => raw.Substring(index * 8, 8)))).ToArray();
        await using var tx = await registry.Database.BeginTransactionAsync();
        if (!(await users.SetAuthenticationTokenAsync(user, Provider, Key, JsonSerializer.Serialize(codes.Select(code => Hash(user.Id, code))))).Succeeded ||
            !(await users.UpdateSecurityStampAsync(user)).Succeeded) return null;
        await tx.CommitAsync();
        return codes;
    }
    public async Task<bool> RevokeAsync(LocalUser user)
    {
        await using var tx = await registry.Database.BeginTransactionAsync();
        if (!(await users.RemoveAuthenticationTokenAsync(user, Provider, Key)).Succeeded || !(await users.UpdateSecurityStampAsync(user)).Succeeded) return false;
        await tx.CommitAsync();
        return true;
    }
    public async Task<bool> RecoverAsync(string username, string code, string password, CancellationToken token)
    {
        var candidate = await users.FindByNameAsync(username);
        if (candidate is null) return false;
        var gate = stores.Gate(candidate.Id);
        await gate.WaitAsync(token);
        try
        {
            registry.ChangeTracker.Clear();
            var user = await users.FindByIdAsync(candidate.Id);
            if (user is null || await users.IsLockedOutAsync(user) || await deletion.IsPendingAsync(user)) return false;
            var hashes = await ReadAsync(user);
            var match = hashes.FirstOrDefault(hash => CryptographicOperations.FixedTimeEquals(Convert.FromHexString(hash), Convert.FromHexString(Hash(user.Id, code))));
            if (match is null) { await users.AccessFailedAsync(user); return false; }
            await using var tx = await registry.Database.BeginTransactionAsync(token);
            var reset = await users.GeneratePasswordResetTokenAsync(user);
            if (!(await users.ResetPasswordAsync(user, reset, password)).Succeeded ||
                !(await users.SetAuthenticationTokenAsync(user, Provider, Key, JsonSerializer.Serialize(hashes.Where(hash => hash != match)))).Succeeded ||
                !(await users.ResetAccessFailedCountAsync(user)).Succeeded || !(await users.SetLockoutEndDateAsync(user, null)).Succeeded ||
                !(await users.RemoveAuthenticationTokenAsync(user, "TaxManager.EmailRecovery", "PendingEmail")).Succeeded ||
                !(await users.RemoveAuthenticationTokenAsync(user, "TaxManager.EmailRecovery", "ResetRequest")).Succeeded ||
                !(await users.SetTwoFactorEnabledAsync(user, false)).Succeeded ||
                !(await users.RemoveAuthenticationTokenAsync(user, "[AspNetUserStore]", "AuthenticatorKey")).Succeeded ||
                !(await users.RemoveAuthenticationTokenAsync(user, ReplayResistantAuthenticator.Provider, ReplayResistantAuthenticator.LastStep)).Succeeded ||
                !(await users.RemoveAuthenticationTokenAsync(user, ReplayResistantAuthenticator.Provider, "Setup")).Succeeded) return false;
            await tx.CommitAsync(token);
            return true;
        }
        finally { gate.Release(); }
    }
    private async Task<string[]> ReadAsync(LocalUser user)
    {
        var value = await users.GetAuthenticationTokenAsync(user, Provider, Key);
        if (value is null) return [];
        var hashes = JsonSerializer.Deserialize<string[]>(value);
        if (hashes is null || hashes.Length > 10 || hashes.Any(hash => hash is null || hash.Length != 64 || !hash.All(Uri.IsHexDigit)) || hashes.Distinct().Count() != hashes.Length)
            throw new InvalidDataException("Invalid backup code metadata.");
        return hashes;
    }
    private static string Hash(string userId, string code) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(userId + "|" + code.Replace("-", "").Replace(" ", "").ToUpperInvariant())));
}
