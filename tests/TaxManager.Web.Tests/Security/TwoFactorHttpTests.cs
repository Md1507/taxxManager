using System.Buffers.Binary;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaxManager.Web.Accounts;
using TaxManager.Web.Demo;
using Xunit;
using static TaxManager.Web.Tests.Security.PasskeyHttpTests;

namespace TaxManager.Web.Tests.Security;

public sealed class TwoFactorHttpTests
{
    internal const string Manage = "/tai-khoan/xac-thuc-hai-buoc";
    internal const string Prompt = "/tai-khoan/xac-thuc-dang-nhap";
    private const string Login = "/tai-khoan/dang-nhap";

    [Fact]
    public async Task Enrollment_requires_password_csrf_verified_code_and_saved_recovery_codes()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host);
        await SignIn(owner);
        var csrf = Token(await owner.GetStringAsync(Manage));
        Assert.Equal(HttpStatusCode.BadRequest, (await owner.PostAsync(Manage + "?handler=Start", Form("", ("Password", Password)))).StatusCode);
        using var wrongPassword = await owner.PostAsync(Manage + "?handler=Start", Form(csrf, ("Password", "wrong")));
        Assert.DoesNotContain("data:image/png", await wrongPassword.Content.ReadAsStringAsync());
        using var premature = await owner.PostAsync(Manage + "?handler=Enable", Form(csrf, ("ConfirmSaved", "true")));
        Assert.Contains("hết hạn", Html(await premature.Content.ReadAsStringAsync()));
        var setup = await Start(owner);
        var key = await Key(host, user.Id);
        Assert.Contains(key, setup);
        Assert.Contains("data:image/png;base64,", setup);
        Assert.DoesNotContain(key, await owner.GetStringAsync(Manage));
        using var wrongCode = await owner.PostAsync(Manage + "?handler=Verify", Form(Token(setup), ("Code", "abcdef")));
        Assert.Contains("Mã chưa đúng", Html(await wrongCode.Content.ReadAsStringAsync()));
        using var verified = await owner.PostAsync(Manage + "?handler=Verify", Form(Token(await wrongCode.Content.ReadAsStringAsync()), ("Code", Totp(key, -1))));
        var saved = Html(await verified.Content.ReadAsStringAsync());
        var codes = ExtractCodes(saved);
        Assert.Equal(10, codes.Length);
        Assert.False(await Enabled(host, user.Id));
        using var notSaved = await owner.PostAsync(Manage + "?handler=Enable", Form(Token(saved)));
        Assert.Contains("Xác nhận đã lưu", Html(await notSaved.Content.ReadAsStringAsync()));
        using var enable = await owner.PostAsync(Manage + "?handler=Enable", Form(Token(await notSaved.Content.ReadAsStringAsync()), ("ConfirmSaved", "true")));
        Assert.Equal(HttpStatusCode.Redirect, enable.StatusCode);
        Assert.True(await Enabled(host, user.Id));
        var finalPage = Html(await owner.GetStringAsync(Manage));
        Assert.Contains("Đã bật Authenticator", finalPage);
        foreach (var code in codes) Assert.DoesNotContain(code, finalPage);
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LocalIdentityDb>();
        var encrypted = (await db.UserTokens.SingleAsync(t => t.UserId == user.Id && t.Name == "AuthenticatorKey")).Value!;
        Assert.StartsWith("totp1:", encrypted);
        Assert.DoesNotContain(key, encrypted);
        var export = scope.ServiceProvider.GetRequiredService<AccountSecretProtection>();
        Assert.Equal(key, export.Unprotect(user.Id, encrypted));
        Assert.ThrowsAny<Exception>(() => export.Unprotect(Guid.NewGuid().ToString(), encrypted));
        using var exported = await owner.PostAsync("/tai-khoan/xuat-du-lieu", Form(Token(await owner.GetStringAsync("/tai-khoan/xuat-du-lieu")), ("Password", Password)));
        var json = await exported.Content.ReadAsStringAsync();
        Assert.True(JsonDocument.Parse(json).RootElement.GetProperty("account").GetProperty("twoFactorEnabled").GetBoolean());
        Assert.DoesNotContain(key, json);
        Assert.DoesNotContain(encrypted, json);
        Assert.DoesNotContain("LastStep", json);
    }

    [Fact]
    public async Task Password_grants_only_pending_state_and_correct_code_completes_sign_in_once()
    {
        await using var host = await Host();
        var user = await Account(host);
        var key = await EnableDirect(host, user.Id);
        var cookies = new CookieContainer();
        using var client = Client(host, cookies);
        await Begin(client, "/ho-so?view=annual");
        var pendingCookies = cookies.GetCookies(host.Address).Cast<Cookie>().Select(c => new Cookie(c.Name, c.Value, c.Path)).ToArray();
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync("/ho-so")).StatusCode);
        var csrf = Token(await client.GetStringAsync(Prompt));
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync(Prompt, Form("", ("Code", Totp(key))))).StatusCode);
        using var invalid = await client.PostAsync(Prompt, Form(csrf, ("Code", "abcdef")));
        Assert.Contains("Mã chưa đúng", Html(await invalid.Content.ReadAsStringAsync()));
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync("/ho-so")).StatusCode);
        var code = Totp(key);
        using var good = await client.PostAsync(Prompt, Form(csrf, ("Code", code.Insert(3, " "))));
        Assert.Equal(HttpStatusCode.Redirect, good.StatusCode);
        Assert.Equal("/ho-so?view=annual", good.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/ho-so")).StatusCode);
        var replayJar = new CookieContainer();
        foreach (var cookie in pendingCookies) replayJar.Add(host.Address, cookie);
        using var replay = Client(host, replayJar);
        using var rejected = await replay.PostAsync(Prompt, Form(csrf, ("Code", Totp(key, 1))));
        Assert.Equal(Login, rejected.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.Redirect, (await replay.GetAsync("/ho-so")).StatusCode);
        using var second = Client(host);
        await Begin(second);
        using var sameCode = await Send(second, code);
        Assert.Equal(HttpStatusCode.OK, sameCode.StatusCode);
        Assert.Contains("Mã chưa đúng", Html(await sameCode.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Backup_code_requires_password_challenge_is_single_use_and_keeps_totp_enabled()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host);
        await SignIn(owner);
        var codes = await BackupCodesHttpTests.Generate(owner);
        await EnableDirect(host, user.Id);
        using var client = Client(host);
        Assert.Equal(Login, (await client.GetAsync(Prompt)).Headers.Location!.OriginalString);
        await Begin(client);
        using var valid = await Send(client, codes[0], recovery: true);
        Assert.Equal(HttpStatusCode.Redirect, valid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/ho-so")).StatusCode);
        Assert.True(await Enabled(host, user.Id));
        using var other = Client(host);
        await Begin(other);
        using var replay = await Send(other, codes[0], recovery: true);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        using var scope = host.Services.CreateScope();
        Assert.Equal(9, await scope.ServiceProvider.GetRequiredService<BackupCodes>().CountAsync(user));
    }

    [Theory]
    [InlineData("stamp")]
    [InlineData("locked")]
    [InlineData("deleting")]
    [InlineData("expired")]
    public async Task Stale_expired_locked_or_deleting_pending_user_cannot_sign_in(string failure)
    {
        var clock = new Clock();
        await using var host = await Host(clock: clock);
        var user = await Account(host);
        var key = await EnableDirect(host, user.Id);
        using var client = Client(host);
        await Begin(client);
        var csrf = Token(await client.GetStringAsync(Prompt));
        using (var scope = host.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
            var fresh = (await users.FindByIdAsync(user.Id))!;
            if (failure == "stamp") await users.UpdateSecurityStampAsync(fresh);
            if (failure == "locked") await users.SetLockoutEndDateAsync(fresh, DateTimeOffset.UtcNow.AddMinutes(5));
            if (failure == "deleting") await users.AddClaimAsync(fresh, new(AccountDeletion.ClaimType, "synthetic"));
            if (failure == "expired") clock.Advance(TimeSpan.FromMinutes(6));
        }
        using var rejected = await client.PostAsync(Prompt, Form(csrf, ("Code", Totp(key))));
        Assert.Equal(Login, rejected.Headers.Location!.OriginalString);
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync("/ho-so")).StatusCode);
    }

    [Fact]
    public async Task Concurrent_same_totp_in_two_password_challenges_signs_in_only_once()
    {
        await using var host = await Host();
        var user = await Account(host);
        var key = await EnableDirect(host, user.Id);
        using var first = Client(host);
        using var second = Client(host);
        await Begin(first); await Begin(second);
        var firstCsrf = Token(await first.GetStringAsync(Prompt));
        var secondCsrf = Token(await second.GetStringAsync(Prompt));
        var code = Totp(key);
        var results = await Task.WhenAll(first.PostAsync(Prompt, Form(firstCsrf, ("Code", code))), second.PostAsync(Prompt, Form(secondCsrf, ("Code", code))));
        Assert.Single(results, r => r.StatusCode == HttpStatusCode.Redirect);
        Assert.Single(results, r => r.StatusCode == HttpStatusCode.OK);
        foreach (var result in results) result.Dispose();
    }

    [Fact]
    public async Task Five_wrong_codes_lock_account_without_consuming_valid_code()
    {
        await using var host = await Host();
        var user = await Account(host);
        var key = await EnableDirect(host, user.Id);
        using var client = Client(host);
        await Begin(client);
        var csrf = Token(await client.GetStringAsync(Prompt));
        for (var i = 0; i < 5; i++)
        {
            using var wrong = await client.PostAsync(Prompt, Form(csrf, ("Code", "abcdef")));
            Assert.Equal(HttpStatusCode.OK, wrong.StatusCode);
        }
        using var valid = await client.PostAsync(Prompt, Form(csrf, ("Code", Totp(key))));
        Assert.Equal(Login, valid.Headers.Location!.OriginalString);
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        Assert.True(await users.IsLockedOutAsync((await users.FindByIdAsync(user.Id))!));
    }

    [Fact]
    public async Task Disable_requires_password_and_fresh_code_revokes_other_sessions_and_removes_seed()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host); using var other = Client(host);
        await SignIn(owner); await SignIn(other);
        var key = await EnableDirect(host, user.Id, rotateStamp: false);
        using var noPassword = await owner.PostAsync(Manage + "?handler=Disable", Form(Token(await owner.GetStringAsync(Manage)), ("Code", Totp(key))));
        Assert.True(await Enabled(host, user.Id));
        using var noCode = await owner.PostAsync(Manage + "?handler=Disable", Form(Token(await noPassword.Content.ReadAsStringAsync()), ("Password", Password)));
        Assert.True(await Enabled(host, user.Id));
        using var good = await owner.PostAsync(Manage + "?handler=Disable", Form(Token(await noCode.Content.ReadAsStringAsync()), ("Password", Password), ("Code", Totp(key))));
        Assert.Equal(HttpStatusCode.Redirect, good.StatusCode);
        Assert.False(await Enabled(host, user.Id));
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("/ho-so")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await other.GetAsync("/ho-so")).StatusCode);
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        Assert.Null(await users.GetAuthenticatorKeyAsync((await users.FindByIdAsync(user.Id))!));
    }

    [Fact]
    public async Task Encrypted_seed_survives_restart_and_reset_by_backup_code_removes_lost_authenticator()
    {
        string root, key, usedCode; LocalUser user; string[] codes;
        await using (var host = await Host())
        {
            root = host.Services.GetRequiredService<SyntheticDatabase>().RootPath;
            user = await Account(host);
            using var owner = Client(host); await SignIn(owner);
            codes = await BackupCodesHttpTests.Generate(owner);
            key = await EnableDirect(host, user.Id);
            using var firstLogin = Client(host);
            await Begin(firstLogin);
            usedCode = Totp(key, -1);
            using var firstSuccess = await Send(firstLogin, usedCode);
            Assert.Equal(HttpStatusCode.Redirect, firstSuccess.StatusCode);
        }
        await using var reopened = await Host(root);
        Assert.Equal(key, await Key(reopened, user.Id));
        using var login = Client(reopened);
        await Begin(login);
        using var reused = await Send(login, usedCode);
        Assert.Equal(HttpStatusCode.OK, reused.StatusCode);
        using var success = await Send(login, Totp(key));
        Assert.Equal(HttpStatusCode.Redirect, success.StatusCode);
        using var recovery = Client(reopened);
        const string path = "/tai-khoan/khoi-phuc-bang-ma";
        using var reset = await recovery.PostAsync(path, Form(Token(await recovery.GetStringAsync(path)), ("Username", "alice"), ("RecoveryCode", codes[0]), ("Password", "new synthetic password"), ("ConfirmPassword", "new synthetic password")));
        Assert.Equal(HttpStatusCode.Redirect, reset.StatusCode);
        Assert.False(await Enabled(reopened, user.Id));
        using var scope = reopened.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        var fresh = (await users.FindByIdAsync(user.Id))!;
        Assert.Null(await users.GetAuthenticatorKeyAsync(fresh));
        Assert.Equal(user.StoreRoot, fresh.StoreRoot);
        await SignIn(recovery, password: "new synthetic password");
        Assert.Equal(HttpStatusCode.OK, (await recovery.GetAsync("/ho-so")).StatusCode);
    }

    [Fact]
    public async Task Passkey_with_user_verification_remains_one_step_with_totp_enabled()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host); await SignIn(owner);
        using var authenticator = new Authenticator();
        await Register(owner, authenticator, user.Id);
        await EnableDirect(host, user.Id);
        using var client = Client(host);
        await PasskeyLogin(client, authenticator, user.Id);
    }

    [Fact]
    public async Task Cancel_setup_removes_secret_and_get_never_enables_or_exposes_it()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host); await SignIn(owner);
        var setup = await Start(owner);
        using var cancel = await owner.PostAsync(Manage + "?handler=Cancel", Form(Token(setup)));
        Assert.Equal(HttpStatusCode.Redirect, cancel.StatusCode);
        Assert.False(await Enabled(host, user.Id));
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        Assert.Null(await users.GetAuthenticatorKeyAsync((await users.FindByIdAsync(user.Id))!));
    }

    [Fact]
    public async Task Setup_expiry_prevents_verification_and_enabling()
    {
        var clock = new Clock();
        await using var host = await Host(clock: clock);
        var user = await Account(host);
        using var owner = Client(host); await SignIn(owner);
        var setup = await Start(owner);
        var key = await Key(host, user.Id);
        clock.Advance(TimeSpan.FromMinutes(11));
        using var verify = await owner.PostAsync(Manage + "?handler=Verify", Form(Token(setup), ("Code", Totp(key))));
        Assert.Contains("hết hạn", Html(await verify.Content.ReadAsStringAsync()));
        using var enable = await owner.PostAsync(Manage + "?handler=Enable", Form(Token(await verify.Content.ReadAsStringAsync()), ("ConfirmSaved", "true")));
        Assert.Contains("hết hạn", Html(await enable.Content.ReadAsStringAsync()));
        Assert.False(await Enabled(host, user.Id));
    }

    [Fact]
    public async Task Existing_backup_codes_require_explicit_replacement_and_start_does_not_replace_them()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host); await SignIn(owner);
        await BackupCodesHttpTests.Generate(owner);
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LocalIdentityDb>();
        var original = (await db.UserTokens.AsNoTracking().SingleAsync(t => t.UserId == user.Id && t.Name == "Hashes")).Value;
        using var denied = await owner.PostAsync(Manage + "?handler=Start", Form(Token(await owner.GetStringAsync(Manage)), ("Password", Password)));
        Assert.Contains("Xác nhận thay bộ mã", Html(await denied.Content.ReadAsStringAsync()));
        Assert.DoesNotContain("data:image/png", await denied.Content.ReadAsStringAsync());
        await Start(owner);
        Assert.Equal(original, (await db.UserTokens.AsNoTracking().SingleAsync(t => t.UserId == user.Id && t.Name == "Hashes")).Value);
        Assert.False(await Enabled(host, user.Id));
    }

    internal static async Task<string> Start(HttpClient client)
    {
        using var response = await client.PostAsync(Manage + "?handler=Start", Form(Token(await client.GetStringAsync(Manage)), ("Password", Password), ("ConfirmReplace", "true")));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = Html(await response.Content.ReadAsStringAsync());
        Assert.Contains("data:image/png;base64,", html);
        return html;
    }
    internal static async Task<string> EnableDirect(DemoHost host, string id, bool rotateStamp = true)
    {
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        var user = (await users.FindByIdAsync(id))!;
        var stamp = user.SecurityStamp;
        Assert.True((await users.ResetAuthenticatorKeyAsync(user)).Succeeded);
        Assert.True((await users.SetTwoFactorEnabledAsync(user, true)).Succeeded);
        if (!rotateStamp) { user.SecurityStamp = stamp; Assert.True((await users.UpdateAsync(user)).Succeeded); }
        return (await users.GetAuthenticatorKeyAsync(user))!;
    }
    internal static async Task<string> Key(DemoHost host, string id)
    {
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        return (await users.GetAuthenticatorKeyAsync((await users.FindByIdAsync(id))!))!;
    }
    private static async Task<bool> Enabled(DemoHost host, string id)
    {
        using var scope = host.Services.CreateScope();
        return (await scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>().FindByIdAsync(id))!.TwoFactorEnabled;
    }
    internal static async Task Begin(HttpClient client, string returnUrl = "/ho-so")
    {
        using var response = await client.PostAsync(Login + "?returnUrl=" + Uri.EscapeDataString(returnUrl), Form(Token(await client.GetStringAsync(Login)), ("Username", "alice"), ("Password", Password)));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(Prompt, response.Headers.Location!.OriginalString);
    }
    private static async Task<HttpResponseMessage> Send(HttpClient client, string code, bool recovery = false) =>
        await client.PostAsync(Prompt, Form(Token(await client.GetStringAsync(Prompt)), ("Code", code), ("Recovery", recovery ? "true" : "false")));
    private static string[] ExtractCodes(string html) => Regex.Matches(html, "<code>([A-F0-9-]+)</code>").Select(m => m.Groups[1].Value).ToArray();
    internal static string Totp(string secret, int offset = 0)
    {
        var bitString = string.Concat(secret.Select(c => Convert.ToString("ABCDEFGHIJKLMNOPQRSTUVWXYZ234567".IndexOf(c), 2).PadLeft(5, '0')));
        var key = Enumerable.Range(0, bitString.Length / 8).Select(i => Convert.ToByte(bitString.Substring(i * 8, 8), 2)).ToArray();
        var counter = new byte[8]; BinaryPrimitives.WriteInt64BigEndian(counter, DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30 + offset);
        var digest = HMACSHA1.HashData(key, counter); var start = digest[^1] & 15;
        return ((BinaryPrimitives.ReadUInt32BigEndian(digest.AsSpan(start, 4)) & 0x7fffffff) % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }
}
