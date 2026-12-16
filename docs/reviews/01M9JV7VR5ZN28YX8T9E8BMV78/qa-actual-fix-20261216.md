# Tái kiểm finding .3 — nhãn trạng thái thực tế

Kết luận: đã sửa mã, chờ kiểm giao diện thật và quét source Razor trên bản sửa này. Đây là tự kiểm, không thay review độc lập. Các bằng chứng nền và giới hạn P2 focus Lưu ở cửa sổ thấp giữ theo qa-after-skip-fix-20261216.md.

Phạm vi: bảng 12 tháng Forecast, bốn cột lương, bảo hiểm, người phụ thuộc, khấu trừ. _ForecastMonths.cshtml dùng _ForecastStatus cho mọi trạng thái có giá trị; trường thiếu vẫn không có nhãn. Không sửa dữ liệu, handler, CSS hay JS. Partial chung hiện render Actual thành badge actual với chữ Thực tế. CSS hiện hữu cho badge bảng giới hạn chiều rộng và cho xuống dòng; đọc mã không chứng minh layout thật.

Kiểm tra mục tiêu đóng băng: `dotnet test tests/TaxManager.Web.Tests --no-restore --disable-build-servers -m:1 --filter FullyQualifiedName~ForecastRedesignInputBlackBoxTests` đạt 19/19, 16/12/2026. Các cảnh báo NU1902/NU1903 của package hiện có vẫn được in. Không sửa test đóng băng.

Sàn b-ui: scan CSS và verdict trước giữ tại qa-after-skip-fix-20261216.md; Razor vừa sửa chưa quét lại. Đã sao chép nguyên byte partial thành tệp .html trong TEMP theo [k:01M9AD99HZ2RJW22DEHNZY03ED], nhưng Git Bash chạy script nguyên bản D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh báo `CreateFileMapping ... Win32 error 5`; không sửa script hoặc coi đây là scan đạt. Đọc thủ công diff: chỉ thay bốn nhánh ẩn bằng partial trạng thái có sẵn.

Cần điều phối build đúng source rồi mở fixture synthetic trộn Actual/Planned/Assumed; kiểm cả bốn cột, đủ 48 nhãn khi đủ dữ liệu và 47 nếu thiếu một khấu trừ, nhãn có layout nhìn thấy, không clip hoặc lấn ô ở 1440/1025/390/320. Không Save chỉ để kiểm. Thu ảnh/số đo và quét bản sao Razor bằng floor.sh; chỉ sau đó đối chiếu lại AC-1, AC-2, AC-4, AC-5. Runner bước này không được phép dùng browser; ảnh trước sửa không chứng minh bản sửa. Mẫu chưa được người dùng duyệt, chưa rollout Đ1–Đ4.
