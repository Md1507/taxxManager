# Mẫu Đ0: bằng chứng bổ sung ngày 09/12

**Chưa đủ để chốt theme.** Lượt này chỉ bổ sung ảnh đầu trang và kiểm tra khả năng mở lại dữ liệu; không thay mã sản phẩm, không nhân rộng đợt 1–4. Báo cáo này bổ sung, không thay thế ma trận còn thiếu trong `2026-12-08-ui-theme-d0-qa-5199.md`.

## Build và dữ liệu

Source HEAD `50f1bd363099c2b5313220230eb3f0fb7a9f55ee`, không có diff tracked trước lượt; các tệp untracked của phiên khác được giữ nguyên. Host `TEMP/taxx-d0-qa-host-5199/host.csproj` tham chiếu project Web, build bằng SDK local với `dotnet build ... --no-restore -p:UseSharedCompilation=false -m:1`: 0 lỗi, 0 cảnh báo. SHA-256 Web DLL trong host `125C84E08393F9410B81B8515D3BB18011B048DE6F50E6FECA2321F0D8BF3A7A`; `site.css` `40E6D602D0F977F47EEFD4B3B180E6E5C15D429B14C562F0ABDF6033B0872CC8`, `tokens.css` `00765CC8D9239D3066C8A9C5447622FE9C80E2C7749D984671FB69FFB111AF7B`, `workspace.js` `E6C75A4105A210339E71B5884166FDB106B35C7BF64EC65753DB6EE02828E62A`. Asset lấy trực tiếp từ cây tại thời điểm chụp, không phải bản đóng băng.

Host chạy từ `D:/Project/taxxManager` với `SyntheticDemo=true`, `SyntheticStore=C:/Users/LENOVO/AppData/Local/Temp/taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c`, lệnh `.dotnet/dotnet.exe TEMP/taxx-d0-qa-host-5199/bin/Debug/net10.0/host.dll`; cổng 5199. Chạy từ TEMP trước đó trả HTTP 500 `Key ring must be outside protected directories`, vì thư mục làm việc bị coi là thư mục bảo vệ chứa khóa; chạy từ dự án trả HTTP 200. Không tạo lại marker hoặc khóa. Hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, revision 1, record `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`.

## Ảnh sau, 390 × 900 CSS px

Ảnh Orca là trạng thái thường ở đầu trang, không phải cặp trước/sau, không kiểm zoom trình duyệt hoặc toàn bộ nội dung ngoài khung nhìn:

- [Hồ sơ](ui-theme-d0/2026-12-09-qa-profiles-390.png): `/ho-so`.
- [Editor](ui-theme-d0/2026-12-09-qa-editor-390.png): `/Forecast?id=2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`.
- [Tháng 1](ui-theme-d0/2026-12-09-qa-month-390.png): `/ho-so/2bea6b3b-aafb-4a9f-b246-8faf3d0434a7/thang/1?revision=1`.
- [Lịch sử và kết quả năm](ui-theme-d0/2026-12-09-qa-annual-390.png): `/ForecastAnnualHistory?id=2bea6b3b-aafb-4a9f-b246-8faf3d0434a7&record=0d1f2160-ecb7-42d9-aed4-51fad8a5b827`.

Cây truy cập của tháng 1 có số thuế 950.000,00 đ, kỳ áp dụng, cảnh báo nguồn Unverified và giới hạn phạm vi; cây truy cập năm có nghĩa vụ 11.400.000,00 đ, độ phủ nghĩa vụ 4/12 và khấu trừ 10/12. Sự hiện diện trong cây không chứng minh các thông tin đều nằm trong viewport hoặc không bị che khi cuộn. Ảnh tháng cho thấy đoạn giải thích khá dài trên điện thoại; cần xem cùng các phần còn lại trước khi quyết định thay đổi mật độ.

## Kiểm tra và giới hạn

Orca trong sandbox trả `runtime_access_denied` / `EPERM`; `orca status --json` ngoài sandbox trả `runtime.reachable=true`. Tab riêng đã được dùng. Tại hồ sơ 390, `orca keypress --key Tab` chuyển `activeElement` tới “Đến nội dung”, nhưng `document.hasFocus()` và `:focus` đều false: không coi đó là bằng chứng focus bàn phím [k:01M98MC8HDMHYC9MC3QNJE7QPG]. Cần kiểm bằng cửa sổ thực nhận focus. Không kết luận lỗi CSS từ phép thử này.

Test đóng băng `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-build --no-restore --filter FullyQualifiedName~ThemeSampleBlackBoxTests` qua 13/13. `goal-9.log` trước lượt build thành công, Core 209 và Data 340 qua, Web dừng vì `Test host process crashed` sau 192 test; test riêng xanh không xác định nguyên nhân crash hoặc thay thế cổng đầy đủ. Benchmark cũ không chạy lại.

Còn thiếu cặp ảnh trước/sau cùng fixture và build xác định, 320/1440, zoom trình duyệt thực 200% trên các màn còn thiếu, focus/error/missing, Tab/Shift+Tab, menu và Enter nhiều giai đoạn, tắt JavaScript thật, đếm trạng thái hiển thị và tương phản đầy đủ. Chưa có cơ sở ghi AC-1–4 đạt. Attribution ba tài liệu đầu vào vẫn là finding lịch sử chưa xử lý; không sửa tài liệu hoặc state để che finding. Theme vẫn chờ người dùng xem và quyết định.
