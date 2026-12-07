# Tiếp tục mẫu theme đợt 0 — fixture mới 07/12

**Chưa đủ bằng chứng để chốt.** Tự kiểm tuần tự của implementer; chưa phải review độc lập. Tiếp dụng báo cáo 29/11, 30/11 và `2026-12-07-ui-theme-d0-kho-cu.md`. Không nhân rộng đợt 1–4.

## Build và fixture

HEAD `fbbb46e19d7d8774b9d366c0d903c047036e2d10`; cây có thay đổi chưa commit của phiên khác ở `ForecastAnnualHistory.cshtml`, `site.css` và tài liệu. Không sửa các tệp đó. Build `dotnet build src/TaxManager.Web/TaxManager.Web.csproj --no-restore -o <TEMP>/taxx-d0-qa-new-20261207 -p:UseAppHost=false -p:UseSharedCompilation=false -m:1 -v:minimal` thành công, 0 lỗi, 0 cảnh báo; SHA-256 Web DLL `33B250DE36F683C4538DD477471FE0ADDAE5FB7FC0903626FB7A30C0745079CA`. Static assets đọc từ cây tại thời điểm thao tác; không chứng minh bất biến toàn phiên.

Host Development/SyntheticDemo riêng ở 127.0.0.1:5088 tự tạo kho mới hợp lệ `TEMP/taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c`. Kho này không phải kho cũ; không thể ghép ảnh cũ thành cặp trước/sau cùng fixture. Qua ứng dụng, tạo hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, record năm `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`, revision 1: gross 30 triệu/tháng, bảo hiểm thực tế/dự kiến/giả định, khấu trừ tháng 12 thiếu, nguồn dài và ghi chú. Kết quả 11.400.000 đ, độ phủ nghĩa vụ 4/4/4 tháng, khấu trừ 10 thực tế, 1 dự kiến, 1 thiếu. Dữ liệu là synthetic.

## Critique và ảnh đã xem

Người dùng cần chọn lần tính theo kỳ, thời điểm, kết quả và độ phủ. Ảnh [lịch sử 390](ui-theme-d0/2026-12-07-history-new-fixture-390.png) cho thấy các thông tin này; hành động điều hướng là nút không gạch chân thường trực và thông tin kỹ thuật nằm trong “Chi tiết lần tính”. Đây là ảnh sau, viewport Orca 390×844 CSS px, không phải touch hoặc zoom Chrome.

Ảnh [năm 390](ui-theme-d0/2026-12-07-annual-new-fixture-390.png), [320](ui-theme-d0/2026-12-07-annual-new-fixture-320.png) và [1440](ui-theme-d0/2026-12-07-annual-new-fixture-1440.png) chụp các vị trí cuộn khác nhau trên route `/ForecastAnnualHistory` với record trên. Ở 390, kết quả, Unverified, giới hạn và thiếu khấu trừ xuất hiện; ảnh 1440 cho thấy riêng độ phủ và chi tiết. Không kết luận luôn nhìn thấy trên mọi viewport hay trạng thái từ các ảnh này.

So với ảnh annual người dùng cung cấp, mẫu vẫn có nhiều đoạn cùng trọng lượng, hai khối độ phủ lặp và badge đóng khung, kể cả số 0. Ở 320/390, chữ bị giãn khoảng trắng khó đọc; `orca eval` trên các đoạn `#annual-result p` trả `text-align: justify`, font `Inter, system-ui, sans-serif`. Đây là finding trình bày còn mở, không phải thay đổi đã sửa. Nên giữ số và cảnh báo gần kết quả, cân nhắc căn trái và tổ chức lại kết quả → thông tin quyết định → chi tiết → giải thích; lựa chọn còn chờ người dùng xem mẫu hoàn chỉnh. Không suy việc giảm chữ là đủ.

## Audit và giới hạn

Orca 1.4.257 reachable ngoài sandbox; trong sandbox `orca snapshot` trả `runtime_access_denied`/EPERM; chạy riêng ngoài sandbox thành công [k:01M8P13MR9MPRNXSRWGVYMH4Z7]. Có GET `/ho-so` HTTP 200 và thao tác tạo fixture, không chứng minh hồi quy hay toàn bộ accessibility. Chưa có cặp ảnh trước/sau cùng kho mới, zoom Chrome 200%, no-JS thật, ma trận focus/menu/Enter, contrast, số đếm hiện tại và 48 trạng thái preview đủ dữ liệu. Chưa kiểm touch hoặc screen reader. Không gọi sàn b-ui/Hallmark cũ là kết quả mới. Benchmark 29/11 giữ phạm vi cũ: 444,47 → 458,60 ms, 30/30 HTTP 200 đủ 1000 hàng, 0 lỗi mỗi phía.

Finding .4 còn mở vì thiếu các bằng chứng trên. Finding .5 còn mở: provenance commit `518fc126cce17402186bb39925c14a266ce827d4` ghi ở báo cáo kho cũ; `bint task diff --stat` trong sandbox lần này lỗi `insufficient permission for adding an object to repository database .git/objects`, không chứng minh đã loại attribution. Không sửa state, tài liệu đầu vào hoặc thay đổi phiên khác.

AC-1 và AC-3 chưa đạt; AC-2 và AC-4 chưa đủ bằng chứng xác nhận trên build này; AC-5 có mốc đo cũ, không suy cho các sửa đổi sau đó. Cần hoàn tất ảnh trước/sau cùng fixture, ma trận thao tác và review; không coi lời duyệt tiếp tục là duyệt thẩm mỹ.
