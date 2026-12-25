using System.Net;
using System.Text.RegularExpressions;
using Xunit;

namespace TaxManager.Web.Tests.Forecasting;

public sealed class ForecastProfilesHttpTests
{
    [Fact]
    public async Task Rename_in_editor_preserves_unsaved_input_and_saved_revision()
    {
        await using var host = await DemoHost.StartAsync();
        using var client = new HttpClient(new HttpClientHandler { UseCookies = true }) { BaseAddress = host.Address };
        var initial = await client.GetStringAsync("/Forecast");
        string Field(string html, string name) => WebUtility.HtmlDecode(Regex.Match(html, $"name=\"{name}\"[^>]*value=\"([^\"]*)\"").Groups[1].Value);
        using var saved = await client.PostAsync("/Forecast?handler=Save", new FormUrlEncodedContent(new Dictionary<string, string> {
            ["__RequestVerificationToken"] = Field(initial, "__RequestVerificationToken"),
            ["FromMonth"] = "1", ["ToMonth"] = "12", ["Gross"] = "12345678", ["ProfileName"] = "Tên ban đầu"
        }));
        saved.EnsureSuccessStatusCode();
        var editor = await saved.Content.ReadAsStringAsync();
        var id = Field(editor, "ProfileId");
        Assert.NotEmpty(id);
        Assert.Matches("<details[^>]*class=\"profile-rename\"[^>]*>[\\s\\S]*aria-label=\"Đổi tên hồ sơ\"", editor);
        using var renamed = await client.PostAsync("/Forecast?handler=Rename", new FormUrlEncodedContent(new Dictionary<string, string> {
            ["__RequestVerificationToken"] = Field(editor, "__RequestVerificationToken"), ["ProfileId"] = id,
            ["Revision"] = Field(editor, "Revision"), ["NameVersion"] = Field(editor, "NameVersion"),
            ["ProfileName"] = "Tên mới", ["FromMonth"] = "1", ["ToMonth"] = "12", ["Gross"] = "99999999"
        }));
        var response = WebUtility.HtmlDecode(await renamed.Content.ReadAsStringAsync());
        Assert.True(renamed.IsSuccessStatusCode, response);
        Assert.Contains("Tên mới", response);
        Assert.Contains("99999999", response);
        var reopened = WebUtility.HtmlDecode(await client.GetStringAsync("/Forecast?id=" + id));
        Assert.Contains("Tên mới", reopened);
        Assert.Contains("12345678", reopened);
        Assert.DoesNotContain("99999999", reopened);
        Assert.Contains("Bản lưu 1", reopened);
    }
    [Fact]
    public async Task Section_navigation_stays_in_the_posted_preview_document()
    {
        await using var host = await DemoHost.StartAsync();
        using var client = new HttpClient(new HttpClientHandler { UseCookies = true }) { BaseAddress = host.Address };
        var editor = await client.GetStringAsync("/Forecast");
        var fields = new Dictionary<string, string> {
            ["__RequestVerificationToken"] = Regex.Match(editor, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value,
            ["FromMonth"] = "1", ["ToMonth"] = "12", ["Gross"] = "12345678"
        };
        using var response = await client.PostAsync("/Forecast?handler=Preview", new FormUrlEncodedContent(fields));
        response.EnsureSuccessStatusCode();
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        var navigation = Regex.Match(html, "<nav\\b[^>]*>[\\s\\S]*?</nav>").Value;
        var document = new Uri(host.Address, "/Forecast?handler=Preview");
        var positions = new List<int>();
        foreach (Match link in Regex.Matches(navigation, "href=\"#([^\"]+)\""))
            positions.Add(Regex.Match(html, $"\\bid=\"{link.Groups[1].Value}\"").Index);
        Assert.Equal(3, positions.Count);
        Assert.Equal(positions.Order(), positions);
        Assert.True(html.IndexOf("id=\"nguoi-phu-thuoc\"", StringComparison.Ordinal) <
            html.IndexOf("id=\"bang-thang\"", StringComparison.Ordinal));
        Assert.True(html.IndexOf("id=\"bang-thang\"", StringComparison.Ordinal) <
            html.IndexOf("id=\"tong-quan\"", StringComparison.Ordinal));
        foreach (var section in new[] { "du-lieu", "nguoi-phu-thuoc", "tong-quan" })
        {
            var href = Regex.Match(navigation, $"href=\"([^\"]*#{section})\"").Groups[1].Value;
            Assert.NotEmpty(href);
            var destination = new Uri(document, href);
            Assert.Equal(document.PathAndQuery, destination.PathAndQuery);
            Assert.Contains($"id=\"{section}\"", html);
        }
    }

    [Fact]
    public async Task List_and_editor_are_separate_and_completeness_distinguishes_zero_from_missing()
    {
        await using var host = await DemoHost.StartAsync();
        using var client = new HttpClient(new HttpClientHandler { UseCookies = true }) { BaseAddress = host.Address };
        var empty = await client.GetStringAsync("/ho-so");
        Assert.Contains("Chưa có hồ sơ đã lưu", empty);
        Assert.DoesNotContain("<form", empty);
        Assert.Contains("href=\"/Forecast\"", empty);
        Assert.DoesNotContain("Mở hồ sơ để xem các mục của hồ sơ", empty);
        Assert.Contains("Công cụ tính tháng", empty);
        Assert.Contains("Sao lưu và khôi phục", empty);

        var ids = new List<string>();
        foreach (var complete in new[] { false, true })
        {
            var editor = await client.GetStringAsync("/Forecast");
            Assert.DoesNotContain("<table class=\"profiles-table\"", editor);
            var fields = new Dictionary<string, string> {
                ["__RequestVerificationToken"] = Regex.Match(editor, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value,
                ["FromMonth"] = "1", ["ToMonth"] = "12", ["Gross"] = "0"
            };
            for (var i = 0; i < 12; i++)
            {
                fields[$"Exceptions[{i}].Month"] = (i + 1).ToString();
                fields[$"Exceptions[{i}].Insurance"] = complete ? "0" : "";
                fields[$"Exceptions[{i}].Dependents"] = "0";
                fields[$"Exceptions[{i}].Withheld"] = "0";
            }
            using var response = await client.PostAsync("/Forecast?handler=Save", new FormUrlEncodedContent(fields));
            response.EnsureSuccessStatusCode();
            var reopened = await response.Content.ReadAsStringAsync();
            ids.Add(Regex.Match(reopened, "id=\"ProfileId\"[^>]*value=\"([^\"]+)\"").Groups[1].Value);
            Assert.NotEmpty(ids[^1]);
        }
        var list = WebUtility.HtmlDecode(await client.GetStringAsync("/ho-so"));
        var text = Regex.Replace(list, "<[^>]+>", " ");
        Assert.Contains("Đổi tên", text);
        Assert.Contains("Lưu tên", text);
        Assert.Contains("Thiếu dữ liệu", text);
        Assert.Contains("Đủ dữ liệu", text);
        Assert.DoesNotContain("lần lưu", text);
        Assert.DoesNotContain("Dữ liệu cần bổ sung", text);
        foreach (var id in ids)
        {
            Assert.DoesNotContain(id, text);
            var row = Regex.Match(list, $"<article class=\"profile-row\">(?:(?!</article>)[\\s\\S])*{id}(?:(?!</article>)[\\s\\S])*</article>").Value;
            Assert.Contains(id == ids[1] ? "Đủ dữ liệu" : "Thiếu dữ liệu", row);
        }
        Assert.Single(Regex.Matches(list, "class=\"button primary\""));
    }

    [Fact]
    public async Task Rename_error_summary_targets_the_dialog_name_field()
    {
        await using var host = await DemoHost.StartAsync();
        using var client = new HttpClient(new HttpClientHandler { UseCookies = true }) { BaseAddress = host.Address };
        var editor = await client.GetStringAsync("/Forecast");
        string Field(string html, string name) => WebUtility.HtmlDecode(Regex.Match(html, $"name=\"{name}\"[^>]*value=\"([^\"]*)\"").Groups[1].Value);
        using var saved = await client.PostAsync("/Forecast?handler=Save", new FormUrlEncodedContent(new Dictionary<string, string> {
            ["__RequestVerificationToken"] = Field(editor, "__RequestVerificationToken"),
            ["FromMonth"] = "1", ["ToMonth"] = "12", ["Gross"] = "12345678", ["ProfileName"] = "Hồ sơ lỗi liên kết"
        }));
        saved.EnsureSuccessStatusCode();
        var savedHtml = await saved.Content.ReadAsStringAsync();
        var id = Field(savedHtml, "ProfileId");
        var rename = await client.GetStringAsync("/ho-so?rename=" + id);
        using var invalid = await client.PostAsync("/ho-so?handler=Rename", new FormUrlEncodedContent(new Dictionary<string, string> {
            ["__RequestVerificationToken"] = Field(rename, "__RequestVerificationToken"),
            ["Id"] = Field(rename, "Id"), ["NameVersion"] = Field(rename, "NameVersion"),
            ["ProfileName"] = new string('x', 101)
        }));
        var html = await invalid.Content.ReadAsStringAsync();
        Assert.True(invalid.IsSuccessStatusCode);
        Assert.Contains("id=\"ProfileName\"", html);
        Assert.Contains("<label for=\"ProfileName\">", html);
        Assert.Contains("href=\"#ProfileName\"", html);

        using var conflict = await client.PostAsync("/ho-so?handler=Rename", new FormUrlEncodedContent(new Dictionary<string, string> {
            ["__RequestVerificationToken"] = Field(rename, "__RequestVerificationToken"),
            ["Id"] = Field(rename, "Id"), ["NameVersion"] = "-1",
            ["ProfileName"] = "Tên chưa được lưu"
        }));
        var conflictHtml = await conflict.Content.ReadAsStringAsync();
        Assert.True(conflict.IsSuccessStatusCode);
        Assert.Contains("Không thể đổi tên", WebUtility.HtmlDecode(conflictHtml));
        Assert.Contains("href=\"#ProfileName\"", conflictHtml);
        Assert.Contains("<label for=\"ProfileName\">", conflictHtml);
        Assert.Contains("id=\"ProfileName\"", conflictHtml);
        Assert.Contains("Tên chưa được lưu", WebUtility.HtmlDecode(conflictHtml));
        var listAfterConflict = WebUtility.HtmlDecode(await client.GetStringAsync("/ho-so"));
        Assert.Contains("Hồ sơ lỗi liên kết", listAfterConflict);
        Assert.DoesNotContain("Tên chưa được lưu", listAfterConflict);
    }
}
