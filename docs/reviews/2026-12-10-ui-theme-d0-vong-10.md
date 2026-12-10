# Bổ sung bằng chứng mẫu Đ0 — vòng 10

**Kết luận: thiếu bằng chứng để chốt mẫu.** Đây là tự kiểm, không thay review độc lập. Giữ Inter, 12 màu và luồng nghiệp vụ hiện có; người dùng chưa duyệt thẩm mỹ và chưa nhân rộng đợt 1–4.

## Build và dữ liệu

HEAD `c36687911b566743ea71fca3443aa7fbe0711b88`. Khi build có diff chưa commit của phiên khác ở `BasisView.cs`, `ForecastMonth.cshtml`, `_ForecastBasis.cshtml`, `_LegalSources.cshtml` và `ForecastMonthHttpTests.cs`; không sửa hay hoàn tác chúng. Build host `TEMP/taxx-d0-qa-host-5199/host.csproj` bằng SDK local, `dotnet build --no-restore -p:UseSharedCompilation=false -m:1 -o TEMP/taxx-d0-v10-build`: thành công, 0 lỗi, 0 cảnh báo. Web DLL SHA-256 `588AC3126691FE2BD08B61EBCD253CA8F6D42AEA37D22B5DEB305982D683BC4A`; site.css `30D37BC4FC3BD150839EC1F8C2A4BDF0E7F2F0A8E85D522D357DD88A7D9B2024`, tokens.css `00765CC8D9239D3066C8A9C5447622FE9C80E2C7749D984671FB69FFB111AF7B`, workspace.js `E6C75A4105A210339E71B5884166FDB106B35C7BF64EC65753DB6EE02828E62A`. Asset được phục vụ từ cây làm việc, không phải bản đóng băng độc lập.

Mở host từ thư mục dự án với `SyntheticDemo=true`, `SyntheticStore=%TEMP%/taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c` và `.dotnet/dotnet.exe %TEMP%/taxx-d0-v10-build/host.dll`; `/ho-so` trả 200. Kho có marker và khóa cũ, hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, revision 1, lần tính `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`. Lần đầu chạy host từ TEMP trả 500 `Key ring must be outside protected directories`; dừng host riêng rồi chạy lại từ dự án, không sửa kho hoặc khóa. Orca 1.4.257: `orca status --json` trong sandbox trả `runtime_access_denied`/EPERM; ngoài sandbox `runtime.reachable=true`. Không dùng host có sẵn khác kho.

## Quan sát và ảnh

Ảnh sau trên Orca, viewport CSS, chiều cao 900; không phải cặp trước/sau và không chứng minh phần ngoài ảnh:

- `/ho-so`: [320 px](ui-theme-d0/2026-12-10-v10-profiles-320.png). Hồ sơ hiện năm, thời điểm cập nhật và trạng thái thiếu; `innerWidth=320`, `documentElement.scrollWidth=320` tại vị trí này.
- `/ForecastAnnualHistory?id=2bea6b3b-aafb-4a9f-b246-8faf3d0434a7&record=0d1f2160-ecb7-42d9-aed4-51fad8a5b827`: [320](ui-theme-d0/2026-12-10-v10-annual-320.png), [390](ui-theme-d0/2026-12-10-v10-annual-390.png), [1440](ui-theme-d0/2026-12-10-v10-annual-1440.png). Danh sách cho thấy năm, thời điểm, nghĩa vụ 11.400.000 đ và hai độ phủ; ảnh 1440 còn thấy kết quả, cảnh báo Unverified và giới hạn. Ở mobile phần kết quả bên dưới khung ảnh nên các ảnh đầu trang không xác minh nội dung đó.

Trong ảnh 320/390, nhãn độ phủ và giá trị dài xuống nhiều dòng; cần người dùng xem mật độ, không suy từ đây rằng dữ liệu mất. Trong ảnh 1440, giá trị chính và cảnh báo nằm cạnh nhau, song đoạn giới hạn còn khá dày. Recipe cần giữ thứ tự kết quả, cảnh báo/giới hạn, độ phủ và chi tiết; không rút chữ bằng cách giấu dữ liệu thuế. Bản ghi lịch sử có vùng chi tiết riêng dưới hàng, nhưng bộ ảnh lượt này chụp trạng thái đóng. Văn phong lịch sử trong báo cáo nghiên cứu đã sửa thành: “Mã lần tính dài nằm ở hàng riêng; phiên bản dữ liệu và phiên bản luật được ghi rõ để tra cứu.” Đây là đề xuất, không phải duyệt toàn theme.

Trên trang năm 1440, đếm các phần tử có hộp layout bằng `getClientRects().length`: tập `fontFamily` computed chỉ có `Inter, system-ui, sans-serif`; `innerWidth=1440`, `scrollWidth=1425`. Đây không phải kiểm toàn bộ màu, cỡ chữ, trạng thái, contrast hay font thực đã tải. `document.hasFocus()=false`, vì vậy không dùng kết quả đó làm chứng cứ focus bàn phím [k:01M98MC8HDMHYC9MC3QNJE7QPG]. Sau mỗi điều hướng Orca reset viewport; ảnh năm được đặt lại kích thước trước chụp.

## Giới hạn và bàn giao

Chưa có cặp trước/sau đồng bộ trên đúng fixture và source/assets cho bốn màn, zoom trình duyệt thật 200%, ảnh mở chi tiết ở lượt này, đủ focus/error/missing, menu và bàn phím trên mọi viewport, no-JS thật, contrast và số đếm màu/primary/status đầy đủ. Vòng 9 đã có Enter hai giai đoạn, Tab/Shift+Tab 390 và 48 trạng thái trong DOM, trong đó 32 nhãn Thực tế ẩn thị giác; không gọi đó là 48 nhãn hiện trên màn hình. Các phép kiểm đó thuộc build và phạm vi ghi trong báo cáo vòng 9, không tự chuyển sang build này.

Chưa chạy lại benchmark: báo cáo 29/11 ghi trước 444,47 ms, sau 458,60 ms, mỗi phía 30/30 HTTP 200 đủ 1.000 hàng, 0 lỗi. Mốc `goal-11` xanh 903 test và EF là trước diff đang có. Không chạy full suite trong bước Bint. Chưa chạy sàn b-ui, Hallmark hoặc Impeccable cho lượt chỉ bổ sung ảnh này; ảnh và source scan không thay nghiệm thu thị giác. Các chiều accessibility, performance, theming, responsive và implementation integrity chưa đủ bằng chứng để chấm toàn diện.

Finding attribution ba tài liệu đầu vào vẫn mở: provenance lịch sử đã ghi ở các vòng trước, chưa có kết quả CLI hợp lệ loại attribution; không sửa state, tài liệu đầu vào hay mở scope. Tiếp tục cần dựng baseline có provenance cùng fixture, kiểm zoom thật và JS tắt thật rồi khôi phục, bàn phím/focus có `document.hasFocus()`, menu, nguồn và giới hạn theo từng màn, và đếm/contrast theo selector rõ. Theme vẫn chờ người dùng xem; không coi việc tiếp tục QA là duyệt thẩm mỹ.
