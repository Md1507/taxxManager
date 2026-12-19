# Quyết định tương tác Đ2 — 19/12/2026

Phiếu: `01M8KGKX8KZ8XGVGBHNNYWFDN7` — Editor và bảng tháng.

## Đã chốt

Người dùng hỏi có thể làm giao diện dynamic, mượt hơn và thêm transition không,
đồng thời hỏi việc đó có cần thiết không. Sau đề xuất bên dưới, người dùng trả lời
“oke”, rồi hỏi tiếp liệu layout sidebar có hợp lý hay nên thiết kế lại.

Phương án tương tác được chấp thuận:

- Thêm/bỏ khoản, chọn/xóa tháng và lưu phải giữ dữ liệu và vị trí làm việc hợp lý;
  mở vùng liên quan và đưa focus đúng chỗ khi cần.
- Có phản hồi đang xử lý, thành công hoặc lỗi phù hợp với hành động thực tế.
- Transition nhẹ khoảng 120–180 ms hỗ trợ nhận biết thay đổi màu/nền hoặc vùng
  vừa cập nhật; tôn trọng lựa chọn giảm chuyển động, không trì hoãn focus.
- Giữ bảng Xem trước sau toàn bộ đầu vào và cụm Preview/Lưu, trước kết quả năm,
  theo quyết định 8BMV78. Preview/Enter tiếp tục cập nhật tại chỗ.
- Không thêm thư viện hay hiệu ứng chuyển trang. Giữ fallback không JavaScript,
  route/handler, logic thuế, payload, vi-VN cả tháng ẩn và thiếu khác 0.
- Cho phép mở scope đúng phần `workspace.js` và test cần thiết cho tương tác;
  giữ nguyên lệnh verify đã được xác nhận và các test mục tiêu đóng băng.

Đây là quyết định yêu cầu, chưa phải bằng chứng đã triển khai hoặc nghiệm thu.

## Câu hỏi layout đang trao đổi

Người dùng: “tôi thắc mắc là bố cục layout kiểu sidebar này có hợp lí không, hay
thiết kế lại”. Chưa có quyết định thay sidebar. Đề xuất của orchestrator là giữ
sidebar desktop và menu gọn trên mobile, làm rõ điều hướng ứng dụng với ngữ cảnh
hồ sơ. Nhận định dựa trên markup hiện tại và ảnh Đ1 ngày 18/12; chưa chạy kiểm
browser mới và không coi đây là một yêu cầu đã chốt về thay cấu trúc điều hướng.

Người dùng chọn xem phương án khác trước, đồng thời hỏi việc đổi layout có làm
lãng phí Đ1 không. Bản so sánh sơ đồ ở `ui-layout-comparison/layout-options.html`
chỉ minh họa cấu trúc, chưa phải build sản phẩm hoặc mẫu được nghiệm thu. Các phần
giữ nháp, Preview/Enter tại chỗ, hành vi bàn phím và test của Đ1 vẫn có thể dùng lại;
markup/CSS điều hướng có thể cần sửa nếu chọn cấu trúc khác.

Sau khi xem ảnh tĩnh, người dùng chọn hướng C vì sidebar có quá nhiều thông tin,
nhấn mạnh việc lưu và quản lý các hồ sơ riêng biệt. Người dùng yêu cầu đọc nguồn
UI/UX trên web và skill để chọn bố trí dễ hiểu. Hướng C thay đề xuất giữ sidebar
trước đó; không còn chờ chọn A/B/C. Nghiên cứu, nguồn và đề xuất cụ thể nằm tại
`ui-layout-comparison/research-direction-c.md`. Chọn hướng không có nghĩa đã
nghiệm thu thiết kế hoàn thiện hoặc mọi hành vi trên browser.

Người dùng giao agent chọn phương án hợp tác vụ và lọc nguồn mạng, không áp dụng
rập khuôn. Orchestrator chọn C theo nghiên cứu trên, cập nhật tiêu chí/scope Đ2
và giao Bint chạy luồng b-do; không hỏi lại lựa chọn A/B/C. Phiếu danh sách được
gắn phụ thuộc Đ2 để dùng cùng shell và tránh sửa chồng CSS.

## Phiếu bổ sung cho màn Hồ sơ thuế

Người dùng yêu cầu note thêm một task vì màn Hồ sơ thuế/danh sách hồ sơ không đẹp,
không hợp mắt, đồng thời hỏi có phải sidebar ép bố cục thành như vậy hay không.
Đã tạo phiếu backlog `01MA6ZRRCN2KXNN14RZJE3D5XB`, con của chuỗi redesign hiện có,
trạng thái `created`, chưa chạy. Phiếu yêu cầu so sánh cách tổ chức danh sách trên
cùng dữ liệu và người dùng xem/chốt mẫu; chưa cho phép tự thay sidebar toàn app.

## Làm rõ trải nghiệm lần đầu

Người dùng yêu cầu phân tích từ vào link, đăng nhập đến màn đầu và cách bắt đầu/
tiếp tục hồ sơ. Ví dụ “file save” chỉ giúp giải thích hồ sơ độc lập; điều quan tâm
là trải nghiệm ngay khi nhìn thấy ứng dụng, không phải mô phỏng giao diện tệp.
Đã bổ sung phân tích hiện trạng, hướng màn đầu theo rỗng/một/nhiều hồ sơ và cách
kiểm trong `ui-layout-comparison/research-direction-c.md`, đồng thời đưa yêu cầu
vào phiếu danh sách. Đề xuất Hồ sơ thuế làm nơi bắt đầu mặc định cần planner đánh
giá riêng vì hiện `/` là Công cụ tính tháng và auth có ReturnUrl; chưa mở scope
hoặc sửa routing/tài khoản. Đ2 giữ nguyên phạm vi đã lập.
