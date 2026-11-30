# Lịch sử tính thuế năm — lượt triển khai 30/11/2026

Chưa hoàn thành. Ảnh nền `annual-history-redesign/before-{320,390,1440}.png` chụp bằng Orca từ host synthetic 5088, hồ sơ `0125d755-e3c7-4135-943e-799c28ce4014`, bản tính `b9f299b5-1f3a-4f17-a4d8-f5b4a880537a`; disclosure đang đóng. Host này là build cũ, không phải bằng chứng cho phần sửa.

Đã bắt đầu tổ chức kết quả, tách coverage khấu trừ theo trạng thái và đưa chênh lệch lên gần nghĩa vụ. `dotnet test` lọc `Withholding_coverage|Actual_month_count` qua 6 ca sau restore từ cache cục bộ. Chưa kiểm chứng giao diện mới, dữ liệu tháng, căn cứ, căn lề, ảnh sau, Chrome 200%, các record khác, hồ sơ đã xóa hoặc export.

`bint task check` chọn scope full. Lần đầu PowerShell chặn script; khi đặt execution policy trong tiến trình, Core 209 và Data 332 qua nhưng Web lỗi `CryptographicException: Access denied` tại `DemoHost.cs:30` khi nạp chứng chỉ HTTPS trong sandbox (log `check-3.log` của tác vụ). Gọi lại ngoài sandbox chỉ nhận kết quả cache, không chạy lại. Chưa xác nhận hai tiêu chí; không sửa các test hoặc cấu hình máy để che lỗi.

Lần chạy lại ngoài sandbox sau đó vẫn chọn scope full: Core 209 và Data 332 qua, Web chạy kéo dài nên đã dừng để tuân thủ giới hạn không chạy cả repo trong b-feat. Không coi lần này là cổng xanh.
