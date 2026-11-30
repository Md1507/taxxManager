# Bảng xem trước 12 tháng — kiểm tra ngày 29/11/2026

Đã chỉnh recipe trong `site.css`: giảm padding dọc, nhãn trong bảng còn 13 px, bỏ hình trạng thái trong riêng bảng và căn nút Sửa với header. Nhãn và màu vẫn lấy từ partial dùng chung; không sửa dữ liệu hay handler.

## Quan sát trên fixture synthetic

Các ảnh `month-preview-visual/before-{1440,390,320}.png` và `after-{1440,390,320}.png` được chụp bằng Orca trên cùng hồ sơ synthetic `0125d755-e3c7-4135-943e-799c28ce4014`. Đã xem trực tiếp ảnh 1440 và 320 sau: bảng gọn hơn; màn hình hẹp vẫn cuộn ngang, không giấu cột. DOM đo 12 hàng, 48 nhãn; hàng đầu 66 → 53 px, nút Sửa 44 × 44 px. Ảnh chỉ ghi viewport.

**Giới hạn quan trọng:** tab sau là một bản app đã tải với stylesheet mới nhưng HTML thiếu câu “Nguồn dữ liệu do bạn nhập chưa được xác minh” có trong `_ForecastMonths.cshtml` hiện tại và trong ảnh trước. Do đó cặp ảnh không phải bằng chứng so sánh cùng bản HTML; chưa xác nhận được app build từ toàn bộ mã hiện tại. Không dùng ảnh sau để kết luận nguồn còn hiển thị hoặc nghiệm thu tiêu chí. Host thử nghiệm mở lại cùng kho synthetic không mở cổng trong thời gian kiểm; host do lượt này tạo đã dừng.

Màu tính theo sRGB trên nền trắng: Actual `#246647` 6,85:1, Planned `#365C85` 6,94:1, Assumed `#895600` 6,19:1. Đây là phép tính màu, không thay thế kiểm trực quan đủ ba trạng thái trên bản build mới. Focus bằng gọi `focus()` không khớp `:focus-visible`, nên chưa chứng minh viền focus bàn phím.

## Kiểm thử và phần còn thiếu

`dotnet test tests/TaxManager.Web.Tests --no-build --no-restore --filter 'FullyQualifiedName~ThemeSampleBlackBoxTests|FullyQualifiedName~Default_submit_previews_without_removing_a_period' --verbosity minimal`: 14/14 đạt, dùng binary có sẵn; chưa chứng minh bản build mới. `git diff --check -- src/TaxManager.Web/wwwroot/site.css` không báo lỗi khoảng trắng.

Chưa có ảnh sau từ build hiện tại, kiểm focus bàn phím và trạng thái Planned/Assumed thực, hoặc kiểm Enter trực tiếp sau thay đổi. Các phần AC-3 của phiếu cha vẫn thiếu như báo cáo đợt 0: zoom trình duyệt 200% thật, no-JS, che input/focus khi cuộn, menu tại thanh hành động, nguồn/giới hạn ở các màn liên quan, và đối chiếu trực quan panel/ghi chú. Không chạy lại benchmark hay toàn bộ test; không coi các ảnh cũ là bằng chứng mới cho các phần còn thiếu.

## Lượt tiếp tục — icon và bản build hiện tại

Hai thao tác dùng SVG bút chì và mắt, `aria-label` và `title` chỉ rõ tháng; không gạch chân, mỗi vùng đo 44 × 44 px. “Thực tế” trong bảng dùng `--text-muted`, còn các trạng thái khác giữ màu và chữ. Partial trạng thái và nguồn/ngày/ghi chú không thay đổi.

Build `dotnet build src/TaxManager.Web/TaxManager.Web.csproj --no-restore --disable-build-servers -m:1 -p:UseArtifactsOutput=true -p:ArtifactsPath=D:/Project/taxxManager/.dotnet/ui-redesign-verification` đạt, 0 lỗi, 0 cảnh báo. Chạy DLL trong output đó với Development, `SyntheticDemo=true`, cùng `SyntheticStore`; HTTP và DOM xác nhận có câu nguồn chưa xác minh cùng `title` của hai icon trước khi chụp. Các ảnh `icons-{1440,390,320}.png` là bản này, cùng hồ sơ với ảnh trước. Đã xem ảnh desktop và 320: icon gọn, bảng mobile cuộn ngang. DOM có 12 hàng, 48 nhãn; hàng cao 53 px so với 66 px trước, hai vùng nhấn 44 × 44 px.

Tương phản sRGB trên nền trắng: Actual `#526057` 6,63:1; Planned `#365C85` 6,94:1; Assumed `#895600` 6,19:1. Fixture hiển thị Actual, hai màu còn lại được tính từ token, chưa chụp fixture có trạng thái hỗn hợp. Tab từ nút Sửa đến Chi tiết và Shift+Tab quay lại; Orca không kích hoạt `:focus-visible`, nên recipe cho hai nút còn hiển thị viền khi `:focus`. Đo viền 2 px, offset 4 px; ảnh `icons-focus-1440.png` cho thấy viền. Nhấn Enter từ Gross chuyển tới `?handler=Preview`, hiển thị bản xem trước chưa lưu; nhấn icon Sửa tháng 1 chuyển tới `?handler=SelectMonth#sua-thang`.

Test build mới: `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 -p:UseArtifactsOutput=true -p:ArtifactsPath=D:/Project/taxxManager/.dotnet/ui-redesign-verification --filter 'FullyQualifiedName~ThemeSampleBlackBoxTests|FullyQualifiedName~Default_submit_previews_without_removing_a_period' --verbosity minimal` đạt 14/14. Có hai cảnh báo analyzer xUnit2031 hiện hữu trong `ForecastPersistenceBlackBoxTests`; không sửa test đóng băng. `git diff --check` không báo lỗi khoảng trắng.

Các phần AC-3 của phiếu cha liệt kê ở trên vẫn chưa được xác nhận; lượt này không thay thế kiểm zoom trình duyệt thật hoặc no-JS và không kết luận AC-3 của phiếu cha đã đạt.

## Lượt tiếp tục — màu Thực tế

Theo phản hồi mới, bỏ quy tắc màu xám riêng của bảng để nhãn Actual dùng lại `--success` xanh lục trầm; kích thước nhãn, icon hành động và các trạng thái khác giữ nguyên. Trên cùng fixture và DLL build ở lượt trước, Orca đo màu thực tế `rgb(36, 102, 71)` (`#246647`), tương phản 6,85:1 trên nền bảng trắng; DOM vẫn có 48 nhãn, 24 icon hành động, hàng cao 53 px và câu nguồn chưa xác minh. Các ảnh mới `icons-green-top-{1440,390,320}.png` chụp đầu bảng; đã xem trực tiếp ảnh 1440 và 320. Ảnh `icons-green-{1440,390,320}.png` là các viewport được chụp thêm, trong đó ảnh 320 đang cuộn xuống. Các ảnh `icons-*` và số màu xám trong mục trước chỉ mô tả lượt trước.

Chỉ đổi CSS nên không build hoặc chạy lại 14 test đã đạt ở lượt trước theo yêu cầu; `git diff --check` không báo lỗi khoảng trắng. AC-3 của phiếu cha vẫn chưa được xác nhận.

## Lượt sửa responsive theo phản hồi mobile

Giữ một bảng và một bộ thao tác: tại 320/390 px mỗi hàng tháng là lưới hai cột, tháng và hai icon ở đầu, bốn chỉ tiêu cùng giá trị và trạng thái ở bên dưới. Không còn hướng dẫn vuốt ngang. Trên desktop bảng so sánh giữ nguyên. Đã giới hạn hai selector trạng thái mới vào `.monthly-preview .forecast-preview` để không đổi bảng báo cáo khác. HTML giữ row/column header và bổ sung role bảng khi CSS chuyển display; snapshot trợ năng Orca ở 320 cho thấy columnheader, rowheader và cell có tên chỉ tiêu, giá trị, trạng thái.

Ứng dụng build lại, chạy DLL trong `.dotnet/ui-redesign-verification` với cùng kho synthetic và hồ sơ `0125d755-e3c7-4135-943e-799c28ce4014`. Ảnh `responsive-{320,390,1440}.png` là bản mới; ảnh `icons-green-top-{320,390,1440}.png` là trước thay đổi mobile. Đã xem trực tiếp cả ba ảnh mới: từng tháng mobile đọc đủ bốn chỉ tiêu không kéo ngang, desktop vẫn thẳng cột. DOM đo 12 hàng, 48 nhãn, bốn chỉ tiêu và hai thao tác mỗi tháng. Ở 320: document 305 px, bảng/vùng bảng 273 px; ở 390: document 375 px, bảng/vùng bảng 343 px; ở 1440: document 1425 px, bảng 1036 px. Nhóm tháng cao 222 px ở mobile; hàng desktop 53 px. Nút đo 44 × 44 px; focus có outline 2 px, offset 4 px. Actual tính lại theo màu thực `#246647` trên trắng là 6,85:1; Planned `#365C85` 6,94:1 và Assumed `#895600` 6,19:1 theo token, fixture chỉ hiển thị Actual. Nguồn chưa xác minh vẫn hiện trên ảnh.

Sau kích hoạt SDK local, `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 -p:UseArtifactsOutput=true -p:ArtifactsPath=D:/Project/taxxManager/.dotnet/ui-redesign-verification --filter 'FullyQualifiedName~ThemeSampleBlackBoxTests|FullyQualifiedName~Default_submit_previews_without_removing_a_period' --verbosity minimal` đạt 14/14; có hai cảnh báo xUnit2031 có sẵn. `git diff --check` đạt. Không đổi frozen test, handler hay giá trị nhập. Chưa kiểm bằng screen reader thật; snapshot chỉ xác nhận cây trợ năng của Orca.

Các phần AC-3 phiếu cha ở mục trước vẫn còn thiếu, bao gồm zoom trình duyệt thật 200%, no-JS và kiểm che focus toàn diện; ảnh lần này không thay thế các kiểm đó.

## Lượt sửa lề và focus mobile

Ảnh phản hồi cho thấy viền xanh là outline của vùng bảng khi nhận focus bàn phím, không phải nội dung bị cắt. Trước sửa ở 320 px, Orca đo wrapper và bảng cùng x=16–289 px, padding 0, outline 2 px offset 4 px. Recipe mobile nay cho vùng bảng nền trắng và padding ngang 12 px, outline offset -2 px; giữ tabindex để vùng cuộn desktop tiếp tục dùng được bằng bàn phím. Icon vẫn giữ focus riêng, không đổi markup hoặc hooks.

Host synthetic khởi tạo chậm rồi mở thành công; đã reload app từ DLL hiện tại và CSS trên đĩa, cùng hồ sơ trước. Orca đo ở 320: viewport 320, document 305, wrapper x=16–289, bảng x=28–277; ở 390: viewport 390, document 375, wrapper x=16–359, bảng x=28–347. Cả hai có 12 hàng, 48 trạng thái, hai action ở hàng đầu, hàng cao 222 px, nền trắng, outline wrapper 2 px offset -2 px. Desktop 1440: document 1425, bảng rộng 1036, hàng 53 px, outline offset 4 px. Icon Sửa rộng 44 px, focus 2 px offset 4 px. Màu Actual `#246647` trên trắng 6,85:1 như phép đo lượt trước. Ảnh `gutter-focus-{320,390}.png`, `gutter-unfocused-{320,390}.png`, `gutter-icon-focus-{320,390}.png` và `gutter-focus-1440.png` chụp app sau reload; đã xem trực tiếp ảnh 320 và 390, chữ và số trong các vùng ảnh không bị cắt, viền icon hiện rõ.

Test hẹp `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 -p:UseArtifactsOutput=true -p:ArtifactsPath=D:/Project/taxxManager/.dotnet/ui-redesign-verification --filter 'FullyQualifiedName~ThemeSampleBlackBoxTests|FullyQualifiedName~Default_submit_previews_without_removing_a_period' --verbosity minimal`: 14/14 đạt. `git diff --check -- src/TaxManager.Web/wwwroot/site.css` không báo lỗi. Không có skill verify app riêng trong `.bint/skills`.

Các bằng chứng AC-3 của phiếu cha vẫn còn thiếu như mục trước: zoom trình duyệt thực 200%, no-JS, nguồn/giới hạn tại kết quả năm và tháng, menu tại thanh hành động, focus tại mọi vị trí cuộn và đối chiếu panel/ghi chú trực quan; chưa thể đưa số lượng đầy đủ cho các trường hợp này. Không kết luận AC-3 phiếu cha đạt.

## Lượt sửa trình bày nguồn và ghi chú

Giữ disclosure chung, tách mỗi tháng thành heading và mỗi khoản thành dòng giá trị cùng danh sách `dl` nhãn–giá trị. Nguồn trống hiển thị “Chưa bổ sung”; ghi chú trống không thêm hàng. Thưởng và giai đoạn người phụ thuộc cũng dùng cùng cách trình bày, giữ trạng thái, giá trị và ngày giờ Việt Nam. Các giá trị và điều kiện thiếu/0 giữ nguyên.

Build từ test hẹp mới, mở lại cùng kho synthetic và hồ sơ `0125d755-e3c7-4135-943e-799c28ce4014`. Ảnh `sources-{1440,390,320}.png` chụp disclosure mở; đã xem trực tiếp cả ba. DOM ghi 12 heading tháng, 48 nhóm khoản và 48 trạng thái trong bảng. Kích thước dòng chính 16 px, metadata 14 px; nhãn `#526057` trên nền thực `#f3f6f3` tương phản 6,09:1. Chiều rộng document lần lượt 1425/375/305 px so với viewport 1440/390/320. Tại 320, thử thay tạm nội dung nguồn trên DOM bằng chuỗi dài không có khoảng trắng: ô 189 px, scrollWidth 189 px, document 305 px; dữ liệu fixture không bị ghi lại. Fixture này không có thưởng hoặc giai đoạn người phụ thuộc nên ảnh không chứng minh trực quan hai nhóm đó.

`dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 -p:UseArtifactsOutput=true -p:ArtifactsPath=D:/Project/taxxManager/.dotnet/ui-redesign-verification --filter 'FullyQualifiedName~ThemeSampleBlackBoxTests|FullyQualifiedName~ForecastPersistenceBlackBoxTests' --verbosity minimal`: 29/29 đạt. `git diff --check` không báo lỗi khoảng trắng. Không có skill verify app riêng. Các giới hạn AC-3 phiếu cha nêu trên vẫn còn; không suy ra đã hoàn thành từ lượt kiểm này.

## Chẩn đoán cổng ForecastHttpTests

Đã trả `data-label` lương về `Lương`, khớp hợp đồng cũ và selector CSS; nhãn mobile do đó hiển thị “Lương”, header desktop vẫn là “Lương gross”. Test thiếu lương qua lại. Chạy test build output riêng với SDK local, `--no-restore --disable-build-servers -m:1 -p:UseArtifactsOutput=true -p:ArtifactsPath=D:/Project/taxxManager/.dotnet/ui-redesign-verification -p:BaseOutputPath=D:/Project/taxxManager/.dotnet/forecast-diagnosis/bin/`, lọc năm ForecastHttpTests được báo lỗi, ThemeSampleBlackBoxTests và Default_submit_previews_without_removing_a_period: 15/19 đạt, 4 lỗi. Cụ thể test lương thay đổi dừng ở dòng 395 vì `<table class="forecast-preview" role="table">` không khớp chuỗi cũ; test thời gian dòng 42 yêu cầu span gộp ghi chú/ngày; hai test thiếu/0 dòng 315, 334 yêu cầu chuỗi `Nguồn: ...` liền, trong khi nguồn là cặp `dt`/`dd`. Các assertion thiếu/0 trước đó đã chạy qua. Không có bằng chứng từ các lỗi này rằng giá trị đã bị mất; cũng không coi chúng là bằng chứng kiểm đầy đủ metadata. Test mục tiêu 13/13 và Enter 1/1 nằm trong 15 test đạt. Hai cảnh báo xUnit2031 đã có từ trước. Không chạy full, không chụp lại ảnh.

Đề xuất cụ thể để duyệt trước khi sửa test ngoài scope: thêm HTML parser AngleSharp vào project test và thay các assertion phụ thuộc cách tuần tự hóa HTML bằng kiểm DOM theo từng hàng/khoản; giữ các assertion hiện có về giá trị, thiếu/0 và thời điểm. Không sửa ThemeSampleBlackBoxTests. Diff dưới đây là đề xuất, **chưa áp dụng hoặc chạy**; cần restore package theo quy trình dự án. Test lương thiếu hiện đã qua, đề xuất tăng thêm kiểm theo hàng để chứng minh đúng tháng, không chỉ tìm chuỗi bất kỳ.

```diff
--- a/tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj
+++ b/tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj
@@
   <ItemGroup>
+    <PackageReference Include="AngleSharp" Version="1.2.0" />
     <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
--- a/tests/TaxManager.Web.Tests/Forecasting/ForecastHttpTests.cs
+++ b/tests/TaxManager.Web.Tests/Forecasting/ForecastHttpTests.cs
@@
+using AngleSharp.Dom;
+using AngleSharp.Html.Parser;
@@
 public sealed class ForecastHttpTests
 {
+    private static IDocument Dom(string html) => new HtmlParser().ParseDocument(html);
+    private static IElement Row(IDocument dom, int month) => Assert.Single(
+        dom.QuerySelectorAll("table.forecast-preview tbody tr"),
+        row => row.QuerySelector("th")?.TextContent.Trim() == $"Tháng {month}");
+    private static IElement Entry(IDocument dom, string title) => Assert.Single(
+        dom.QuerySelectorAll(".forecast-sources .forecast-source-entry"),
+        entry => entry.QuerySelector("p")?.TextContent.Trim() == title);
+    private static string Metadata(IElement entry, string label)
+    {
+        var term = Assert.Single(entry.QuerySelectorAll("dt"), dt => dt.TextContent.Trim() == label);
+        Assert.Equal("DD", term.NextElementSibling?.TagName);
+        return term.NextElementSibling!.TextContent.Trim();
+    }
@@ Repeated_preview_keeps_entry_time_for_unchanged_values
-        Assert.Matches("Bảo hiểm tháng 1: 0 đ[^<]*<span>[^<]*ghi chú mới[^<]*02/01/2026 11:05 giờ Việt Nam", thirdHtml);
+        var insurance = Entry(Dom(thirdHtml), "Bảo hiểm tháng 1: 0 đ");
+        Assert.Equal("ghi chú mới", Metadata(insurance, "Ghi chú"));
+        Assert.Equal("02/01/2026 11:05 giờ Việt Nam", Metadata(insurance, "Ngày nhập"));
@@ Preview_allows_unknown_base_salary_and_shows_known_months
         Assert.Contains("data-label=\"Lương\">Chưa nhập", html);
+        var dom = Dom(html);
+        Assert.Contains("30.000.000 đ", Row(dom, 1).QuerySelector("td[data-label='Lương']")!.TextContent);
+        Assert.Equal("Chưa nhập", Row(dom, 2).QuerySelector("td[data-label='Lương']")!.TextContent.Trim());
@@ Preview_distinguishes_missing_and_zero_dependents_and_withholding
-        Assert.Contains("Nguồn: Phiếu lương", html);
+        Assert.Equal("Phiếu lương", Metadata(Entry(Dom(html), "Khấu trừ tháng 1: 0 đ"), "Nguồn"));
@@ Preview_distinguishes_missing_and_zero_insurance_for_each_month
-        Assert.Contains("Nguồn: Phiếu bảo hiểm", html);
+        Assert.Equal("Phiếu bảo hiểm", Metadata(Entry(Dom(html), "Bảo hiểm tháng 1: 0 đ"), "Nguồn"));
@@ Preview_accepts_a_salary_change_during_the_year
-        var salaryTable = html[html.IndexOf("<table class=\"forecast-preview\">", StringComparison.Ordinal)..html.IndexOf("</table>", StringComparison.Ordinal)];
-        Assert.DoesNotContain("Chưa nhập", string.Join("", Regex.Matches(salaryTable, "data-label=\"Lương\">([^<]+)").Select(m => m.Groups[1].Value)));
+        var dom = Dom(html);
+        Assert.Equal(12, dom.QuerySelectorAll("table.forecast-preview tbody tr").Length);
+        for (var month = 1; month <= 12; month++)
+        {
+            var salary = Row(dom, month).QuerySelector("td[data-label='Lương']");
+            Assert.NotNull(salary);
+            Assert.Contains(month <= 6 ? "20.000.000 đ" : "30.000.000 đ", salary.TextContent);
+            Assert.DoesNotContain("Chưa nhập", salary.TextContent);
+        }
```

Đề xuất giữ các assertion ngày cũ/mới ở đầu test thời gian, và các assertion tháng 1/2 thiếu khác 0 ở hai test còn lại. Đây là phạm vi cần quyền sửa test và project test; chưa được phép theo constraint lượt này. Cổng full còn đỏ, không xác nhận lại tiêu chí hoàn thành từ lần chạy này. [k:01M8F49W9Q99372V01ZZBZV6NK]

## Lượt áp dụng diff test đã duyệt

Người dùng đã cho phép mở rộng scope hai tệp test và áp dụng diff ở trên, kể cả AngleSharp 1.2.0. Các assertion mới chọn hàng tháng và cặp nhãn–giá trị trong DOM, giữ các kiểm tra thời gian, nguồn, ghi chú, thiếu khác 0 và thêm kiểm tra lương theo 12 tháng. Không sửa ThemeSampleBlackBoxTests.

Restore ban đầu trong sandbox thất bại NU1301 do kết nối NuGet bị từ chối; restore lại ngoài sandbox thành công. NuGet báo **NU1902: AngleSharp 1.2.0 có lỗ hổng mức trung bình** [GHSA-pgww-w46g-26qg](https://github.com/advisories/GHSA-pgww-w46g-26qg); đây là dependency test được người dùng chỉ định. Có NU1900 cho Web/Data do không lấy được dữ liệu kiểm tra lỗ hổng, không coi đây là kiểm tra bảo mật thành công.

Chạy lại cùng filter năm ForecastHttpTests, ThemeSampleBlackBoxTests và Default_submit_previews_without_removing_a_period, dùng `--no-restore --disable-build-servers -m:1 -p:UseArtifactsOutput=true -p:ArtifactsPath=D:/Project/taxxManager/.dotnet/ui-redesign-verification -p:BaseOutputPath=D:/Project/taxxManager/.dotnet/forecast-diagnosis/bin/`: **19/19 đạt**. Có hai cảnh báo xUnit2031 đã tồn tại. Không chạy full theo chỉ dẫn; orchestrator chạy cổng sau khi worker dừng. Không chụp lại ảnh hoặc kiểm lại UI đã qua.

## Cập nhật dependency kiểm DOM

Đổi dependency test AngleSharp từ 1.2.0 sang **1.11.0** theo quyết định bảo mật mới; giữ nguyên các assertion DOM đã duyệt và test mục tiêu đóng băng. Restore bằng SDK local 10.0.404, cache `.dotnet/nuget-packages`, cùng `UseArtifactsOutput`, `ArtifactsPath` và `BaseOutputPath` ở trên thành công sau khi chạy ngoài sandbox; lần trong sandbox không tải được package vì kết nối NuGet bị từ chối. Restore vẫn cảnh báo NU1900 cho Web/Data do không lấy được dữ liệu audit; không xem đó là kiểm tra bảo mật thành công.

Chạy `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 -p:UseArtifactsOutput=true -p:ArtifactsPath=D:/Project/taxxManager/.dotnet/ui-redesign-verification -p:BaseOutputPath=D:/Project/taxxManager/.dotnet/forecast-diagnosis/bin/ --filter 'FullyQualifiedName~ForecastHttpTests|FullyQualifiedName~ThemeSampleBlackBoxTests|FullyQualifiedName~Default_submit_previews_without_removing_a_period' --verbosity minimal`: **40/40 đạt**, gồm toàn bộ ForecastHttpTests, test mục tiêu và Enter Preview. Build có hai cảnh báo xUnit2031 sẵn có và NU1900 nêu trên. Không chạy full, không kiểm lại ảnh; cổng đầy đủ do orchestrator thực hiện và AC-3 phiếu cha vẫn chưa được kết luận.
