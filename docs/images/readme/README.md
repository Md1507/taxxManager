# Hình ảnh giới thiệu TaxManager

Cập nhật ngày 18/12/2026. Các tệp trong thư mục này phục vụ README ở gốc dự án.

## Nguồn hình ảnh

- `banner.svg`: banner vector, dùng lại đường nét biểu tượng từ `_Layout.cshtml` và màu `#395B40`, `#E7FFEC` từ `wwwroot/css/tokens.css`. Tên hiển thị TaxManager khớp ứng dụng; tên repository vẫn là taxxManager.
- `income-desktop.png`: ảnh chụp nguyên khung trình duyệt của `/Forecast`, viewport 1440 × 1100 CSS px.
- `annual-result-desktop.png`: ảnh chụp nguyên khung trình duyệt của `/ForecastAnnualHistory`, cuộn tới kết quả năm, viewport 1440 × 1250 CSS px.

Ảnh PNG được chụp bằng trình duyệt tích hợp Orca, không ghép hoặc sửa số liệu. Chiều rộng ảnh là 1425 px vì phần chụp không bao gồm thanh cuộn dọc 15 px.

## Build và dữ liệu mẫu

HEAD: `8ed063255026901e3909f7944510bb9d4db6b7a9`. Không có thay đổi mã sản phẩm khi chụp; các thay đổi chưa commit có sẵn thuộc README và báo cáo/ảnh UI của lượt khác.

Chạy `run.ps1` từ source hiện tại, SDK 10.0.404, HTTPS `https://localhost:5088`, có tài khoản thử và kho synthetic mới riêng. Fixture được nhập vào form thật rồi lưu và tính bằng ứng dụng:

- Hồ sơ “Lương và thưởng 2026 (mẫu)”, bản dữ liệu 1.
- Tháng 1–6: lương gross 30.000.000 đồng, trạng thái thực tế.
- Tháng 7–12: lương gross 35.000.000 đồng, trạng thái dự kiến.
- Thưởng tháng 12: 30.000.000 đồng ngoài gross, dự kiến.
- Mỗi tháng: bảo hiểm 3.150.000 đồng, 1 người phụ thuộc, khấu trừ 1.000.000 đồng; đều dự kiến.
- Kết quả do ứng dụng tính: nghĩa vụ năm 6.180.000 đồng; nộp thừa ước tính 5.820.000 đồng. Ảnh giữ cảnh báo nguồn chưa xác minh và giới hạn hoàn thuế.

## Kiểm tra tài liệu

Đã mở xem hai PNG và banner trong bản dựng Markdown tạm, kiểm tra ở 1280 và 390 CSS px. Ba ảnh tải được; trang xem thử không tràn ngang. Đã kiểm tra đường dẫn nội bộ, UTF-8, cú pháp XML của SVG và `git diff --check` cho README.

Bản xem thử dùng Python Markdown và CSS gần cách GitHub trình bày. Ảnh được nhúng vào bản xem thử tạm để tránh giới hạn tải tài nguyên chéo thư mục của trang `file:`; README vẫn dùng đường dẫn tương đối tới tệp trong repository. Chưa kiểm trên trang GitHub sau khi đẩy mã. Lượt này chỉ sửa tài liệu và hình ảnh, không chạy lại bộ test ứng dụng hoặc nghiệm thu UI theo ma trận đầy đủ. Tab và host riêng phục vụ chụp ảnh đã đóng sau khi kiểm tra.

## Tham khảo cách trình bày

Đọc ngày 18/12/2026, tham khảo bố cục và cách chọn nội dung:

- [Make a README](https://www.makeareadme.com/): giới thiệu mục đích, đối tượng, hình minh họa, ví dụ, trạng thái dự án và nơi tìm tài liệu.
- [Actual Budget](https://github.com/actualbudget/actual/blob/master/README.md): hình sản phẩm đi cùng lời giới thiệu ngắn, tài liệu chi tiết nằm riêng.
- [Immich](https://github.com/immich-app/immich/blob/main/README.md): nhận diện sản phẩm và ảnh giao diện đặt sớm trong README.

README TaxManager giữ nội dung giới thiệu bằng tiếng Việt, dùng hình của chính dự án và dẫn tới hướng dẫn hiện có.
