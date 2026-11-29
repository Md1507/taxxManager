// Loại đầu vào: danh sách hồ sơ trống và có dữ liệu, forecast đang sửa với tiền vi-VN và metadata Unicode, trạng thái Actual Planned Assumed, tiền sai định dạng, tháng thiếu dữ liệu và zero tường minh, thưởng đã gồm và chưa gồm gross, kết quả năm có dữ liệu
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace TaxManager.Web.Tests.Forecasting;

/// <summary>
/// Independent HTTP probes for the stage-zero samples, using only the supplied request.
/// No product internals, task documents, stylesheet selectors or screenshot naming contract.
/// ExposedText checks HTML disclosure/hidden semantics only: CSS occlusion, focus, viewport
/// widths 1440/390/320, 200% zoom, palette/font counts and before/after images need visual QA.
/// Annual data is a regression fixture; whether recipes touch annual results is a visual-review
/// condition, so this probe does not require redesigning the annual surface in stage zero.
/// This is a fixed twelve-month editor, not a per-record processing change; no bulk Perf case.
/// </summary>
public sealed class ThemeSampleBlackBoxTests
{
    [Theory]
    [InlineData("danh sách hồ sơ trống", false)]
    [InlineData("danh sách hồ sơ có dữ liệu đủ và thiếu", true)]
    public async Task Profile_list_samples_expose_completeness_and_editor_navigation(string inputType, bool populated)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var ids = new List<string>();
        if (populated)
            foreach (var missing in new[] { false, true })
            {
                var data = Inputs();
                data["Exceptions[0].Insurance"] = missing ? "" : "0";
                var saved = await Submit(client, await client.GetStringAsync("/Forecast"), "Lưu", data);
                ids.Add(ProfileId(saved));
            }

        var list = await client.GetStringAsync("/ho-so");
        var text = ExposedText(list);
        if (populated)
        {
            Assert.Contains("Đủ dữ liệu", text);
            Assert.Contains("Thiếu dữ liệu", text);
            foreach (var id in ids)
                Assert.Contains("/Forecast?id=" + id, WebUtility.HtmlDecode(list));
        }
        else Assert.Contains("Chưa có hồ sơ", text);
        Assert.Matches("href=[\"']/Forecast(?:[\"'?])", list);
    }

    [Theory]
    [InlineData("forecast đang sửa với tiền vi-VN và metadata Unicode — Actual", "Actual", "Thực tế")]
    [InlineData("forecast đang sửa với tiền vi-VN và metadata Unicode — Planned", "Planned", "Dự kiến")]
    [InlineData("forecast đang sửa với tiền vi-VN và metadata Unicode — Assumed", "Assumed", "Giả định")]
    public async Task Editor_sample_roundtrips_money_provenance_and_status(string inputType, string status, string label)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var data = Inputs();
        data["AmountFormat"] = "vi-VN";
        data["Gross"] = "30.000.000,50";
        data["Status"] = status;
        data["Source"] = "SYN_THEME — Bảng lương tháng 6 / Công ty Ánh Dương";
        data["Note"] = "Đối chiếu chứng từ <b>gốc</b>\nDòng hai: chưa xác nhận thưởng & phụ cấp.";
        var saved = await Submit(client, await client.GetStringAsync("/Forecast"), "Lưu", data);
        var id = ProfileId(saved);
        var reopened = await client.GetStringAsync("/Forecast?id=" + id);
        var fields = Fields(reopened).ToLookup(p => p.Key, p => p.Value);
        Assert.Equal(data["Source"], Assert.Single(fields["Source"]));
        Assert.Equal(data["Note"], Assert.Single(fields["Note"]).Replace("\r\n", "\n"));
        Assert.Equal(status, Assert.Single(fields["Status"]));
        // Read the value by the advertised protocol, allowing either formatted or raw HTML.
        var gross = Assert.Single(fields["Gross"]);
        var grouped = fields["AmountFormat"].Contains("vi-VN");
        var normalized = grouped ? gross.Replace(".", "").Replace(',', '.') : gross.Replace(',', '.');
        Assert.Equal(30_000_000.50m, decimal.Parse(normalized, CultureInfo.InvariantCulture));
        var preview = await Submit(client, reopened, "Xem trước");
        Assert.Contains(label, ExposedText(preview));
        AssertSourceStatusExposed(preview);
    }

    [Theory]
    [InlineData("tiền sai định dạng ở lương gốc", "Gross", "1.23.456")]
    [InlineData("tiền sai định dạng ở bảo hiểm tháng đang sửa", "Exceptions[5].Insurance", "1,234,567")]
    [InlineData("tiền sai định dạng ở khấu trừ tháng đang sửa", "Exceptions[5].Withheld", "abc")]
    public async Task Error_sample_keeps_attempted_value_and_exposes_a_field_error(string inputType, string field, string amount)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var data = Inputs();
        data["AmountFormat"] = "vi-VN";
        data["SelectedMonth"] = "6";
        data["EditingMonth"] = "6";
        data[field] = amount;
        var html = await Submit(client, await client.GetStringAsync("/Forecast"), "Xem trước", data);
        Assert.Equal(amount, Assert.Single(Fields(html), p => p.Key == field).Value);
        var text = ExposedText(html);
        Assert.Contains("Số tiền chưa đúng định dạng", text);
        // A field error must be associated with the bad control, without assuming a CSS recipe.
        var control = Controls(html).Single(c => Attr(c, "name") == field);
        Assert.Equal("true", Attr(control, "aria-invalid"));
        var descriptions = Attr(control, "aria-describedby").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Assert.Contains(descriptions, id => ExposedElementText(html, id).Contains("Số tiền chưa đúng định dạng"));
        Assert.Contains("Chưa có hồ sơ", ExposedText(await client.GetStringAsync("/ho-so")));
    }

    [Theory]
    [InlineData("tháng thiếu bảo hiểm", "", true)]
    [InlineData("tháng có zero tường minh", "0", false)]
    public async Task Month_sample_exposes_missing_instead_of_converting_it_to_zero(string inputType, string insurance, bool missing)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var data = Inputs();
        data["Gross"] = "0";
        data["Exceptions[5].Insurance"] = insurance;
        var saved = await Submit(client, await client.GetStringAsync("/Forecast"), "Lưu", data);
        var id = ProfileId(saved);
        var detail = await client.GetStringAsync($"/ho-so/{id}/thang/6?revision=1");
        var text = ExposedText(detail);
        Assert.Contains("Tháng 6/2026", text);
        if (missing)
        {
            Assert.Contains("Chưa đủ dữ liệu", text);
            Assert.Contains("Bảo hiểm bắt buộc", text);
        }
        else
        {
            Assert.DoesNotContain("Chưa đủ dữ liệu tính thuế tháng", text);
            Assert.Matches(@"0(?:,00)?\s*đ", text);
            AssertSourceStatusExposed(detail);
        }
        Assert.Contains($"/Forecast?id={id}", WebUtility.HtmlDecode(detail));
        var reopened = await client.GetStringAsync($"/Forecast?id={id}&month=6");
        Assert.Equal(insurance, Assert.Single(Fields(reopened), p => p.Key == "Exceptions[5].Insurance").Value);
    }

    [Theory]
    [InlineData("thưởng đã gồm gross", true, 265_000)]
    [InlineData("thưởng chưa gồm gross", false, 365_000)]
    public async Task Month_sample_keeps_bonus_decision_and_calculation_limit_exposed(string inputType, bool included, int expected)
    {
        Assert.NotEmpty(inputType);
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var data = Inputs();
        data["Exceptions[5].Insurance"] = "3000000";
        data["Exceptions[5].Dependents"] = "1";
        data["Exceptions[5].Withheld"] = "";
        data["Bonuses[0].Month"] = "6";
        data["Bonuses[0].Amount"] = "2000000";
        data["Bonuses[0].Status"] = "Actual";
        data["Bonuses[0].IncludedInGross"] = included ? "true" : "false";
        var saved = await Submit(client, await client.GetStringAsync("/Forecast"), "Lưu", data);
        var detail = await client.GetStringAsync($"/ho-so/{ProfileId(saved)}/thang/6?revision=1");
        var text = ExposedText(detail);
        // 30m - 3m - 15.5m - 6.2m = 5.3m at 5%; add 2m only if excluded from gross.
        Assert.Contains(expected.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + ",00 đ", text);
        Assert.Matches(included ? "(?i)đã gồm.*gross" : "(?i)(chưa|ngoài|không).{0,40}gross|cộng.{0,40}(gross|lương)|gross.{0,40}(chưa|ngoài|không)", text);
        Assert.Contains("Chưa nhập khấu trừ tháng này", text);
        Assert.Contains("chưa lưu vào lịch sử", text);
        AssertSourceStatusExposed(detail);
    }

    [Fact]
    public async Task Annual_result_with_data_preserves_numbers_source_status_and_estimate_limits()
    {
        await using var host = await DemoHost.StartAsync();
        using var client = Client(host);
        var saved = await Submit(client, await client.GetStringAsync("/Forecast"), "Lưu", Inputs());
        var result = await Submit(client, saved, "(?i)(tính|tổng hợp).*(năm|nghĩa vụ)|tính lại");
        var text = ExposedText(result);
        // 360m - 186m = 174m; 120m*5% + 54m*10% = 11.4m under the existing 2026 catalog.
        Assert.Contains("11.400.000", text);
        Assert.Matches("(?i)Unverified|chưa (được )?(xác minh|kiểm chứng|thẩm định)", WebUtility.HtmlDecode(result));
        Assert.Matches("(?i)ước tính|tham khảo", text);
        Assert.Matches(@"12\s*/\s*12", text);
    }

    private static HttpClient Client(DemoHost host) => new(new HttpClientHandler { UseCookies = true }) { BaseAddress = host.Address };

    private static Dictionary<string, string> Inputs()
    {
        var data = new Dictionary<string, string>
        {
            ["FromMonth"] = "1", ["ToMonth"] = "12", ["Gross"] = "30000000", ["Status"] = "Actual",
            ["Source"] = "SYN_THEME — Bảng lương tổng hợp", ["Note"] = "Mẫu synthetic để kiểm giao diện"
        };
        for (var i = 0; i < 12; i++)
        {
            data[$"Exceptions[{i}].Month"] = (i + 1).ToString(CultureInfo.InvariantCulture);
            foreach (var group in new[] { "Insurance", "Dependents", "Withheld" })
            {
                data[$"Exceptions[{i}].{group}"] = "0";
                data[$"Exceptions[{i}].{group}Status"] = "Actual";
                data[$"Exceptions[{i}].{group}Source"] = "Chứng từ synthetic";
            }
        }
        return data;
    }

    private static string ProfileId(string html)
    {
        var id = Assert.Single(Fields(html), p => p.Key == "ProfileId").Value;
        Assert.True(Guid.TryParse(id, out _), "Save must advertise the saved profile ID.");
        return id;
    }

    private static async Task<string> Submit(HttpClient client, string page, string label, Dictionary<string, string>? changes = null)
    {
        var matches = Regex.Matches(page, @"<form\b[^>]*>[\s\S]*?</form>", RegexOptions.IgnoreCase)
            .SelectMany(form => Regex.Matches(form.Value, @"<button\b[^>]*>[\s\S]*?</button>", RegexOptions.IgnoreCase)
                .Where(button => Attr(button.Value, "type") is "" or "submit")
                .Where(button => Regex.IsMatch(ExposedText(button.Value), label))
                .Select(button => (Form: form.Value, Button: button.Value))).ToArray();
        Assert.True(matches.Length > 0, "No advertised submit action matching " + label);
        var chosen = matches[0];
        var fields = Fields(chosen.Form);
        if (changes is not null)
            foreach (var pair in changes)
            {
                fields.RemoveAll(p => p.Key == pair.Key);
                fields.Add(pair);
            }
        if (Attr(chosen.Button, "name") is { Length: > 0 } name)
            fields.Add(new(name, Attr(chosen.Button, "value")));
        var action = Attr(chosen.Button, "formaction");
        if (action.Length == 0) action = Attr(chosen.Form, "action");
        Assert.NotEmpty(action);
        using var response = await client.PostAsync(action, new FormUrlEncodedContent(fields));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    private static IEnumerable<string> Controls(string html) => Regex.Matches(html,
        @"<input\b[^>]*>|<textarea\b[^>]*>[\s\S]*?</textarea>|<select\b[^>]*>[\s\S]*?</select>", RegexOptions.IgnoreCase).Select(m => m.Value);

    private static List<KeyValuePair<string, string>> Fields(string html)
    {
        var fields = new List<KeyValuePair<string, string>>();
        foreach (var control in Controls(html))
        {
            var name = Attr(control, "name");
            var type = Attr(control, "type");
            if (name.Length == 0 || type is "submit" or "button" || Has(control, "disabled")) continue;
            if (type is "checkbox" or "radio" && !Has(control, "checked")) continue;
            var value = Attr(control, "value");
            if (control.StartsWith("<textarea", StringComparison.OrdinalIgnoreCase))
            {
                value = WebUtility.HtmlDecode(control[(control.IndexOf('>') + 1)..control.LastIndexOf('<')]);
                if (value.StartsWith("\r\n")) value = value[2..];
                else if (value.StartsWith('\n')) value = value[1..]; // HTML textarea parsing rule.
            }
            else if (control.StartsWith("<select", StringComparison.OrdinalIgnoreCase))
            {
                var options = Regex.Matches(control, @"<option\b[^>]*>[\s\S]*?</option>").Select(m => m.Value).ToArray();
                value = Attr(options.FirstOrDefault(o => Has(o, "selected")) ?? options[0], "value");
            }
            fields.Add(new(name, value)); // Keep repeated hidden __Invariant controls.
        }
        return fields;
    }

    private static string Attr(string tag, string name) => WebUtility.HtmlDecode(Regex.Match(tag.Split('>')[0],
        @"\s" + Regex.Escape(name) + @"\s*=\s*(?:""([^""]*)""|'([^']*)')", RegexOptions.IgnoreCase)
        .Groups.Cast<Group>().Skip(1).FirstOrDefault(g => g.Success)?.Value ?? "");
    private static bool Has(string tag, string name) => Regex.IsMatch(tag.Split('>')[0],
        @"\s" + Regex.Escape(name) + @"(?:\s|=|/?>|$)", RegexOptions.IgnoreCase);

    private static string ExposedElementText(string html, string id)
    {
        var element = Regex.Match(html, @"<([a-z][\w-]*)\b[^>]*\bid=""" + Regex.Escape(id) + @"""[^>]*>[\s\S]*?</\1>", RegexOptions.IgnoreCase);
        return element.Success ? ExposedText(element.Value) : "";
    }

    private static void AssertSourceStatusExposed(string html)
    {
        const string status = "(?i)Unverified|chưa (được )?(xác minh|kiểm chứng|thẩm định)";
        var rawContainsStatus = Regex.IsMatch(WebUtility.HtmlDecode(html), status);
        Assert.True(Regex.IsMatch(ExposedText(html), status), rawContainsStatus
            ? "Source verification status exists in the response but is hidden by HTML disclosure/hidden semantics. Decision information must be exposed on the sample."
            : "The sample response does not disclose the source verification status.");
    }

    private static string ExposedText(string html)
    {
        var stack = new List<(string Tag, bool Hidden, bool Closed)>();
        var text = new StringBuilder();
        foreach (Match token in Regex.Matches(html, @"<!--[\s\S]*?-->|<[^>]+>|[^<]+"))
        {
            var value = token.Value;
            if (value.StartsWith("<!")) continue;
            if (value.StartsWith("</"))
            {
                var tag = Regex.Match(value, @"^</([\w-]+)").Groups[1].Value.ToLowerInvariant();
                var index = stack.FindLastIndex(f => f.Tag == tag);
                if (index >= 0) stack.RemoveRange(index, stack.Count - index);
            }
            else if (value.StartsWith('<'))
            {
                var tag = Regex.Match(value, @"^<([\w-]+)").Groups[1].Value.ToLowerInvariant();
                if (tag.Length == 0 || Regex.IsMatch(tag, "^(area|base|br|col|embed|hr|img|input|link|meta|param|source|track|wbr)$")) continue;
                stack.Add((tag, Has(value, "hidden") || Attr(value, "aria-hidden") == "true" ||
                    tag is "script" or "style" or "textarea" or "select", tag == "details" && !Has(value, "open")));
            }
            else if (!stack.Any(f => f.Hidden) && !stack.Where((f, i) => f.Closed && !stack.Skip(i + 1).Any(s => s.Tag == "summary")).Any())
                text.Append(' ').Append(WebUtility.HtmlDecode(value));
        }
        return Regex.Replace(text.ToString(), @"\s+", " ").Trim();
    }
}
