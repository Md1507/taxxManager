# Báo cáo duyệt UI — bảng xem trước 12 tháng

Kết luận: tự kiểm triển khai; còn giới hạn nghiệm thu nêu dưới đây. Phạm vi `/Forecast`, bảng tháng và Xem/Sửa; Hallmark app và rubric Impeccable, critique tuần tự bởi cùng implementer, không phải review độc lập.

## Build và dữ liệu

- HEAD `8c25aadd5fadab76526a339190b39a7e1733013e`, kèm diff bảng, CSS, assertion và feedback trong cây. Build helper ReviewHost với SDK local, `-p:ArtifactsPath=TEMP/monthly-qa-20261214 -p:NuGetAudit=false -m:1`: 0 warning, 0 error; Web DLL SHA-256 `56D0FABFF77B4F5ABA1A39F32E6248223F82CC22689D4AF3E1330024D9CC5452`. CSS được phục vụ từ source hiện tại; ảnh sau sửa lấy từ host này.
- Host synthetic riêng `http://127.0.0.1:5094/Forecast`, tab Orca riêng; không dùng kho hay tab người dùng. Fixture: gross 30.000.000 tháng 1 Actual, 2 Planned, 3 Assumed (ghi chú QA current input); bảo hiểm/phụ thuộc/khấu trừ 0 ở tháng 1–3, tháng 4 khấu trừ thiếu. Nhập fixture bằng form, gửi Preview. Ảnh trong `monthly-table-compact/`: `desktop-1440-fix.png`, `mobile-390-fix.png`, `mobile-320-fix.png`. Orca 1.4.257, viewport emulation, không phải thiết bị thật.
- Baseline review trước tại 800 cho thấy grid min-content ép số; ảnh cũ không dùng chứng minh bản mới. Không có dark theme trong sản phẩm; không giả lập màu.

## Critique trước detector

Người dùng quét số theo tháng, tìm khoản thiếu rồi xem nguồn hoặc sửa. Ba giá trị giống nhau cùng trục, nhãn ngoại lệ là chữ nhẹ hơn; Actual vẫn có trong cây trợ năng. Cảnh báo chưa xác minh ở đầu, nguồn/ngày/ghi chú trong chi tiết. Trên mobile mỗi tháng có hai cột và hai hành động ở cuối; đã xem ảnh 1440 và 320. Hai câu báo ngoại lệ tháng vẫn hiện vì fixture có xung đột; chúng chiếm thêm chiều cao nhưng không loại bỏ thông tin. Mức độ dễ đọc và hành động được đánh giá trong phạm vi ảnh và thao tác nêu dưới, chưa phải toàn ứng dụng. Các nhóm heuristic về trạng thái, ngôn ngữ, quyền kiểm soát, nhất quán, ngăn lỗi, nhận biết, hiệu quả, phân cấp, phục hồi và hướng dẫn được đối chiếu trong phạm vi bảng; không suy ra các luồng khác đạt.

## Audit và ma trận bằng chứng

| Viewport | Kết quả trên cùng fixture |
|---|---|
| 1440 × 900 | Bảng 1036px; hàng 45px; mép phải gross Actual/Planned/Assumed đều 584,5703px. Inter; số 0 rõ; Xem/Sửa icon. Ảnh desktop. |
| 1024 × 900 | Bảng 961px, hàng 45px; ba mép phải đều 281,0703px. Gap Giả định–số 2,445px, Dự kiến–số 6,523px; không chồng trong fixture. |
| 800 / 769 × 900 | Container query chuyển sang thẻ hai cột; bảng 713 / 682px; document scrollWidth 785 / 754 nhỏ hơn viewport; không ép số khỏi cột ở fixture. |
| 390 / 320 × 900 | Thẻ hai cột; bảng client/scroll 319 / 319 và 249 / 249; document scrollWidth 375 / 305. Ảnh mobile tương ứng. Ở 320 hai nút rộng 116,5px, cao 44px, gap 16px, không viền; tên truy cập đúng tháng. |

Snapshot truy cập có 48 vùng trạng thái; ba gross được đọc kèm Thực tế, Dự kiến, Giả định; tháng 4 khấu trừ Chưa nhập khác 0. Click Xem tháng 3 đến `PreviewMonth#chi-tiet-thang-3`, chi tiết mở, hiện số, Giả định, ghi chú và ngày; ProfileId rỗng. Click Sửa tháng 3 đến `SelectMonth#sua-thang`, giữ gross và ghi chú, SelectedMonth=3. Enter từ ô gross đến Preview, còn 12 hàng và giá trị tháng 3. Từ vùng bảng nhấn Tab tới Xem tháng 1: document.hasFocus=true, focus-visible=true, outline xanh 2px. Test HTTP riêng bên dưới kiểm bản lưu/revision, không coi browser draft là kiểm bản lưu.

Chưa kiểm zoom trình duyệt thực 200%, JS tắt thật, thiết bị touch, screen reader, lỗi form đầy đủ và mọi màn dùng CSS chung; viewport emulation không chứng minh touch. Không gán điểm cho các chiều accessibility, performance, theming, responsive, integrity vì bằng chứng chưa đủ toàn phạm vi. Không benchmark: không đổi đường tính nóng.

## Công cụ và phát hiện

- Sàn b-ui: `sh .agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/wwwroot/site.css` chạy thành công qua quyền được cấp, 1 tệp. Bảng output: F1=1, R0=3, R5=3; F2/F3/F4/F4b/F5/F6/F11 và R1/R2/R3/R6/R9/R10/R14/R15/R17/R18 đều 0. F1 là `repeat(3)` CSS, không phải số liệu; R5 là comment stamp; R0 là literal Google sign-in và QR có sẵn ngoài bảng. Razor không thuộc đuôi được scanner hỗ trợ. Các luật chỉ đọc F9/F10/F12–F15, R4/R7/R8/R11–R13/R16 không được script quét; chưa kết luận toàn bộ sàn qua.
- Hallmark sloplint 2.0 static `--scope app --genre modern-minimal`: 7 FAIL, 2 WARN, 1 NOTE trên stylesheet chung: màu/font Google và QR ngoài bảng; hai sticky top thuộc context khác nhau cần kiểm render, justify theo quy ước dự án và recipe panel cần xét ngữ cảnh. Không scan Razor/render; không nhận đây là pass. Impeccable detector chưa chạy; rubric thủ công không phải detector pass.
- Test hẹp với ArtifactsPath riêng và NuGet cache: `Preview_allows_unknown_base_salary_and_shows_known_months`, `Default_submit_previews_without_removing_a_period`, `Month_draft_submit_keeps_current_input_and_saved_link_opens_separately`: 3/3 qua; hai cảnh báo xUnit2031 ở test persistence ngoài thay đổi. Check-5 hoàn tất sau lượt trước: Core 209, Data 340, Web 354 qua và EF không có thay đổi model. Check-6 không qua: Web 209/354, 145 lỗi `CryptographicException: Access denied` khi nạp chứng thư test tại `X509CertificateLoader.LoadPkcs12`. Gọi check qua quyền được cấp vẫn nhận kết quả cache check-6; không coi check-5 là kiểm ảnh/báo cáo thêm sau đó.

Finding cũ: assertion thiếu đã qua test hẹp; nhãn mobile và căn 800 đã kiểm trên build này; báo cáo/ảnh đã bổ sung, nhưng dark không có và zoom/JS/touch/screen reader còn thiếu như trên. Không khẳng định toàn bộ AC đã đạt khi thiếu các phép kiểm tương ứng. Giữ nguyên frozen tests và thay đổi ngoài phiếu; không chỉnh logic thuế hoặc theme.

## Bàn giao

Review độc lập và Bint verify còn cần chạy. Kiểm thêm zoom thật 200%, JS tắt, touch/screen reader và bản lưu trên browser nếu cần nghiệm thu đầy đủ. Không thay zoom hoặc cấu hình JS của người dùng; đã đóng đúng tab và dừng host QA do lượt này tạo.

## Bổ sung phiếu 01M9TEZCZW7ZPPYBTSQBSCA14A

Kết luận: **thiếu bằng chứng**. Tự kiểm của implementer theo Hallmark phạm vi app và rubric Impeccable; không phải review độc lập. HEAD và diff nền như trên; CSS đã thay sau bộ ảnh cũ nên ảnh, số đo và kết quả tương tác cũ không nghiệm thu thay đổi này. Không có build, host, fixture, route hoặc ảnh mới: runner bước này cấm mở trình duyệt, dù phiếu cho phép QA Orca. Đây là mâu thuẫn chỉ dẫn, không phải kết luận máy thiếu trình duyệt hay lệnh browser bị từ chối.

Hợp đồng thiết kế: người dùng đối chiếu giá trị và trạng thái trong bảng 12 tháng, dùng Xem/Sửa để thao tác; giữ phân biệt thiếu, 0, Actual, Planned và Assumed. Trên bảng, nhãn và số có thể xuống hai dòng khi tổng độ rộng không vừa; số neo về mép phải. Thẻ hẹp giữ hai cột và thứ tự nội dung hiện có. Giữ token, Inter và màu xanh, tránh thêm panel hoặc ghi chú.

Critique trước detector dựa trên finding vòng 4: hai trạng thái ngoại lệ chồng số tại 970 và 1024 với cả ba cột tiền; cách sửa dùng flex wrap theo nội dung mỗi ô thay giả định hai track luôn đủ chỗ. Chưa quan sát bản sửa nên chưa kết luận về phân cấp, mật độ, trạng thái hệ thống, hành động, bàn phím hoặc khả năng đọc. Không chấm năm chiều accessibility, performance, theming, responsive, implementation integrity khi chưa đủ bằng chứng.

| Kiểm tra | Kết quả |
|---|---|
| 1440, 1200, 1100, 1024, 970, 930, 900, 800, 769, 390, 320 và hai phía breakpoint | Chưa kiểm render, chưa có ảnh hoặc phép đo build mới. |
| 48 trạng thái, thiếu/0, Xem/Sửa, Enter, mobile không tràn | Chưa kiểm trên app thật sau sửa. |
| Zoom thực 200%, JS tắt, touch, screen reader | Chưa kiểm. |

Sàn `sh .agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/wwwroot/site.css`: quét 1 tệp; bảng tóm tắt thật: F1 1; F2/F3/F4/F4b/F5/F6/F11 0; R0 3; R1/R2/R3 0; R5 3; R6/R9/R10/R14/R15/R17/R18 0. F1 là `repeat(3)` tại dòng 259, không phải số liệu; R0 là màu Google sign-in và QR có sẵn, ngoài phần sửa; R5 là chú thích stamp hiện có, không phải nội dung giao diện. Phần CSS sửa không tạo điều khiển, hình, motion hay màu mới; F10 và kiểm tràn thực chưa được xác nhận bằng render. F9, F12–F15, R4, R7, R8, R11–R13, R16 không được script quét. Hallmark sloplint và Impeccable detector chưa chạy cho thay đổi này; không coi rubric là detector pass.

Test hẹp với SDK local, `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --filter "FullyQualifiedName~Preview_allows_unknown_base_salary_and_shows_known_months|FullyQualifiedName~Default_submit_previews_without_removing_a_period|FullyQualifiedName~Month_draft_submit_keeps_current_input_and_saved_link_opens_separately" -m:1 -p:ArtifactsPath=<.dotnet/monthly-table-build> -p:NuGetAudit=false`: 3/3 qua, hai cảnh báo xUnit2031 có sẵn trong ForecastPersistenceBlackBoxTests. Test HTTP không đo bố cục trình duyệt.

Bàn giao: tạo host synthetic riêng bằng build mới, mở `/Forecast`, nhập tháng 1 Actual, tháng 2 Planned, tháng 3 Assumed với gross 30.000.000, bảo hiểm 3.000.000, khấu trừ 30.000.000; Preview rồi chụp và đo mép trạng thái/số ở các viewport của phiếu. Kiểm chiều cao hàng 1440, 48 trạng thái và dữ liệu thiếu/0; kiểm hai cột mobile, Xem/Sửa và Enter giữ dữ liệu. Ghi build, fixture, viewport và ảnh mới; không dùng ảnh cũ thay thế. Bint chịu trách nhiệm cổng verify; không chạy trùng tại bước này.

## QA tiếp nối 01M9TFGTEYQXP7JWJXKZ2ZE8HW

Lượt này thay thế trạng thái chưa kiểm của mục trên. Tự kiểm implementer, chưa phải review độc lập. Orca 1.4.257 runtime `18ed6fba-cbac-40b2-b704-00daffa9bfed` reachable qua quyền được cấp; `orca status --json` trong sandbox trả `runtime_access_denied` / `Permission denied connecting to Orca (EPERM)`. Không sửa ACL. Build helper mới `dotnet build .../taxx-01M9TFG-qa/ReviewHost.csproj -m:1 -p:ArtifactsPath=.../taxx-01M9TFG-qa/artifacts -p:NuGetAudit=false --ignore-failed-sources`: 0 lỗi, 0 cảnh báo; Web DLL SHA-256 `51EFE08BCB5A241275BAF5BC98D41750346E6B2424E926450DA5E65778C6D47C`, CSS SHA-256 `7EF1BE3B86C94BA50F816B305182B3C41FFEA26476B9E30C0D8E523696A05F47`. Host synthetic riêng `http://127.0.0.1:5197/Forecast`, nguồn CSS hiện tại; tab riêng. Fixture nhập vào form, submit Preview thật: tháng 1 Actual, 2 Planned, 3 Assumed; mỗi tháng gross 30.000.000, bảo hiểm 3.000.000, khấu trừ 30.000.000, phụ thuộc 0; tháng 4 thiếu. Trường ẩn tháng 2–3 được điền bằng DOM và tháng 3 có lý do; không coi đây là kiểm nhập tay toàn bộ form.

Ảnh đã xem: [1440](monthly-table-compact/qa-flex-1440.png), [1024](monthly-table-compact/qa-flex-1024.png), [970](monthly-table-compact/qa-flex-970.png), [390](monthly-table-compact/qa-flex-390.png), [320](monthly-table-compact/qa-flex-320.png). Ở 970 và 1024 nhãn tự xuống dòng khi cần, số giữ trục, không thấy chồng; mobile giữ hai cột. Đo DOM ba hàng × ba cột tiền: diện tích giao bounding rectangles nhãn/số bằng 0 tại 1440, 1200, 1100, 1024, 970, 930, 900, 800, 769, 390, 320 và 943/944, 1183/1184. Tại 1024 mép phải Actual/Planned/Assumed lần lượt giống nhau cho từng cột: gross 281,07; bảo hiểm 454,05; khấu trừ 771,17 px, đều bằng mép nội dung ô. Tại 970 tương ứng 265,95 / 429,21 / 728,52 px. Tại 1440 tương ứng 584,57 / 771,05 / 1112,92 px; hàng Actual cao 45px. 1200 bảng 897px, 1100 thẻ; 1024 bảng 961px, 970 bảng 907px; 930/900/800/769/390/320 thẻ. Container 880px chuyển tại viewport 943/944 và 1183/1184 tùy sidebar. Document scrollWidth tại 390/320 là 375/305px; không cuộn ngang ở hai viewport này.

Snapshot accessibility hiển thị đủ tên trạng thái ở 12 ô đầu, Actual nằm trong `visually-hidden`; tháng 4 `Chưa nhập` khác số 0 ở phụ thuộc tháng 1. Một lượt Preview bổ sung 9 tháng synthetic có đủ 48 trạng thái: 16 Thực tế, 16 Dự kiến, 16 Giả định. Xem tháng 3 mở `PreviewMonth#chi-tiet-thang-3`, chi tiết mở và còn lý do giả định; Sửa tới `SelectMonth#sua-thang`, chọn tháng 3 và giữ ba số cùng ghi chú. Focus ô gross và nhấn Enter bằng Orca tới `handler=Preview`, giữ 12 hàng và dữ liệu tháng 3. Các test HTTP 3/3 của lượt trước vẫn là bằng chứng bổ sung, không đo bố cục.

Chưa kiểm zoom thật 200%, JS tắt, touch thiết bị thật hoặc screen reader; viewport giả lập và snapshot accessibility không thay thế các kiểm tra đó. Không benchmark và không chạy lại full verify; Bint điều phối. Ảnh mới có thể làm affected-test nới scope [k:01M8F671GP7FD4E6G4CVEW6E7R], không suy ra test toàn bộ đã qua. Review độc lập còn lại.
