// Loại đầu vào: transport, headers, cookie/session, anonymous/authenticated, CSRF, recovery, passkey, TOTP, Google, email, cross-account, dữ liệu nhạy cảm trong response/log, guard demo, hiệu năng đầu vào lớn
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using TaxManager.Web.Accounts;
using Xunit;

namespace TaxManager.Web.Tests.Security;

// Independent HTTP yardstick: fixtures use rendered forms and outgoing email, not Identity/DB state.
// No numeric rate/lockout/expiry assertions: the supplied request specifies no budgets or durations.
// ASVS/architecture decision documentation has no named public HTTP seam and is not inferred from code layout.
public sealed class C2PerimeterInputBlackBoxTests
{
    private const string Login = "/tai-khoan/dang-nhap";
    private const string Register = "/tai-khoan/dang-ky";
    private const string ManageEmail = "/tai-khoan/email";
    private const string Forgot = "/tai-khoan/quen-mat-khau";
    private const string Recover = "/tai-khoan/khoi-phuc-bang-ma";
    private const string Codes = "/tai-khoan/ma-du-phong";
    private const string TwoFactor = "/tai-khoan/xac-thuc-hai-buoc";
    private const string OtpPrompt = "/tai-khoan/xac-thuc-dang-nhap";
    private const string Passkeys = "/tai-khoan/passkey";
    private const string PasskeyEntry = "/tai-khoan/dang-nhap-passkey";
    private const string Origin = "https://localhost:5088";
    private const string Password = "Synthetic C2 password ! 7429";
    private const string Replacement = "Synthetic replacement ! 9538";
    private const string Address = "c2.owner+recovery@example.invalid";
    private const string ApiSecret = "synthetic-c2-mail-secret-6281";

    [Theory]
    [InlineData("Production", true)]
    [InlineData("Staging", true)]
    [InlineData("Development", false)]
    public void Guard_demo_requires_development_and_explicit_synthetic_opt_in(string environment, bool optIn)
    {
        Assert.Throws<InvalidOperationException>(() => DemoApplication.Build(
            optIn ? ["--SyntheticDemo=true"] : [], environment, 0));
    }

    [Theory]
    [InlineData("attacker.example")]
    [InlineData("localhost.attacker.example")]
    [InlineData("127.0.0.1.attacker.example")]
    public async Task Guard_demo_rejects_host_spoofing_even_with_forwarded_loopback(string authority)
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        Assert.True(host.Address.IsLoopback);
        using var client = host.AccountClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, Login);
        request.Headers.Host = authority;
        request.Headers.TryAddWithoutValidation("Forwarded", "for=127.0.0.1;host=localhost;proto=https");
        request.Headers.TryAddWithoutValidation("X-Forwarded-Host", "localhost");
        using var response = await client.SendAsync(request);
        Assert.Contains(response.StatusCode, new[] { HttpStatusCode.BadRequest, HttpStatusCode.Forbidden });
        Assert.Null(response.Headers.Location);
    }

    [Fact]
    public async Task Transport_identity_uses_https_and_plain_http_cannot_serve_login()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        Assert.Equal(Uri.UriSchemeHttps, host.Address.Scheme);
        using var client = host.AccountClient();
        using var secure = await client.GetAsync(Login);
        Assert.Equal(HttpStatusCode.OK, secure.StatusCode);
        var cleartext = new UriBuilder(host.Address) { Scheme = Uri.UriSchemeHttp }.Uri;
        try
        {
            using var rejected = await client.GetAsync(new Uri(cleartext, Login));
            Assert.False(rejected.IsSuccessStatusCode);
            Assert.Empty(rejected.Headers.TryGetValues("Set-Cookie", out var cookies) ? cookies : []);
        }
        catch (HttpRequestException) { /* A TLS-only listener can close a cleartext connection. */ }
    }

    [Theory]
    [InlineData("/tai-khoan/dang-nhap", false)]
    [InlineData("/tai-khoan", true)]
    [InlineData("/ho-so", true)]
    public async Task Headers_private_html_disables_storage_sniffing_and_foreign_framing(string path, bool authenticated)
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var client = host.AccountClient();
        if (authenticated) await RegisterAndLogin(client, "header.owner");
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore == true);
        Assert.True(response.Headers.TryGetValues("X-Content-Type-Options", out var sniffing));
        Assert.Contains(sniffing!, value => value.Equals("nosniff", StringComparison.OrdinalIgnoreCase));
        var frameOptions = response.Headers.TryGetValues("X-Frame-Options", out var frames) &&
            frames.Any(value => value.Equals("DENY", StringComparison.OrdinalIgnoreCase) || value.Equals("SAMEORIGIN", StringComparison.OrdinalIgnoreCase));
        var framePolicy = response.Headers.TryGetValues("Content-Security-Policy", out var policies) && policies.Any(policy =>
            policy.Split(';').Any(directive => Regex.IsMatch(directive.Trim(), @"^frame-ancestors\s+'(?:none|self)'\s*$", RegexOptions.IgnoreCase)));
        Assert.True(frameOptions || framePolicy, "HTML needs a frame policy that excludes foreign origins.");
    }

    [Fact]
    public async Task Cookie_session_login_sets_secure_http_only_host_scoped_cookies()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var client = host.AccountClient();
        await RegisterAccount(client, "cookie.owner");
        using var response = await SignIn(client, "cookie.owner");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var cookies = response.Headers.GetValues("Set-Cookie").ToArray();
        Assert.NotEmpty(cookies);
        foreach (var cookie in cookies)
        {
            var attributes = cookie.Split(';').Select(part => part.Trim()).ToArray();
            Assert.Contains(attributes, part => part.Equals("Secure", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(attributes, part => part.Equals("HttpOnly", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(attributes, part => part.Equals("Path=/", StringComparison.OrdinalIgnoreCase));
            Assert.DoesNotContain(attributes, part => part.StartsWith("Domain=", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(attributes, part => part.Equals("SameSite=Strict", StringComparison.OrdinalIgnoreCase) || part.Equals("SameSite=Lax", StringComparison.OrdinalIgnoreCase));
        }
        await AssertSignedIn(client);
    }

    [Theory]
    [InlineData("https://outside.invalid/collect")]
    [InlineData("//outside.invalid/collect")]
    [InlineData("/\\outside.invalid/collect")]
    public async Task Cookie_session_login_does_not_redirect_credentials_to_external_return_urls(string returnUrl)
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var client = host.AccountClient();
        await RegisterAccount(client, "redirect.owner");
        using var response = await SignIn(client, "redirect.owner", returnUrl: returnUrl);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal(host.Address.Authority, new Uri(host.Address, response.Headers.Location).Authority);
        await NoSecrets(response, Password);
        await AssertSignedIn(client);
    }

    [Fact]
    public async Task Cookie_session_copied_ticket_cannot_be_replayed_after_owner_logout()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        var jar = new CookieContainer();
        using var owner = host.AccountClient(jar);
        await RegisterAndLogin(owner, "session.owner");
        var csrf = Token(await owner.GetStringAsync("/tai-khoan"));
        using var replay = host.AccountClient();
        replay.DefaultRequestHeaders.Add("Cookie", jar.GetCookieHeader(host.Address));
        await AssertSignedIn(replay); // Positive control: the captured ticket was valid before revocation.
        using var logout = await owner.PostAsync("/tai-khoan?handler=Logout", Form(csrf));
        Assert.Equal(HttpStatusCode.Redirect, logout.StatusCode);
        await AssertSignedOut(owner);
        await AssertSignedOut(replay);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("malformed")]
    [InlineData("other-browser")]
    public async Task Csrf_logout_rejects_missing_malformed_or_other_browser_token_without_mutation(string kind)
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var owner = host.AccountClient();
        using var foreign = host.AccountClient();
        await RegisterAndLogin(owner, "csrf.owner");
        var token = kind == "other-browser" ? Token(await foreign.GetStringAsync(Login)) : kind == "missing" ? "" : "not-a-csrf-token";
        using var rejected = await owner.PostAsync("/tai-khoan?handler=Logout", Form(token));
        Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
        await AssertSignedIn(owner);
        var valid = Token(await owner.GetStringAsync("/tai-khoan"));
        using var logout = await owner.PostAsync("/tai-khoan?handler=Logout", Form(valid));
        Assert.Equal(HttpStatusCode.Redirect, logout.StatusCode);
        await AssertSignedOut(owner);
    }

    [Fact]
    public async Task Anonymous_authenticated_and_cross_account_profile_reads_are_isolated()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var alice = host.AccountClient();
        using var bob = host.AccountClient();
        using var anonymous = host.AccountClient();
        await RegisterAndLogin(alice, "isolation.alice");
        await RegisterAndLogin(bob, "isolation.bob");
        const string source = "Synthetic private payroll C2 owner 62817";
        const string gross = "37462819";
        var id = await SaveProfile(alice, gross, source);
        var ownerPage = await alice.GetStringAsync("/Forecast?id=" + Uri.EscapeDataString(id));
        Assert.Contains(source, WebUtility.HtmlDecode(ownerPage));
        foreach (var path in ProfileRoutes(id).Concat(["/tai-khoan", "/tai-khoan/xuat-du-lieu", "/sao-luu", "/khoi-phuc"]))
        {
            using var denied = await anonymous.GetAsync(path);
            AssertDenied(denied, host.Address);
            await NoSecrets(denied, source, gross, "37.462.819");
        }
        foreach (var path in ProfileRoutes(id))
        {
            using var denied = await bob.GetAsync(path);
            await NoSecrets(denied, source, gross, "37.462.819");
            Assert.Null(denied.Content.Headers.ContentDisposition);
        }
        Assert.DoesNotContain(source, WebUtility.HtmlDecode(await bob.GetStringAsync("/ho-so")));
    }

    [Fact]
    public async Task Cross_account_profile_mutations_cannot_change_owner_saved_input()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var alice = host.AccountClient();
        using var bob = host.AccountClient();
        await RegisterAndLogin(alice, "mutation.alice");
        await RegisterAndLogin(bob, "mutation.bob");
        const string source = "Synthetic private payroll mutation owner";
        const string gross = "37462819";
        var id = await SaveProfile(alice, gross, source);
        var ownerPage = await alice.GetStringAsync("/Forecast?id=" + Uri.EscapeDataString(id));
        var revision = Input(ownerPage, "Revision");
        var bobToken = Token(await bob.GetStringAsync("/Forecast"));
        using var changed = await bob.PostAsync("/Forecast?handler=Save", ProfileForm(bobToken, "59000123", "foreign overwrite", id, revision));
        Assert.NotEqual(HttpStatusCode.BadRequest, changed.StatusCode); // A CSRF fixture failure must not masquerade as account isolation.
        var list = await alice.GetStringAsync("/ho-so");
        using var renamed = await bob.PostAsync("/ho-so?handler=Rename", Form(bobToken,
            ("Id", id), ("NameVersion", Input(list, "NameVersion")), ("ProfileName", "foreign rename")));
        Assert.NotEqual(HttpStatusCode.BadRequest, renamed.StatusCode);
        using var removed = await bob.PostAsync("/ForecastDelete", Form(bobToken, ("Id", id), ("Revision", revision)));
        Assert.NotEqual(HttpStatusCode.BadRequest, removed.StatusCode);
        var after = await alice.GetStringAsync("/Forecast?id=" + Uri.EscapeDataString(id));
        Assert.Equal(gross, Input(after, "Gross"));
        Assert.Equal(revision, Input(after, "Revision"));
        Assert.Contains(source, WebUtility.HtmlDecode(after));
        Assert.DoesNotContain("foreign rename", await alice.GetStringAsync("/ho-so"));
    }

    [Fact]
    public async Task Recovery_backup_code_is_bound_to_account_and_redeemable_after_foreign_attempt()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var alice = host.AccountClient();
        using var bob = host.AccountClient();
        using var recovery = host.AccountClient();
        await RegisterAndLogin(alice, "recovery.alice");
        await RegisterAndLogin(bob, "recovery.bob");
        var codes = await GenerateCodes(alice);
        using var wrongAccount = await Redeem(recovery, "recovery.bob", codes[0], Replacement);
        await NoSecrets(wrongAccount, codes[0], Replacement);
        using var checkBob = host.AccountClient();
        using var bobLogin = await SignIn(checkBob, "recovery.bob");
        Assert.Equal(HttpStatusCode.Redirect, bobLogin.StatusCode);
        await AssertSignedIn(checkBob);
        using var rightAccount = await Redeem(recovery, "recovery.alice", codes[0], Replacement);
        Assert.Equal(HttpStatusCode.Redirect, rightAccount.StatusCode);
        using var checkAlice = host.AccountClient();
        using var aliceLogin = await SignIn(checkAlice, "recovery.alice", Replacement);
        Assert.Equal(HttpStatusCode.Redirect, aliceLogin.StatusCode);
        await AssertSignedIn(checkAlice);
        await AssertSignedIn(bob);
    }

    [Fact]
    public async Task Recovery_redeemed_code_revokes_copied_sessions_and_cannot_reset_again()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        var jar = new CookieContainer();
        using var owner = host.AccountClient(jar);
        await RegisterAndLogin(owner, "recover.owner");
        var codes = await GenerateCodes(owner);
        using var copied = host.AccountClient();
        copied.DefaultRequestHeaders.Add("Cookie", jar.GetCookieHeader(host.Address));
        await AssertSignedIn(copied);
        using var recovery = host.AccountClient();
        using var reset = await Redeem(recovery, "recover.owner", codes[0], Replacement);
        Assert.Equal(HttpStatusCode.Redirect, reset.StatusCode);
        await AssertSignedOut(copied);
        await AssertSignedOut(owner);
        using var replay = await Redeem(recovery, "recover.owner", codes[0], Password);
        await NoSecrets(replay, codes[0], Password);
        using var oldPassword = await SignIn(recovery, "recover.owner");
        await AssertSignedOut(recovery);
        using var newPassword = await SignIn(recovery, "recover.owner", Replacement);
        Assert.Equal(HttpStatusCode.Redirect, newPassword.StatusCode);
        await AssertSignedIn(recovery);
    }

    [Fact]
    public async Task Email_reset_link_is_single_use_and_revokes_previously_valid_sessions()
    {
        var mailbox = new Mailbox();
        await using var host = await EmailHost(mailbox);
        using var owner = host.AccountClient();
        await ConfirmEmail(host, owner, mailbox);
        using var recovery = host.AccountClient();
        using var request = await RequestReset(recovery, Address);
        Assert.Equal(HttpStatusCode.OK, request.StatusCode);
        var link = MailLink(mailbox.Messages.Last());
        using var page = await recovery.GetAsync(link.PathAndQuery);
        Assert.True(page.Headers.CacheControl?.NoStore == true);
        Assert.Contains("no-referrer", page.Headers.GetValues("Referrer-Policy"));
        var csrf = Token(await page.Content.ReadAsStringAsync());
        using var reset = await recovery.PostAsync(link.PathAndQuery, Form(csrf, ("Password", Replacement), ("ConfirmPassword", Replacement)));
        Assert.Equal(HttpStatusCode.Redirect, reset.StatusCode);
        await AssertSignedOut(owner);
        using var replay = await recovery.PostAsync(link.PathAndQuery, Form(csrf, ("Password", Password), ("ConfirmPassword", Password)));
        await NoSecrets(replay, Password, Replacement);
        using var check = host.AccountClient();
        using var oldLogin = await SignIn(check, "email.owner");
        await AssertSignedOut(check);
        using var newLogin = await SignIn(check, "email.owner", Replacement);
        Assert.Equal(HttpStatusCode.Redirect, newLogin.StatusCode);
        await AssertSignedIn(check);
    }

    [Fact]
    public async Task Email_unknown_and_unverified_recovery_requests_have_same_public_result()
    {
        var mailbox = new Mailbox();
        await using var host = await EmailHost(mailbox);
        using var owner = host.AccountClient();
        await RegisterAndLogin(owner, "unverified.owner");
        using var pending = await owner.PostAsync(ManageEmail, Form(Token(await owner.GetStringAsync(ManageEmail)), ("Email", Address), ("Password", Password)));
        Assert.Equal(HttpStatusCode.Redirect, pending.StatusCode);
        var sentBefore = mailbox.Messages.ToArray();
        using var recovery = host.AccountClient();
        using var unverified = await RequestReset(recovery, Address);
        using var unknown = await RequestReset(recovery, "absent.person@example.invalid");
        Assert.Equal(HttpStatusCode.OK, unverified.StatusCode);
        Assert.Equal(unverified.StatusCode, unknown.StatusCode);
        Assert.Equal(Visible(await unverified.Content.ReadAsStringAsync()), Visible(await unknown.Content.ReadAsStringAsync()));
        Assert.Equal(sentBefore, mailbox.Messages.ToArray());
        await NoSecrets(unverified, Address, ApiSecret, Password);
        await NoSecrets(unknown, "absent.person@example.invalid", ApiSecret, Password);
    }

    [Theory]
    [InlineData("application/json")]
    [InlineData("text/plain")]
    public async Task Sensitive_response_invalid_credentials_and_content_types_do_not_echo_secrets(string mediaType)
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var client = host.AccountClient();
        var token = Token(await client.GetStringAsync(Login));
        using var request = new HttpRequestMessage(HttpMethod.Post, Login)
        {
            Content = new StringContent(JsonSerializer.Serialize(new { Username = "unknown.owner", Password }), Encoding.UTF8, mediaType)
        };
        request.Headers.Add("RequestVerificationToken", token);
        using var response = await client.SendAsync(request);
        await NoSecrets(response, Password);
        await AssertSignedOut(client);
        using var formResponse = await client.PostAsync(Login, Form(token, ("Username", "unknown.owner"), ("Password", Password)));
        await NoSecrets(formResponse, Password);
        await AssertSignedOut(client);
    }

    [Fact]
    public async Task Sensitive_logs_email_link_and_invalid_credential_never_expose_tokens_or_passwords()
    {
        var mailbox = new Mailbox();
        var logs = new CapturedLogs();
        await using var host = await EmailHost(mailbox, logs);
        using var owner = host.AccountClient();
        await RegisterAndLogin(owner, "log.owner");
        using var submitted = await owner.PostAsync(ManageEmail, Form(Token(await owner.GetStringAsync(ManageEmail)), ("Email", Address), ("Password", Password)));
        Assert.Equal(HttpStatusCode.Redirect, submitted.StatusCode);
        var link = MailLink(Assert.Single(mailbox.Messages));
        using var anonymous = host.AccountClient();
        using var opened = await anonymous.GetAsync(link.PathAndQuery);
        Assert.Equal(HttpStatusCode.OK, opened.StatusCode);
        using var wrong = await anonymous.PostAsync(Login, Form(Token(await anonymous.GetStringAsync(Login)), ("Username", "log.owner"), ("Password", Replacement)));
        await NoSecrets(wrong, Replacement, ApiSecret);
        var secret = QueryHelpers.ParseQuery(link.Query)["code"].ToString();
        Assert.NotEmpty(secret);
        var output = string.Join('\n', logs.Messages);
        // Deliberately emitting no logs is also valid; this test does not mandate a logging architecture.
        foreach (var value in new[] { Password, Replacement, ApiSecret, secret, Uri.EscapeDataString(secret) })
            Assert.DoesNotContain(value, output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sensitive_logs_profile_preview_does_not_disclose_money_or_source()
    {
        var logs = new CapturedLogs();
        await using var host = await DemoHost.StartAsync(accounts: true, configure: services => services.AddSingleton<ILoggerProvider>(logs));
        using var owner = host.AccountClient();
        await RegisterAndLogin(owner, "salary.log.owner");
        const string amount = "37462819,37";
        const string source = "Synthetic salary provenance secret 764298";
        using var preview = await owner.PostAsync("/Forecast?handler=Preview", ProfileForm(Token(await owner.GetStringAsync("/Forecast")), amount, source));
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Contains("37.462.819,37", WebUtility.HtmlDecode(await preview.Content.ReadAsStringAsync()));
        var output = string.Join('\n', logs.Messages);
        foreach (var value in new[] { amount, "37462819.37", "37.462.819,37", source, Password })
            Assert.DoesNotContain(value, output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("https://outside.invalid")]
    public async Task Passkey_options_reject_missing_or_foreign_origin_even_with_valid_csrf(string? origin)
    {
        await using var host = await PasskeyHost();
        using var client = PasskeyClient(host);
        var token = Token(await client.GetStringAsync(PasskeyEntry));
        client.DefaultRequestHeaders.Remove("Origin");
        if (origin is not null) client.DefaultRequestHeaders.Add("Origin", origin);
        using var rejected = await client.PostAsync(PasskeyEntry + "?handler=Options", Form(token));
        Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
        await AssertSignedOut(client);
        client.DefaultRequestHeaders.Remove("Origin");
        client.DefaultRequestHeaders.Add("Origin", Origin);
        using var control = await client.PostAsync(PasskeyEntry + "?handler=Options", Form(token));
        Assert.Equal(HttpStatusCode.OK, control.StatusCode);
        using var options = JsonDocument.Parse(await control.Content.ReadAsStringAsync());
        Assert.False(string.IsNullOrWhiteSpace(options.RootElement.GetProperty("challenge").GetString()));
    }

    [Fact]
    public async Task Passkey_ceremony_cannot_move_to_another_account_or_replay_in_another_browser()
    {
        await using var host = await PasskeyHost();
        using var alice = PasskeyClient(host);
        using var bob = PasskeyClient(host);
        await RegisterAndLogin(alice, "passkey.alice");
        await RegisterAndLogin(bob, "passkey.bob");
        using var device = new SoftwareAuthenticator();
        var tokenA = Token(await alice.GetStringAsync(Passkeys));
        using var options = await alice.PostAsync(Passkeys + "?handler=Options", Form(tokenA, ("Password", Password), ("Name", "Synthetic personal device")));
        Assert.Equal(HttpStatusCode.OK, options.StatusCode);
        var credential = device.Create(await options.Content.ReadAsStringAsync());
        using var foreign = await bob.PostAsync(Passkeys + "?handler=Complete", Form(Token(await bob.GetStringAsync(Passkeys)), ("CredentialJson", credential)));
        Assert.Equal(HttpStatusCode.BadRequest, foreign.StatusCode);
        using var complete = await alice.PostAsync(Passkeys + "?handler=Complete", Form(tokenA, ("CredentialJson", credential), ("Name", "Synthetic personal device")));
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
        Assert.DoesNotContain("Synthetic personal device", await bob.GetStringAsync(Passkeys));
        using var entry = PasskeyClient(host);
        var entryToken = Token(await entry.GetStringAsync(PasskeyEntry));
        using var challenge = await entry.PostAsync(PasskeyEntry + "?handler=Options", Form(entryToken));
        Assert.Equal(HttpStatusCode.OK, challenge.StatusCode);
        var assertion = device.Sign(await challenge.Content.ReadAsStringAsync());
        using var login = await entry.PostAsync(PasskeyEntry + "?handler=Complete", Form(entryToken, ("CredentialJson", assertion)));
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        await AssertSignedIn(entry);
        Assert.Contains("passkey.alice", await entry.GetStringAsync("/tai-khoan"));
        using var replay = PasskeyClient(host);
        using var rejected = await replay.PostAsync(PasskeyEntry + "?handler=Complete", Form(Token(await replay.GetStringAsync(PasskeyEntry)), ("CredentialJson", assertion)));
        Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
        await AssertSignedOut(replay);
    }

    [Fact]
    public async Task Totp_unverified_setup_cannot_enable_or_authenticate_another_account()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var alice = host.AccountClient();
        using var bob = host.AccountClient();
        await RegisterAndLogin(alice, "totp.alice");
        await RegisterAndLogin(bob, "totp.bob");
        var token = Token(await alice.GetStringAsync(TwoFactor));
        using var setup = await alice.PostAsync(TwoFactor + "?handler=Start", Form(token, ("Password", Password)));
        var setupHtml = await setup.Content.ReadAsStringAsync();
        var document = new HtmlParser().ParseDocument(setupHtml);
        var key = document.QuerySelector("details code")?.TextContent.Trim();
        Assert.False(string.IsNullOrWhiteSpace(key));
        Assert.DoesNotContain(key!, await bob.GetStringAsync(TwoFactor));
        using var premature = await alice.PostAsync(TwoFactor + "?handler=Enable", Form(Token(setupHtml), ("ConfirmSaved", "true")));
        using var otherBrowser = host.AccountClient();
        using var control = await SignIn(otherBrowser, "totp.alice");
        Assert.Equal(HttpStatusCode.Redirect, control.StatusCode);
        await AssertSignedIn(otherBrowser); // No verified TOTP proof was supplied, so setup must not enable it.
        using var foreign = await bob.PostAsync(TwoFactor + "?handler=Verify", Form(Token(await bob.GetStringAsync(TwoFactor)), ("Code", "823741")));
        await NoSecrets(foreign, key!, "823741");
        using var anonymous = host.AccountClient();
        using var bypass = await anonymous.PostAsync(OtpPrompt, Form(Token(await anonymous.GetStringAsync(Login)), ("Code", "823741")));
        await NoSecrets(bypass, "823741");
        await AssertSignedOut(anonymous);
    }

    [Fact]
    public async Task Totp_completed_password_challenge_cannot_be_replayed_with_an_unused_backup_code()
    {
        var logs = new CapturedLogs();
        await using var host = await DemoHost.StartAsync(accounts: true, configure: services => services.AddSingleton<ILoggerProvider>(logs));
        var jar = new CookieContainer();
        using var owner = host.AccountClient(jar);
        await RegisterAndLogin(owner, "totp.replay.owner");
        using var setup = await owner.PostAsync(TwoFactor + "?handler=Start", Form(Token(await owner.GetStringAsync(TwoFactor)), ("Password", Password)));
        Assert.Equal(HttpStatusCode.OK, setup.StatusCode);
        var setupHtml = await setup.Content.ReadAsStringAsync();
        var key = new HtmlParser().ParseDocument(setupHtml).QuerySelector("details code")?.TextContent.Trim();
        Assert.False(string.IsNullOrWhiteSpace(key));
        using var verified = await owner.PostAsync(TwoFactor + "?handler=Verify", Form(Token(setupHtml), ("Code", CurrentTotp(key!))));
        var verifiedHtml = await verified.Content.ReadAsStringAsync();
        var codes = new HtmlParser().ParseDocument(verifiedHtml).QuerySelectorAll("ol code").Select(code => code.TextContent.Trim()).ToArray();
        Assert.NotEmpty(codes);
        using var enabled = await owner.PostAsync(TwoFactor + "?handler=Enable", Form(Token(verifiedHtml), ("ConfirmSaved", "true")));
        Assert.Equal(HttpStatusCode.Redirect, enabled.StatusCode);
        using var logout = await owner.PostAsync("/tai-khoan?handler=Logout", Form(Token(await owner.GetStringAsync("/tai-khoan"))));
        Assert.Equal(HttpStatusCode.Redirect, logout.StatusCode);
        using var begin = await SignIn(owner, "totp.replay.owner");
        Assert.Equal(HttpStatusCode.Redirect, begin.StatusCode);
        Assert.Equal(OtpPrompt, begin.Headers.Location!.OriginalString);
        await AssertSignedOut(owner);
        var csrf = Token(await owner.GetStringAsync(OtpPrompt));
        var captured = jar.GetCookieHeader(host.Address);
        using var valid = await owner.PostAsync(OtpPrompt, Form(csrf, ("Code", codes[0]), ("Recovery", "true")));
        Assert.Equal(HttpStatusCode.Redirect, valid.StatusCode);
        await AssertSignedIn(owner);
        using var replay = host.AccountClient();
        replay.DefaultRequestHeaders.Add("Cookie", captured);
        using var rejected = await replay.PostAsync(OtpPrompt, Form(csrf, ("Code", codes.Last()), ("Recovery", "true")));
        await NoSecrets(rejected, key!, codes.Last());
        await AssertSignedOut(replay);
        var output = string.Join('\n', logs.Messages);
        foreach (var secret in codes.Append(key!)) Assert.DoesNotContain(secret, output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Google_challenge_requires_csrf_and_forged_callback_cannot_create_a_session()
    {
        await using var host = await DemoHost.StartAsync(accounts: true, extraArgs:
            ["--Authentication:Google:Enabled=true", "--Authentication:Google:ClientId=synthetic-c2-client", "--Authentication:Google:ClientSecret=" + ApiSecret]);
        using var client = host.AccountClient();
        const string entry = "/tai-khoan/google/dang-nhap";
        using var noCsrf = await client.PostAsync(entry, Form(""));
        Assert.Equal(HttpStatusCode.BadRequest, noCsrf.StatusCode);
        using var challenge = await client.PostAsync(entry, Form(Token(await client.GetStringAsync(Login))));
        Assert.Equal(HttpStatusCode.Redirect, challenge.StatusCode);
        Assert.NotNull(challenge.Headers.Location);
        var query = QueryHelpers.ParseQuery(challenge.Headers.Location.Query);
        Assert.False(string.IsNullOrWhiteSpace(query["state"]));
        Assert.False(string.IsNullOrWhiteSpace(query["code_challenge"]));
        Assert.DoesNotContain(ApiSecret, challenge.Headers.Location.OriginalString);
        var callback = query["redirect_uri"].ToString();
        Assert.True(Uri.TryCreate(callback, UriKind.Absolute, out var callbackUri));
        using var forged = await client.GetAsync(callbackUri!.AbsolutePath + "?state=not-the-issued-state&code=synthetic-fake-code");
        await NoSecrets(forged, ApiSecret, "synthetic-fake-code");
        await AssertSignedOut(client);
    }

    [Fact]
    public async Task Google_link_confirmation_cannot_move_from_one_account_to_another()
    {
        await using var host = await DemoHost.StartAsync(accounts: true, extraArgs:
            ["--Authentication:Google:Enabled=true", "--Authentication:Google:ClientId=synthetic-c2-client", "--Authentication:Google:ClientSecret=" + ApiSecret],
            configure: services => services.Configure<GoogleOptions>(GoogleDefaults.AuthenticationScheme,
                options => options.Backchannel = new HttpClient(new SyntheticGoogle())));
        using var alice = host.AccountClient();
        using var bob = host.AccountClient();
        await RegisterAndLogin(alice, "google.alice");
        await RegisterAndLogin(bob, "google.bob");
        const string manage = "/tai-khoan/google";
        using var start = await alice.PostAsync(manage + "?handler=Start", Form(Token(await alice.GetStringAsync(manage))));
        Assert.Equal(HttpStatusCode.Redirect, start.StatusCode);
        await GoogleCallback(alice, start);
        using var stolen = await bob.PostAsync(manage + "?handler=Complete", Form(Token(await bob.GetStringAsync(manage))));
        await NoSecrets(stolen, ApiSecret, SyntheticGoogle.AccessToken);
        using var complete = await alice.PostAsync(manage + "?handler=Complete", Form(Token(await alice.GetStringAsync(manage))));
        Assert.Equal(HttpStatusCode.Redirect, complete.StatusCode);
        using var login = host.AccountClient();
        using var challenge = await login.PostAsync("/tai-khoan/google/dang-nhap", Form(Token(await login.GetStringAsync(Login))));
        Assert.Equal(HttpStatusCode.Redirect, challenge.StatusCode);
        await GoogleCallback(login, challenge);
        await AssertSignedIn(login);
        Assert.Contains("google.alice", await login.GetStringAsync("/tai-khoan"));
        await AssertSignedIn(bob);
    }

    [Fact]
    public async Task Perf_large_input_authenticated_preview_compared_with_same_synthetic_demo_entry()
    {
        await using var guarded = await DemoHost.StartAsync(accounts: true);
        await using var direct = await DemoHost.StartAsync();
        using var authenticated = guarded.AccountClient();
        using var demo = direct.AccountClient();
        await RegisterAndLogin(authenticated, "perf.owner");
        var guardedToken = Token(await authenticated.GetStringAsync("/Forecast"));
        var directToken = Token(await demo.GetStringAsync("/Forecast"));
        // Few-MB user input; identical public form/handler, with the identity perimeter absent on the demo path.
        var note = string.Concat(Enumerable.Repeat("synthetic performance note\n", 100_000));
        await Preview(demo, directToken, note);
        await Preview(authenticated, guardedToken, note);
        var directSamples = new List<double>();
        var guardedSamples = new List<double>();
        // Alternate measurement order and use medians to reduce scheduler/GC noise when verify runs other classes.
        foreach (var trial in Enumerable.Range(0, 3))
        {
            if (trial % 2 == 0)
            {
                directSamples.Add(await Measure(demo, directToken));
                guardedSamples.Add(await Measure(authenticated, guardedToken));
            }
            else
            {
                guardedSamples.Add(await Measure(authenticated, guardedToken));
                directSamples.Add(await Measure(demo, directToken));
            }
        }
        var directTime = directSamples.Order().ElementAt(directSamples.Count / 2);
        var guardedTime = guardedSamples.Order().ElementAt(guardedSamples.Count / 2);
        const double maximumRatio = 3; // nguồn: luật Perf của Bint — tỷ số ≤ 3×.
        Assert.True(guardedTime / directTime <= maximumRatio,
            $"Authenticated preview median {guardedTime} ms; equivalent demo preview median {directTime} ms.");

        async Task<double> Measure(HttpClient client, string csrf)
        {
            var watch = Stopwatch.StartNew();
            await Preview(client, csrf, note);
            return watch.Elapsed.TotalMilliseconds;
        }
    }

    private static async Task RegisterAccount(HttpClient client, string name)
    {
        using var response = await client.PostAsync(Register, Form(Token(await client.GetStringAsync(Register)),
            ("Username", name), ("Password", Password), ("ConfirmPassword", Password), ("AcceptDataUse", "true")));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static async Task RegisterAndLogin(HttpClient client, string name)
    {
        await RegisterAccount(client, name);
        using var response = await SignIn(client, name);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        await AssertSignedIn(client);
    }

    private static async Task<HttpResponseMessage> SignIn(HttpClient client, string name, string password = Password, string returnUrl = "") =>
        await client.PostAsync(Login, Form(Token(await client.GetStringAsync(Login)), ("Username", name), ("Password", password), ("ReturnUrl", returnUrl)));

    private static async Task AssertSignedIn(HttpClient client)
    {
        using var response = await client.GetAsync("/ho-so");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task AssertSignedOut(HttpClient client)
    {
        using var response = await client.GetAsync("/ho-so");
        var origin = new Uri(client.BaseAddress!.Scheme + "://" + (client.DefaultRequestHeaders.Host ?? client.BaseAddress.Authority));
        AssertDenied(response, origin);
    }

    private static void AssertDenied(HttpResponseMessage response, Uri origin)
    {
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden) return;
        Assert.Contains(response.StatusCode, new[] { HttpStatusCode.Redirect, HttpStatusCode.SeeOther, HttpStatusCode.TemporaryRedirect });
        Assert.NotNull(response.Headers.Location);
        var destination = new Uri(origin, response.Headers.Location);
        Assert.Equal(origin.Authority, destination.Authority);
        Assert.Equal(Login, destination.AbsolutePath);
    }

    private static string Input(string html, string name)
    {
        var document = new HtmlParser().ParseDocument(html);
        var input = document.QuerySelector($"input[name='{name}']");
        Assert.NotNull(input);
        return input.GetAttribute("value") ?? "";
    }

    private static string Token(string html)
    {
        var value = Input(html, "__RequestVerificationToken");
        Assert.NotEmpty(value);
        return value;
    }

    private static FormUrlEncodedContent Form(string token, params (string Key, string Value)[] fields) => new(
        fields.Select(field => new KeyValuePair<string, string>(field.Key, field.Value)).Append(new("__RequestVerificationToken", token)));

    private static FormUrlEncodedContent ProfileForm(string token, string gross, string source, string? id = null, string revision = "", string note = "")
    {
        var fields = new List<(string, string)>
        {
            ("FromMonth", "1"), ("ToMonth", "12"), ("Gross", gross), ("Status", "Actual"), ("Source", source), ("Note", note)
        };
        if (id is not null) { fields.Add(("ProfileId", id)); fields.Add(("Revision", revision)); }
        foreach (var month in Enumerable.Range(1, 12))
        {
            fields.Add(($"Exceptions[{month - 1}].Month", month.ToString(CultureInfo.InvariantCulture)));
            foreach (var field in new[] { "Insurance", "Dependents", "Withheld" }) fields.Add(($"Exceptions[{month - 1}].{field}", "0"));
        }
        return Form(token, fields.ToArray());
    }

    private static async Task<string> SaveProfile(HttpClient client, string gross, string source)
    {
        using var saved = await client.PostAsync("/Forecast?handler=Save", ProfileForm(Token(await client.GetStringAsync("/Forecast")), gross, source));
        Assert.Equal(HttpStatusCode.Redirect, saved.StatusCode);
        Assert.NotNull(saved.Headers.Location);
        var page = await client.GetStringAsync(saved.Headers.Location);
        var id = Input(page, "ProfileId");
        Assert.NotEmpty(id);
        return id;
    }

    private static IEnumerable<string> ProfileRoutes(string id)
    {
        var escaped = Uri.EscapeDataString(id);
        return [$"/Forecast?id={escaped}", $"/ho-so/{escaped}/thang/1?revision=1", $"/ForecastAnnualHistory?id={escaped}",
            $"/ho-so/{escaped}/bao-cao?revision=1", $"/ho-so/{escaped}/bao-cao?handler=Csv&revision=1", $"/ho-so/{escaped}/kich-ban", $"/ho-so/{escaped}/doi-chieu"];
    }

    private static async Task<string[]> GenerateCodes(HttpClient client)
    {
        using var generated = await client.PostAsync(Codes, Form(Token(await client.GetStringAsync(Codes)), ("Password", Password)));
        Assert.Equal(HttpStatusCode.OK, generated.StatusCode);
        var document = new HtmlParser().ParseDocument(await generated.Content.ReadAsStringAsync());
        var codes = document.QuerySelectorAll("ol code").Select(code => code.TextContent.Trim()).ToArray();
        Assert.NotEmpty(codes);
        return codes;
    }

    private static async Task<HttpResponseMessage> Redeem(HttpClient client, string name, string code, string password) =>
        await client.PostAsync(Recover, Form(Token(await client.GetStringAsync(Recover)), ("Username", name), ("RecoveryCode", code), ("Password", password), ("ConfirmPassword", password)));

    private static Task<DemoHost> EmailHost(Mailbox mailbox, CapturedLogs? logs = null) => DemoHost.StartAsync(accounts: true, extraArgs:
        ["--EmailRecovery:Enabled=true", "--EmailRecovery:PublicOrigin=" + Origin, "--EmailRecovery:Resend:ApiKey=" + ApiSecret,
            "--EmailRecovery:Resend:From=synthetic.sender@example.invalid"], configure: services =>
        {
            services.Replace(ServiceDescriptor.Singleton<IAccountEmailSender>(mailbox));
            if (logs is not null) services.AddSingleton<ILoggerProvider>(logs);
        });

    private static async Task ConfirmEmail(DemoHost host, HttpClient owner, Mailbox mailbox)
    {
        await RegisterAndLogin(owner, "email.owner");
        using var sent = await owner.PostAsync(ManageEmail, Form(Token(await owner.GetStringAsync(ManageEmail)), ("Email", Address), ("Password", Password)));
        Assert.Equal(HttpStatusCode.Redirect, sent.StatusCode);
        var link = MailLink(Assert.Single(mailbox.Messages));
        using var recipient = host.AccountClient();
        using var confirmed = await recipient.PostAsync(link.PathAndQuery, Form(Token(await recipient.GetStringAsync(link.PathAndQuery))));
        Assert.Equal(HttpStatusCode.Redirect, confirmed.StatusCode);
        using var login = await SignIn(owner, "email.owner");
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        await AssertSignedIn(owner);
    }

    private static async Task<HttpResponseMessage> RequestReset(HttpClient client, string email) =>
        await client.PostAsync(Forgot, Form(Token(await client.GetStringAsync(Forgot)), ("Email", email)));

    private static Uri MailLink(AccountEmail email)
    {
        var match = Regex.Match(email.Text, @"https://[^\s]+");
        Assert.True(match.Success);
        return new Uri(match.Value);
    }

    private static string Visible(string html) => Regex.Replace(new HtmlParser().ParseDocument(html).Body!.TextContent, @"\s+", " ").Trim();

    private static async Task NoSecrets(HttpResponseMessage response, params string[] secrets)
    {
        var text = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()) + response.Headers + response.Content.Headers;
        foreach (var secret in secrets)
        {
            Assert.DoesNotContain(secret, text, StringComparison.Ordinal);
            Assert.DoesNotContain(Uri.EscapeDataString(secret), text, StringComparison.Ordinal);
        }
        Assert.False(text.Contains("DeveloperExceptionPage", StringComparison.Ordinal),
            $"A developer stack trace was returned by {response.RequestMessage?.Method} {response.RequestMessage?.RequestUri?.AbsolutePath} (HTTP {response.StatusCode}).");
        Assert.DoesNotContain("Microsoft.AspNetCore.Diagnostics", text, StringComparison.Ordinal);
        Assert.DoesNotContain("System.InvalidOperationException:", text, StringComparison.Ordinal);
    }

    private static Task<DemoHost> PasskeyHost() => DemoHost.StartAsync(accounts: true, extraArgs:
        ["--Authentication:Passkey:Enabled=true", "--Authentication:Passkey:Origin=" + Origin]);

    private static HttpClient PasskeyClient(DemoHost host)
    {
        var client = host.AccountClient();
        client.DefaultRequestHeaders.Host = new Uri(Origin).Authority;
        client.DefaultRequestHeaders.Add("Origin", Origin);
        return client;
    }

    private static async Task Preview(HttpClient client, string token, string note)
    {
        using var response = await client.PostAsync("/Forecast?handler=Preview", ProfileForm(token, "37462819", "Synthetic performance input", note: note));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        Assert.Contains("37.462.819", html); // Positive control: the large form reached the calculator.
    }

    private static string CurrentTotp(string secret)
    {
        // RFC 6238 fixture generation for the existing six-digit, 30-second authenticator protocol.
        // These are protocol encodings, not assertions about an accepted expiry/window threshold.
        var bits = string.Concat(secret.Select(c => Convert.ToString("ABCDEFGHIJKLMNOPQRSTUVWXYZ234567".IndexOf(c), 2).PadLeft(5, '0')));
        var bytes = Enumerable.Range(0, bits.Length / 8).Select(i => Convert.ToByte(bits.Substring(i * 8, 8), 2)).ToArray();
        Span<byte> counter = stackalloc byte[8];
        BinaryPrimitives.WriteInt64BigEndian(counter, DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30);
        var digest = HMACSHA1.HashData(bytes, counter);
        var offset = digest[^1] & 15;
        return ((BinaryPrimitives.ReadUInt32BigEndian(digest.AsSpan(offset, 4)) & 0x7fffffff) % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }

    private static async Task GoogleCallback(HttpClient client, HttpResponseMessage start)
    {
        Assert.NotNull(start.Headers.Location);
        var query = QueryHelpers.ParseQuery(start.Headers.Location.Query);
        Assert.True(Uri.TryCreate(query["redirect_uri"].ToString(), UriKind.Absolute, out var callback));
        using var response = await client.GetAsync(callback!.AbsolutePath + "?code=synthetic-c2-grant&state=" + Uri.EscapeDataString(query["state"].ToString()));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        using var result = await client.GetAsync(response.Headers.Location);
        Assert.True(result.IsSuccessStatusCode || result.StatusCode == HttpStatusCode.Redirect);
    }

    private sealed class SyntheticGoogle : HttpMessageHandler
    {
        public const string AccessToken = "synthetic-c2-google-access-secret";
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var json = request.RequestUri!.AbsoluteUri == GoogleDefaults.TokenEndpoint
                ? JsonSerializer.Serialize(new { access_token = AccessToken, token_type = "Bearer" })
                : request.RequestUri.AbsoluteUri == GoogleDefaults.UserInformationEndpoint
                    ? JsonSerializer.Serialize(new { sub = "synthetic-c2-google-subject", email = Address })
                    : throw new InvalidOperationException("Unexpected external request in synthetic OAuth fixture.");
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
        }
    }

    private sealed class Mailbox : IAccountEmailSender
    {
        public ConcurrentQueue<AccountEmail> Messages { get; } = new();
        public Task SendAsync(AccountEmail email, CancellationToken token) { Messages.Enqueue(email); return Task.CompletedTask; }
    }

    private sealed class CapturedLogs : ILoggerProvider
    {
        public ConcurrentQueue<string> Messages { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Capture(Messages);
        public void Dispose() { }
        private sealed class Capture(ConcurrentQueue<string> messages) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
                messages.Enqueue(formatter(state, exception) + (exception is null ? "" : "\n" + exception));
        }
    }

    // A synthetic authenticator speaks the existing WebAuthn HTTP contract; it never accesses server storage.
    private sealed class SoftwareAuthenticator : IDisposable
    {
        private readonly ECDsa key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        private readonly byte[] id = RandomNumberGenerator.GetBytes(32);
        private string? userHandle;
        public string Create(string options)
        {
            using var json = JsonDocument.Parse(options);
            userHandle = json.RootElement.GetProperty("user").GetProperty("id").GetString();
            var client = ClientData(json, "webauthn.create");
            var parameters = key.ExportParameters(false);
            byte[] cose = [0xA5, 0x01, 0x02, 0x03, 0x26, 0x20, 0x01, 0x21, 0x58, 0x20, .. parameters.Q.X!, 0x22, 0x58, 0x20, .. parameters.Q.Y!];
            byte[] auth = [.. Header(0x45, 0), .. new byte[16], 0, (byte)id.Length, .. id, .. cose];
            byte[] attestation = [0xA3, .. Text("fmt"), .. Text("none"), .. Text("attStmt"), 0xA0, .. Text("authData"), 0x58, (byte)auth.Length, .. auth];
            return JsonSerializer.Serialize(new { id = B64(id), rawId = B64(id), type = "public-key", response = new
                { clientDataJSON = B64(client), attestationObject = B64(attestation), transports = new[] { "internal" } }, clientExtensionResults = new { } });
        }
        public string Sign(string options)
        {
            using var json = JsonDocument.Parse(options);
            var client = ClientData(json, "webauthn.get");
            var auth = Header(0x05, 1);
            var signature = key.SignData([.. auth, .. SHA256.HashData(client)], HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
            return JsonSerializer.Serialize(new { id = B64(id), rawId = B64(id), type = "public-key", response = new
                { clientDataJSON = B64(client), authenticatorData = B64(auth), signature = B64(signature), userHandle }, clientExtensionResults = new { } });
        }
        private static byte[] ClientData(JsonDocument options, string type) => JsonSerializer.SerializeToUtf8Bytes(new
            { type, challenge = options.RootElement.GetProperty("challenge").GetString(), origin = Origin, crossOrigin = false });
        private static byte[] Header(byte flags, uint counter)
        {
            var bytes = new byte[37];
            SHA256.HashData(Encoding.UTF8.GetBytes("localhost")).CopyTo(bytes, 0);
            bytes[32] = flags;
            BinaryPrimitives.WriteUInt32BigEndian(bytes.AsSpan(33), counter);
            return bytes;
        }
        private static byte[] Text(string value) => [(byte)(0x60 + value.Length), .. Encoding.UTF8.GetBytes(value)];
        private static string B64(byte[] bytes) => WebEncoders.Base64UrlEncode(bytes);
        public void Dispose() => key.Dispose();
    }
}
