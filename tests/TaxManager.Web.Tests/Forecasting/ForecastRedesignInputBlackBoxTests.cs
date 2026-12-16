// Loại đầu vào: lương theo giai đoạn và ngoại lệ zero, dữ liệu nghĩa vụ thiếu, bảo hiểm nhập tay, người phụ thuộc từng tháng và theo giai đoạn, khấu trừ thiếu và zero và đủ, trạng thái Actual Planned Assumed, thưởng đã gồm và cộng thêm gross, tiền vi-VN ở tháng ẩn và tiền thập phân no-JS, tiền sai định dạng, nguồn và ghi chú Unicode nhiều dòng
using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Xunit;

namespace TaxManager.Web.Tests.Forecasting;

/// <summary>
/// Independent probes for the supplied Forecast redesign request. All inputs and observations
/// use the existing synthetic host and advertised HTTP forms, including antiforgery tokens.
/// No task-directory input, product edits, CSS recipe assertions, or fabricated result API.
/// These are preservation checks, not an approval of the proposed theme. Layout, forest green,
/// density, focus, real Enter, JS formatting, 1440/390/320 screenshots, and the actual floor.sh
/// summary require the implementer's browser/source-scan evidence and are not claimed here.
/// No Perf case: this change presents a fixed twelve-month form, not a bulk/per-record pipeline.
/// </summary>
public sealed class ForecastRedesignInputBlackBoxTests
{
    [Fact]
    public async Task Loai_luong_theo_giai_doan_va_ngoai_le_zero_keeps_all_twelve_months_and_edit_path()
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = new Browser(host.Address);
        var page = await browser.Get();
        page = await browser.Submit(page, "AddPeriod");
        var input = Inputs();
        input["ToMonth"] = "6";
        input["Periods[0].FromMonth"] = "7";
        input["Periods[0].ToMonth"] = "12";
        input["Periods[0].Gross"] = "40000000";
        input["Periods[0].Status"] = "Planned";
        input["Periods[0].Source"] = "Phụ lục tăng lương — dữ liệu giả";
        input["Exceptions[2].Gross"] = "0";
        input["Exceptions[2].Status"] = "Actual";
        page = await browser.Submit(page, "Preview", input);
        // Exact fixture cardinality; request explicitly asks for the twelve-month preview.
        Assert.Equal(Enumerable.Range(1, 12).Select(m => $"Tháng {m}"),
            MonthlyTable(page).QuerySelectorAll("tbody tr th").Select(e => Text(e)));
        for (var month = 1; month <= 12; month++)
            AssertMoney(Cell(page, month, "Lương|gross"), month == 3 ? 0m : month <= 6 ? 30_000_000m : 40_000_000m);
        page = await browser.Submit(page, "SelectMonth", new() { ["targetMonth"] = "7" });
        Assert.Equal("7", FieldValue(page, "EditingMonth"));
        Assert.Equal("0", FieldValue(page, "Exceptions[2].Gross"));
        // Emulate the form's default submitter without JS; a browser must also check real Enter.
        page = await browser.Submit(page, null);
        AssertMoney(Cell(page, 7, "Lương|gross"), 40_000_000m);
        AssertMoney(Cell(page, 3, "Lương|gross"), 0m);
        Assert.Contains("Phụ lục tăng lương", Text(page.Body!));
    }

    [Theory]
    [InlineData("dữ liệu nghĩa vụ thiếu — lương", "Gross", "lương|gross")]
    [InlineData("dữ liệu nghĩa vụ thiếu — bảo hiểm nhập tay", "Insurance", "bảo hiểm")]
    [InlineData("dữ liệu nghĩa vụ thiếu — người phụ thuộc từng tháng", "Dependents", "người phụ thuộc")]
    public async Task Loai_du_lieu_nghia_vu_thieu_is_not_silently_zero(string inputType, string field, string label)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new Browser(host.Address);
        var input = Inputs();
        if (field == "Gross") input["Gross"] = ""; // A blank exception would inherit base salary.
        else input[$"Exceptions[4].{field}"] = "";
        var page = await browser.Submit(await browser.Get(), "Save", input);
        page = await browser.Submit(page, "Calculate");
        Assert.Null(page.QuerySelector("#annual-result"));
        Assert.Matches("(?i)chưa nhập|thiếu|chưa đủ", Text(Cell(page, 5, label)));
        // The existing public repair action must lead to the missing month without JavaScript.
        page = await browser.Submit(page, "SelectMonth", new() { ["targetMonth"] = "5" });
        Assert.Equal("", FieldValue(page, $"Exceptions[4].{field}"));
        Assert.Equal("5", FieldValue(page, "EditingMonth"));
    }

    [Theory]
    [InlineData("khấu trừ thiếu", "", 0, 0)]
    [InlineData("khấu trừ zero tường minh", "0", 0, 0)]
    [InlineData("khấu trừ thực tế và dự kiến đủ", "1000000", 6000000, 6000000)]
    public async Task Loai_khau_tru_keeps_actual_forecast_and_missing_separate(
        string inputType, string withheld, decimal actual, decimal forecast)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new Browser(host.Address);
        var input = Inputs();
        for (var i = 0; i < 12; i++)
        {
            input[$"Exceptions[{i}].Withheld"] = withheld;
            input[$"Exceptions[{i}].WithheldStatus"] = i < 6 ? "Actual" : "Planned";
        }
        var page = await browser.Submit(await browser.Get(), "Save", input);
        page = await browser.Submit(page, "Calculate");
        var annual = Annual(page);
        // Existing 2026 reference catalog: (360m - 186m) => 120m*5% + 54m*10%.
        // Exact regression result for this fixture, not a new legal assertion or tolerance.
        Assert.Contains("11.400.000", Text(annual));
        AssertMetric(annual, "(?:đã )?khấu trừ thực tế", actual);
        AssertMetric(annual, "khấu trừ dự kiến(?:/giả định)?(?: đã nhập)?", forecast);
        AssertMetric(annual, "tổng khấu trừ", actual + forecast);
        if (withheld == "")
        {
            Assert.Matches("(?i)(chưa đủ|thiếu).*khấu trừ|khấu trừ.*(chưa đủ|thiếu)", Text(annual));
            Assert.DoesNotMatch(@"(?i)nộp (thêm|thừa)\s*(ước tính)?\s*:\s*[+−-]?\d", Text(annual));
            Assert.Matches("(?i)chưa nhập|thiếu", Text(Cell(page, 12, "Khấu trừ")));
        }
        else
        {
            AssertMoney(Cell(page, 12, "Khấu trừ"), decimal.Parse(withheld, CultureInfo.InvariantCulture));
            Assert.Contains(withheld == "0" ? "Nộp thêm" : "Nộp thừa", Text(annual));
            Assert.Contains(withheld == "0" ? "11.400.000" : "600.000", Text(annual));
        }
        Assert.Contains("Unverified", Text(annual));
        Assert.Matches("(?i)một nơi trả|một nơi.*lương", Text(annual));
        Assert.Contains("bảo hiểm nhập tay", Text(annual));
        Assert.Matches("(?i)chưa hỗ trợ", Text(annual));
        Assert.Contains(annual.QuerySelectorAll("a[href]"), a => Uri.TryCreate(a.GetAttribute("href"), UriKind.Absolute, out var uri)
            && uri.Scheme == "https");
    }

    [Theory]
    [InlineData("trạng thái Actual", "Actual", "Thực tế")]
    [InlineData("trạng thái Planned", "Planned", "Dự kiến")]
    [InlineData("trạng thái Assumed", "Assumed", "Giả định")]
    public async Task Loai_trang_thai_va_nguon_Unicode_roundtrip_without_becoming_verified(
        string inputType, string status, string label)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new Browser(host.Address);
        var input = Inputs();
        input["Status"] = status;
        input["Source"] = "Bảng lương giả — Công ty Ánh Dương & cộng sự";
        input["Note"] = "Giả định theo hợp đồng, chưa chốt.";
        input["Exceptions[11].InsuranceStatus"] = status;
        input["Exceptions[11].InsuranceSource"] = "Chứng từ bảo hiểm giả tháng 12";
        input["Exceptions[11].InsuranceNote"] = "Dòng một <b>giữ nguyên chữ</b>\nDòng hai: cần đối chiếu & xác nhận.";
        var saved = await browser.Submit(await browser.Get(), "Save", input);
        // Reopen from the route returned in the form; no DB/service or serialized-payload inspection.
        var page = await browser.Get("/Forecast?id=" + Uri.EscapeDataString(FieldValue(saved, "ProfileId")));
        foreach (var key in new[] { "Source", "Note", "Status", "Exceptions[11].InsuranceSource", "Exceptions[11].InsuranceNote", "Exceptions[11].InsuranceStatus" })
            Assert.Equal(input[key], FieldValue(page, key).Replace("\r\n", "\n"));
        page = await browser.Submit(page, "Preview");
        Assert.Contains(label, Text(Cell(page, 12, "Lương|gross")));
        Assert.Contains(label, Text(Cell(page, 12, "Bảo hiểm")));
        Assert.Contains(input["Source"], Text(page.Body!));
        page = await browser.Submit(page, "Calculate");
        Assert.Contains("Unverified", Text(Annual(page)));
    }

    [Theory]
    [InlineData("thưởng thực tế cộng thêm gross", false, "Actual", 380000000, 20000000, 0)]
    [InlineData("thưởng dự kiến đã gồm gross", true, "Planned", 360000000, 0, 20000000)]
    public async Task Loai_thuong_does_not_double_count(string inputType, bool included, string status,
        decimal gross, decimal added, decimal alreadyIncluded)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new Browser(host.Address);
        var input = Inputs();
        input["Bonuses[0].Amount"] = "20000000";
        input["Bonuses[0].Month"] = "12";
        input["Bonuses[0].IncludedInGross"] = included ? "true" : "false";
        input["Bonuses[0].Status"] = status;
        input["Bonuses[0].Source"] = "Thông báo thưởng giả cuối năm";
        var page = await browser.Submit(await browser.Get(), "Save", input);
        page = await browser.Submit(page, "Calculate");
        var annual = Annual(page);
        AssertMetric(annual, "tổng thu nhập chịu thuế", gross);
        AssertMetric(annual, "thưởng cộng thêm", added);
        AssertMetric(annual, "thưởng đã gồm", alreadyIncluded);
    }

    [Fact]
    public async Task Loai_nguoi_phu_thuoc_theo_giai_doan_keeps_monthly_override()
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = new Browser(host.Address);
        var input = Inputs();
        input["DependentPeriods[0].FromMonth"] = "7";
        input["DependentPeriods[0].ToMonth"] = "12";
        input["DependentPeriods[0].Count"] = "1";
        input["DependentPeriods[0].Status"] = "Planned";
        for (var i = 6; i < 12; i++) input[$"Exceptions[{i}].Dependents"] = "";
        input["Exceptions[8].Dependents"] = "2";
        var page = await browser.Submit(await browser.Get(), "Save", input);
        Assert.Contains("0", Text(Cell(page, 6, "Người phụ thuộc")));
        Assert.Contains("1", Text(Cell(page, 7, "Người phụ thuộc")));
        Assert.Contains("2", Text(Cell(page, 9, "Người phụ thuộc")));
        page = await browser.Submit(page, "Calculate");
        AssertMetric(Annual(page), "giảm trừ người phụ thuộc", 7m * 6_200_000m);
    }

    [Theory]
    [InlineData("tiền vi-VN ở tháng ẩn", "vi-VN", "30.000.000,50", "1.234,50", "950.000,25")]
    [InlineData("tiền thập phân no-JS dấu phẩy", "", "30000000,50", "1234,50", "950000,25")]
    [InlineData("tiền thập phân no-JS dấu chấm", "", "30000000.50", "1234.50", "950000.25")]
    public async Task Loai_dinh_dang_tien_keeps_hidden_month_values(string inputType, string format,
        string gross, string insurance, string withheld)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new Browser(host.Address);
        var input = Inputs();
        input["AmountFormat"] = format;
        input["Gross"] = gross;
        input["Exceptions[11].Insurance"] = insurance;
        input["Exceptions[11].Withheld"] = withheld;
        var initial = await browser.Get();
        // Month 12 is outside the selected editor (hidden inputs in the baseline UI).
        // Do not require a particular input type from the redesigned editor.
        var page = await browser.Submit(initial, "Save", input);
        AssertMoney(Cell(page, 12, "Lương|gross"), 30_000_000.50m);
        AssertMoney(Cell(page, 12, "Bảo hiểm"), 1_234.50m);
        AssertMoney(Cell(page, 12, "Khấu trừ"), 950_000.25m);
        page = await browser.Submit(page, "SelectMonth", new() { ["targetMonth"] = "12" });
        page = await browser.Submit(page, null);
        AssertMoney(Cell(page, 12, "Bảo hiểm"), 1_234.50m);
    }

    [Theory]
    [InlineData("tiền sai định dạng lương", "Gross", "1.23.456")]
    [InlineData("tiền sai định dạng bảo hiểm tháng ẩn", "Exceptions[11].Insurance", "1,234,567")]
    [InlineData("tiền sai định dạng khấu trừ tháng ẩn", "Exceptions[11].Withheld", "không biết")]
    public async Task Loai_tien_sai_dinh_dang_retains_attempted_value_and_accessible_error(
        string inputType, string field, string attempted)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var browser = new Browser(host.Address);
        var input = Inputs();
        input["AmountFormat"] = "vi-VN";
        input["Gross"] = "30.000.000";
        input[field] = attempted;
        var page = await browser.Submit(await browser.Get(), "Save", input);
        var control = Field(page, field);
        Assert.Equal(attempted, FieldValue(page, field));
        Assert.Equal("true", control.GetAttribute("aria-invalid"));
        var descriptions = (control.GetAttribute("aria-describedby") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(page.GetElementById).Where(e => e is not null).Select(e => Text(e!));
        Assert.Contains(descriptions, s => Regex.IsMatch(s, "(?i)định dạng|dấu chấm|dấu phẩy"));
        Assert.Equal("", FieldValue(page, "ProfileId"));
        Assert.Null(page.QuerySelector("#annual-result"));
    }

    private static Dictionary<string, string> Inputs()
    {
        var input = new Dictionary<string, string> { ["Gross"] = "30000000", ["FromMonth"] = "1", ["ToMonth"] = "12", ["Status"] = "Actual" };
        for (var i = 0; i < 12; i++)
        {
            input[$"Exceptions[{i}].Month"] = (i + 1).ToString(CultureInfo.InvariantCulture);
            foreach (var group in new[] { "Insurance", "Dependents", "Withheld" })
            {
                input[$"Exceptions[{i}].{group}"] = "0";
                input[$"Exceptions[{i}].{group}Status"] = "Actual";
            }
        }
        return input;
    }

    private static string Text(IElement element) => Regex.Replace(element.TextContent, @"\s+", " ").Trim();
    private static IElement Field(IDocument page, string name) => Assert.Single(page.QuerySelectorAll("input,select,textarea"), e => e.GetAttribute("name") == name);
    private static string FieldValue(IDocument page, string name) => Value(Field(page, name));
    private static string Value(IElement control) => control.TagName switch
    {
        "TEXTAREA" => control.TextContent,
        "SELECT" => (control.QuerySelector("option[selected]") ?? control.QuerySelector("option"))?.GetAttribute("value") ?? "",
        _ => control.GetAttribute("value") ?? ""
    };
    private static IElement Annual(IDocument page) => Assert.IsAssignableFrom<IElement>(page.QuerySelector("#annual-result"));
    private static IElement MonthlyTable(IDocument page) => Assert.Single(page.QuerySelectorAll("table"),
        t => t.QuerySelectorAll("thead th").Any(h => Text(h) == "Tháng") && t.QuerySelectorAll("thead th").Any(h => Text(h) == "Khấu trừ"));
    private static IElement Cell(IDocument page, int month, string label)
    {
        var table = MonthlyTable(page);
        var headers = table.QuerySelectorAll("thead th").ToArray();
        var header = Assert.Single(headers, h => Regex.IsMatch(Text(h), label, RegexOptions.IgnoreCase));
        var row = Assert.Single(table.QuerySelectorAll("tbody tr"), r => Text(r.QuerySelector("th")!) == $"Tháng {month}");
        return row.QuerySelectorAll("th,td")[Array.IndexOf(headers, header)];
    }
    private static void AssertMoney(IElement element, decimal expected)
    {
        var money = Regex.Match(Text(element), @"\d[\d.]*(?:,\d+)?(?=\s*(?:đ|₫|VND))");
        Assert.True(money.Success, "Missing displayed VND amount: " + Text(element));
        Assert.Equal(expected, decimal.Parse(money.Value.Replace(".", "").Replace(',', '.'), CultureInfo.InvariantCulture));
    }
    private static void AssertMetric(IElement result, string label, decimal expected)
    {
        // Associate the displayed label with its following VND amount, allowing a definition
        // list, table, or plain text grouping. The request does not prescribe annual markup.
        var metric = Regex.Match(Text(result), "(?:" + label + @")[^\d]*?(?<amount>\d[\d.]*(?:,\d+)?)\s*(?:đ|₫|VND)", RegexOptions.IgnoreCase);
        Assert.True(metric.Success, "Missing labelled annual amount: " + label);
        Assert.Equal(expected, decimal.Parse(metric.Groups["amount"].Value.Replace(".", "").Replace(',', '.'), CultureInfo.InvariantCulture));
    }

    private sealed class Browser : IDisposable
    {
        private readonly HttpClient client;
        public Browser(Uri address) => client = new HttpClient(new HttpClientHandler { UseCookies = true }) { BaseAddress = address };
        public async Task<IDocument> Get(string url = "/Forecast") => new HtmlParser().ParseDocument(await client.GetStringAsync(url));
        public async Task<IDocument> Submit(IDocument page, string? handler, Dictionary<string, string>? changes = null)
        {
            var form = page.GetElementById("forecast-form")!; // Existing ID explicitly preserved by the task constraints.
            Assert.NotNull(form);
            bool Associated(IElement control)
            {
                if (control.HasAttribute("form")) return control.GetAttribute("form") == form.Id;
                for (var parent = control.ParentElement; parent is not null; parent = parent.ParentElement)
                    if (parent == form) return true;
                return false;
            }
            string Action(IElement button) => button.GetAttribute("formaction") ?? form.GetAttribute("action") ?? "";
            bool Handles(IElement button) => new Uri(client.BaseAddress!, Action(button)).Query.TrimStart('?').Split('&')
                .Any(q => q == "handler=" + handler);
            var buttons = page.QuerySelectorAll("button[type=submit]").Where(Associated).Where(b => !b.HasAttribute("disabled"));
            var submitter = handler is null ? buttons.First() : buttons.First(Handles);
            if (handler is null) Assert.True(HandlesPreview(Action(submitter)), "Default submission must advertise Preview, including when JS is disabled.");
            var values = page.QuerySelectorAll("input,select,textarea").Where(Associated)
                .Where(e => e.HasAttribute("name") && !e.HasAttribute("disabled"))
                .Where(e => e.GetAttribute("type") is not ("submit" or "button" or "reset"))
                .Where(e => e.GetAttribute("type") is not ("checkbox" or "radio") || e.HasAttribute("checked"))
                .Select(e => new KeyValuePair<string, string>(e.GetAttribute("name")!, Value(e))).ToList();
            if (changes is not null)
                foreach (var pair in changes) { values.RemoveAll(p => p.Key == pair.Key); values.Add(pair); }
            if (submitter.GetAttribute("name") is { Length: > 0 } name) values.Add(new(name, Value(submitter)));
            using var response = await client.PostAsync(Action(submitter), new FormUrlEncodedContent(values));
            response.EnsureSuccessStatusCode();
            return new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync());
        }
        private static bool HandlesPreview(string action) => new Uri(new Uri("http://localhost"), action).Query.TrimStart('?').Split('&').Contains("handler=Preview");
        public void Dispose() => client.Dispose();
    }
}
