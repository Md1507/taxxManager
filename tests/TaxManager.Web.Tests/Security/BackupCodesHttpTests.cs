using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaxManager.Web.Accounts;
using Xunit;
using static TaxManager.Web.Tests.Security.PasskeyHttpTests;

namespace TaxManager.Web.Tests.Security;

public sealed class BackupCodesHttpTests
{
    private const string Codes = "/tai-khoan/ma-du-phong";
    private const string Recover = "/tai-khoan/khoi-phuc-bang-ma";
    private const string NewPassword = "new synthetic recovery password 456";

    [Fact]
    public async Task Codes_require_csrf_and_credential_appear_once_are_hashed_and_not_exported()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var client = Client(host);
        await SignIn(client);
        var csrf = Token(await client.GetStringAsync(Codes));
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync(Codes, Form("", ("Password", Password)))).StatusCode);
        using var denied = await client.PostAsync(Codes, Form(csrf, ("Password", "wrong-secret")));
        Assert.Contains("Chưa xác nhận được tài khoản", Html(await denied.Content.ReadAsStringAsync()));
        Assert.DoesNotContain("wrong-secret", await denied.Content.ReadAsStringAsync());
        var codes = await Generate(client);
        Assert.Equal(10, codes.Length);
        Assert.Equal(10, codes.Distinct().Count());
        var page = await client.GetStringAsync(Codes);
        Assert.Contains("Còn 10 mã chưa dùng", Html(page));
        foreach (var code in codes) Assert.DoesNotContain(code, page);
        using (var scope = host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LocalIdentityDb>();
            var value = (await db.UserTokens.SingleAsync(token => token.UserId == user.Id && token.LoginProvider == "TaxManager.BackupCodes.v1")).Value!;
            var hashes = JsonSerializer.Deserialize<string[]>(value)!;
            Assert.Equal(10, hashes.Length);
            Assert.All(hashes, hash => Assert.Equal(64, hash.Length));
            foreach (var code in codes) { Assert.DoesNotContain(code, value); Assert.DoesNotContain(code.Replace("-", ""), value); }
        }
        using var exported = await client.PostAsync("/tai-khoan/xuat-du-lieu", Form(Token(await client.GetStringAsync("/tai-khoan/xuat-du-lieu")), ("Password", Password)));
        var json = await exported.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        Assert.Equal(10, document.RootElement.GetProperty("account").GetProperty("remainingBackupCodes").GetInt32());
        Assert.DoesNotContain("Hashes", json);
        foreach (var code in codes) Assert.DoesNotContain(code, json);
    }

    [Fact]
    public async Task Code_resets_password_once_and_revokes_sessions_without_changing_store()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host);
        await SignIn(owner);
        var codes = await Generate(owner);
        using var client = Client(host);
        var csrf = Token(await client.GetStringAsync(Recover));
        using var reset = await client.PostAsync(Recover, Recovery(csrf, codes[0].ToLowerInvariant().Replace("-", " ")));
        Assert.Equal(HttpStatusCode.Redirect, reset.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await owner.GetAsync("/ho-so")).StatusCode);
        using var replay = await client.PostAsync(Recover, Recovery(csrf, codes[0]));
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        var error = await replay.Content.ReadAsStringAsync();
        Assert.Contains("Chưa khôi phục được tài khoản", Html(error));
        Assert.DoesNotContain(codes[0], error);
        Assert.DoesNotContain(NewPassword, error);
        await SignIn(client, password: NewPassword);
        Assert.Contains("Còn 9 mã chưa dùng", Html(await client.GetStringAsync(Codes)));
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        var after = (await users.FindByIdAsync(user.Id))!;
        Assert.Equal(user.StoreRoot, after.StoreRoot);
        Assert.False(await users.CheckPasswordAsync(after, Password));
        Assert.True(await users.CheckPasswordAsync(after, NewPassword));
    }

    [Fact]
    public async Task Invalid_password_does_not_consume_code_and_wrong_user_cannot_use_it()
    {
        await using var host = await Host();
        var alice = await Account(host);
        await Account(host, "bob");
        using var owner = Client(host);
        await SignIn(owner);
        var codes = await Generate(owner);
        using var client = Client(host);
        var csrf = Token(await client.GetStringAsync(Recover));
        using var wrongOwner = await client.PostAsync(Recover, Recovery(csrf, codes[0], name: "bob"));
        Assert.Equal(HttpStatusCode.OK, wrongOwner.StatusCode);
        using var shortPassword = await client.PostAsync(Recover, Recovery(csrf, codes[0], password: "short"));
        Assert.Equal(HttpStatusCode.OK, shortPassword.StatusCode);
        using var whitespace = await client.PostAsync(Recover, Recovery(csrf, codes[0], password: "        "));
        Assert.Equal(HttpStatusCode.OK, whitespace.StatusCode);
        using (var scope = host.Services.CreateScope())
        {
            Assert.Equal(10, await scope.ServiceProvider.GetRequiredService<BackupCodes>().CountAsync(alice));
        }
        using var valid = await client.PostAsync(Recover, Recovery(csrf, codes[0]));
        Assert.Equal(HttpStatusCode.Redirect, valid.StatusCode);
    }

    [Fact]
    public async Task Regenerate_and_revoke_require_explicit_confirmation_and_invalidate_old_set()
    {
        await using var host = await Host();
        await Account(host);
        using var owner = Client(host);
        await SignIn(owner);
        var first = await Generate(owner);
        var csrf = Token(await owner.GetStringAsync(Codes));
        using var noCheckbox = await owner.PostAsync(Codes, Form(csrf, ("Password", Password)));
        Assert.Contains("Đánh dấu xác nhận", Html(await noCheckbox.Content.ReadAsStringAsync()));
        var second = await Generate(owner, replacing: true);
        using var client = Client(host);
        using var denied = await client.PostAsync(Recover, Recovery(Token(await client.GetStringAsync(Recover)), first[0]));
        Assert.Equal(HttpStatusCode.OK, denied.StatusCode);
        using var revoked = await owner.PostAsync(Codes + "?handler=Revoke", Form(Token(await owner.GetStringAsync(Codes)), ("Password", Password), ("ConfirmReplace", "true")));
        Assert.Equal(HttpStatusCode.Redirect, revoked.StatusCode);
        Assert.Contains("chưa có mã dự phòng", Html(await owner.GetStringAsync(Codes)));
        using var secondDenied = await client.PostAsync(Recover, Recovery(Token(await client.GetStringAsync(Recover)), second[0]));
        Assert.Equal(HttpStatusCode.OK, secondDenied.StatusCode);
    }

    [Fact]
    public async Task Concurrent_same_code_recovers_only_once()
    {
        await using var host = await Host();
        await Account(host);
        using var owner = Client(host);
        await SignIn(owner);
        var codes = await Generate(owner);
        using var first = Client(host);
        using var second = Client(host);
        var firstToken = Token(await first.GetStringAsync(Recover));
        var secondToken = Token(await second.GetStringAsync(Recover));
        var responses = await Task.WhenAll(first.PostAsync(Recover, Recovery(firstToken, codes[0])), second.PostAsync(Recover, Recovery(secondToken, codes[0])));
        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Redirect);
        Assert.All(responses, response => Assert.Contains(response.StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.Redirect }));
        foreach (var response in responses) response.Dispose();
    }

    [Fact]
    public async Task Codes_survive_host_restart_in_same_registry_and_do_not_require_email()
    {
        string root;
        string code;
        await using (var host = await Host())
        {
            root = host.Services.GetRequiredService<TaxManager.Web.Demo.SyntheticDatabase>().RootPath;
            await Account(host);
            using var client = Client(host);
            await SignIn(client);
            code = (await Generate(client))[0];
        }
        await using var reopened = await Host(root);
        using var reader = Client(reopened);
        using var reset = await reader.PostAsync(Recover, Recovery(Token(await reader.GetStringAsync(Recover)), code));
        Assert.Equal(HttpStatusCode.Redirect, reset.StatusCode);
        await SignIn(reader, password: NewPassword);
    }

    [Fact]
    public async Task Failed_codes_apply_lockout_and_pending_deletion_cannot_recover()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host);
        await SignIn(owner);
        var codes = await Generate(owner);
        using var client = Client(host);
        var csrf = Token(await client.GetStringAsync(Recover));
        for (var index = 0; index < 5; index++)
        {
            using var failed = await client.PostAsync(Recover, Recovery(csrf, "invalid-code"));
            Assert.Equal(HttpStatusCode.OK, failed.StatusCode);
        }
        using var locked = await client.PostAsync(Recover, Recovery(csrf, codes[0]));
        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
        using (var scope = host.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
            var stored = (await users.FindByIdAsync(user.Id))!;
            Assert.True(await users.IsLockedOutAsync(stored));
            await users.SetLockoutEndDateAsync(stored, null);
            await users.AddClaimAsync(stored, new(AccountDeletion.ClaimType, "synthetic"));
        }
        using var deleting = await client.PostAsync(Recover, Recovery(csrf, codes[0]));
        Assert.Equal(HttpStatusCode.OK, deleting.StatusCode);
    }

    internal static async Task<string[]> Generate(HttpClient client, bool replacing = false)
    {
        using var response = await client.PostAsync(Codes, Form(Token(await client.GetStringAsync(Codes)), ("Password", Password), ("ConfirmReplace", replacing ? "true" : "false")));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = Html(await response.Content.ReadAsStringAsync());
        var codes = Regex.Matches(html, "<code>([A-F0-9-]+)</code>").Select(match => match.Groups[1].Value).ToArray();
        Assert.Equal(10, codes.Length);
        return codes;
    }
    private static FormUrlEncodedContent Recovery(string csrf, string code, string name = "alice", string password = NewPassword) =>
        Form(csrf, ("Username", name), ("RecoveryCode", code), ("Password", password), ("ConfirmPassword", password));
}
