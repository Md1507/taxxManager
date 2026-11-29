using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace TaxManager.Web.Accounts;

public sealed record PasskeyCeremony(string Purpose, string? User, string? Stamp, string Challenge, DateTimeOffset Expires);

// Framework verifies WebAuthn. This server state additionally prevents saved-cookie replay and cross-purpose reuse.
public sealed class PasskeyCeremonies(TimeProvider clock)
{
    private const string Cookie = "__Host-taxmanager.passkey-ceremony";
    private readonly ConcurrentDictionary<string, PasskeyCeremony> ceremonies = new();
    public void Issue(HttpContext context, string purpose, LocalUser? user, string options)
    {
        foreach (var entry in ceremonies.Where(entry => entry.Value.Expires <= clock.GetUtcNow())) ceremonies.TryRemove(entry.Key, out _);
        if (context.Request.Cookies[Cookie] is { } old) ceremonies.TryRemove(old, out _);
        if (ceremonies.Count >= 2048) throw new InvalidOperationException("Too many passkey ceremonies.");
        using var json = JsonDocument.Parse(options);
        var nonce = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        ceremonies[nonce] = new(purpose, user?.Id, user?.SecurityStamp, json.RootElement.GetProperty("challenge").GetString()!, clock.GetUtcNow().AddMinutes(2));
        context.Response.Cookies.Append(Cookie, nonce, new() { Secure = true, HttpOnly = true, SameSite = SameSiteMode.Strict, Path = "/", MaxAge = TimeSpan.FromMinutes(2), IsEssential = true });
    }
    public PasskeyCeremony? Take(HttpContext context, string purpose, string credential)
    {
        context.Response.Cookies.Delete(Cookie, new() { Secure = true, HttpOnly = true, SameSite = SameSiteMode.Strict, Path = "/" });
        if (context.Request.Cookies[Cookie] is not { } nonce || !ceremonies.TryRemove(nonce, out var ceremony) ||
            ceremony.Purpose != purpose || ceremony.Expires <= clock.GetUtcNow()) return null;
        try
        {
            using var json = JsonDocument.Parse(credential);
            var encoded = json.RootElement.GetProperty("response").GetProperty("clientDataJSON").GetString()!;
            using var client = JsonDocument.Parse(WebEncoders.Base64UrlDecode(encoded));
            return client.RootElement.GetProperty("challenge").GetString() == ceremony.Challenge ? ceremony : null;
        }
        catch (Exception ex) when (ex is JsonException or FormatException or InvalidOperationException or KeyNotFoundException or ArgumentException) { return null; }
    }
}
