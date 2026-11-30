# Tên hồ sơ — kiểm chứng

Tên là metadata hiện hành được mã hóa. Đổi tên có audit riêng, không tăng số lần lưu hoặc tạo revision đầu vào. Danh sách dùng ngày audit đã xác thực, fallback ổn định cho hồ sơ chưa đặt tên và form đổi tên SSR. Backup schema cũ được nâng trên bản sao staging sau khi kiểm tra khóa.

`verify-6.log` và `goal-4.log` đã qua sau lượt sửa truy vấn audit: Core 209, Data 335, Web 340 và EF không có thay đổi model đang chờ, theo kết quả Bint và review vòng 3.

Sau sửa truy vấn, test mục tiêu `ProfileNamesAcceptanceBlackBoxTests` chạy trên output riêng ngoài sandbox qua 16/16. `bint task check` tạo `check-16.log` thất bại vì DLL Web.Tests trong output mặc định đang bị tiến trình khác giữ. Không coi lượt check này là qua.

QA app thật do phiên điều phối thực hiện trên build 22:31 với kho synthetic cũ: đổi tên tiếng Việt dài 89 ký tự rồi đổi lại thành “Công ty A – 2026”, danh sách giữ 1 lần lưu. Ở 320 và 390 px, chiều rộng tài liệu bằng viewport, nút bút 44×44 px và tên dài không bị cắt. Focus Hủy có vòng focus. Trên desktop, hover Xem trước có nền `#E7FFEC`, chữ và viền `#395B40`. Nhấn Enter trong ô Gross gửi Preview, giữ heading tên và 12 tháng. Ảnh sau thay đổi: `profile-names/desktop-long-name.png`, `mobile-390-long-name.png`, `mobile-320-long-name.png`, `mobile-320-rename-focus.png` và `desktop-secondary-hover.png`.

Theo bằng chứng phiên điều phối được review vòng 3 xác nhận, lúc 23:03 đã khởi động lại host thật với cùng kho synthetic và khóa, mở lại và thấy heading giữ tên. Bằng chứng này chưa xác nhận riêng thao tác đăng nhập lại hay có ảnh ở cả ba kích thước. Chưa có đủ ảnh trước/sau ở 320, 390 và 1440 px, kiểm tra zoom 200% và thao tác không JavaScript. Kiểm thử HTTP mở host mới không thay thế các bước trình duyệt này.

Các bước QA còn lại: trên host mới dùng cùng kho và khóa, đăng nhập lại và mở hồ sơ đã đổi tên, đối chiếu heading và số lần lưu; chụp danh sách và editor ở 320, 390, 1440 px và so với ảnh trước thay đổi nếu có; thử zoom trình duyệt 200% và kiểm không tràn hoặc mất điều khiển; tắt JavaScript rồi mở danh sách, đổi tên bằng form SSR và kiểm tên sau tải lại. Ghi kết quả thực tế và ảnh trước khi kết luận QA đầy đủ.

Phép đo SQL dùng test `ProfileNamesQueryTests` trên kho synthetic, không thay hoặc xóa kho benchmark hiện có. Sentinel và các audit được lấy cùng một truy vấn, sau đó từng payload được xác thực. Test qua với interceptor đo đúng một SELECT bổ sung ở cả một hồ sơ có hai audit và bốn hồ sơ có tám audit.
