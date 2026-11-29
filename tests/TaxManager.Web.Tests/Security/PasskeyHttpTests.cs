using System.Buffers.Binary;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaxManager.Web.Accounts;
using TaxManager.Web.Demo;
using Xunit;

namespace TaxManager.Web.Tests.Security;

// A synthetic authenticator signs actual WebAuthn payloads. The Identity passkey handler is never mocked.
public sealed class PasskeyHttpTests
{
    internal const string Password = "synthetic passkey password 123";
    internal const string Manage = "/tai-khoan/passkey";
    internal const string Entry = "/tai-khoan/dang-nhap-passkey";
    internal const string Origin = "https://localhost:5088";

    [Fact]
    public async Task Disabled_passkey_is_hidden_and_enabled_settings_require_fixed_https_localhost()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var client = host.AccountClient();
        Assert.DoesNotContain("data-passkey-form", await client.GetStringAsync("/tai-khoan/dang-nhap"));
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(Entry)).StatusCode);
        foreach (var origin in new[] { "http://localhost", "https://outside.invalid", "https://127.0.0.1:5088", "https://localhost/a" })
            await Assert.ThrowsAsync<InvalidOperationException>(() => Host(origin: origin));
    }

    [Fact]
    public async Task Login_starts_passkey_on_same_page_and_registration_name_is_optional()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var client = Client(host);
        var login = await client.GetStringAsync("/tai-khoan/dang-nhap?returnUrl=%2FForecast");
        var passkeyForm = Regex.Match(login, "<form[^>]*data-passkey-form=\"get\"[\\s\\S]*?</form>").Value;
        Assert.Contains("action=\"" + Entry + "\"", passkeyForm);
        Assert.Contains("data-passkey-start", passkeyForm);
        Assert.DoesNotContain("name=\"Password\"", passkeyForm);
        Assert.Contains("value=\"/Forecast\"", passkeyForm);
        await SignIn(client);
        using var authenticator = new Authenticator();
        var csrf = Token(await client.GetStringAsync(Manage));
        using var options = await client.PostAsync(Manage + "?handler=Options", Form(csrf, ("Password", Password)));
        Assert.Equal(HttpStatusCode.OK, options.StatusCode);
        using var complete = await client.PostAsync(Manage + "?handler=Complete", Form(csrf, ("CredentialJson", authenticator.Create(await options.Content.ReadAsStringAsync()))));
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
        using var scope = host.Services.CreateScope();
        Assert.Equal("Passkey", Assert.Single(await scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>().GetPasskeysAsync(user)).Name);
    }

    [Fact]
    public async Task Deletion_removes_passkeys_and_backup_codes_and_export_excludes_credential_material()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var client = Client(host);
        await SignIn(client);
        using var authenticator = new Authenticator();
        await Register(client, authenticator, user.Id);
        await BackupCodesHttpTests.Generate(client);
        const string export = "/tai-khoan/xuat-du-lieu";
        using var response = await client.PostAsync(export, Form(Token(await client.GetStringAsync(export)), ("Password", Password)));
        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        var key = Assert.Single(document.RootElement.GetProperty("account").GetProperty("passkeys").EnumerateArray());
        Assert.Equal(new[] { "createdAt", "isBackedUp", "name" }, key.EnumerateObject().Select(property => property.Name).Order().ToArray());
        Assert.DoesNotContain(WebEncoders.Base64UrlEncode(authenticator.Id), json);
        const string delete = "/tai-khoan/xoa";
        using var deleted = await client.PostAsync(delete, Form(Token(await client.GetStringAsync(delete)), ("Password", Password), ("ConfirmDeletion", "true")));
        Assert.Equal(HttpStatusCode.Redirect, deleted.StatusCode);
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LocalIdentityDb>();
        Assert.Empty(await db.UserPasskeys.Where(key => key.UserId == user.Id).ToArrayAsync());
        Assert.Empty(await db.UserTokens.Where(token => token.UserId == user.Id).ToArrayAsync());
        Assert.Null(await db.Users.FindAsync(user.Id));
    }

    [Fact]
    public async Task Attestation_and_assertion_use_real_handler_keep_same_store_and_reject_saved_cookie_replay()
    {
        string root;
        LocalUser user;
        using var authenticator = new Authenticator();
        await using (var host = await Host())
        {
            root = host.Services.GetRequiredService<SyntheticDatabase>().RootPath;
            user = await Account(host);
            using var owner = Client(host);
            await SignIn(owner);
            await Register(owner, authenticator, user.Id);
            Assert.Contains("Máy cá nhân", Html(await owner.GetStringAsync(Manage)));
            using (var scope = host.Services.CreateScope())
            {
                var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
                var key = Assert.Single(await users.GetPasskeysAsync((await users.FindByIdAsync(user.Id))!));
                Assert.True(key.IsUserVerified);
                Assert.Equal(authenticator.Id, key.CredentialId);
            }
            var cookies = new CookieContainer();
            using var anonymous = Client(host, cookies);
            var csrf = Token(await anonymous.GetStringAsync(Entry));
            using var options = await anonymous.PostAsync(Entry + "?handler=Options", Form(csrf));
            var assertion = authenticator.Assert(await options.Content.ReadAsStringAsync(), user.Id);
            var saved = cookies.GetCookies(host.Address).Cast<Cookie>().Select(cookie => new Cookie(cookie.Name, cookie.Value, cookie.Path, cookie.Domain)).ToArray();
            using var loggedIn = await anonymous.PostAsync(Entry + "?handler=Complete", Form(csrf, ("CredentialJson", assertion), ("ReturnUrl", "https://outside.invalid")));
            Assert.Equal(HttpStatusCode.OK, loggedIn.StatusCode);
            using var result = JsonDocument.Parse(await loggedIn.Content.ReadAsStringAsync());
            Assert.Equal("/ho-so", result.RootElement.GetProperty("redirect").GetString());
            Assert.Contains("alice", Html(await anonymous.GetStringAsync("/tai-khoan")));
            var replayCookies = new CookieContainer();
            foreach (var cookie in saved) replayCookies.Add(host.Address, cookie);
            using var replayClient = Client(host, replayCookies);
            using var replay = await replayClient.PostAsync(Entry + "?handler=Complete", Form(csrf, ("CredentialJson", assertion)));
            Assert.Equal(HttpStatusCode.BadRequest, replay.StatusCode);
            Assert.Equal(HttpStatusCode.Redirect, (await replayClient.GetAsync("/ho-so")).StatusCode);
        }
        await using var reopened = await Host(root);
        using var reader = Client(reopened);
        await PasskeyLogin(reader, authenticator, user.Id);
        using var reopenedScope = reopened.Services.CreateScope();
        Assert.Equal(user.StoreRoot, (await reopenedScope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>().FindByIdAsync(user.Id))!.StoreRoot);
    }

    [Fact]
    public async Task Creating_options_requires_csrf_current_credential_exact_origin_and_enforces_uv()
    {
        await using var host = await Host();
        await Account(host);
        using var client = Client(host);
        await SignIn(client);
        var token = Token(await client.GetStringAsync(Manage));
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync(Manage + "?handler=Options", Form("", ("Name", "name"), ("Password", Password)))).StatusCode);
        using var denied = await client.PostAsync(Manage + "?handler=Options", Form(token, ("Name", "name"), ("Password", "wrong-secret")));
        Assert.Equal(HttpStatusCode.BadRequest, denied.StatusCode);
        Assert.DoesNotContain("wrong-secret", await denied.Content.ReadAsStringAsync());
        client.DefaultRequestHeaders.Remove("Origin");
        client.DefaultRequestHeaders.Add("Origin", "https://outside.invalid");
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync(Manage + "?handler=Options", Form(token, ("Name", "name"), ("Password", Password)))).StatusCode);
        client.DefaultRequestHeaders.Remove("Origin");
        client.DefaultRequestHeaders.Add("Origin", Origin);
        using var options = await client.PostAsync(Manage + "?handler=Options", Form(token, ("Name", "name"), ("Password", Password)));
        Assert.Equal(HttpStatusCode.OK, options.StatusCode);
        using var json = JsonDocument.Parse(await options.Content.ReadAsStringAsync());
        Assert.Equal("localhost", json.RootElement.GetProperty("rp").GetProperty("id").GetString());
        Assert.Equal("required", json.RootElement.GetProperty("authenticatorSelection").GetProperty("userVerification").GetString());
        Assert.Equal("required", json.RootElement.GetProperty("authenticatorSelection").GetProperty("residentKey").GetString());
    }

    [Theory]
    [InlineData("origin")]
    [InlineData("challenge")]
    [InlineData("uv")]
    [InlineData("crossorigin")]
    public async Task Forged_attestation_is_rejected_without_persisting_key(string fault)
    {
        await using var host = await Host();
        var user = await Account(host);
        using var client = Client(host);
        await SignIn(client);
        var csrf = Token(await client.GetStringAsync(Manage));
        using var options = await client.PostAsync(Manage + "?handler=Options", Form(csrf, ("Name", "name"), ("Password", Password)));
        using var authenticator = new Authenticator();
        var credential = authenticator.Create(await options.Content.ReadAsStringAsync(), fault);
        using var denied = await client.PostAsync(Manage + "?handler=Complete", Form(csrf, ("Name", "name"), ("CredentialJson", credential)));
        Assert.Equal(HttpStatusCode.BadRequest, denied.StatusCode);
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        Assert.Empty(await users.GetPasskeysAsync((await users.FindByIdAsync(user.Id))!));
    }

    [Theory]
    [InlineData("signature")]
    [InlineData("origin")]
    [InlineData("uv")]
    [InlineData("user")]
    public async Task Invalid_assertion_cannot_sign_in(string fault)
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host);
        await SignIn(owner);
        using var authenticator = new Authenticator();
        await Register(owner, authenticator, user.Id);
        using var client = Client(host);
        var csrf = Token(await client.GetStringAsync(Entry));
        using var options = await client.PostAsync(Entry + "?handler=Options", Form(csrf));
        var assertion = authenticator.Assert(await options.Content.ReadAsStringAsync(), user.Id, fault);
        using var denied = await client.PostAsync(Entry + "?handler=Complete", Form(csrf, ("CredentialJson", assertion)));
        Assert.Equal(HttpStatusCode.BadRequest, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await client.GetAsync("/ho-so")).StatusCode);
    }

    [Fact]
    public async Task Expired_ceremony_cannot_add_a_key()
    {
        var clock = new Clock();
        await using var host = await Host(clock: clock);
        await Account(host);
        using var client = Client(host);
        await SignIn(client);
        var csrf = Token(await client.GetStringAsync(Manage));
        using var options = await client.PostAsync(Manage + "?handler=Options", Form(csrf, ("Name", "name"), ("Password", Password)));
        using var authenticator = new Authenticator();
        var credential = authenticator.Create(await options.Content.ReadAsStringAsync());
        clock.Advance(TimeSpan.FromMinutes(3));
        using var denied = await client.PostAsync(Manage + "?handler=Complete", Form(csrf, ("Name", "name"), ("CredentialJson", credential)));
        Assert.Equal(HttpStatusCode.BadRequest, denied.StatusCode);
    }

    [Fact]
    public async Task Ceremony_bound_to_alice_cannot_add_key_to_bob_after_session_switch()
    {
        await using var host = await Host();
        var alice = await Account(host);
        var bob = await Account(host, "bob");
        var cookies = new CookieContainer();
        using var client = Client(host, cookies);
        await SignIn(client);
        var csrf = Token(await client.GetStringAsync(Manage));
        using var options = await client.PostAsync(Manage + "?handler=Options", Form(csrf, ("Name", "name"), ("Password", Password)));
        var bobCookies = new CookieContainer();
        using var bobClient = Client(host, bobCookies);
        await SignIn(bobClient, "bob");
        foreach (Cookie cookie in bobCookies.GetCookies(host.Address))
            if (cookie.Name.StartsWith("__Host-taxmanager.identity", StringComparison.Ordinal)) cookies.Add(host.Address, cookie);
        using var authenticator = new Authenticator();
        using var denied = await client.PostAsync(Manage + "?handler=Complete", Form(Token(await client.GetStringAsync(Manage)), ("Name", "name"), ("CredentialJson", authenticator.Create(await options.Content.ReadAsStringAsync()))));
        Assert.Equal(HttpStatusCode.BadRequest, denied.StatusCode);
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        Assert.Empty(await users.GetPasskeysAsync((await users.FindByIdAsync(alice.Id))!));
        Assert.Empty(await users.GetPasskeysAsync((await users.FindByIdAsync(bob.Id))!));
    }

    [Fact]
    public async Task Removal_rechecks_password_revokes_other_sessions_and_deleted_key_cannot_login()
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host);
        using var other = Client(host);
        await SignIn(owner);
        await SignIn(other);
        using var authenticator = new Authenticator();
        await Register(owner, authenticator, user.Id);
        var csrf = Token(await owner.GetStringAsync(Manage));
        var key = WebEncoders.Base64UrlEncode(authenticator.Id);
        using var denied = await owner.PostAsync(Manage + "?handler=Remove", Form(csrf, ("CredentialId", key)));
        Assert.Contains("Chưa xác nhận được tài khoản", Html(await denied.Content.ReadAsStringAsync()));
        using var removed = await owner.PostAsync(Manage + "?handler=Remove", Form(csrf, ("CredentialId", key), ("Password", Password)));
        Assert.Equal(HttpStatusCode.Redirect, removed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("/ho-so")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await other.GetAsync("/ho-so")).StatusCode);
        using var anonymous = Client(host);
        var token = Token(await anonymous.GetStringAsync(Entry));
        using var options = await anonymous.PostAsync(Entry + "?handler=Options", Form(token));
        using var failed = await anonymous.PostAsync(Entry + "?handler=Complete", Form(token, ("CredentialJson", authenticator.Assert(await options.Content.ReadAsStringAsync(), user.Id))));
        Assert.Equal(HttpStatusCode.BadRequest, failed.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Locked_or_deleting_account_cannot_authenticate_with_valid_passkey(bool deleting)
    {
        await using var host = await Host();
        var user = await Account(host);
        using var owner = Client(host);
        await SignIn(owner);
        using var authenticator = new Authenticator();
        await Register(owner, authenticator, user.Id);
        using (var scope = host.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
            var stored = (await users.FindByIdAsync(user.Id))!;
            Assert.True((deleting ? await users.AddClaimAsync(stored, new(AccountDeletion.ClaimType, "synthetic")) : await users.SetLockoutEndDateAsync(stored, DateTimeOffset.UtcNow.AddMinutes(5))).Succeeded);
        }
        using var client = Client(host);
        var csrf = Token(await client.GetStringAsync(Entry));
        using var options = await client.PostAsync(Entry + "?handler=Options", Form(csrf));
        using var result = await client.PostAsync(Entry + "?handler=Complete", Form(csrf, ("CredentialJson", authenticator.Assert(await options.Content.ReadAsStringAsync(), user.Id))));
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
    }

    internal static Task<DemoHost> Host(string? root = null, TimeProvider? clock = null, string origin = Origin) => DemoHost.StartAsync(accounts: true, syntheticRoot: root, clock: clock,
        extraArgs: ["--Authentication:Passkey:Enabled=true", "--Authentication:Passkey:Origin=" + origin]);
    internal static HttpClient Client(DemoHost host, CookieContainer? cookies = null)
    {
        var client = host.AccountClient(cookies);
        client.DefaultRequestHeaders.Host = "localhost:5088";
        client.DefaultRequestHeaders.Add("Origin", Origin);
        return client;
    }
    internal static async Task<LocalUser> Account(DemoHost host, string name = "alice")
    {
        using var store = new SyntheticDatabase(Directory.GetCurrentDirectory());
        using var scope = host.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<LocalUser>>();
        var user = new LocalUser { UserName = name, StoreRoot = store.RootPath };
        Assert.True((await users.CreateAsync(user, Password)).Succeeded);
        Assert.True((await scope.ServiceProvider.GetRequiredService<LocalDataUse>().AcceptAsync(user)).Succeeded);
        return user;
    }
    internal static async Task SignIn(HttpClient client, string name = "alice", string password = Password)
    {
        const string login = "/tai-khoan/dang-nhap";
        using var response = await client.PostAsync(login, Form(Token(await client.GetStringAsync(login)), ("Username", name), ("Password", password)));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
    internal static async Task Register(HttpClient client, Authenticator authenticator, string id)
    {
        var csrf = Token(await client.GetStringAsync(Manage));
        using var options = await client.PostAsync(Manage + "?handler=Options", Form(csrf, ("Name", "Máy cá nhân"), ("Password", Password)));
        Assert.Equal(HttpStatusCode.OK, options.StatusCode);
        using var complete = await client.PostAsync(Manage + "?handler=Complete", Form(csrf, ("Name", "Máy cá nhân"), ("CredentialJson", authenticator.Create(await options.Content.ReadAsStringAsync()))));
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
    }
    internal static async Task PasskeyLogin(HttpClient client, Authenticator authenticator, string id)
    {
        var csrf = Token(await client.GetStringAsync(Entry));
        using var options = await client.PostAsync(Entry + "?handler=Options", Form(csrf));
        using var result = await client.PostAsync(Entry + "?handler=Complete", Form(csrf, ("CredentialJson", authenticator.Assert(await options.Content.ReadAsStringAsync(), id))));
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/ho-so")).StatusCode);
    }
    internal static string Html(string html) => WebUtility.HtmlDecode(html);
    internal static string Token(string html)
    {
        var token = Html(Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value);
        Assert.NotEmpty(token);
        return token;
    }
    internal static FormUrlEncodedContent Form(string token, params (string Key, string Value)[] fields) =>
        new(fields.Select(field => new KeyValuePair<string, string>(field.Key, field.Value)).Append(new("__RequestVerificationToken", token)));
    internal sealed class Clock : TimeProvider
    {
        private DateTimeOffset now = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => now;
        public void Advance(TimeSpan duration) => now += duration;
    }
    internal sealed class Authenticator : IDisposable
    {
        private readonly ECDsa key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        public byte[] Id { get; } = RandomNumberGenerator.GetBytes(32);
        private uint count;
        public string Create(string options, string? fault = null)
        {
            using var json = JsonDocument.Parse(options);
            var client = ClientData(json, "webauthn.create", fault);
            var parameters = key.ExportParameters(false);
            byte[] cose = [0xA5, 0x01, 0x02, 0x03, 0x26, 0x20, 0x01, 0x21, 0x58, 0x20, .. parameters.Q.X!, 0x22, 0x58, 0x20, .. parameters.Q.Y!];
            byte[] auth = [.. Header(fault == "uv" ? (byte)0x41 : (byte)0x45, 0), .. new byte[16], 0, 32, .. Id, .. cose];
            byte[] attestation = [0xA3, .. Text("fmt"), .. Text("none"), .. Text("attStmt"), 0xA0, .. Text("authData"), .. Bytes(auth)];
            return JsonSerializer.Serialize(new { id = B64(Id), rawId = B64(Id), type = "public-key", response = new { clientDataJSON = B64(client), attestationObject = B64(attestation), transports = new[] { "internal" } }, clientExtensionResults = new { } });
        }
        public string Assert(string options, string userId, string? fault = null)
        {
            using var json = JsonDocument.Parse(options);
            var client = ClientData(json, "webauthn.get", fault);
            var auth = Header(fault == "uv" ? (byte)1 : (byte)5, ++count);
            var signature = key.SignData([.. auth, .. SHA256.HashData(client)], HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
            if (fault == "signature") signature[^1] ^= 0x01;
            return JsonSerializer.Serialize(new { id = B64(Id), rawId = B64(Id), type = "public-key", response = new { clientDataJSON = B64(client), authenticatorData = B64(auth), signature = B64(signature), userHandle = B64(Encoding.UTF8.GetBytes(fault == "user" ? Guid.NewGuid().ToString() : userId)) }, clientExtensionResults = new { } });
        }
        private static byte[] ClientData(JsonDocument options, string type, string? fault) => JsonSerializer.SerializeToUtf8Bytes(new { type, challenge = fault == "challenge" ? "invalid" : options.RootElement.GetProperty("challenge").GetString(), origin = fault == "origin" ? "https://outside.invalid" : Origin, crossOrigin = fault == "crossorigin" });
        private static byte[] Header(byte flags, uint counter)
        {
            var header = new byte[37];
            SHA256.HashData(Encoding.UTF8.GetBytes("localhost")).CopyTo(header, 0);
            header[32] = flags;
            BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(33), counter);
            return header;
        }
        private static byte[] Text(string value) => [(byte)(0x60 + value.Length), .. Encoding.UTF8.GetBytes(value)];
        private static byte[] Bytes(byte[] bytes) => [0x58, (byte)bytes.Length, .. bytes];
        private static string B64(byte[] value) => WebEncoders.Base64UrlEncode(value);
        public void Dispose() => key.Dispose();
    }
}
