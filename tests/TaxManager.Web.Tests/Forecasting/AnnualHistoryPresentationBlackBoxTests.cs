// Loại đầu vào: khấu trừ thiếu và zero, khấu trừ bằng và vượt nghĩa vụ, Actual Planned Assumed độc lập, nguồn trống và ghi chú trống, metadata Unicode nhiều dòng và URL dài, thưởng đã gồm và chưa gồm gross, căn cứ tham khảo Unverified có trường tùy chọn, nhiều lần tính và bản dữ liệu, hồ sơ đã xóa
using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Xunit;

namespace TaxManager.Web.Tests.Forecasting;

/// <summary>
/// Independent probes of the advertised Forecast forms and history links. No task-plan
/// input, source inspection assertions, database access or manufactured result snapshots.
/// HTTP cannot establish computed layout, wrapping, focus, zoom or screenshot quality.
/// The UI takes twelve months, not an unbounded stream; no bulk-history benchmark is used.
/// </summary>
public sealed class AnnualHistoryPresentationBlackBoxTests
{
    [Theory]
    [InlineData("khấu trừ thiếu", true)]
    [InlineData("khấu trừ zero", false)]
    public async Task Withholding_missing_and_zero_keep_distinct_results_and_visible_warnings(string inputType, bool missing)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync(clock: new Clock());
        using var browser = new Browser(host.Address);
        var input = CompleteInput();
        if (missing) input["Exceptions[11].Withheld"] = "";
        var saved = await browser.Submit(await browser.Get("/Forecast"), "Lưu hồ sơ", input);
        var calculated = await browser.Submit(saved, "Tính thuế năm");
        var history = await browser.Get(HistoryLink(calculated));
        foreach (var page in new[] { calculated, history })
        {
            var result = Result(page);
            AssertMoney(result, 11_400_000m); // (360m - 186m): 120m*5% + 54m*10%.
            AssertMoney(result, 360_000_000m);
            AssertVisibleText(result, "Unverified|chưa (được )?xác minh");
            AssertVisibleText(result, "một nơi trả|một nơi.*lương");
            if (missing)
            {
                AssertVisibleText(result, "(thiếu|chưa đủ|chưa nhập).{0,100}khấu trừ|khấu trừ.{0,100}(thiếu|chưa đủ|chưa nhập)");
                Assert.Matches("(?i)khấu trừ.{0,100}12|12.{0,100}khấu trừ", Text(result));
                Assert.DoesNotMatch("(?i)nộp (thêm|thừa)[^0-9]{0,40}[+−-]?11[. ]400[. ]000", Text(result));
                Assert.Matches("(?i)chưa nhập|thiếu", Text(Month(result, 12)));
            }
            else
            {
                Assert.Matches("(?i)nộp thêm", Text(result));
                Assert.Matches(@"\b0\s*đ\b", Text(Month(result, 12)));
            }
        }
    }

    [Theory]
    [InlineData("khấu trừ bằng nghĩa vụ", "950000", 0)]
    [InlineData("khấu trừ vượt nghĩa vụ", "1000000", 600000)]
    public async Task Complete_withholding_keeps_zero_and_overpayment_differences(string inputType, string withheld, int difference)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync(clock: new Clock());
        using var browser = new Browser(host.Address);
        var input = CompleteInput();
        for (var i = 0; i < 12; i++) input[$"Exceptions[{i}].Withheld"] = withheld;
        var calculated = await browser.Submit(await browser.Submit(await browser.Get("/Forecast"), "Lưu hồ sơ", input), "Tính thuế năm");
        foreach (var page in new[] { calculated, await browser.Get(HistoryLink(calculated)) })
        {
            var result = Result(page);
            AssertMoney(result, 11_400_000m);
            var label = difference == 0 ? "nộp thêm|chênh lệch|cân bằng" : "nộp thừa";
            var summary = result.QuerySelectorAll("p,div,section,dl,li")
                .Where(e => Regex.IsMatch(Text(e), label, RegexOptions.IgnoreCase))
                .Where(e => Regex.IsMatch(Text(e), MoneyPattern(difference)))
                .OrderBy(e => Text(e).Length).FirstOrDefault();
            Assert.NotNull(summary);
            Assert.True(Exposed(summary, result), "The difference must be visible next to the result.");
            if (difference > 0) AssertVisibleText(result, "không.{0,50}(cam kết|bảo đảm|đảm bảo).{0,30}hoàn");
        }
    }

    [Fact]
    public async Task Actual_Planned_Assumed_coverage_separates_obligation_and_withholding()
    {
        await using var host = await DemoHost.StartAsync(clock: new Clock());
        using var browser = new Browser(host.Address);
        var input = CompleteInput();
        for (var i = 0; i < 12; i++)
        {
            input[$"Exceptions[{i}].InsuranceStatus"] = i < 4 ? "Actual" : i < 8 ? "Planned" : "Assumed";
            input[$"Exceptions[{i}].InsuranceNote"] = i >= 8 ? "Giả định từ mức bảo hiểm tháng trước" : "";
            input[$"Exceptions[{i}].WithheldStatus"] = i < 10 ? "Actual" : i == 10 ? "Planned" : "Assumed";
            input[$"Exceptions[{i}].WithheldNote"] = i == 11 ? "Giả định chưa phát sinh khấu trừ" : "";
        }
        var saved = await browser.Submit(await browser.Get("/Forecast"), "Lưu hồ sơ", input);
        var calculated = await browser.Submit(saved, "Tính thuế năm");
        foreach (var page in new[] { calculated, await browser.Get(HistoryLink(calculated)) })
        {
            var result = Result(page);
            AssertCoverage(result, "nghĩa vụ", 4, 4, 4);
            AssertCoverage(result, "khấu trừ", 10, 1, 1);
            AssertMoney(result, 11_400_000m);
        }
    }

    [Theory]
    [InlineData("nguồn trống và ghi chú trống", false)]
    [InlineData("metadata Unicode nhiều dòng và URL dài", true)]
    public async Task Monthly_data_has_readable_rows_and_nonempty_definition_metadata(string inputType, bool metadata)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync(clock: new Clock());
        using var browser = new Browser(host.Address);
        var input = CompleteInput();
        var source = "https://example.org/chung-tu/" + new string('a', 120) + "?ky=2026-01&ban=2";
        const string note = "Đối chiếu bảng lương — Nguyễn Ánh\nGiữ nguyên <em>nội dung</em> & số 0";
        if (metadata)
        {
            input["Exceptions[0].InsuranceSource"] = source;
            input["Exceptions[0].InsuranceNote"] = note;
        }
        var saved = await browser.Submit(await browser.Get("/Forecast"), "Lưu hồ sơ", input);
        var calculated = await browser.Submit(saved, "Tính thuế năm");
        foreach (var page in new[] { calculated, await browser.Get(HistoryLink(calculated)) })
        {
            var result = Result(page);
            for (var month = 1; month <= 12; month++)
            {
                var block = Month(result, month);
                Assert.NotEmpty(block.QuerySelectorAll("dl")); // Metadata dl is explicitly requested.
                AssertDefinitionsHaveValues(block);
                var labels = Text(block) + " " + block.Closest("table")?.QuerySelector("thead")?.TextContent;
                Assert.Matches("(?i)gross|lương", labels);
                Assert.Contains("bảo hiểm", labels, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("người phụ thuộc", labels, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("khấu trừ", labels, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("Thực tế", Text(block));
                Assert.DoesNotMatch("(?i)gross[^;]{0,90};[^;]{0,90};", Text(block));
                Assert.Contains("Chưa bổ sung", Text(block));
                Assert.DoesNotContain(block.QuerySelectorAll("dt"), dt => Regex.IsMatch(Text(dt), "(?i)ghi chú") &&
                    string.IsNullOrWhiteSpace(dt.NextElementSibling?.TextContent));
                Assert.True(Ancestors(block, result).Count(e => e.TagName == "DETAILS") <= 1,
                    "Monthly data must not require nested disclosures.");
            }
            var first = Month(result, 1);
            Assert.Contains("02/01/2026 10:04", Text(first));
            Assert.True(Regex.Matches(Text(result), "không xác nhận đăng ký", RegexOptions.IgnoreCase).Count <= 1,
                "The dependent-registration caveat must not repeat for all twelve months.");
            if (metadata)
            {
                Assert.Contains(source, first.TextContent);
                Assert.Contains(Regex.Replace(note, @"\s+", " "), Text(first));
                Assert.DoesNotContain(first.QuerySelectorAll("em"), e => e.TextContent == "nội dung");
            }
        }
    }

    [Theory]
    [InlineData("thưởng đã gồm gross", "true", 11_400_000)]
    [InlineData("thưởng chưa gồm gross", "false", 13_400_000)]
    public async Task Bonuses_retain_amount_status_source_and_inclusion(string inputType, string included, int expectedTax)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync(clock: new Clock());
        using var browser = new Browser(host.Address);
        var editor = await browser.Get("/Forecast");
        if (editor.Dom.QuerySelector("[name='Bonuses[0].Amount']") is null)
            editor = await browser.Submit(editor, "Thêm khoản thưởng");
        var input = CompleteInput();
        input["Bonuses[0].Month"] = "12";
        input["Bonuses[0].Amount"] = "20000000";
        input["Bonuses[0].Status"] = "Planned";
        input["Bonuses[0].IncludedInGross"] = included;
        input["Bonuses[0].Source"] = "Thông báo thưởng cuối năm – bộ phận nhân sự";
        input["Bonuses[0].Note"] = "Dự toán thưởng, chưa thực nhận";
        var calculated = await browser.Submit(await browser.Submit(editor, "Lưu hồ sơ", input), "Tính thuế năm");
        foreach (var page in new[] { calculated, await browser.Get(HistoryLink(calculated)) })
        {
            var result = Result(page);
            AssertMoney(result, expectedTax);
            AssertMoney(result, 20_000_000m);
            Assert.Contains(input["Bonuses[0].Source"], Text(result));
            Assert.Contains(input["Bonuses[0].Note"], Text(result));
            Assert.Contains("Dự kiến", Text(result));
            Assert.Matches(included == "true" ? "(?i)đã gồm.*gross" : "(?i)cộng thêm.*gross", Text(result));
        }
    }

    [Fact]
    public async Task Unverified_reference_sources_use_named_entries_and_only_populated_legal_metadata()
    {
        await using var host = await DemoHost.StartAsync(clock: new Clock());
        using var browser = new Browser(host.Address);
        var calculated = await browser.Submit(await browser.Submit(await browser.Get("/Forecast"), "Lưu hồ sơ", CompleteInput()), "Tính thuế năm");
        foreach (var page in new[] { calculated, await browser.Get(HistoryLink(calculated)) })
        {
            var result = Result(page);
            var title = result.QuerySelectorAll("summary,h2,h3,h4").First(e => Regex.IsMatch(Text(e), "(?i)căn cứ"));
            var basis = title.ParentElement!;
            while (basis != result && basis.QuerySelector("a[href^='https://']") is null) basis = basis.ParentElement!;
            Assert.NotSame(result, basis);
            Assert.Contains(basis.QuerySelectorAll("li, [role='listitem']"), entry =>
                Text(entry).Contains("Unverified", StringComparison.OrdinalIgnoreCase) && entry.QuerySelector("dl") is not null);
            Assert.NotEmpty(basis.QuerySelectorAll("dl"));
            AssertDefinitionsHaveValues(basis);
            Assert.Contains("Unverified", Text(basis));
            Assert.Matches("(?i)phiên bản", Text(basis));
            Assert.Matches("(?i)kỳ", Text(basis));
            Assert.Contains(basis.QuerySelectorAll("a[href]"), a =>
                Uri.TryCreate(a.GetAttribute("href"), UriKind.Absolute, out var url) && url.Scheme == "https");
            Assert.DoesNotMatch("(?i)(điều|khoản|điểm)\\s*[,;]", Text(basis));
        }
    }

    [Fact]
    public async Task Multiple_calculations_revisions_and_deleted_profile_keep_the_exact_selected_snapshot()
    {
        var clock = new Clock();
        await using var host = await DemoHost.StartAsync(clock: clock);
        using var browser = new Browser(host.Address);
        var saved = await browser.Submit(await browser.Get("/Forecast"), "Lưu hồ sơ", CompleteInput());
        var first = await browser.Submit(saved, "Tính thuế năm");
        var firstLink = HistoryLink(first);
        var original = Text(Result(await browser.Get(firstLink)));
        clock.Now = clock.Now.AddHours(1);
        var second = await browser.Submit(await browser.Get(saved.Address.PathAndQuery), "Tính thuế năm");
        var links = HistoryLinks(second).Distinct().ToArray();
        Assert.Equal(2, links.Length);
        clock.Now = clock.Now.AddDays(1);
        saved = await browser.Submit(await browser.Get(saved.Address.PathAndQuery), "Lưu hồ sơ", new() { ["Gross"] = "40000000" });
        var third = await browser.Submit(saved, "Tính thuế năm");
        var thirdLink = HistoryLinks(third).First(link => !links.Contains(link));
        var newer = await browser.Get(thirdLink);
        AssertMoney(Result(newer), 23_400_000m); // 480m - 186m = 294m; 120m*5% + 174m*10%.
        Assert.Equal(original, Text(Result(await browser.Get(firstLink))));
        var deleteLink = saved.Dom.QuerySelectorAll("a[href]").First(a => Text(a).Contains("thao tác xóa", StringComparison.OrdinalIgnoreCase));
        await browser.Submit(await browser.Get(deleteLink.GetAttribute("href")!), "Xác nhận xóa hồ sơ");
        var deleted = await browser.Get(firstLink);
        Assert.Matches("(?i)hồ sơ.{0,60}đã xóa", Text(deleted.Dom.Body!));
        Assert.Equal(original, Text(Result(deleted)));
        foreach (var link in links.Append(thirdLink))
        {
            var record = await browser.Get(link);
            Assert.NotNull(Result(record));
            Assert.Contains(record.Dom.QuerySelectorAll("a[href]"), a => a.GetAttribute("href") == firstLink);
        }
    }

    private static Dictionary<string, string> CompleteInput()
    {
        var fields = new Dictionary<string, string> { ["FromMonth"] = "1", ["ToMonth"] = "12", ["Gross"] = "30000000", ["Status"] = "Actual", ["Source"] = "", ["Note"] = "" };
        for (var i = 0; i < 12; i++)
        {
            fields[$"Exceptions[{i}].Month"] = (i + 1).ToString(CultureInfo.InvariantCulture);
            foreach (var group in new[] { "Insurance", "Dependents", "Withheld" })
            {
                fields[$"Exceptions[{i}].{group}"] = "0";
                fields[$"Exceptions[{i}].{group}Status"] = "Actual";
                fields[$"Exceptions[{i}].{group}Source"] = "";
                fields[$"Exceptions[{i}].{group}Note"] = "";
            }
        }
        return fields;
    }

    private static IElement Result(Page page) => Assert.IsAssignableFrom<IElement>(page.Dom.QuerySelector("#annual-result"));
    private static string Text(IElement element) => Regex.Replace(element.TextContent, @"\s+", " ").Trim();
    private static IEnumerable<string> HistoryLinks(Page page) => page.Dom.QuerySelectorAll("a[href]")
        .Select(a => a.GetAttribute("href")!).Where(h => h.Contains("/ForecastAnnualHistory?", StringComparison.OrdinalIgnoreCase) && h.Contains("record=", StringComparison.OrdinalIgnoreCase));
    private static string HistoryLink(Page page) => HistoryLinks(page).First();
    private static string MoneyPattern(decimal expected) => @"(?<![0-9.,])" + Regex.Escape(expected.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))) + @"(?:,0+)?\s*đ\b";
    private static void AssertMoney(IElement element, decimal expected) => Assert.Matches(MoneyPattern(expected), Text(element));
    private static IEnumerable<IElement> Ancestors(IElement element, IElement root)
    {
        for (var current = element; current is not null && current != root; current = current.ParentElement) yield return current;
    }
    private static IElement Month(IElement result, int month)
    {
        var heading = Assert.Single(result.QuerySelectorAll("h2,h3,h4,h5,h6,th,caption,legend,dt,[role='rowheader']"),
            h => Regex.IsMatch(Text(h), $@"^Tháng\s+0?{month}(?:\s*/\s*2026)?$", RegexOptions.IgnoreCase));
        if (heading.TagName == "TH" || heading.GetAttribute("role") == "rowheader")
            return Assert.IsAssignableFrom<IElement>(heading.Closest("tr,[role='row']"));
        if (heading.TagName == "CAPTION") return heading.ParentElement!;
        var block = heading.ParentElement!;
        while (block != result && !Regex.IsMatch(Text(block), "(?i)gross|lương")) block = block.ParentElement!;
        Assert.NotSame(result, block);
        return block;
    }
    private static void AssertDefinitionsHaveValues(IElement block)
    {
        foreach (var term in block.QuerySelectorAll("dt"))
        {
            Assert.False(string.IsNullOrWhiteSpace(term.TextContent));
            Assert.Equal("DD", term.NextElementSibling?.TagName);
            Assert.False(string.IsNullOrWhiteSpace(term.NextElementSibling!.TextContent), $"Empty metadata: {Text(term)}");
        }
    }
    private static void AssertVisibleText(IElement root, string pattern)
    {
        var candidates = root.QuerySelectorAll("*").Where(e => Regex.IsMatch(Text(e), pattern, RegexOptions.IgnoreCase));
        Assert.Contains(candidates, e => !e.Children.Any(c => Regex.IsMatch(Text(c), pattern, RegexOptions.IgnoreCase)) && Exposed(e, root));
    }
    private static bool Exposed(IElement element, IElement root)
    {
        for (var current = element; current is not null; current = current.ParentElement)
        {
            if (current.HasAttribute("hidden") || current.GetAttribute("aria-hidden") == "true") return false;
            if (current.TagName == "DETAILS" && !current.HasAttribute("open") && !current.Children.Any(c => c.TagName == "SUMMARY" && (c == element || c.Contains(element)))) return false;
            if (current == root) return true;
        }
        return false;
    }
    private static void AssertCoverage(IElement result, string group, int actual, int planned, int assumed)
    {
        // No CSS class or container shape is prescribed. Look for the smallest labelled
        // group that exposes all three classifications and their independent counts.
        var candidates = result.QuerySelectorAll("section,div,dl,ul,table").Where(e =>
            (Text(e) + " " + e.GetAttribute("aria-label")).Contains(group, StringComparison.OrdinalIgnoreCase) &&
            new[] { "Thực tế", "Dự kiến", "Giả định" }.All(label => Text(e).Contains(label, StringComparison.OrdinalIgnoreCase))).ToArray();
        var block = candidates.OrderBy(e => Text(e).Length).FirstOrDefault();
        Assert.NotNull(block);
        foreach (var (label, count) in new[] { ("Thực tế", actual), ("Dự kiến", planned), ("Giả định", assumed) })
            Assert.Matches($@"(?i)({label}\s*:?\s*{count}\b(?:\s*/\s*12)?|\b{count}(?:\s*/\s*12)?\s*(tháng\s*)?{label})", Text(block));
    }
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 1, 2, 3, 4, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }
    private sealed record Page(Uri Address, IDocument Dom);
    private sealed class Browser : IDisposable
    {
        private readonly HttpClient client;
        public Browser(Uri address) => client = new(new HttpClientHandler { UseCookies = true }) { BaseAddress = address };
        public async Task<Page> Get(string address)
        {
            using var response = await client.GetAsync(address);
            response.EnsureSuccessStatusCode();
            return new(response.RequestMessage!.RequestUri!, new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync()));
        }
        public async Task<Page> Submit(Page page, string label, Dictionary<string, string>? changes = null)
        {
            var button = page.Dom.QuerySelectorAll("button").First(b => Text(b).Contains(label, StringComparison.OrdinalIgnoreCase));
            var form = button.Closest("form") ?? page.Dom.GetElementById(button.GetAttribute("form")!);
            Assert.NotNull(form);
            var values = new List<KeyValuePair<string, string>>();
            foreach (var control in form.QuerySelectorAll("input[name],select[name],textarea[name]"))
            {
                if (control.HasAttribute("disabled")) continue;
                var type = control.GetAttribute("type") ?? "";
                if (type is "submit" or "button" || (type is "checkbox" or "radio") && !control.HasAttribute("checked")) continue;
                var value = control.TagName switch
                {
                    "TEXTAREA" => control.TextContent,
                    "SELECT" => (control.QuerySelector("option[selected]") ?? control.QuerySelector("option"))?.GetAttribute("value") ?? "",
                    _ => control.GetAttribute("value") ?? ""
                };
                values.Add(new(control.GetAttribute("name")!, value)); // Preserve repeated __Invariant controls.
            }
            foreach (var (key, value) in changes ?? [])
            {
                values.RemoveAll(pair => pair.Key == key);
                values.Add(new(key, value));
            }
            if (button.GetAttribute("name") is { Length: > 0 } name) values.Add(new(name, button.GetAttribute("value") ?? ""));
            Assert.Contains(values, pair => pair.Key == "__RequestVerificationToken");
            var action = button.GetAttribute("formaction") ?? form.GetAttribute("action") ?? page.Address.PathAndQuery;
            var target = new Uri(page.Address, action);
            Assert.Equal(client.BaseAddress!.Authority, target.Authority);
            using var response = await client.PostAsync(target, new FormUrlEncodedContent(values));
            response.EnsureSuccessStatusCode();
            return new(response.RequestMessage!.RequestUri!, new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync()));
        }
        public void Dispose() => client.Dispose();
    }
}
