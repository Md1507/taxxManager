# Tên hồ sơ — kiểm chứng

Tên là metadata hiện hành được mã hóa. Đổi tên có audit riêng, không tăng số lần lưu hoặc tạo revision đầu vào. Danh sách dùng ngày audit đã xác thực, fallback ổn định cho hồ sơ chưa đặt tên và form đổi tên SSR. Backup schema cũ được nâng trên bản sao staging sau khi kiểm tra khóa.

`verify-6.log` và `goal-4.log` đã qua sau lượt sửa truy vấn audit: Core 209, Data 335, Web 340 và EF không có thay đổi model đang chờ, theo kết quả Bint và review vòng 3.

Sau sửa truy vấn, test mục tiêu `ProfileNamesAcceptanceBlackBoxTests` chạy trên output riêng ngoài sandbox qua 16/16. `bint task check` tạo `check-16.log` thất bại vì DLL Web.Tests trong output mặc định đang bị tiến trình khác giữ. Không coi lượt check này là qua.

QA app thật do phiên điều phối thực hiện trên build 22:31 với kho synthetic cũ: đổi tên tiếng Việt dài 89 ký tự rồi đổi lại thành “Công ty A – 2026”, danh sách giữ 1 lần lưu. Ở 320 và 390 px, chiều rộng tài liệu bằng viewport, nút bút 44×44 px và tên dài không bị cắt. Focus Hủy có vòng focus. Trên desktop, hover Xem trước có nền `#E7FFEC`, chữ và viền `#395B40`. Nhấn Enter trong ô Gross gửi Preview, giữ heading tên và 12 tháng. Ảnh sau thay đổi: `profile-names/desktop-long-name.png`, `mobile-390-long-name.png`, `mobile-320-long-name.png`, `mobile-320-rename-focus.png` và `desktop-secondary-hover.png`.

Theo bằng chứng phiên điều phối được review vòng 4 xác nhận, lúc 23:03 đã khởi động lại host thật với cùng kho synthetic và khóa, mở lại và thấy heading giữ tên “Công ty A – 2026”. Bằng chứng này chưa xác nhận riêng thao tác đăng nhập lại. Lúc 23:35 phiên điều phối kiểm trên Chrome với zoom thực 200% được UI Automation xác nhận: heading và ô tên vẫn hiển thị, không bị cắt ngang, bố cục chuyển sang mobile. Ảnh lưu tạm có cả chrome và các tab khác nên không đưa vào repository.

Các thao tác đăng nhập lại và không JavaScript của baseline cũ đã được phiên điều phối kiểm bổ sung như ghi bên dưới. Kiểm thử HTTP mở host mới không thay thế kiểm tra trình duyệt.

Phép đo SQL dùng test `ProfileNamesQueryTests` trên kho synthetic, không thay hoặc xóa kho benchmark hiện có. Sentinel và các audit được lấy cùng một truy vấn, sau đó từng payload được xác thực. Test qua với interceptor đo đúng một SELECT bổ sung ở cả một hồ sơ có hai audit và bốn hồ sơ có tám audit.

## Chuyển hướng giao diện ngày 01/12

Phản hồi mới thay nút bút bằng chữ “Đổi tên”, form mở tại chỗ, và tên mặc định “Hồ sơ thuế N” với số cố định. Editor dùng disclosure đóng mặc định và gửi thao tác đổi tên cùng draft đang nhập, nhưng service chỉ ghi metadata tên. Migration mới cấp số cho dữ liệu cũ và dùng bộ cấp số không tái sử dụng khi xóa; backup cũ được nâng trên bản sao đã xác thực khóa.

Kiểm thử hẹp trên output riêng: 12/12 ca Data cho persistence, số sau xóa, nâng schema và số truy vấn qua. Test mục tiêu đóng băng qua 16/16 trên bản mới; 14/14 ca Web được chạy lại theo các lỗi trong `check-22` cũng qua, gồm giữ draft khi đổi tên, lưu/xóa và phiên bản cũ. Backup hai schema cũ đã qua 2/2. Các lượt Web dùng quyền kho chứng thư Windows. `check-21` phát hiện lỗi tracking sau trigger, đã sửa và kiểm hẹp qua. `check-22` qua Core 209 và Data 337 nhưng không build được Web do DLL mặc định bị giữ; không coi đó là cổng xanh. Các ảnh và phép đo ở trên ghi nhận **giao diện cũ**, không chứng minh giao diện disclosure mới.

Phiên điều phối đã kiểm trên giao diện cũ: tắt JavaScript và đổi tên SSR thành công; đăng xuất, đăng nhập tài khoản QA giả rồi mở lại đúng tên và một lần lưu; sau đó khởi động host mới cùng kho và khóa, đăng nhập và mở lại đúng tên. Zoom Chrome thực 200% cũng được kiểm trên bản cũ. Kho benchmark và khóa gốc được giữ nguyên.

Ngày 01/12, phiên điều phối kiểm build 17:07 và 17:15 trên host mới với cùng kho và khóa synthetic. Đổi tên từ danh sách giữ một lần lưu. Trong editor, đổi tên khi gross có draft 45 triệu giữ draft và revision 1; tab mới mở cùng hồ sơ đọc gross đã lưu 30 triệu và tên mới, chứng minh thao tác đổi tên không lưu draft. Sau đăng nhập lại, host mới vẫn mở đúng tên và bản lưu 1. Nhấn Enter thật trong gross gửi Preview, giữ tên, kỳ 1–12 và revision 1. Ở danh sách 320 px, `scrollWidth = innerWidth = 320` và summary cao 44 px.

Ảnh giao diện mới trước chỉnh mũi tên và căn đoạn cuối: `profile-names/new-list-{320,390,1440}.png` và `profile-names/new-editor-{320,390,1440}.png`. Ảnh đối chiếu trước tính năng là `../reviews/ui-theme-d0/after-profiles-{320,390,1440}.png`. Ảnh danh sách mới còn hai chỉ báo mở, sau đó SVG thừa được bỏ. Phiên điều phối kiểm CSS căn đều trên host thật: ba đoạn `#salary-terms p` có computed `text-align: justify`, ở 320 và 390 px `scrollWidth` bằng viewport. Ảnh sau CSS: `profile-names/justify-320.png` và `profile-names/justify-390.png`. Chưa xác nhận đổi tên disclosure mới khi tắt JavaScript và zoom thực 200% trên giao diện mới. Không dùng QA baseline để khẳng định các kiểm tra đó đã qua.

Liên kết “Quên mật khẩu?” được chuyển thành liên kết văn bản gạch chân bên cạnh nhãn mật khẩu, giữ đích khôi phục và focus-visible chung. Thay đổi này chưa được kiểm trực quan trên trình duyệt.

`check-24` qua Core 209/209 và Data 337/337. Web qua 197/342, cả 145 lỗi đều là `CryptographicException: Access denied` khi DemoHost nhập chứng thư trong sandbox. Lượt này không chạy được cổng EF cuối sau Web, vì vậy cần Bint kiểm chứng lại trong môi trường được cấp quyền chứng thư. Không có skill verify ứng dụng riêng trong `.bint/skills`; các kết quả HTTP không thay cho QA trình duyệt.

Sau chỉnh CSS và chỉ báo, `bint task check` sinh `check-25.log` nhưng không build được Web.Tests vì DLL trong output mặc định đang được tiến trình khác sử dụng. Không coi lượt này là cổng xanh; cần điều phối chạy lại khi output rảnh.
