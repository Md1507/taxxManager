using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.WebUtilities;

namespace TaxManager.Web.Accounts;

public sealed record TwoFactorChallenge(string User, string Stamp, string Destination, DateTimeOffset Expires);

// Identity's preliminary cookie names the user; server state additionally binds the stamp and prevents cookie replay.
public sealed class TwoFactorChallenges(TimeProvider clock)
{
    private const string Cookie = "__Host-taxmanager.two-factor-request";
    private readonly ConcurrentDictionary<string, TwoFactorChallenge> pending = new();
    public void Issue(HttpContext context, LocalUser user, string destination)
    {
        foreach (var item in pending.Where(item => item.Value.Expires <= clock.GetUtcNow())) pending.TryRemove(item.Key, out _);
        Clear(context);
        if (pending.Count >= 2048) throw new InvalidOperationException("Too many pending sign-ins.");
        var nonce = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        pending[nonce] = new(user.Id, user.SecurityStamp!, destination, clock.GetUtcNow().AddMinutes(5));
        context.Response.Cookies.Append(Cookie, nonce, new() { Secure = true, HttpOnly = true, SameSite = SameSiteMode.Strict, Path = "/", MaxAge = TimeSpan.FromMinutes(5), IsEssential = true });
    }
    public TwoFactorChallenge? Read(HttpContext context, LocalUser user) => context.Request.Cookies[Cookie] is { } nonce &&
        pending.TryGetValue(nonce, out var value) && value.User == user.Id && value.Stamp == user.SecurityStamp && value.Expires > clock.GetUtcNow() ? value : null;
    public bool Take(HttpContext context, LocalUser user)
    {
        if (Read(context, user) is null) return false;
        var taken = pending.TryRemove(context.Request.Cookies[Cookie]!, out _);
        context.Response.Cookies.Delete(Cookie, new() { Secure = true, HttpOnly = true, SameSite = SameSiteMode.Strict, Path = "/" });
        return taken;
    }
    public void Clear(HttpContext context)
    {
        if (context.Request.Cookies[Cookie] is { } old) pending.TryRemove(old, out _);
        context.Response.Cookies.Delete(Cookie, new() { Secure = true, HttpOnly = true, SameSite = SameSiteMode.Strict, Path = "/" });
    }
}
