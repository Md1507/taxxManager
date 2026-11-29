using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace TaxManager.Web.Accounts;

// Identity validates TOTP. The account gate plus durable counter prevents a valid time code being reused.
public sealed class ReplayResistantAuthenticator(TimeProvider clock) : AuthenticatorTokenProvider<LocalUser>
{
    public const string Provider = "TaxManager.Totp.v1";
    public const string LastStep = "LastStep";
    public override async Task<bool> ValidateAsync(string purpose, string token, UserManager<LocalUser> manager, LocalUser user)
    {
        if (token.Length != 6 || token.Any(c => c is < '0' or > '9') || !await base.ValidateAsync(purpose, token, manager, user)) return false;
        var key = await manager.GetAuthenticatorKeyAsync(user) ?? throw new InvalidDataException("Missing authenticator key.");
        var step = MatchStep(key, token, clock.GetUtcNow().ToUnixTimeSeconds() / 30);
        if (step is null) return false;
        var previous = await manager.GetAuthenticationTokenAsync(user, Provider, LastStep);
        if (previous is not null && step <= long.Parse(previous, CultureInfo.InvariantCulture)) return false;
        return (await manager.SetAuthenticationTokenAsync(user, Provider, LastStep, step.Value.ToString(CultureInfo.InvariantCulture))).Succeeded;
    }
    private static long? MatchStep(string secret, string token, long current)
    {
        // RFC 6238/HOTP truncation, same 30-second step and +/-2 tolerance as Identity's authenticator provider.
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        var bytes = new List<byte>();
        var buffer = 0; var bits = 0;
        foreach (var c in secret.TrimEnd('='))
        {
            var digit = alphabet.IndexOf(c);
            if (digit < 0) throw new InvalidDataException("Invalid authenticator key.");
            buffer = (buffer << 5) | digit; bits += 5;
            if (bits >= 8) { bits -= 8; bytes.Add((byte)(buffer >> bits)); }
        }
        var key = bytes.ToArray();
        try
        {
            Span<byte> counter = stackalloc byte[8];
            foreach (var offset in new[] { 0, -1, 1, -2, 2 })
            {
                var step = current + offset;
                BinaryPrimitives.WriteInt64BigEndian(counter, step);
                var hash = HMACSHA1.HashData(key, counter);
                var index = hash[^1] & 15;
                var number = BinaryPrimitives.ReadUInt32BigEndian(hash.AsSpan(index, 4)) & 0x7fffffff;
                var expected = (number % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
                if (CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(token))) return step;
            }
            return null;
        }
        finally { CryptographicOperations.ZeroMemory(key); }
    }
}
