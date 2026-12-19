// Loại đầu vào: lương theo giai đoạn và ngoại lệ, tiền vi-VN và số thập phân no-JS, tháng ẩn và sửa một tháng, dữ liệu thiếu và zero, thưởng đã gồm và cộng thêm gross, người phụ thuộc theo giai đoạn, trạng thái Actual Planned Assumed và metadata Unicode, thêm bỏ giai đoạn, chọn hủy xóa và xóa tháng, dữ liệu lỗi, mười hai tháng công cụ theo năm, hồ sơ độc lập và thay đổi chưa lưu
using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Xunit;

namespace TaxManager.Web.Tests.Forecasting;

/// <summary>
/// Independent preservation probes through advertised HTTP forms, without DB access.
/// Expected behavior comes from the supplied request/constraints; existing markup supplies
/// only the form protocol. These probes neither approve shell C nor assert CSS recipes.
/// The later constraint takes precedence: inputs -> Preview/Save -> table -> annual section.
/// HTTP cannot prove phone scroll usability, grid geometry/editor proximity, focus/scroll,
/// live loading/success/error feedback, real Enter, JS apply/undo, or reduced motion.
/// Note consolidation's before/after inventory also needs a review artifact, not an invented API.
/// No Perf probe: fixed twelve-month UI; the constraints explicitly drop a separate benchmark.
/// </summary>
public sealed class EditorMonthsInputBlackBoxTests
{
    [Theory]
    [InlineData("tiền vi-VN", "vi-VN", "32.750.000,25", "2.345.678,50", "856.789,25", "12.345.678,50")]
    [InlineData("tiền no-JS dấu chấm", "", "32750000.25", "2345678.50", "856789.25", "12345678.50")]
    [InlineData("tiền no-JS dấu phẩy", "", "32750000,25", "2345678,50", "856789,25", "12345678,50")]
    public async Task Loai_luong_thuong_phu_thuoc_trang_thai_Actual_Planned_Assumed_metadata_Unicode_roundtrip_all_inputs(
        string inputType, string format, string gross, string insurance, string withheld, string bonus)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new FormBrowser(host.Address);
        var page = await browser.Get();
        page = await browser.Submit(page, "AddPeriod");
        page = await browser.Submit(page, "AddBonus");
        page = await browser.Submit(page, "AddDependentPeriod");
        var values = Fixture();
        values["AmountFormat"] = format;
        values["ProfileName"] = "Gia đình Ánh Dương — riêng năm 2026";
        values["Gross"] = gross;
        values["ToMonth"] = "6";
        values["Periods[0].FromMonth"] = "7";
        values["Periods[0].ToMonth"] = "12";
        values["Periods[0].Gross"] = gross;
        values["Periods[0].Status"] = "Assumed";
        values["Periods[0].Source"] = "Phụ lục hợp đồng giả — bộ phận R&D";
        values["Periods[0].Note"] = "Chờ ký phụ lục\nDự kiến tăng ca, chưa xác nhận.";
        values["Bonuses[0].Month"] = "6";
        values["Bonuses[0].Amount"] = bonus;
        values["Bonuses[0].IncludedInGross"] = "true";
        values["Bonuses[0].Status"] = "Actual";
        values["Bonuses[0].Source"] = "Phiếu lương giả tháng 6";
        values["Bonuses[0].Note"] = "Đã gồm gross; không cộng hai lần.";
        values["Bonuses[1].Month"] = "12";
        values["Bonuses[1].Amount"] = bonus;
        values["Bonuses[1].IncludedInGross"] = "false";
        values["Bonuses[1].Status"] = "Planned";
        values["Bonuses[1].Source"] = "Thông báo thưởng giả cuối năm";
        values["Bonuses[1].Note"] = "Khoản cộng thêm\nChưa chi trả.";
        values["DependentPeriods[0].FromMonth"] = "1";
        values["DependentPeriods[0].ToMonth"] = "6";
        values["DependentPeriods[0].Count"] = "1";
        values["DependentPeriods[0].Status"] = "Actual";
        values["DependentPeriods[0].Source"] = "Hồ sơ đăng ký giả";
        values["DependentPeriods[1].FromMonth"] = "7";
        values["DependentPeriods[1].ToMonth"] = "12";
        values["DependentPeriods[1].Count"] = "2";
        values["DependentPeriods[1].Status"] = "Assumed";
        values["DependentPeriods[1].Note"] = "Chờ kiểm tra đăng ký\nKhông tự xác nhận đủ điều kiện.";
        for (var i = 0; i < 12; i++) values[$"Exceptions[{i}].Dependents"] = "";
        values["Exceptions[8].Dependents"] = "0";
        values["Exceptions[2].Gross"] = "0";
        values["Exceptions[2].Status"] = "Actual";
        values["Exceptions[11].Insurance"] = insurance;
        values["Exceptions[11].Withheld"] = withheld;
        values["Exceptions[11].InsuranceStatus"] = "Assumed";
        values["Exceptions[11].InsuranceSource"] = "Chứng từ giả — Công ty Ánh Dương & cộng sự";
        values["Exceptions[11].InsuranceNote"] = "Chờ đối chiếu <b>không phải markup</b> & xác nhận.";
        page = await browser.Submit(page, "Save", values);
        var id = FieldValue(page, "ProfileId");
        Assert.NotEmpty(id);
        var reopened = await browser.Get("/Forecast?id=" + Uri.EscapeDataString(id));
        foreach (var pair in values.Where(p => p.Key != "AmountFormat"))
        {
            if (IsMoneyField(pair.Key) && pair.Value != "")
                Assert.Equal(ParseMoney(pair.Value, format), ParseMoney(FieldValue(reopened, pair.Key), ""));
            else
                Assert.Equal(pair.Value, FieldValue(reopened, pair.Key).Replace("\r\n", "\n"));
        }
        page = await browser.Submit(reopened, "Preview");
        AssertTwelveMonths(page);
        AssertMoney(Cell(page, 3, "Lương gross"), 0m);
        AssertDependentCount(page, 9, 0);
        AssertDependentCount(page, 6, 1);
        AssertDependentCount(page, 7, 2);
        AssertMoney(Cell(page, 12, "Bảo hiểm"), 2_345_678.50m);
        AssertMoney(Cell(page, 12, "Khấu trừ"), 856_789.25m);
        AssertPreviewOrder(page);
    }

    [Theory]
    [InlineData("tháng đầu năm", 1)]
    [InlineData("tháng giữa năm", 7)]
    [InlineData("tháng cuối năm", 12)]
    public async Task Loai_thang_an_sua_mot_thang_and_default_submit_keep_other_months(string inputType, int month)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new FormBrowser(host.Address);
        var values = Fixture();
        for (var i = 0; i < 12; i++)
        {
            values[$"Exceptions[{i}].Gross"] = (31_000_000 + i * 125_000).ToString(CultureInfo.InvariantCulture);
            values[$"Exceptions[{i}].Insurance"] = (2_500_000 + i).ToString(CultureInfo.InvariantCulture);
            values[$"Exceptions[{i}].Source"] = $"Phiếu lương giả tháng {i + 1}";
        }
        var page = await browser.Submit(await browser.Get(), "Preview", values);
        page = await browser.Submit(page, "SelectMonth", new() { ["targetMonth"] = month.ToString(CultureInfo.InvariantCulture) }, month.ToString(CultureInfo.InvariantCulture));
        var edited = $"Exceptions[{month - 1}].Gross";
        Assert.NotEqual("hidden", Field(page, edited).GetAttribute("type"));
        // Existing first associated submitter models no-JS default submission; real Enter needs a browser.
        page = await browser.Submit(page, null, new() { [edited] = "0" });
        AssertTwelveMonths(page);
        for (var i = 0; i < 12; i++)
        {
            AssertMoney(Cell(page, i + 1, "Lương gross"), i + 1 == month ? 0m : 31_000_000m + i * 125_000m);
            AssertMoney(Cell(page, i + 1, "Bảo hiểm"), 2_500_000m + i);
            Assert.Equal(values[$"Exceptions[{i}].Source"], FieldValue(page, $"Exceptions[{i}].Source"));
        }
        AssertPreviewOrder(page);
    }

    [Theory]
    [InlineData("chưa nhập bảo hiểm", "", true)]
    [InlineData("bảo hiểm zero tường minh", "0", false)]
    public async Task Loai_du_lieu_thieu_va_zero_remain_distinct_after_save(string inputType, string amount, bool missing)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new FormBrowser(host.Address);
        var values = Fixture();
        values["Exceptions[11].Insurance"] = amount;
        var saved = await browser.Submit(await browser.Get(), "Save", values);
        var page = await browser.Get("/Forecast?id=" + Uri.EscapeDataString(FieldValue(saved, "ProfileId")));
        Assert.Equal(amount, FieldValue(page, "Exceptions[11].Insurance"));
        page = await browser.Submit(page, "Preview");
        if (missing) Assert.Contains("Chưa nhập", Text(Cell(page, 12, "Bảo hiểm")));
        else AssertMoney(Cell(page, 12, "Bảo hiểm"), 0m);
    }

    [Fact]
    public async Task Loai_ho_so_doc_lap_va_thay_doi_chua_luu_preview_does_not_overwrite_either_profile()
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = new FormBrowser(host.Address);
        var firstInput = Fixture();
        firstInput["ProfileName"] = "Chị Mai — hồ sơ riêng";
        firstInput["Gross"] = "34750000.25";
        firstInput["Exceptions[11].InsuranceSource"] = "Chứng từ giả riêng của Mai";
        var first = await browser.Submit(await browser.Get(), "Save", firstInput);
        var firstId = FieldValue(first, "ProfileId");
        Assert.NotEmpty(firstId);
        var secondInput = Fixture();
        secondInput["ProfileName"] = "Anh Dũng — hồ sơ riêng";
        secondInput["Gross"] = "28625000.50";
        secondInput["Exceptions[11].InsuranceSource"] = "Chứng từ giả riêng của Dũng";
        var second = await browser.Submit(await browser.Get(), "Save", secondInput);
        var secondId = FieldValue(second, "ProfileId");
        Assert.NotEmpty(secondId);
        Assert.NotEqual(firstId, secondId);
        var preview = await browser.Submit(first, null, new() { ["Gross"] = "99999999.75" });
        AssertMoney(Cell(preview, 1, "Lương gross"), 99_999_999.75m);
        foreach (var item in new[] { (Id: firstId, Input: firstInput), (Id: secondId, Input: secondInput) })
        {
            var reopened = await browser.Get("/Forecast?id=" + Uri.EscapeDataString(item.Id));
            Assert.Equal(item.Input["ProfileName"], FieldValue(reopened, "ProfileName"));
            AssertMoneyValue(reopened, "Gross", ParseMoney(item.Input["Gross"], ""));
            Assert.Equal(item.Input["Exceptions[11].InsuranceSource"], FieldValue(reopened, "Exceptions[11].InsuranceSource"));
        }
    }

    [Fact]
    public async Task Loai_chon_huy_xoa_va_xoa_thang_only_clears_the_confirmed_month()
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = new FormBrowser(host.Address);
        var values = Fixture();
        values["Exceptions[0].Gross"] = "34567890.25";
        values["Exceptions[11].Gross"] = "45678901.50";
        values["Exceptions[11].Source"] = "Phiếu lương giả cuối năm";
        values["targetMonth"] = "12";
        var page = await browser.Submit(await browser.Get(), "SelectMonth", values, "12");
        page = await browser.Submit(page, "ConfirmClearMonth");
        Assert.NotEmpty(FormBrowser.Buttons(page, "ClearMonth"));
        page = await browser.Submit(page, "SelectMonth", submitterText: "Hủy xóa");
        Assert.Empty(FormBrowser.Buttons(page, "ClearMonth"));
        AssertMoneyValue(page, "Exceptions[11].Gross", 45_678_901.50m);
        page = await browser.Submit(page, "ConfirmClearMonth");
        page = await browser.Submit(page, "ClearMonth");
        foreach (var key in new[] { "Gross", "Insurance", "Dependents", "Withheld", "Source" })
            Assert.Equal("", FieldValue(page, $"Exceptions[11].{key}"));
        AssertMoneyValue(page, "Exceptions[0].Gross", 34_567_890.25m);
        page = await browser.Submit(page, "Save");
        page = await browser.Get("/Forecast?id=" + Uri.EscapeDataString(FieldValue(page, "ProfileId")));
        Assert.Equal("", FieldValue(page, "Exceptions[11].Source"));
        AssertMoneyValue(page, "Exceptions[0].Gross", 34_567_890.25m);
        page = await browser.Submit(page, "Preview");
        AssertMoney(Cell(page, 12, "Lương gross"), 30_000_000m); // Clearing an exception restores the base salary.
        Assert.Contains("Chưa nhập", Text(Cell(page, 12, "Bảo hiểm")));
    }

    [Fact]
    public async Task Loai_them_bo_giai_doan_preserves_remaining_period_bonus_and_dependents()
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = new FormBrowser(host.Address);
        var page = await browser.Submit(await browser.Get(), "AddPeriod", Fixture());
        page = await browser.Submit(page, "AddPeriod", new()
        {
            ["ToMonth"] = "4", ["Periods[0].FromMonth"] = "5", ["Periods[0].ToMonth"] = "8",
            ["Periods[0].Gross"] = "34000000", ["Periods[0].Source"] = "Phụ lục giả tháng 5"
        });
        page = await browser.Submit(page, "Preview", new()
        {
            ["Periods[1].FromMonth"] = "9", ["Periods[1].ToMonth"] = "12", ["Periods[1].Gross"] = "38000000",
            ["Periods[1].Source"] = "Phụ lục giả tháng 9", ["Bonuses[0].Amount"] = "5000000",
            ["Bonuses[0].Month"] = "12", ["DependentPeriods[0].Count"] = "1"
        });
        page = await browser.Submit(page, "RemovePeriod", submitterValue: "0");
        Assert.Equal("Phụ lục giả tháng 9", FieldValue(page, "Periods[0].Source"));
        AssertMoneyValue(page, "Bonuses[0].Amount", 5_000_000m);
        Assert.Equal("1", FieldValue(page, "DependentPeriods[0].Count"));
        page = await browser.Submit(page, null);
        AssertTwelveMonths(page);
        AssertMoney(Cell(page, 9, "Lương gross"), 38_000_000m);
        AssertMoney(Cell(page, 4, "Lương gross"), 30_000_000m);
        Assert.Contains("Chưa nhập", Text(Cell(page, 5, "Lương gross")));
    }

    [Theory]
    [InlineData("tiền sai nhóm", "Gross", "1.23.456", "")]
    [InlineData("tiền sai ở tháng ẩn", "Exceptions[11].Insurance", "1,234,567", "")]
    [InlineData("gross ngoại lệ âm", "Exceptions[6].Gross", "-1", "")]
    [InlineData("thưởng âm", "Bonuses[0].Amount", "-5000000", "")]
    [InlineData("số người phụ thuộc âm", "DependentPeriods[0].Count", "-1", "")]
    [InlineData("giai đoạn thiếu gross", "Periods[0].Gross", "", "AddPeriod")]
    [InlineData("giai đoạn chồng tháng", "Periods[0].FromMonth", "7", "AddPeriod")]
    [InlineData("giai đoạn đảo khoảng tháng", "Periods[0].ToMonth", "6", "AddPeriod")]
    [InlineData("giả định thiếu lý do", "Note", "", "Assumed")]
    public async Task Loai_du_lieu_loi_keeps_attempted_input_other_data_and_saved_version(
        string inputType, string field, string attempted, string setup)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new FormBrowser(host.Address);
        var values = Fixture();
        values["Source"] = "Nguồn lương giả — giữ khi lỗi";
        values["Exceptions[0].Withheld"] = "765432";
        var saved = await browser.Submit(await browser.Get(), "Save", values);
        var url = "/Forecast?id=" + Uri.EscapeDataString(FieldValue(saved, "ProfileId"));
        var page = setup == "AddPeriod" ? await browser.Submit(saved, "AddPeriod") : saved;
        var changes = new Dictionary<string, string> { ["AmountFormat"] = "vi-VN", [field] = attempted };
        if (setup == "Assumed") changes["Status"] = "Assumed";
        if (setup == "AddPeriod")
        {
            changes["Periods[0].FromMonth"] = "7";
            changes["Periods[0].ToMonth"] = "12";
            changes["Periods[0].Gross"] = "40000000";
            changes[field] = attempted;
        }
        page = await browser.Submit(page, "Save", changes);
        Assert.Equal(attempted, FieldValue(page, field));
        var control = Field(page, field);
        Assert.Equal("true", control.GetAttribute("aria-invalid"));
        var descriptions = (control.GetAttribute("aria-describedby") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(page.GetElementById).Where(e => e is not null).Select(e => Text(e!));
        Assert.Contains(descriptions, text => text.Length != 0);
        Assert.Equal(values["Source"], FieldValue(page, "Source"));
        AssertMoneyValue(page, "Exceptions[0].Withheld", 765_432m);
        var reopened = await browser.Get(url);
        Assert.Equal(FieldValue(saved, "Revision"), FieldValue(reopened, "Revision"));
        AssertMoneyValue(reopened, "Gross", 30_000_000m);
        AssertMoneyValue(reopened, "Exceptions[0].Withheld", 765_432m);
    }

    [Theory]
    [InlineData("công cụ 2025", "2025")]
    [InlineData("công cụ 2026", "2026")]
    public async Task Loai_muoi_hai_thang_cong_cu_noJS_keeps_order_and_individual_values(string inputType, string year)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var client = new HttpClient(new HttpClientHandler { UseCookies = true }) { BaseAddress = host.Address };
        var page = new HtmlParser().ParseDocument(await client.GetStringAsync("/"));
        var values = new List<KeyValuePair<string, string>>
        {
            new("__RequestVerificationToken", FieldValue(page, "__RequestVerificationToken")), new("year", year)
        };
        for (var i = 0; i < 12; i++)
        {
            values.Add(new("gross", (30_000_000 + i * 100_000).ToString(CultureInfo.InvariantCulture)));
            values.Add(new("insurance", "0"));
            values.Add(new("withheld", (i * 1_000).ToString(CultureInfo.InvariantCulture)));
        }
        using var response = await client.PostAsync("/", new FormUrlEncodedContent(values));
        response.EnsureSuccessStatusCode();
        page = new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync());
        Assert.Contains("Kết quả 12 tháng", Text(page.Body!));
        foreach (var name in new[] { "gross", "insurance", "withheld" })
            Assert.Equal(values.Where(p => p.Key == name).Select(p => p.Value),
                page.QuerySelectorAll($"input[name='{name}']").Select(Value));
    }

    private static Dictionary<string, string> Fixture()
    {
        var values = new Dictionary<string, string>
        {
            ["Gross"] = "30000000", ["FromMonth"] = "1", ["ToMonth"] = "12", ["Status"] = "Actual"
        };
        for (var i = 0; i < 12; i++)
        {
            values[$"Exceptions[{i}].Month"] = (i + 1).ToString(CultureInfo.InvariantCulture);
            foreach (var key in new[] { "Insurance", "Withheld" }) values[$"Exceptions[{i}].{key}"] = "0";
            values[$"Exceptions[{i}].Dependents"] = "";
        }
        return values;
    }

    private static IElement Field(IDocument page, string name) => Assert.Single(
        page.QuerySelectorAll("input,select,textarea"), e => e.GetAttribute("name") == name);
    private static string FieldValue(IDocument page, string name) => Value(Field(page, name));
    private static string Value(IElement control) => control.TagName switch
    {
        "TEXTAREA" => control.TextContent,
        "SELECT" => (control.QuerySelector("option[selected]") ?? control.QuerySelector("option"))?.GetAttribute("value") ?? "",
        _ => control.GetAttribute("value") ?? ""
    };
    private static string Text(IElement element) => Regex.Replace(element.TextContent, @"\s+", " ").Trim();
    private static bool IsMoneyField(string key) => new[] { "Gross", "Insurance", "Withheld", "Amount" }
        .Any(suffix => key == suffix || key.EndsWith("." + suffix, StringComparison.Ordinal));
    private static decimal ParseMoney(string value, string format) => decimal.Parse(
        (format == "vi-VN" ? value.Replace(".", "") : value).Replace(',', '.'), CultureInfo.InvariantCulture);
    private static void AssertMoneyValue(IDocument page, string name, decimal expected) => Assert.Equal(expected, ParseMoney(FieldValue(page, name), ""));
    private static IElement Table(IDocument page) => Assert.Single(page.QuerySelectorAll("table"),
        t => t.QuerySelectorAll("thead th").Any(e => Text(e) == "Tháng") && t.QuerySelectorAll("thead th").Any(e => Text(e) == "Khấu trừ"));
    private static IElement Cell(IDocument page, int month, string label)
    {
        var table = Table(page);
        var headers = table.QuerySelectorAll("thead th").ToArray();
        var header = Assert.Single(headers, h => Text(h) == label);
        var row = Assert.Single(table.QuerySelectorAll("tbody tr"), r => Text(r.QuerySelector("th")!) == $"Tháng {month}");
        return row.QuerySelectorAll("th,td")[Array.IndexOf(headers, header)];
    }
    private static void AssertMoney(IElement element, decimal expected)
    {
        var amount = Regex.Match(Text(element), @"\d[\d.]*(?:,\d+)?(?=\s*(?:đ|₫|VND))");
        Assert.True(amount.Success, "Missing displayed VND amount: " + Text(element));
        Assert.Equal(expected, ParseMoney(amount.Value, "vi-VN"));
    }
    private static void AssertDependentCount(IDocument page, int month, int expected)
    {
        var count = Regex.Match(Text(Cell(page, month, "Người phụ thuộc")), @"^\d+");
        Assert.True(count.Success, "Missing displayed dependent count.");
        Assert.Equal(expected, int.Parse(count.Value, CultureInfo.InvariantCulture));
    }
    private static void AssertTwelveMonths(IDocument page) => Assert.Equal(
        Enumerable.Range(1, 12).Select(m => $"Tháng {m}"), Table(page).QuerySelectorAll("tbody tr th").Select(Text));
    private static void AssertPreviewOrder(IDocument page)
    {
        var elements = page.QuerySelectorAll("*").ToArray();
        var table = Table(page);
        var position = Array.IndexOf(elements, table);
        foreach (var control in page.QuerySelectorAll("input,select,textarea").Where(e =>
            e.GetAttribute("name") is "Gross" or "FromMonth" or "ToMonth" ||
            new[] { "Periods[", "Bonuses[", "DependentPeriods[", "Exceptions[" }.Any(prefix => (e.GetAttribute("name") ?? "").StartsWith(prefix, StringComparison.Ordinal))))
            Assert.True(Array.IndexOf(elements, control) < position, "All forecast inputs must precede the monthly preview (latest supplied constraint).");
        Assert.True(Array.IndexOf(elements, FormBrowser.Buttons(page, "Save").First()) < position);
        Assert.True(Array.IndexOf(elements, page.GetElementById("tong-quan")) > position);
        for (var parent = table.ParentElement; parent is not null; parent = parent.ParentElement)
            Assert.False(parent.HasAttribute("hidden"), "The preview must not be in a hidden panel.");
    }

    private sealed class FormBrowser : IDisposable
    {
        private readonly HttpClient client;
        public FormBrowser(Uri address) => client = new HttpClient(new HttpClientHandler { UseCookies = true }) { BaseAddress = address };
        public async Task<IDocument> Get(string url = "/Forecast") => new HtmlParser().ParseDocument(await client.GetStringAsync(url));
        private static string Action(IElement form, IElement button) => button.GetAttribute("formaction") ?? form.GetAttribute("action") ?? "";
        private static bool Associated(IElement control, IElement form)
        {
            if (control.HasAttribute("form")) return control.GetAttribute("form") == form.Id;
            for (var parent = control.ParentElement; parent is not null; parent = parent.ParentElement)
                if (parent == form) return true;
            return false;
        }
        public static IEnumerable<IElement> Buttons(IDocument page, string? handler)
        {
            var form = page.GetElementById("forecast-form")!;
            Assert.NotNull(form);
            var buttons = page.QuerySelectorAll("button[type=submit],input[type=submit]")
                .Where(b => Associated(b, form) && !b.HasAttribute("disabled"));
            return handler is null ? buttons : buttons.Where(b => new Uri(new Uri("http://localhost"), Action(form, b))
                .Query.TrimStart('?').Split('&').Contains("handler=" + handler));
        }
        public async Task<IDocument> Submit(IDocument page, string? handler,
            Dictionary<string, string>? changes = null, string? submitterValue = null, string? submitterText = null)
        {
            var form = page.GetElementById("forecast-form")!;
            Assert.NotNull(form);
            var submitter = Buttons(page, handler).First(b => (submitterValue is null || Value(b) == submitterValue)
                && (submitterText is null || Text(b) == submitterText));
            var action = Action(form, submitter);
            if (handler is null) Assert.Contains("handler=Preview", new Uri(client.BaseAddress!, action).Query);
            // A list preserves repeated Razor __Invariant values and any other repeated form keys.
            var values = page.QuerySelectorAll("input,select,textarea").Where(e => Associated(e, form))
                .Where(e => e.HasAttribute("name") && !e.HasAttribute("disabled"))
                .Where(e => e.GetAttribute("type") is not ("submit" or "button" or "reset"))
                .Where(e => e.GetAttribute("type") is not ("checkbox" or "radio") || e.HasAttribute("checked"))
                .Select(e => new KeyValuePair<string, string>(e.GetAttribute("name")!, Value(e))).ToList();
            if (submitter.GetAttribute("name") is { Length: > 0 } name) values.Add(new(name, Value(submitter)));
            if (changes is not null)
                foreach (var pair in changes) { values.RemoveAll(p => p.Key == pair.Key); values.Add(pair); }
            using var response = await client.PostAsync(action, new FormUrlEncodedContent(values));
            response.EnsureSuccessStatusCode();
            return new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync());
        }
        public void Dispose() => client.Dispose();
    }
}
