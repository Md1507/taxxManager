using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace TaxManager.Web.Accounts;

// External cookies are bearer credentials too. Consume server state before issuing
// an application session, and bind existing accounts to their stamp at callback time.
public sealed class GoogleLoginTickets(TimeProvider clock)
{
    private const string Key = "taxmanager.google.login-ticket";
    private sealed record Ticket(string Subject, string? User, string? Stamp, DateTimeOffset Expires);
    private readonly ConcurrentDictionary<string, Ticket> pending = new();

    public bool Issue(AuthenticationProperties properties, string subject, string? user, string? stamp)
    {
        foreach (var item in pending.Where(item => item.Value.Expires <= clock.GetUtcNow()))
            pending.TryRemove(item.Key, out _);
        if (pending.Count >= 2048) return false;
        var nonce = Guid.NewGuid().ToString("N");
        pending[nonce] = new(subject, user, stamp, clock.GetUtcNow().AddMinutes(5));
        properties.Items[Key] = nonce;
        return true;
    }

    public bool Matches(ExternalLoginInfo info, string? user, string? stamp) =>
        info.AuthenticationProperties?.Items.TryGetValue(Key, out var nonce) == true && nonce is not null &&
        pending.TryGetValue(nonce, out var ticket) && Valid(ticket, info, user, stamp);

    public bool Take(ExternalLoginInfo info, string? user, string? stamp) =>
        info.AuthenticationProperties?.Items.TryGetValue(Key, out var nonce) == true && nonce is not null &&
        pending.TryRemove(nonce, out var ticket) && Valid(ticket, info, user, stamp);

    private bool Valid(Ticket ticket, ExternalLoginInfo info, string? user, string? stamp) =>
        info.LoginProvider == GoogleSignIn.Scheme && ticket.Subject == info.ProviderKey &&
        ticket.User == user && ticket.Stamp == stamp && ticket.Expires > clock.GetUtcNow();
}
