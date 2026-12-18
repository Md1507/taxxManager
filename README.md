![TaxManager — Theo dõi lương và ước tính thuế thu nhập cá nhân](docs/images/readme/banner.svg)

# TaxManager

TaxManager là ứng dụng theo dõi lương và tính thử thuế thu nhập cá nhân, dành cho người nhận lương từ một công ty. Bạn có thể dùng ứng dụng trên trình duyệt với giao diện tiếng Việt.

Bạn nhập lương, thưởng, tiền bảo hiểm và số người phụ thuộc được giảm trừ thuế. Từ những thông tin này, ứng dụng tính số thuế ước tính theo tháng và cả năm, kèm các bước tính để bạn xem lại. Nếu nhập đủ số thuế công ty đã trừ từ lương, bạn còn có thể biết mình có khả năng phải nộp thêm hay đã nộp thừa bao nhiêu.

![Màn hình nhập hai mức lương cho tháng 1–6 và tháng 7–12](docs/images/readme/income-desktop.png)

*Hồ sơ mẫu có mức lương 30 triệu đồng trong sáu tháng đầu năm và 35 triệu đồng trong sáu tháng cuối năm.*

Nếu nhiều tháng có cùng mức lương, bạn chỉ cần nhập một lần cho những tháng đó. Chẳng hạn, với hồ sơ trong ảnh, bạn nhập mức 30 triệu đồng cho tháng 1 đến tháng 6, rồi mức 35 triệu đồng cho tháng 7 đến tháng 12. Tiền thưởng được ghi thêm vào tháng nhận thưởng.

Những khoản chưa có số chính thức có thể ghi là dự kiến. Khi nhận được phiếu lương, bạn cập nhật lại rồi tính lần nữa. Mỗi lần tính thuế năm đều được lưu riêng, nên bạn vẫn xem lại được kết quả cũ sau khi sửa hồ sơ.

Ứng dụng cũng cho phép thử thêm một khoản thưởng để so sánh số thuế trước và sau khi có khoản đó. Bạn có thể đối chiếu hồ sơ với số liệu tự nhập từ công ty hoặc eTax, tải bảng số liệu về máy và tạo bản sao lưu có mật khẩu.

![Kết quả thuế năm của hồ sơ mẫu, gồm số thuế ước tính, tiền đã khấu trừ và các khoản giảm trừ](docs/images/readme/annual-result-desktop.png)

*Kết quả tính từ dữ liệu giả. Các lưu ý về số liệu và quy định được dùng để tính thuế nằm ngay cạnh kết quả.*

## Phiên bản hiện tại

TaxManager là dự án cá nhân đang được phát triển. **Bản hiện tại chỉ chạy thử trên máy cá nhân và chỉ dùng dữ liệu giả.** Hồ sơ năm hỗ trợ năm 2026; công cụ tính tháng riêng hỗ trợ năm 2025 và 2026. Số liệu từ công ty hoặc eTax vẫn cần nhập bằng tay.

Kết quả chỉ dùng để tham khảo, không thay thế tư vấn thuế hay hồ sơ quyết toán. Số tiền nộp thừa do ứng dụng tính cũng chưa phải số tiền chắc chắn được hoàn lại.

## Tài liệu

Cách chạy bản thử và sử dụng các chức năng có trong [hướng dẫn sử dụng](docs/web-mvp.md). Nếu muốn tìm hiểu mã nguồn hoặc đóng góp cho dự án, bạn có thể đọc [tài liệu phát triển](docs/development.md) và [lộ trình dự án](docs/product-roadmap.md).

Bạn có thể gửi góp ý hoặc báo lỗi tại [Issues](https://github.com/Md1507/taxxManager/issues). Khi báo lỗi tính toán, hãy dùng dữ liệu giả và ghi lại các bước đã làm để người khác kiểm tra được.

Mã nguồn được phát hành theo [giấy phép MIT](LICENSE). Bạn được sử dụng, sửa đổi và chia sẻ lại khi giữ thông báo bản quyền và nội dung giấy phép. Phông chữ Inter đi kèm có giấy phép riêng trong `src/TaxManager.Web/wwwroot/fonts/OFL.txt`.
