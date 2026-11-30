// Loại đầu vào: tên Unicode tiếng Việt và khoảng trắng, tên chứa HTML và đường dẫn, tên rỗng và quá dài, hồ sơ cũ chưa tên và trùng năm, preview chưa lưu, đổi tên kèm draft và metadata tháng, lịch sử tính đã lưu, form thiếu CSRF và overpost, form cũ và hồ sơ đã xóa, tài khoản khác và export, backup restore và host mới, hiệu năng đầu vào lớn
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Microsoft.Extensions.DependencyInjection;
using TaxManager.Core.Forecasting;
using TaxManager.Data.Exports;
using TaxManager.Data.Forecasting;
using TaxManager.Web.Backup;
using TaxManager.Web.Demo;
using Xunit;

namespace TaxManager.Web.Tests.Forecasting;

/// <summary>
/// Independent request-derived probes. New name fields and rename actions are discovered
/// from rendered labels/forms, never from guessed handler or model names. Existing public
/// store APIs only seed unnamed profiles and observe persisted inputs/history. No task plans.
/// HTTP cannot establish pixel size, hover, keyboard focus or viewport overflow: those need QA.
/// Unnamed data uses the existing public input contract, not a manufactured old schema.
/// Corrupt-key/sentinel injection and old migration byte checks remain in the existing suite:
/// this probe does not guess storage files, encryption fields or migration identifiers.
/// </summary>
public sealed class ProfileNamesAcceptanceBlackBoxTests
{
    private const string Password = "Synthetic name probe password 2026!";
    private const string InitialName = "Kế hoạch gia đình – Nguyễn Ánh 2026";

    [Theory]
    [InlineData("tên Unicode tiếng Việt và khoảng trắng", "  Nguyễn Ánh – lương ở Đà Nẵng 🏡  ")]
    [InlineData("tên Unicode tiếng Việt và khoảng trắng", "Kế hoạch e\u0302́ và lương 東京 2026")]
    [InlineData("tên chứa HTML và đường dẫn", "<b>Nhà & lương</b> \"2026\"")]
    [InlineData("tên chứa HTML và đường dẫn", "../gia đình/2026\\thu nhập")]
    public async Task Named_inputs_survive_a_new_host_as_literal_trimmed_text(string inputType, string input)
    {
        Assert.NotEmpty(inputType);
        string root;
        Guid id;
        await using (var host = await DemoHost.StartAsync())
        {
            root = Storage(host).RootPath;
            using var browser = Client(host);
            id = await Create(browser, input);
            await AssertName(browser, id, input.Trim());
        }
        await using var next = await DemoHost.StartAsync(syntheticRoot: root);
        using var fresh = Client(next);
        await AssertName(fresh, id, input.Trim());
        var list = await Get(fresh, "/ho-so");
        Assert.DoesNotContain(list.Dom.QuerySelectorAll("b, script"), e => e.TextContent.Contains("Nhà & lương", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Preview_unsaved_name_does_not_rename_or_save_input()
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var id = await Create(browser, InitialName);
        var before = await Image(Storage(host), id);
        var editor = await Get(browser, $"/Forecast?id={id}");
        var field = NameField(editor.Dom);
        await Submit(browser, editor, "Xem trước", new() { [field.GetAttribute("name")!] = "Tên chưa lưu", ["Gross"] = "99999999" });
        await AssertName(browser, id, InitialName);
        Assert.Equal(before, await Image(Storage(host), id));
    }

    [Theory]
    [InlineData("tên rỗng và quá dài", "over-limit")]
    public async Task Invalid_rename_is_inline_and_leaves_persisted_data_unchanged(string inputType, string input)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var id = await Create(browser, InitialName);
        var before = await Image(Storage(host), id);
        var rename = await RenameForm(browser, id);
        var field = NameField(rename.Dom);
        var limit = Limit(field);
        if (input == "over-limit") input = new string('ấ', limit + 1);
        var invalid = await Submit(browser, rename, "đổi tên|lưu", new() { [field.GetAttribute("name")!] = input }, allowError: true);
        Assert.True((int)invalid.Status < 500, "Validation must not produce a server error.");
        var repeated = NameField(invalid.Dom);
        Assert.Equal(input, Value(repeated));
        Assert.True(HasInlineError(invalid.Dom, repeated), "Name validation must be associated with the field, not only a global error.");
        await AssertName(browser, id, InitialName);
        Assert.Equal(before, await Image(Storage(host), id));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   \t  ")]
    public async Task Blank_name_is_either_inline_invalid_or_a_distinguishable_unnamed_profile(string blank)
    {
        // The original request does not decide whether clearing a name is allowed.
        // Both choices must preserve saved inputs and keep the list usable.
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var id = await Create(browser, InitialName);
        var before = await Saved(Storage(host), id);
        var rename = await RenameForm(browser, id);
        var field = NameField(rename.Dom);
        var result = await Submit(browser, rename, "đổi tên|lưu", new() { [field.GetAttribute("name")!] = blank }, allowError: true);
        Assert.True((int)result.Status < 500);
        var editor = await Get(browser, $"/Forecast?id={id}");
        var currentName = Value(NameField(editor.Dom));
        if (currentName == InitialName)
            Assert.True(HasInlineError(result.Dom, NameField(result.Dom)));
        else
        {
            Assert.Equal("", currentName);
            var list = await Get(browser, "/ho-so");
            var label = Row(list.Dom, id).TextContent.Trim();
            Assert.NotEmpty(label);
            Assert.DoesNotContain(id.ToString(), label);
            Assert.Equal(label, Row((await Get(browser, "/ho-so")).Dom, id).TextContent.Trim());
        }
        var after = await Saved(Storage(host), id);
        Assert.Equal(before.Payload, after.Payload);
        Assert.Equal(before.Annual, after.Annual);
        Assert.All(before.Versions, prior => Assert.Contains(prior, after.Versions));
    }

    [Fact]
    public async Task Declared_name_limit_accepts_the_boundary_and_new_save_rejects_over_limit()
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var editor = await Get(browser, "/Forecast");
        var field = NameField(editor.Dom);
        var boundary = new string('Á', Limit(field));
        var id = await Create(browser, boundary);
        await AssertName(browser, id, boundary);
        editor = await Get(browser, "/Forecast");
        field = NameField(editor.Dom);
        var before = await Count(Storage(host));
        var changes = Inputs();
        changes[field.GetAttribute("name")!] = boundary + "Á";
        var invalid = await Submit(browser, editor, "Lưu hồ sơ", changes, allowError: true);
        Assert.True((int)invalid.Status < 500);
        Assert.True(HasInlineError(invalid.Dom, NameField(invalid.Dom)));
        Assert.Equal(before, await Count(Storage(host)));
    }

    [Fact]
    public async Task Unnamed_same_year_profiles_have_distinct_stable_labels_and_accessible_rename_controls()
    {
        await using var host = await DemoHost.StartAsync();
        var storage = Storage(host);
        var ids = new List<Guid>();
        // The existing non-Web input contract represents old saved data without inventing
        // any future name property, migration or payload envelope.
        for (var i = 0; i < 3; i++)
        {
            await using var db = storage.Open();
            ids.Add(await new ForecastStore(db).CreateAsync(LegacyPayload()));
        }
        using var browser = Client(host);
        var list = await Get(browser, "/ho-so");
        var labels = ids.Select(id => Regex.Replace(Row(list.Dom, id).TextContent, @"\s+", " ").Trim()).ToArray();
        Assert.All(labels, label => Assert.False(string.IsNullOrWhiteSpace(label)));
        Assert.Equal(ids.Count, labels.Distinct(StringComparer.Ordinal).Count());
        Assert.DoesNotContain("Phiên bản", list.Dom.Body!.TextContent);
        Assert.Matches("(?i)lần lưu", list.Dom.Body.TextContent);
        Assert.Matches("(?i)cập nhật", list.Dom.Body.TextContent);
        foreach (var id in ids)
        {
            Assert.DoesNotContain(id.ToString(), list.Dom.Body.TextContent);
            var control = RenameControl(Row(list.Dom, id));
            Assert.False(string.IsNullOrWhiteSpace(control.GetAttribute("aria-label")));
            Assert.False(string.IsNullOrWhiteSpace(control.GetAttribute("title")));
            Assert.NotNull(control.QuerySelector("svg, img"));
        }
        Assert.Equal(ids.Count, ids.Select(id => RenameControl(Row(list.Dom, id)).GetAttribute("aria-label")).Distinct().Count());
        var third = await RenameForm(browser, ids[2]);
        await Submit(browser, third, "đổi tên|lưu", new() { [NameField(third.Dom).GetAttribute("name")!] = "Tên mới cho bản thứ ba" });
        var after = await Get(browser, "/ho-so");
        for (var i = 0; i < 2; i++) Assert.Equal(labels[i], Regex.Replace(Row(after.Dom, ids[i]).TextContent, @"\s+", " ").Trim());
        Assert.Contains("Thiếu dữ liệu", list.Dom.Body.TextContent);
    }

    [Theory]
    [InlineData("đổi tên kèm draft và metadata tháng", false)]
    [InlineData("lịch sử tính đã lưu", true)]
    public async Task Rename_preserves_saved_inputs_previous_snapshots_and_calculation_history(string inputType, bool complete)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var id = await Create(browser, InitialName, complete);
        Assert.Contains(complete ? "Đủ dữ liệu" : "Thiếu dữ liệu", Row((await Get(browser, "/ho-so")).Dom, id).TextContent);
        if (complete)
        {
            var editor = await Get(browser, $"/Forecast?id={id}");
            await Submit(browser, editor, "Tính thuế năm");
            await using var db = Storage(host).Open();
            Assert.NotEmpty(await new AnnualForecastService(db).HistoryAsync(id));
        }
        var before = await Saved(Storage(host), id);
        var auditBefore = await Audit(Storage(host));
        var editorBefore = await Get(browser, $"/Forecast?id={id}");
        // Keep a real unsaved preview alive while renaming via the separate list action.
        await Submit(browser, editorBefore, "Xem trước", new() { ["Gross"] = "98765432", ["Source"] = "Nguồn chưa lưu" });
        var rename = await RenameForm(browser, id);
        await Submit(browser, rename, "đổi tên|lưu", new()
        {
            [NameField(rename.Dom).GetAttribute("name")!] = "Lương mới – bản đang dùng",
            // Known existing HTTP input names are malicious extra fields on a rename form.
            ["Gross"] = "99999999", ["Source"] = "OVERPOST", ["Note"] = "Không được lưu draft"
        });
        await AssertName(browser, id, "Lương mới – bản đang dùng");
        var after = await Saved(Storage(host), id);
        Assert.Equal(before.Payload, after.Payload);
        Assert.Equal(before.Annual, after.Annual);
        Assert.All(before.Versions, prior => Assert.Contains(prior, after.Versions));
        var auditAfter = await Audit(Storage(host));
        Assert.True(auditAfter.Length > auditBefore.Length, "A saved rename must be audited.");
        Assert.All(auditBefore, prior => Assert.Contains(prior, auditAfter));
        var editorAfter = await Get(browser, $"/Forecast?id={id}");
        foreach (var key in Inputs(complete).Keys)
            Assert.Equal(Fields(MainForm(editorBefore.Dom))[key], Fields(MainForm(editorAfter.Dom))[key]);
    }

    [Fact]
    public async Task Missing_csrf_stale_rename_and_deleted_profile_never_overwrite_or_resurrect()
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var id = await Create(browser, InitialName);
        var first = await RenameForm(browser, id);
        var stale = await RenameForm(browser, id);
        var form = NameField(first.Dom).Closest("form")!;
        var control = SubmitControl(form, "đổi tên|lưu");
        var changes = new Dictionary<string, string> { [NameField(first.Dom).GetAttribute("name")!] = "CSRF không hợp lệ" };
        var denied = await Send(browser, first, form, control, changes, omitCsrf: true);
        Assert.Equal(HttpStatusCode.BadRequest, denied.Status);
        await AssertName(browser, id, InitialName);
        await Submit(browser, first, "đổi tên|lưu", new() { [NameField(first.Dom).GetAttribute("name")!] = "Tên đã cập nhật" });
        var conflict = await Submit(browser, stale, "đổi tên|lưu", new() { [NameField(stale.Dom).GetAttribute("name")!] = "Tên từ tab cũ" }, allowError: true);
        Assert.True((int)conflict.Status < 500);
        await AssertName(browser, id, "Tên đã cập nhật");
        var pending = await RenameForm(browser, id);
        await using (var db = Storage(host).Open())
        {
            var store = new ForecastStore(db);
            await store.DeleteAsync(id, (await store.ReadAsync(id))!.Revision);
        }
        await Submit(browser, pending, "đổi tên|lưu", new() { [NameField(pending.Dom).GetAttribute("name")!] = "Không hồi sinh" }, allowError: true);
        await using var read = Storage(host).Open();
        Assert.Null(await new ForecastStore(read).ReadAsync(id));
        Assert.DoesNotContain("Không hồi sinh", (await Get(browser, "/ho-so")).Dom.Body!.TextContent);
    }

    [Fact]
    public async Task Backup_restore_and_new_host_keep_the_name_and_original_source_untouched()
    {
        string restoredRoot;
        Guid id;
        await using (var host = await DemoHost.StartAsync())
        {
            using var browser = Client(host);
            id = await Create(browser, InitialName);
            var rename = await RenameForm(browser, id);
            const string name = "Hồ sơ phục hồi – lương Đà Nẵng";
            await Submit(browser, rename, "đổi tên|lưu", new() { [NameField(rename.Dom).GetAttribute("name")!] = name });
            var source = Storage(host);
            var before = await Image(source, id);
            var backup = host.Services.GetRequiredService<BackupStore>();
            var bytes = await backup.ExportAsync(source, Password, DateTimeOffset.UtcNow, default);
            using var imported = (await backup.ImportAsync(bytes, Password, default)).Store;
            restoredRoot = imported.RootPath;
            Assert.NotEqual(source.RootPath, restoredRoot);
            Assert.Equal(before, await Image(source, id));
            await using var exported = imported.Open();
            var data = await new PersonalTaxDataReader(exported).ReadAsync();
            Assert.Contains(name, Strings(JsonSerializer.SerializeToElement(data.Forecasts)));
        }
        await using var reopened = await DemoHost.StartAsync(syntheticRoot: restoredRoot);
        using var fresh = Client(reopened);
        await AssertName(fresh, id, "Hồ sơ phục hồi – lương Đà Nẵng");
    }

    [Fact]
    public async Task Other_account_cannot_read_or_rename_and_export_contains_only_own_current_name()
    {
        await using var host = await DemoHost.StartAsync(accounts: true);
        using var alice = host.AccountClient();
        using var bob = host.AccountClient();
        await RegisterAndLogin(alice, "namealice");
        await RegisterAndLogin(bob, "namebob");
        var id = await Create(alice, InitialName);
        var bobId = await Create(bob, "Tên riêng của Bob");
        Assert.DoesNotContain(InitialName, (await Get(bob, "/ho-so")).Dom.Body!.TextContent);
        using (var foreign = await bob.GetAsync($"/Forecast?id={id}"))
            Assert.DoesNotContain(InitialName, WebUtility.HtmlDecode(await foreign.Content.ReadAsStringAsync()));
        var ownerForm = await RenameForm(alice, id);
        var bobForm = await RenameForm(bob, bobId);
        var ownerField = NameField(ownerForm.Dom);
        var owner = ownerField.Closest("form")!;
        var csrf = Fields(NameField(bobForm.Dom).Closest("form")!)["__RequestVerificationToken"];
        // A valid Bob token with Alice's advertised endpoint and identity still must not
        // access Alice's database. No guessed user/store/ownership parameter is introduced.
        await Send(bob, ownerForm, owner, SubmitControl(owner, "đổi tên|lưu"), new()
        {
            ["__RequestVerificationToken"] = csrf,
            [ownerField.GetAttribute("name")!] = "Tấn công từ Bob"
        });
        await AssertName(alice, id, InitialName);
        const string exportPath = "/tai-khoan/xuat-du-lieu";
        var exportPage = await Get(alice, exportPath);
        using var response = await alice.PostAsync(exportPath, new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = Fields(exportPage.Dom)["__RequestVerificationToken"], ["Password"] = Password
        }));
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var forecasts = json.RootElement.GetProperty("taxData").GetProperty("forecasts");
        Assert.Contains(InitialName, Strings(forecasts));
        Assert.DoesNotContain("Tên riêng của Bob", Strings(json.RootElement));
    }

    [Fact]
    public async Task Perf_large_name_validation_is_within_three_times_equivalent_invalid_draft()
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var page = await Get(browser, "/Forecast");
        var name = NameField(page.Dom).GetAttribute("name")!;
        // ~2.1 MB UTF-8 of realistic Vietnamese characters. Compare the same public Save
        // path and form decoder with existing draft validation and large Note metadata.
        // Negative gross makes both requests invalid without depending on a Note limit.
        var large = new string('ế', 700_000);
        async Task<double> Measure(bool named)
        {
            var fields = Inputs();
            fields[name] = named ? large : InitialName;
            fields["Note"] = named ? "Ghi chú ngắn" : large;
            fields["Gross"] = "-1";
            var timer = Stopwatch.StartNew();
            var result = await Submit(browser, page, "Lưu hồ sơ", fields, allowError: true);
            timer.Stop();
            Assert.True((int)result.Status < 500);
            if (named) Assert.True(HasInlineError(result.Dom, NameField(result.Dom)));
            Assert.Equal(0, await Count(Storage(host)));
            return timer.Elapsed.TotalMilliseconds;
        }
        await Measure(false); await Measure(true);
        var baseline = new List<double>(); var candidate = new List<double>();
        for (var i = 0; i < 5; i++)
        {
            if (i % 2 == 0) { baseline.Add(await Measure(false)); candidate.Add(await Measure(true)); }
            else { candidate.Add(await Measure(true)); baseline.Add(await Measure(false)); }
        }
        var ratio = candidate.Order().ElementAt(2) / baseline.Order().ElementAt(2);
        Assert.True(ratio <= 3, $"Large-name / equivalent invalid-draft median ratio: {ratio:F2} (limit 3).");
    }

    private sealed record Page(Uri Address, IDocument Dom, HttpStatusCode Status);
    private sealed record SavedData(string? Payload, string[] Versions, string Annual);
    private static SyntheticDatabase Storage(DemoHost host) => host.Services.GetRequiredService<SyntheticDatabase>();
    private static HttpClient Client(DemoHost host) => new(new HttpClientHandler { AllowAutoRedirect = false })
        { BaseAddress = host.Address, Timeout = TimeSpan.FromSeconds(90) };
    private static async Task<Page> Get(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path);
        response.EnsureSuccessStatusCode();
        return new(response.RequestMessage!.RequestUri!, new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync()), response.StatusCode);
    }
    private static string Label(IElement e) => string.Join(" ", e.GetAttribute("aria-label"), e.GetAttribute("title"), e.TextContent);
    private static bool Matches(IElement e, string pattern) => Regex.IsMatch(Label(e), pattern, RegexOptions.IgnoreCase);
    private static IElement NameField(IParentNode root)
    {
        foreach (var field in root.QuerySelectorAll("input[name]:not([type=hidden]), textarea[name]"))
        {
            var label = field.GetAttribute("aria-label") ?? "";
            var id = field.GetAttribute("id");
            foreach (var l in root.QuerySelectorAll("label"))
                if ((id is not null && l.GetAttribute("for") == id) || l.Contains(field)) label += " " + l.TextContent;
            if (Regex.IsMatch(label, "(?i)tên.*hồ sơ|hồ sơ.*tên|tên mới|^\\s*tên\\s*$")) return field;
        }
        Assert.Fail("The SSR UI must expose a labeled editable profile-name field.");
        throw new InvalidOperationException();
    }
    private static int Limit(IElement field)
    {
        var raw = field.GetAttribute("maxlength") ?? field.GetAttribute("data-val-length-max");
        if (raw is null)
        {
            var description = string.Join(" ", (field.GetAttribute("aria-describedby") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(id => field.Owner?.GetElementById(id)?.TextContent));
            var visible = description + " " + field.ParentElement?.TextContent;
            raw = Regex.Match(visible, @"(?i)(?:tối đa|không quá|giới hạn)\s+(\d+)\s+ký tự").Groups[1].Value;
        }
        Assert.True(int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var limit) && limit > 0,
            "The name field must declare a finite positive length limit for users.");
        return limit;
    }
    private static string Value(IElement field) => field.LocalName == "textarea" ? field.TextContent : field.GetAttribute("value") ?? "";
    private static bool HasInlineError(IParentNode root, IElement field)
    {
        var described = (field.GetAttribute("aria-describedby") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return root.QuerySelectorAll("[data-valmsg-for], [id]").Any(e => !string.IsNullOrWhiteSpace(e.TextContent) &&
            (e.GetAttribute("data-valmsg-for") == field.GetAttribute("name") || described.Contains(e.Id) &&
                (field.GetAttribute("aria-invalid") == "true" || Matches(e, "lỗi|tối đa|ký tự|nhập|không được"))));
    }
    private static IElement MainForm(IParentNode root) => root.QuerySelectorAll("form").Single(f =>
        f.QuerySelectorAll("input[name]").Any(i => i.GetAttribute("name") == "Gross"));
    private static Dictionary<string, string> Fields(IParentNode root)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var field in root.QuerySelectorAll("input[name], textarea[name], select[name]"))
        {
            if (field.HasAttribute("disabled")) continue;
            var type = field.GetAttribute("type");
            if (type is "submit" or "button" || type is "checkbox" or "radio" && !field.HasAttribute("checked")) continue;
            var value = field.LocalName == "select"
                ? field.QuerySelector("option[selected]")?.GetAttribute("value") ?? field.QuerySelector("option")?.GetAttribute("value") ?? ""
                : Value(field);
            result.TryAdd(field.GetAttribute("name")!, value);
        }
        return result;
    }
    private static IElement SubmitControl(IElement form, string pattern) => form.QuerySelectorAll("button, input[type=submit]")
        .FirstOrDefault(e => Matches(e, pattern)) ?? throw new Xunit.Sdk.XunitException("Missing advertised submit action: " + pattern);
    private static async Task<Page> Submit(HttpClient client, Page page, string label, Dictionary<string, string>? changes = null, bool allowError = false)
    {
        foreach (var form in page.Dom.QuerySelectorAll("form"))
        {
            var button = form.QuerySelectorAll("button, input[type=submit]").FirstOrDefault(b => Matches(b, label));
            if (button is null) continue;
            var result = await Send(client, page, form, button, changes);
            if (!allowError) Assert.True((int)result.Status < 400, $"Advertised action {label}: HTTP {(int)result.Status}");
            return result;
        }
        throw new Xunit.Sdk.XunitException("Missing advertised SSR form action: " + label);
    }
    private static async Task<Page> Send(HttpClient client, Page page, IElement form, IElement button,
        Dictionary<string, string>? changes = null, bool omitCsrf = false)
    {
        var fields = Fields(form);
        foreach (var p in changes ?? []) fields[p.Key] = p.Value;
        if (omitCsrf) fields.Remove("__RequestVerificationToken");
        if (button.GetAttribute("name") is { Length: > 0 } key) fields[key] = button.GetAttribute("value") ?? "";
        var action = button.GetAttribute("formaction") ?? form.GetAttribute("action") ?? page.Address.PathAndQuery;
        var address = new Uri(page.Address, action);
        Assert.Equal(client.BaseAddress!.Authority, address.Authority);
        using var response = await client.PostAsync(address, new FormUrlEncodedContent(fields));
        if ((int)response.StatusCode is >= 300 and < 400 && response.Headers.Location is { } next)
            return await Get(client, new Uri(address, next).PathAndQuery);
        return new(response.RequestMessage!.RequestUri!, new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync()), response.StatusCode);
    }
    private static IElement OpenLink(IParentNode root, Guid id) => root.QuerySelectorAll("a[href]").FirstOrDefault(a =>
        (a.GetAttribute("href") ?? "").StartsWith("/Forecast?", StringComparison.OrdinalIgnoreCase) &&
        Regex.IsMatch(a.GetAttribute("href")!, @"[?&]id=" + Regex.Escape(id.ToString()) + @"(?:&|$)", RegexOptions.IgnoreCase))
        ?? throw new Xunit.Sdk.XunitException("The list must advertise an open action for each saved profile.");
    private static IElement Row(IParentNode root, Guid id)
    {
        for (var parent = OpenLink(root, id).ParentElement; parent is not null; parent = parent.ParentElement)
        {
            var destinations = parent.QuerySelectorAll("a[href]").Select(a => a.GetAttribute("href")!)
                .Where(h => Regex.IsMatch(h, @"(?i)^/Forecast\?[^#]*\bid=")).Distinct().ToArray();
            if (destinations.Length > 1) break;
            if (parent.QuerySelectorAll("a, button, summary").Any(c => Matches(c, "đổi tên|sửa tên"))) return parent;
        }
        throw new Xunit.Sdk.XunitException("Each profile must have a discoverable rename control.");
    }
    private static IElement RenameControl(IElement row) => row.QuerySelectorAll("a, button, summary").First(c => Matches(c, "đổi tên|sửa tên"));
    private static async Task<Page> RenameForm(HttpClient client, Guid id)
    {
        var list = await Get(client, "/ho-so");
        var row = Row(list.Dom, id);
        var control = RenameControl(row);
        Page page;
        if (row.QuerySelector("form input:not([type=hidden])[name], form textarea[name]") is not null)
        {
            var form = NameField(row).Closest("form");
            Assert.NotNull(form);
            page = new(list.Address, new HtmlParser().ParseDocument(form.OuterHtml), list.Status);
        }
        else if (control.GetAttribute("href") is { Length: > 0 } href)
            page = await Get(client, new Uri(list.Address, href).PathAndQuery);
        else
        {
            var form = control.Closest("form");
            Assert.NotNull(form);
            page = await Send(client, list, form, control);
        }
        Assert.NotNull(NameField(page.Dom).Closest("form"));
        return page;
    }
    private static async Task<Guid> Create(HttpClient client, string name, bool complete = false)
    {
        var editor = await Get(client, "/Forecast");
        var input = Inputs(complete);
        input[NameField(editor.Dom).GetAttribute("name")!] = name;
        var saved = await Submit(client, editor, "Lưu hồ sơ", input);
        var value = Fields(MainForm(saved.Dom))["ProfileId"];
        Assert.True(Guid.TryParse(value, out var id));
        return id;
    }
    private static async Task AssertName(HttpClient client, Guid id, string name)
    {
        var editor = await Get(client, $"/Forecast?id={id}");
        // Canonically equivalent Unicode is the same user-visible name.
        Assert.Equal(name.Normalize(), Value(NameField(editor.Dom)).Normalize());
        Assert.Contains(name.Normalize(), string.Join(" ", editor.Dom.QuerySelectorAll("h1, h2").Select(h => h.TextContent)).Normalize());
        var list = await Get(client, "/ho-so");
        Assert.Contains(name.Normalize(), Row(list.Dom, id).TextContent.Normalize());
        Assert.DoesNotContain(id.ToString(), list.Dom.Body!.TextContent);
    }
    private static Dictionary<string, string> Inputs(bool complete = false)
    {
        var values = new Dictionary<string, string>
        {
            ["FromMonth"] = "1", ["ToMonth"] = "12", ["Gross"] = "30000000", ["Status"] = "Actual",
            ["Source"] = "Phiếu lương Đà Nẵng", ["Note"] = "Lương chính – đã xác nhận",
            ["Periods[0].FromMonth"] = "7", ["Periods[0].ToMonth"] = "12", ["Periods[0].Gross"] = "42000000",
            ["Periods[0].Status"] = "Planned", ["Periods[0].Source"] = "Thỏa thuận tăng lương",
            ["Periods[0].Note"] = "Dòng thứ nhất\nDòng thứ hai – giữ nguyên",
            ["Bonuses[0].Month"] = "12", ["Bonuses[0].Amount"] = "12000000", ["Bonuses[0].Status"] = "Planned",
            ["Bonuses[0].IncludedInGross"] = "false", ["Bonuses[0].Source"] = "Kế hoạch thưởng Tết",
            ["Bonuses[0].Note"] = "Chưa chốt\nChờ xác nhận",
            ["DependentPeriods[0].FromMonth"] = "7", ["DependentPeriods[0].ToMonth"] = "12",
            ["DependentPeriods[0].Count"] = "1", ["DependentPeriods[0].Status"] = "Assumed",
            ["DependentPeriods[0].Source"] = "Tự khai", ["DependentPeriods[0].Note"] = "Chờ đăng ký",
            ["Exceptions[2].Gross"] = "0", ["Exceptions[2].Status"] = "Assumed",
            ["Exceptions[2].Source"] = "Nghỉ không lương", ["Exceptions[2].Note"] = "Giữ ngoại lệ khác tháng trống"
        };
        for (var i = 0; i < 12; i++)
        {
            values[$"Exceptions[{i}].Month"] = (i + 1).ToString(CultureInfo.InvariantCulture);
            values[$"Exceptions[{i}].Insurance"] = complete || i == 0 ? "0" : "";
            values[$"Exceptions[{i}].Dependents"] = "0";
            values[$"Exceptions[{i}].Withheld"] = "0";
        }
        return values;
    }
    private static string LegacyPayload() => ForecastDraftReader.Encode(new(2026,
        Enumerable.Range(1, 12).Select(m => new ForecastMonth(m,
            new(30_000_000m, ForecastStatus.Actual, "Phiếu lương", "Chưa đặt tên", new(2026, 1, 2, 0, 0, 0, TimeSpan.Zero)),
            null, new(0, ForecastStatus.Planned, null, null, new(2026, 1, 2, 0, 0, 0, TimeSpan.Zero)), null)).ToArray(), []));
    private static async Task<SavedData> Saved(SyntheticDatabase storage, Guid id)
    {
        await using var db = storage.Open();
        db.ValidateProtection();
        var store = new ForecastStore(db);
        return new((await store.ReadAsync(id))!.Payload,
            (await store.HistoryAsync(id)).Select(s => JsonSerializer.Serialize(new { s.Id, s.Revision, s.SchemaVersion, s.Payload })).ToArray(),
            JsonSerializer.Serialize(await new AnnualForecastService(db).HistoryAsync(id)));
    }
    private static async Task<string> Image(SyntheticDatabase storage, Guid id) => JsonSerializer.Serialize(await Saved(storage, id));
    private static async Task<string[]> Audit(SyntheticDatabase storage)
    {
        await using var db = storage.Open();
        var data = await new PersonalTaxDataReader(db).ReadAsync();
        return data.Audit.Select(a => JsonSerializer.Serialize(a)).ToArray();
    }
    private static async Task<int> Count(SyntheticDatabase storage)
    {
        await using var db = storage.Open();
        return (await new ForecastStore(db).ListAsync()).Count;
    }
    private static IEnumerable<string> Strings(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => [value.GetString()!],
        JsonValueKind.Array => value.EnumerateArray().SelectMany(Strings),
        JsonValueKind.Object => value.EnumerateObject().SelectMany(p => Strings(p.Value)),
        _ => []
    };
    private static async Task RegisterAndLogin(HttpClient client, string username)
    {
        foreach (var path in new[] { "/tai-khoan/dang-ky", "/tai-khoan/dang-nhap" })
        {
            var page = await Get(client, path);
            using var response = await client.PostAsync(path, new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = Fields(page.Dom)["__RequestVerificationToken"],
                ["Username"] = username, ["Password"] = Password, ["ConfirmPassword"] = Password, ["AcceptDataUse"] = "true"
            }));
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        }
    }
}
