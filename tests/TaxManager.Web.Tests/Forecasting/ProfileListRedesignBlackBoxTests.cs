// Loại đầu vào: hồ sơ rỗng, một hồ sơ, nhiều hồ sơ cùng năm và trùng tên, tên dài, tên Unicode và ký tự HTML, hồ sơ chưa đặt tên, dữ liệu thiếu và số 0, trạng thái Actual Planned Assumed, bản xem trước chưa lưu, form đổi tên cũ
using System.Globalization;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Xunit;

namespace TaxManager.Web.Tests.Forecasting;

/// <summary>
/// Thăm dò độc lập từ request/AC/constraints, chỉ qua trang và form HTTP hiện có.
/// Fixture được tạo bằng hành động Lưu hồ sơ; không truy cập store hoặc task plans.
/// Không cố định article/table/card, CSS class, thứ tự hồ sơ hoặc dạng chuỗi ID.
/// Không thể chứng minh bằng HTTP: mẫu so sánh cùng dữ liệu, người dùng duyệt mẫu,
/// ảnh đúng build ở 320/390/1440, bố cục mobile, theme, focus/bàn phím và sàn b-ui.
/// Những mục đó còn cần bằng chứng UI; test xanh không thay nghiệm thu mẫu.
/// Không benchmark: constraints ngày 22/12 loại benchmark riêng và phép đo tự thêm.
/// </summary>
public sealed class ProfileListRedesignBlackBoxTests
{
    [Theory]
    [InlineData("hồ sơ rỗng")]
    public async Task Empty_profiles_offer_creation_without_inventing_saved_data(string inputType)
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var list = await Get(browser, "/ho-so");
        Assert.Empty(OpenLinks(list));
        Assert.Contains("Chưa có hồ sơ", Main(list).TextContent);
        var editor = await Follow(browser, list, CreateLink(list));
        Assert.True(Value(editor.Dom, "ProfileId") == "", inputType);
        Assert.NotNull(editor.Dom.QuerySelector("input[name='Gross']"));
        // Merely opening creation must not manufacture an entry in the saved list.
        Assert.Empty(OpenLinks(await Get(browser, "/ho-so")));
    }

    [Theory]
    [InlineData("một hồ sơ", "Lương chính – Nguyễn Ánh 2026")]
    [InlineData("tên dài", "Gia đình Nguyễn Thị Ánh – lương chính, phụ cấp và thưởng cuối năm tại Đà Nẵng 2026")]
    [InlineData("tên Unicode và ký tự HTML", "Lương e\u0302\u0301 – 東京 🏡 2026")]
    [InlineData("tên Unicode và ký tự HTML", "<b>Ánh & Minh</b> \"2026\"")]
    [InlineData("hồ sơ chưa đặt tên", "")]
    public async Task Single_profile_keeps_its_name_metadata_and_open_destination(string inputType, string name)
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var input = Inputs(name);
        var saved = await Create(browser, input);
        var id = Value(saved.Dom, "ProfileId");
        var list = await Get(browser, "/ho-so");
        var open = Assert.Single(OpenLinks(list));
        Assert.Equal(id, ProfileId(list, open));
        var label = open.TextContent.Trim();
        Assert.True(label.Length != 0, inputType + ": tên mở hồ sơ phải đọc được.");
        if (name.Length != 0) Assert.Equal(name.Normalize(), label.Normalize());
        var row = Row(list, id);
        Assert.Contains("2026", row.TextContent);
        Assert.Contains("Cập nhật", row.TextContent);
        Assert.DoesNotContain("Chưa có thông tin", row.TextContent);
        Assert.Contains("Đủ dữ liệu", row.TextContent);
        Assert.DoesNotContain(open.QuerySelectorAll("a, button, input, summary"), IsRename);
        Assert.Contains(row.QuerySelectorAll("a, button, summary"), IsRename);

        var reopened = await Follow(browser, list, open);
        Assert.Equal(id, Value(reopened.Dom, "ProfileId"));
        AssertInput(input, reopened);
        // Repeat the public list request; unnamed labels must remain useful and stable.
        var repeated = await Get(browser, "/ho-so");
        Assert.Equal(label, OpenLink(repeated, id).TextContent.Trim());
        Assert.NotNull(CreateLink(repeated));
    }

    [Theory]
    [InlineData("dữ liệu thiếu và số 0 / đầy đủ 0", "", "Actual")]
    [InlineData("trạng thái Actual Planned Assumed / Planned", "", "Planned")]
    [InlineData("trạng thái Actual Planned Assumed / Assumed", "", "Assumed")]
    [InlineData("dữ liệu thiếu và số 0 / thiếu gross", "Gross", "Actual")]
    [InlineData("dữ liệu thiếu và số 0 / thiếu bảo hiểm", "Exceptions[5].Insurance", "Actual")]
    [InlineData("dữ liệu thiếu và số 0 / thiếu người phụ thuộc", "Exceptions[5].Dependents", "Planned")]
    [InlineData("dữ liệu thiếu và số 0 / thiếu khấu trừ", "Exceptions[11].Withheld", "Assumed")]
    public async Task List_status_preserves_missing_versus_explicit_zero(
        string inputType, string missingField, string status)
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var input = Inputs("Kiểm tra dữ liệu – " + status, gross: "0", status: status);
        if (missingField.Length != 0) input[missingField] = "";
        var saved = await Create(browser, input);
        var id = Value(saved.Dom, "ProfileId");
        var list = await Get(browser, "/ho-so");
        var row = Row(list, id);
        var complete = missingField.Length == 0;
        Assert.True(row.TextContent.Contains(complete ? "Đủ dữ liệu" : "Thiếu dữ liệu", StringComparison.Ordinal), inputType);
        Assert.DoesNotContain(complete ? "Thiếu dữ liệu" : "Đủ dữ liệu", row.TextContent);
        var reopened = await Follow(browser, list, OpenLink(list, id));
        AssertInput(input, reopened);
        // Another GET must not fill missing fields with zeros or save another version.
        Assert.Equal(Value(saved.Dom, "Revision"), Value(reopened.Dom, "Revision"));
    }

    [Theory]
    [InlineData("nhiều hồ sơ cùng năm và trùng tên")]
    public async Task Opening_and_renaming_one_row_preserves_other_profiles(string inputType)
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var inputs = new[] {
            Inputs("Lương gia đình 2026", "31000000", "Actual"),
            Inputs("Lương gia đình 2026", "42000000", "Planned"),
            Inputs("Lương gia đình 2026 – phương án làm thêm", "53000000", "Assumed")
        };
        inputs[1]["Exceptions[2].Insurance"] = "";
        var saved = new List<Page>();
        foreach (var input in inputs) saved.Add(await Create(browser, input));
        var ids = saved.Select(p => Value(p.Dom, "ProfileId")).ToArray();
        Assert.Equal(ids.Length, ids.Distinct(StringComparer.Ordinal).Count());
        var list = await Get(browser, "/ho-so");
        Assert.Equal(ids.Order(StringComparer.Ordinal), OpenLinks(list).Select(a => ProfileId(list, a)).Order(StringComparer.Ordinal));
        for (var i = 0; i < ids.Length; i++)
        {
            var row = Row(list, ids[i]);
            Assert.Contains("2026", row.TextContent);
            Assert.Contains(i == 1 ? "Thiếu dữ liệu" : "Đủ dữ liệu", row.TextContent);
            AssertInput(inputs[i], await Follow(browser, list, OpenLink(list, ids[i])));
        }

        // The rename action comes from the selected row, not a global selection.
        var rename = await RenameForm(browser, list, ids[1]);
        var newName = "Lương của Minh – cập nhật tháng 12";
        await Submit(browser, rename, "Lưu tên", new() { ["ProfileName"] = newName });
        inputs[1]["ProfileName"] = newName;
        list = await Get(browser, "/ho-so");
        Assert.Equal(ids.Length, OpenLinks(list).Count);
        for (var i = 0; i < ids.Length; i++)
        {
            Assert.Equal(inputs[i]["ProfileName"], OpenLink(list, ids[i]).TextContent.Trim());
            var reopened = await Follow(browser, list, OpenLink(list, ids[i]));
            Assert.True(Value(reopened.Dom, "ProfileId") == ids[i], inputType);
            AssertInput(inputs[i], reopened);
            Assert.Equal(Value(saved[i].Dom, "Revision"), Value(reopened.Dom, "Revision"));
        }

        // A fresh browser can also follow an advertised deep link without prior selection.
        using var fresh = Client(host);
        AssertInput(inputs[0], await Follow(fresh, list, OpenLink(list, ids[0])));
    }

    [Theory]
    [InlineData("bản xem trước chưa lưu")]
    public async Task Preview_does_not_add_a_phantom_profile_to_the_list(string inputType)
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var list = await Get(browser, "/ho-so");
        var editor = await Follow(browser, list, CreateLink(list));
        var input = Inputs("Nháp chưa lưu – không phải hồ sơ trong danh sách");
        var preview = await Submit(browser, editor, "Xem trước 12 tháng", input);
        Assert.True(Value(preview.Dom, "ProfileId") == "", inputType);
        AssertInput(input, preview);
        Assert.Empty(OpenLinks(await Get(browser, "/ho-so")));
        var saved = await Submit(browser, preview, "Lưu hồ sơ");
        list = await Get(browser, "/ho-so");
        Assert.Equal(Value(saved.Dom, "ProfileId"), ProfileId(list, Assert.Single(OpenLinks(list))));
    }

    [Theory]
    [InlineData("form đổi tên cũ")]
    public async Task Stale_rename_does_not_overwrite_the_latest_name_or_saved_inputs(string inputType)
    {
        await using var host = await DemoHost.StartAsync();
        using var browser = Client(host);
        var input = Inputs("Lương ban đầu");
        var saved = await Create(browser, input);
        var id = Value(saved.Dom, "ProfileId");
        var list = await Get(browser, "/ho-so");
        var stale = await RenameForm(browser, list, id);
        var current = await RenameForm(browser, await Get(browser, "/ho-so"), id);
        await Submit(browser, current, "Lưu tên", new() { ["ProfileName"] = "Tên đã lưu mới nhất" });
        var failed = await Submit(browser, stale, "Lưu tên", new() { ["ProfileName"] = "Tên từ form cũ" });
        Assert.True(Main(failed).QuerySelectorAll("[role=alert]").Any(e => e.TextContent.Trim().Length != 0), inputType);
        input["ProfileName"] = "Tên đã lưu mới nhất";
        list = await Get(browser, "/ho-so");
        Assert.Equal(input["ProfileName"], OpenLink(list, id).TextContent.Trim());
        AssertInput(input, await Follow(browser, list, OpenLink(list, id)));
    }

    private sealed record Page(Uri Address, IDocument Dom);

    private static HttpClient Client(DemoHost host) => new(new HttpClientHandler { UseCookies = true }) { BaseAddress = host.Address };

    private static async Task<Page> Get(HttpClient browser, string route)
    {
        using var response = await browser.GetAsync(route);
        response.EnsureSuccessStatusCode();
        return new(response.RequestMessage!.RequestUri!, new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync()));
    }

    private static IElement Main(Page page) => page.Dom.QuerySelector("main")
        ?? throw new Xunit.Sdk.XunitException("Trang cần có nội dung chính.");

    private static string QueryValue(Uri address, string name) => address.Query.TrimStart('?').Split('&')
        .Select(p => p.Split('=', 2)).Where(p => Uri.UnescapeDataString(p[0]) == name)
        .Select(p => p.Length == 2 ? Uri.UnescapeDataString(p[1].Replace("+", " ")) : "").SingleOrDefault() ?? "";

    private static string ProfileId(Page page, IElement link)
    {
        var target = new Uri(page.Address, link.GetAttribute("href")!);
        return target.AbsolutePath == "/Forecast" ? QueryValue(target, "id") : "";
    }

    private static List<IElement> OpenLinks(Page page) => Main(page).QuerySelectorAll("a[href]")
        .Where(a => ProfileId(page, a).Length != 0).ToList();

    private static IElement OpenLink(Page page, string id) => Assert.Single(OpenLinks(page), a => ProfileId(page, a) == id);

    private static IElement CreateLink(Page page) => Assert.Single(Main(page).QuerySelectorAll("a[href]"), a => a.TextContent.Trim() == "Tạo hồ sơ");

    private static bool IsRename(IElement element) => element.TextContent.Trim().StartsWith("Đổi tên", StringComparison.Ordinal);

    private static IElement Row(Page page, string id)
    {
        // Find the smallest group with this open link and its own rename action.
        // No dependency on classes, tag names, or the chosen comparison layout.
        for (var group = OpenLink(page, id).ParentElement; group is not null; group = group.ParentElement)
        {
            var ids = group.QuerySelectorAll("a[href]").Select(a => ProfileId(page, a)).Where(v => v.Length != 0).Distinct().ToArray();
            if (ids.Length != 1) break;
            if (group.QuerySelectorAll("a, button, summary").Any(IsRename)) return group;
        }
        throw new Xunit.Sdk.XunitException("Mỗi hồ sơ cần thao tác đổi tên riêng với đúng điểm mở.");
    }

    private static async Task<Page> Follow(HttpClient browser, Page page, IElement link)
    {
        var target = new Uri(page.Address, link.GetAttribute("href")!);
        Assert.Equal(browser.BaseAddress!.Authority, target.Authority);
        return await Get(browser, target.PathAndQuery);
    }

    private static async Task<Page> RenameForm(HttpClient browser, Page list, string id)
    {
        var row = Row(list, id);
        var inline = row.QuerySelector("input[name='ProfileName']")?.Closest("form");
        if (inline is not null) return new(list.Address, new HtmlParser().ParseDocument(inline.OuterHtml));
        var control = Assert.Single(row.QuerySelectorAll("a, button, summary"), IsRename);
        if (control.GetAttribute("href") is not null) return await Follow(browser, list, control);
        throw new Xunit.Sdk.XunitException("Không tìm thấy form hoặc liên kết đổi tên dùng được qua HTTP.");
    }

    private static string Value(IParentNode root, string name) => ControlValue(Assert.Single(root.QuerySelectorAll("input[name], select[name], textarea[name]"), e => e.GetAttribute("name") == name));

    private static string ControlValue(IElement control) => control.TagName switch
    {
        "TEXTAREA" => control.TextContent,
        "SELECT" => (control.QuerySelector("option[selected]") ?? control.QuerySelector("option"))?.GetAttribute("value") ?? "",
        _ => control.GetAttribute("value") ?? ""
    };

    private static async Task<Page> Submit(HttpClient browser, Page page, string label, Dictionary<string, string>? changes = null)
    {
        var button = Assert.Single(page.Dom.QuerySelectorAll("button"), b =>
            !b.HasAttribute("hidden") && b.GetAttribute("aria-hidden") != "true" && b.TextContent.Trim() == label);
        var form = button.GetAttribute("form") is { } owner ? page.Dom.GetElementById(owner) : button.Closest("form");
        Assert.NotNull(form);
        Assert.Equal("post", form.GetAttribute("method")?.ToLowerInvariant());
        var fields = new Dictionary<string, string>();
        foreach (var field in page.Dom.QuerySelectorAll("input[name], select[name], textarea[name]"))
        {
            var belongs = field.GetAttribute("form") is { } explicitOwner
                ? explicitOwner == form.Id : ReferenceEquals(field.Closest("form"), form);
            if (!belongs || field.HasAttribute("disabled")) continue;
            var type = field.GetAttribute("type");
            if (type is "submit" or "button" or "file") continue;
            if ((type is "checkbox" or "radio") && !field.HasAttribute("checked")) continue;
            fields.TryAdd(field.GetAttribute("name")!, ControlValue(field));
        }
        foreach (var item in changes ?? []) fields[item.Key] = item.Value;
        if (button.GetAttribute("name") is { } key) fields[key] = button.GetAttribute("value") ?? "";
        var address = new Uri(page.Address, button.GetAttribute("formaction") ?? form.GetAttribute("action") ?? page.Address.PathAndQuery);
        Assert.Equal(browser.BaseAddress!.Authority, address.Authority);
        using var response = await browser.PostAsync(address, new FormUrlEncodedContent(fields));
        response.EnsureSuccessStatusCode();
        return new(response.RequestMessage!.RequestUri!, new HtmlParser().ParseDocument(await response.Content.ReadAsStringAsync()));
    }

    private static async Task<Page> Create(HttpClient browser, Dictionary<string, string> input)
    {
        var list = await Get(browser, "/ho-so");
        var saved = await Submit(browser, await Follow(browser, list, CreateLink(list)), "Lưu hồ sơ", input);
        Assert.NotEmpty(Value(saved.Dom, "ProfileId"));
        AssertInput(input, saved);
        return saved;
    }

    private static void AssertInput(Dictionary<string, string> expected, Page page)
    {
        foreach (var item in expected) Assert.Equal(item.Value.Normalize(), Value(page.Dom, item.Key).Normalize());
    }

    private static Dictionary<string, string> Inputs(string name, string gross = "30000000", string status = "Actual")
    {
        var input = new Dictionary<string, string> {
            ["ProfileName"] = name, ["FromMonth"] = "1", ["ToMonth"] = "12", ["Gross"] = gross,
            ["Status"] = status, ["Source"] = "Phiếu lương công ty – Đà Nẵng", ["Note"] = "Lương và phụ cấp theo hợp đồng"
        };
        // Public editor represents the twelve months of the existing 2026 catalog.
        // These are fixture values, not a new capacity or performance threshold.
        for (var index = 0; index < 12; index++)
        {
            input[$"Exceptions[{index}].Month"] = (index + 1).ToString(CultureInfo.InvariantCulture);
            foreach (var kind in new[] { "Insurance", "Dependents", "Withheld" })
            {
                input[$"Exceptions[{index}].{kind}"] = "0";
                input[$"Exceptions[{index}].{kind}Status"] = status;
                input[$"Exceptions[{index}].{kind}Source"] = "Tự khai theo phiếu lương";
                input[$"Exceptions[{index}].{kind}Note"] = status == "Assumed" ? "Giả định chưa có thay đổi trong năm" : "Đã đối chiếu";
            }
        }
        return input;
    }
}
