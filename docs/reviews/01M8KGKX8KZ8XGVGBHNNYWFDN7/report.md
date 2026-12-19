# Báo cáo UI Đ2 — phần đang thực hiện

## Phạm vi và hợp đồng

Chế độ b-ui: in-system. Hệ thống dùng Inter, token và xanh rừng hiện có. Người dùng nhập dự báo theo tháng; hành động chính là xem trước và lưu. Các trạng thái thiếu, lỗi và chưa lưu cần được giữ; trên điện thoại nhóm điều hướng thu vào menu, lưới nhập xếp một cột. Tránh thẻ thống kê và trang trí không phục vụ tính thuế.

Baseline: HEAD db64150ddb, cây có hai tài liệu phản hồi người dùng chưa theo dõi. Chưa có ảnh baseline hoặc build ứng dụng được kiểm bằng mắt. Phần này chưa nghiệm thu UI.

## Thay đổi và critique

Điều hướng dùng layout ngang trên desktop, giữ nav, link fragment và menu hiện hữu. Các trường thưởng và người phụ thuộc được đặt trong lưới, vẫn giữ label, tên trường và thứ tự DOM. Bảng xem trước không chuyển vị trí. Chưa kiểm hình thức thực tế, độ rõ ngữ cảnh hồ sơ hay các thao tác trên app thật.

Gộp hướng dẫn trước/sau:

| Trước | Sau |
|---|---|
| Giải thích lương gross trống trong vùng tháng; giải thích thưởng đã gồm gross trong vùng thưởng. | Một hướng dẫn chung trước vùng dữ liệu giữ cả hai ý. |

## Audit và ma trận bằng chứng

| Màn/trạng thái | 320 | 390 | 1440 | 1920 | Zoom 200% |
|---|---|---|---|---|---|
| Forecast, shell và editor | Chưa kiểm | Chưa kiểm | Chưa kiểm | Chưa kiểm | Chưa kiểm |

Runner cấm trình duyệt trong bước này; chưa có ảnh, kiểm Tab/Enter, focus, no-JS thực, reduced-motion hoặc thao tác tháng trên app thật. Không có kết luận về responsive, accessibility, contrast hoặc trải nghiệm. Đã bổ sung mã cập nhật tại chỗ cho thêm/bỏ/chọn/xóa/lưu; chưa xác nhận tương tác trong trình duyệt. Chưa chấm năm chiều Impeccable do thiếu bằng chứng render.

## Công cụ và phát hiện

`sh .agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/wwwroot/site.css src/TaxManager.Web/Pages/Forecast.cshtml` chạy ngoài sandbox vì sh trong sandbox lỗi CreateFileMapping; script chỉ quét CSS:

| Luật | Số ứng viên |
|---|---:|
| F1 | 4 |
| F2, F3, F4, F4b, F5, F6, F11 | 0 mỗi luật |
| R0 | 3 |
| R5 | 3 |
| R1, R2, R3, R6, R9, R10, R14, R15, R17, R18 | 0 mỗi luật |

F1 là các phép tính độ rộng CSS, không phải số liệu hiển thị. R0 là màu có sẵn của nút Google và nền QR; R5 là dấu phân cách trong comment, không hiển thị. Các luật chỉ đọc chưa được xác nhận đầy đủ. Quét bổ sung bản sao nguyên byte Forecast.cshtml với đuôi html: F5 có 39 ứng viên; các input hiển thị có label asp-for tương ứng, nhưng kiểm source không thay render Razor. Các luật còn lại đều 0. Không xem kết quả này là nghiệm thu accessibility.

Hallmark `node C:/Users/LENOVO/.agents/skills/hallmark/scripts/sloplint.mjs src/TaxManager.Web/wwwroot/site.css --scope app --genre modern-minimal`: 6 FAIL, 3 WARN, 1 NOTE ở quy tắc có sẵn cho Google/QR, viền kết quả năm, panel và căn đều; chưa sửa trong lượt này. Impeccable detector chưa chạy. Các kết quả này không chứng minh thay đổi đã đạt.

## Bàn giao

Chưa đủ bằng chứng nghiệm thu các tiêu chí UI. Cần kiểm đúng build/fixture trên browser, chụp 320/390/1440/1920, bàn phím, Enter, JS tắt, zoom và xác minh hồ sơ A/B. Không có host hoặc tab nào được tạo trong lượt này.

Lượt sửa lõi: kiểm hẹp Bint ban đầu không tìm thấy SDK; SDK 10.0.404 có tại `.dotnet` và kích hoạt được bằng `scripts/dev/activate-dotnet.ps1`. Sau kích hoạt, `bint task check` báo shell Git for Windows không khởi động được trong sandbox (CreateFileMapping, Win32 error 5), chưa có kết quả kiểm nền. Không coi lượt này là kiểm xanh.

## Bổ sung lượt 01MA723D7KBWG635VKJDD5EEGX

Đã bổ sung POST tại chỗ cho thêm/bỏ giai đoạn, thêm thưởng/người phụ thuộc, chọn và xác nhận/xóa tháng, lưu; phản hồi chờ/lỗi/kết quả, bảo toàn submitter và dùng lại định dạng tiền trên mọi ô sau khi thay biểu mẫu. Các điều khiển tạm khóa trong lúc chờ để không ghi đè lần nhập mới. Không có bằng chứng browser xác nhận focus, cuộn, khóa chờ, mất kết nối, dữ liệu hoặc điều hướng sau lưu. Danh sách ghi chú trước/sau ở trên là thay đổi thực tế trong diff, chưa được đối chiếu bằng ảnh.

`node --check src/TaxManager.Web/wwwroot/workspace.js` qua. `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --filter FullyQualifiedName~EditorMonthsInputBlackBoxTests -m:1 -p:UseSharedCompilation=false` qua 22/22 trước nhóm sửa cuối. Lượt kiểm lại đồng thời với Bint bị MSB4018 do khóa `rpswa.dswa.cache.json`, không coi là lỗi chức năng. Cần chạy lại tuần tự sau khi Bint hoàn tất. Cảnh báo NU1902/NU1903 xuất hiện trong build; không thay phiên bản package trong phiếu UI.

Sau khi build của Bint đã hoàn tất, chạy lại test đóng băng với `--no-build --no-restore --filter FullyQualifiedName~EditorMonthsInputBlackBoxTests -m:1`: qua 22/22. Test này là HTTP, không thực thi tương tác JavaScript trong trình duyệt.

Kiểm Bint `check-12.log` ghi Core 209/209, Data 340/340 và Web 420/420; đây là mốc trước một số sửa JavaScript/báo cáo cuối. `check-13.log` không khởi động được Git sh do `CreateFileMapping`, Win32 error 5; Bint báo bỏ qua, chưa có kết quả kiểm nền. Không coi lần bỏ qua là cổng kiểm đã qua. Theo giới hạn bước này không tự chạy toàn bộ suite; Bint thực hiện verify sau bước.

Sàn b-ui chạy lại trên Forecast.cshtml, site.css, workspace.js: chỉ site.css được quét, bảng F1=4, R0=3, R5=3, các luật còn lại bằng 0 như trên. Quét bản sao nguyên byte Forecast.cshtml đuôi html: F5=39, các luật còn lại bằng 0; label Razor có trong source, chưa xác nhận render. Các luật chỉ đọc chưa có đủ bằng chứng. Sàn không kiểm JavaScript hoặc thay thế browser.

Kiểm tay cần thực hiện trên build mới: mở Forecast tại 320/390/1440/1920; tạo hồ sơ A, thêm/bỏ giai đoạn, thưởng, người phụ thuộc, chọn/hủy/xóa tháng, kiểm focus và vị trí, nhập tiền tháng ẩn, Preview bằng Enter, lưu; mở B rồi quay lại A kiểm ID và dữ liệu. Thử lỗi validation, mất mạng lúc gửi, gửi lặp, giảm chuyển động, Tab, zoom 200%, JavaScript tắt và bulk apply/undo. Ghi ảnh đúng fixture, route và revision; không dùng ảnh cũ làm bằng chứng mới.
