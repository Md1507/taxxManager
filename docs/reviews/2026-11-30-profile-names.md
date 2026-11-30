# Tên hồ sơ — trạng thái triển khai

Chưa hoàn tất. Metadata tên và thao tác đổi tên ở tầng dữ liệu đã có trong cây làm việc. Danh sách đã được nối với form đổi tên SSR, tên dự phòng ổn định, lần lưu và thời gian cập nhật tên khi có. Hover nút phụ dùng nền xanh nhạt. Chưa kết luận về backup cũ, cạnh tranh cập nhật hay giới hạn truy vấn.

`verify-2.log` trước các thay đổi mới ghi nhận Core 209, Data 334 và Web 323 bài kiểm tra qua, cùng kiểm tra EF. `check-7.log` không qua trong sandbox do không nạp được chứng thư HTTPS. Các kết quả đó không chứng minh thay đổi mới hoặc kiểm tra mục tiêu đóng băng.

Chưa có ảnh hoặc QA trình duyệt cho bản này. Cần kiểm tra trên host mới với cùng kho synthetic tại 320, 390 và 1440 px: tạo và đổi tên, tên dài, hover và focus bàn phím, nút disabled, Enter và không có JavaScript. Mở lại sau đăng nhập và kiểm dữ liệu, không dùng host cũ làm bằng chứng cho Razor mới.

Sau khi nối danh sách, check-10 phát hiện lỗi namespace Razor đã sửa. Check-11 và check-12 không hoàn thành build test vì DLL trong output Web.Tests bị testhost 31336 giữ. Lệnh test mục tiêu với output riêng chưa trả kết quả. Không coi các cổng này là đã qua; cần chạy lại test mục tiêu và kiểm các ca backup cũ, rename đồng thời với lưu/xóa, cũng như số truy vấn. Thời gian cập nhật dữ liệu cũ chưa có nguồn hiển thị, hiện được ghi là chưa có thông tin.
