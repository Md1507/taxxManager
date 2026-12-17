// Loại đầu vào: màn không có ngữ cảnh hồ sơ, editor hồ sơ mới, các màn hồ sơ đã lưu, draft POST Preview, tiền vi-VN và thập phân không marker, thiếu khác số 0, trạng thái Actual Planned Assumed, lỗi nhập tiền, submit mặc định khi có thao tác xóa hoặc đổi tên, kết quả năm với khấu trừ đủ hoặc thiếu và nguồn Unverified, form và điều hướng không JavaScript
using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Xunit;

namespace TaxManager.Web.Tests.Forecasting;

/// <summary>
/// Independent phase-1 probes through rendered HTTP forms and navigation only.
/// No task plans, product internals, database writes, source scans or CSS assertions.
/// HTTP cannot prove real keyboard focus, menu layering or phone input occlusion.
/// Those remain browser acceptance checks, as does the user's approval of the sample.
/// </summary>
public sealed class NavigationAndContentBlackBoxTests
{
    // Existing public fragment destinations; constraints preserve IDs and navigation hooks.
    private static readonly string[] Sections = ["du-lieu", "nguoi-phu-thuoc", "tong-quan"];

    [Theory]
    [InlineData("màn không có ngữ cảnh hồ sơ / công cụ tháng", "/")]
    [InlineData("màn không có ngữ cảnh hồ sơ / danh sách", "/ho-so")]
    [InlineData("màn không có ngữ cảnh hồ sơ / sao lưu", "/sao-luu")]
    public async Task Global_navigation_does_not_offer_sections_of_an_unopened_profile(string inputType, string route)
    {
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var page = await Get(client, route);
        var navigation = Navigation(page);
        foreach (var section in Sections)
            Assert.DoesNotContain(navigation.QuerySelectorAll("a[href]"), link =>
                new Uri(page.Address, link.GetAttribute("href")!).Fragment == "#" + section);
        Assert.Contains(navigation.QuerySelectorAll("a[href]"), link =>
            new Uri(page.Address, link.GetAttribute("href")!).AbsolutePath == "/ho-so");
        Assert.True(AvailableWithoutScript(navigation), inputType + ": navigation must be available without JS.");
    }

    [Theory]
    [InlineData("editor hồ sơ mới", "/Forecast", false)]
    [InlineData("các màn hồ sơ đã lưu / editor", "/Forecast?id={id}", true)]
    [InlineData("các màn hồ sơ đã lưu / tháng", "/ho-so/{id}/thang/6?revision={revision}", true)]
    [InlineData("các màn hồ sơ đã lưu / lịch sử", "/ForecastAnnualHistory?id={id}", true)]
    [InlineData("các màn hồ sơ đã lưu / báo cáo", "/ho-so/{id}/bao-cao", true)]
    [InlineData("các màn hồ sơ đã lưu / kịch bản", "/ho-so/{id}/kich-ban", true)]
    [InlineData("các màn hồ sơ đã lưu / đối chiếu", "/ho-so/{id}/doi-chieu", true)]
    public async Task Profile_sections_target_the_current_profile_and_work_without_script(
        string inputType, string route, bool saved)
    {
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var editor = await Get(client, "/Forecast");
        if (saved) editor = await Submit(client, editor, "Lưu hồ sơ", Inputs());
        var id = Fields(editor)["ProfileId"];
        var page = await Get(client, route.Replace("{id}", id).Replace("{revision}", Fields(editor)["Revision"]));
        foreach (var section in Sections)
        {
            var link = SectionLink(page, section);
            var target = new Uri(page.Address, link.GetAttribute("href")!);
            Assert.Equal("/Forecast", target.AbsolutePath);
            Assert.Equal(saved ? "?id=" + id : "", target.Query);
            Assert.True(AvailableWithoutScript(link), inputType + ": section links must have a no-JS fallback.");
            Assert.NotNull(editor.Dom.GetElementById(section));
        }
    }

    [Theory]
    [InlineData("draft POST Preview / tiền vi-VN / Actual", "30.000.000,50", true, "Actual", false)]
    [InlineData("draft POST Preview / tiền vi-VN / Planned", "1.234", true, "Planned", false)]
    [InlineData("draft POST Preview / tiền vi-VN / Assumed", "30.000.000", true, "Assumed", false)]
    [InlineData("draft POST Preview / thập phân không marker dấu phẩy", "30000000,50", false, "Actual", false)]
    [InlineData("draft POST Preview / thập phân không marker dấu chấm", "30000000.50", false, "Planned", false)]
    [InlineData("draft POST Preview / thiếu khác số 0", "", false, "Planned", false)]
    [InlineData("draft POST Preview / lỗi nhập tiền", "30.00.000", true, "Actual", true)]
    public async Task Preview_fragments_keep_the_post_document_and_all_draft_fields(
        string inputType, string gross, bool grouped, string status, bool invalid)
    {
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var input = Inputs(grouped, status);
        input["Gross"] = gross;
        input["Exceptions[0].Insurance"] = "";
        input["Exceptions[11].Withheld"] = "";
        var preview = await Submit(client, await Get(client, "/Forecast"), "Xem trước 12 tháng", input);
        AssertFields(input, preview);
        Assert.Equal("", Fields(preview)["ProfileId"]); // Preview must not implicitly save.
        foreach (var section in Sections)
        {
            var link = SectionLink(preview, section);
            var target = new Uri(preview.Address, link.GetAttribute("href")!);
            // Native fragment navigation must not perform a GET that discards the POST body.
            Assert.Equal(preview.Address.PathAndQuery, target.PathAndQuery);
            Assert.NotNull(preview.Dom.GetElementById(section));
            Assert.True(AvailableWithoutScript(link), inputType);
        }
        if (invalid)
        {
            var error = Assert.Single(preview.Dom.QuerySelectorAll("[role=alert] a[href='#Gross']"));
            Assert.True(AvailableWithoutScript(error), inputType + ": the server error link must be exposed.");
            Assert.NotEmpty(error.TextContent.Trim());
        }
        else
        {
            Assert.DoesNotContain(preview.Dom.QuerySelectorAll("[role=alert]"), e => AvailableWithoutScript(e));
            Assert.NotEmpty(Fields(preview)["DraftToken"]);
        }
        // Send the actual rendered values back, including hidden months and multiline notes.
        var repeated = await Submit(client, preview, "Xem trước 12 tháng",
            grouped ? new Dictionary<string, string> { ["AmountFormat"] = "vi-VN" } : null);
        AssertFields(input, repeated);
        if (!invalid)
            Assert.DoesNotContain(repeated.Dom.QuerySelectorAll("[role=alert]"), e => AvailableWithoutScript(e));
    }

    [Theory]
    [InlineData("submit mặc định / hồ sơ mới có nút bỏ giai đoạn và xóa tháng", false)]
    [InlineData("submit mặc định / hồ sơ đã lưu có thêm nút đổi tên", true)]
    public async Task Implicit_submit_uses_preview_and_preserves_periods_months_and_saved_data(string inputType, bool saved)
    {
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var input = Inputs();
        var editor = await Get(client, "/Forecast");
        if (saved) editor = await Submit(client, editor, "Lưu hồ sơ", input);
        var savedId = Fields(editor)["ProfileId"];
        var savedRevision = Fields(editor)["Revision"];
        input["Gross"] = "34567890.50";
        editor = await Submit(client, editor, "Xem trước 12 tháng", input);
        foreach (var section in Sections)
            Assert.Equal(editor.Address.PathAndQuery, new Uri(editor.Address, SectionLink(editor, section).GetAttribute("href")!).PathAndQuery);
        var form = Form(editor);
        var descendants = form.QuerySelectorAll("*").ToList();
        var save = Assert.Single(descendants, e => e.TagName == "BUTTON" && e.TextContent.Trim() == "Lưu hồ sơ");
        var dependentInput = Assert.Single(descendants, e => e.GetAttribute("name") == "DependentPeriods[0].Count");
        var annualSection = editor.Dom.GetElementById("tong-quan");
        Assert.NotNull(annualSection);
        // Source: referenced request plan, section 4 — actions after inputs/dependents, before results.
        // This checks reading order, not computed CSS positioning or phone occlusion.
        Assert.True(descendants.IndexOf(dependentInput) < descendants.IndexOf(save), inputType + ": Save must follow data entry.");
        Assert.True(descendants.IndexOf(save) < descendants.IndexOf(annualSection), inputType + ": Save must precede annual results.");
        Assert.True(AvailableWithoutScript(save), inputType + ": Save must be available without JS.");
        var firstSubmit = editor.Dom.QuerySelectorAll("button,input[type=submit]")
            .First(e => BelongsToForm(e, form) && IsSubmit(e));
        var preview = await Send(client, editor, firstSubmit);
        Assert.Contains("handler=Preview", preview.Address.Query);
        AssertFields(input, preview);
        Assert.Equal(savedId, Fields(preview)["ProfileId"]);
        Assert.Equal(savedRevision, Fields(preview)["Revision"]);
        if (saved)
        {
            var reopened = await Get(client, "/Forecast?id=" + savedId);
            Assert.Equal("30000000", Fields(reopened)["Gross"]);
            Assert.Equal(savedRevision, Fields(reopened)["Revision"]);
        }
        Assert.True(AvailableWithoutScript(Form(preview)), inputType);
    }

    [Theory]
    [InlineData("kết quả năm / khấu trừ 0 tường minh / editor", false, "editor")]
    [InlineData("kết quả năm / thiếu khấu trừ / editor", true, "editor")]
    [InlineData("kết quả năm / khấu trừ 0 tường minh / lịch sử", false, "history")]
    [InlineData("kết quả năm / thiếu khấu trừ / lịch sử", true, "history")]
    [InlineData("kết quả năm / khấu trừ 0 tường minh / báo cáo", false, "report")]
    [InlineData("kết quả năm / thiếu khấu trừ / báo cáo", true, "report")]
    public async Task Annual_source_status_and_scope_limits_are_exposed_without_opening_disclosures(
        string inputType, bool missingWithholding, string screen)
    {
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var input = Inputs();
        if (missingWithholding) input["Exceptions[11].Withheld"] = "";
        var saved = await Submit(client, await Get(client, "/Forecast"), "Lưu hồ sơ", input);
        var calculated = await Submit(client, saved, "Tính thuế năm");
        var page = calculated;
        var id = Fields(saved)["ProfileId"];
        if (screen == "report") page = await Get(client, $"/ho-so/{id}/bao-cao");
        if (screen == "history")
        {
            var history = await Get(client, "/ForecastAnnualHistory?id=" + id);
            var open = Assert.Single(history.Dom.QuerySelectorAll("a[href]"), e => e.TextContent.Trim() == "Mở lần tính");
            page = await Get(client, new Uri(history.Address, open.GetAttribute("href")!).PathAndQuery);
        }
        var result = page.Dom.GetElementById("annual-result");
        Assert.NotNull(result);
        var text = ExposedText(result);
        Assert.Matches("(?i)Unverified|chưa (được )?xác minh", text);
        Assert.Contains("2026", text);
        Assert.Contains("ước tính", text);
        // Scope limits are user-facing information; do not bind their paragraph or CSS class.
        foreach (var phrase in new[] { "một nơi trả", "bảo hiểm nhập tay", "miễn thuế", "từ thiện", "hưu trí", "nơi trả khác" })
            Assert.True(text.Contains(phrase, StringComparison.OrdinalIgnoreCase), inputType + ": hidden/missing limit: " + phrase);
        Assert.Equal(missingWithholding ? "" : "0", Fields(saved)["Exceptions[11].Withheld"]);
        Assert.Equal(missingWithholding, text.Contains("Thiếu khấu trừ tháng 12", StringComparison.OrdinalIgnoreCase));
    }

    private static Dictionary<string, string> Inputs(bool grouped = false, string status = "Actual")
    {
        var input = new Dictionary<string, string>
        {
            ["ProfileName"] = "SYN — hồ sơ thử điều hướng Nguyễn An",
            ["FromMonth"] = "1", ["ToMonth"] = "6", ["Gross"] = grouped ? "30.000.000" : "30000000",
            ["Status"] = status, ["Source"] = "SYN phiếu lương 01–06/2026",
            ["Note"] = "Giả định theo hợp đồng chờ xác nhận",
            ["Periods[0].FromMonth"] = "7", ["Periods[0].ToMonth"] = "12",
            ["Periods[0].Gross"] = grouped ? "40.000.000,75" : "40000000.75",
            ["Periods[0].Status"] = status, ["Periods[0].Source"] = "SYN phụ lục tăng lương tháng 7",
            ["Periods[0].Note"] = "Dòng một: tăng lương\nDòng hai: chờ đối chiếu <HR> & chứng từ",
            ["Bonuses[0].Month"] = "12", ["Bonuses[0].Amount"] = grouped ? "5.000.000,50" : "5000000.50",
            ["Bonuses[0].Status"] = "Planned", ["Bonuses[0].IncludedInGross"] = "false",
            ["Bonuses[0].Source"] = "SYN thông báo thưởng", ["Bonuses[0].Note"] = "Thưởng dự kiến\nChưa quyết toán",
            ["DependentPeriods[0].FromMonth"] = "1", ["DependentPeriods[0].ToMonth"] = "12",
            ["DependentPeriods[0].Count"] = "0", ["DependentPeriods[0].Status"] = "Actual",
            ["SelectedMonth"] = "1", ["EditingMonth"] = "1"
        };
        if (grouped) input["AmountFormat"] = "vi-VN";
        for (var i = 0; i < 12; i++)
        {
            input[$"Exceptions[{i}].Month"] = (i + 1).ToString(CultureInfo.InvariantCulture);
            input[$"Exceptions[{i}].Gross"] = i == 0 ? "0" : "";
            input[$"Exceptions[{i}].Status"] = "Actual";
            foreach (var group in new[] { "Insurance", "Dependents", "Withheld" })
            {
                input[$"Exceptions[{i}].{group}"] = "0";
                input[$"Exceptions[{i}].{group}Status"] = "Actual";
            }
        }
        return input;
    }

    private sealed record Page(Uri Address, IDocument Dom);
    private static HttpClient Client(DemoHost host) => new(new HttpClientHandler { UseCookies = true }) { BaseAddress = host.Address };
    private static async Task<Page> Read(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return new(response.RequestMessage!.RequestUri!, new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync()));
    }
    private static async Task<Page> Get(HttpClient client, string route)
    {
        using var response = await client.GetAsync(route);
        return await Read(response);
    }
    private static IElement Form(Page page) => Assert.Single(page.Dom.QuerySelectorAll("form"), f => f.Id == "forecast-form");
    private static IElement Navigation(Page page) => Assert.Single(page.Dom.QuerySelectorAll("nav"), n => n.GetAttribute("aria-label") == "Điều hướng chính");
    private static IElement SectionLink(Page page, string section) => Assert.Single(Navigation(page).QuerySelectorAll("a[href]"),
        a => new Uri(page.Address, a.GetAttribute("href")!).Fragment == "#" + section);
    private static bool BelongsToForm(IElement element, IElement form) => element.HasAttribute("form")
        ? element.GetAttribute("form") == form.Id : element.Closest("form") == form;
    private static bool IsSubmit(IElement element) => !element.HasAttribute("disabled") &&
        (element.GetAttribute("type")?.ToLowerInvariant() ?? (element.TagName == "BUTTON" ? "submit" : "text")) == "submit";
    private static Dictionary<string, string> Fields(Page page)
    {
        var result = new Dictionary<string, string>();
        var form = Form(page);
        foreach (var element in page.Dom.QuerySelectorAll("input[name],select[name],textarea[name]"))
        {
            if (!BelongsToForm(element, form) || element.HasAttribute("disabled")) continue;
            var type = element.GetAttribute("type");
            if (type is "submit" or "button" or "reset" ||
                (type is "checkbox" or "radio") && !element.HasAttribute("checked")) continue;
            var option = element.QuerySelector("option[selected]") ?? element.QuerySelector("option");
            var value = element.TagName == "TEXTAREA" ? element.TextContent : element.TagName == "SELECT"
                ? option?.GetAttribute("value") ?? option?.TextContent ?? "" : element.GetAttribute("value") ?? "";
            result.TryAdd(element.GetAttribute("name")!, value);
        }
        return result;
    }
    private static void AssertFields(Dictionary<string, string> expected, Page page)
    {
        var fields = Fields(page);
        foreach (var (name, value) in expected)
        {
            if (name == "AmountFormat") continue; // Marker describes this POST, not a persisted input.
            Assert.True(fields.TryGetValue(name, out var actual), page.Address.PathAndQuery + ": missing input " + name);
            Assert.True(value == actual, page.Address.PathAndQuery + ": changed draft field " + name + $"; expected '{value}', got '{actual}'");
        }
    }
    private static Task<Page> Submit(HttpClient client, Page page, string label, Dictionary<string, string>? changes = null) =>
        Send(client, page, Assert.Single(page.Dom.QuerySelectorAll("button"), e =>
            BelongsToForm(e, Form(page)) && IsSubmit(e) && AvailableWithoutScript(e) && e.TextContent.Trim() == label), changes);
    private static async Task<Page> Send(HttpClient client, Page page, IElement submit, Dictionary<string, string>? changes = null)
    {
        var fields = Fields(page);
        foreach (var (name, value) in changes ?? []) fields[name] = value;
        if (submit.GetAttribute("name") is { Length: > 0 } buttonName) fields[buttonName] = submit.GetAttribute("value") ?? "";
        Assert.NotEmpty(fields["__RequestVerificationToken"]);
        var action = submit.GetAttribute("formaction") ?? Form(page).GetAttribute("action") ?? page.Address.PathAndQuery;
        var target = new Uri(page.Address, action);
        Assert.Equal(page.Address.Authority, target.Authority);
        using var response = await client.PostAsync(target, new FormUrlEncodedContent(fields));
        return await Read(response);
    }
    // SSR availability only: no claim about computed CSS, viewport placement or focus.
    private static bool AvailableWithoutScript(IElement element)
    {
        for (IElement? current = element; current is not null; current = current.ParentElement)
        {
            if (current.HasAttribute("hidden") || current.GetAttribute("aria-hidden") == "true") return false;
            var parent = current.ParentElement;
            if (parent?.TagName == "DETAILS" && !parent.HasAttribute("open") && current != parent.QuerySelector("summary")) return false;
        }
        return true;
    }
    private static string ExposedText(IElement element) => Regex.Replace(string.Concat(TextNodes(element)), @"\s+", " ");
    private static IEnumerable<string> TextNodes(INode node)
    {
        if (node is IElement element && !AvailableWithoutScript(element)) yield break;
        if (node.NodeType == NodeType.Text) yield return node.TextContent;
        else
        {
            yield return " ";
            foreach (var child in node.ChildNodes)
                foreach (var text in TextNodes(child)) yield return text;
            yield return " ";
        }
    }
}
