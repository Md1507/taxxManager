# Tiếp tục mẫu theme đợt 0 — 07/12/2026

Kết luận: **thiếu bằng chứng**, chưa giao mẫu để chốt và chưa nhân rộng. Tiếp dụng báo cáo `2026-11-29-ui-theme-d0.md` và `2026-11-30-ui-theme-d0-qa.md`; ảnh và benchmark cũ giữ nguyên, không mặc nhiên chứng minh giao diện của cây hiện tại.

## Mục tiêu thiết kế và nhận định

Người dùng cần nhập và đối chiếu thuế, nhận biết mức chắc chắn trước khi quyết định. Giữ palette 12 màu, Inter, cách ghi tiền và nguồn, độ phủ, giới hạn. Giữ số liệu chi tiết, nhưng tổ chức theo thứ tự kết quả chính → thông tin quyết định → chi tiết → giải thích; metadata thành nhãn–giá trị, số căn phải, trạng thái là thông tin thay vì trông như nút. Ảnh annual người dùng gửi có nhiều đoạn cùng trọng lượng, các nhóm độ phủ lặp, nhãn trạng thái đóng khung và khoảng cách lớn giữa nhãn–giá trị. Đó là điểm cần đối chiếu với mẫu mới, không phải bằng chứng rằng mẫu hiện tại đã khắc phục. Chưa có cặp ảnh đúng build để quyết định phương án chữ, mật độ, copy hoặc recipe annual; các lựa chọn thẩm mỹ vẫn chờ người dùng xem.

## Build và fixture

HEAD `d742095e2f7473f184bb5a123091c194105b38b4`, cây có thay đổi chưa commit của phiên khác ở `ForecastAnnualHistory.cshtml`, `_AnnualResult.cshtml`, `site.css`. Không sửa các tệp đó. Build `dotnet build src/TaxManager.Web/TaxManager.Web.csproj --no-restore -o <TEMP>/taxx-d0-qa-20261207 -p:UseAppHost=false -m:1 -v:normal` thành công 0 lỗi; Razor được biên dịch từ cây lúc build, static assets đọc từ cây hiện tại. Lần build đầu thất bại mã 1 không có lỗi chi tiết; lần hai báo compiler-server pipe bị từ chối nhưng dùng fallback thành công. Chưa đối chiếu source bất biến trong toàn bộ phiên, nên bằng chứng chỉ ứng với thời điểm thao tác, không xác nhận các ảnh 29/11 là build này.

Host 5088 được chạy riêng từ DLL vừa build, Development/SyntheticDemo, mở kho cũ `taxmanager-web-demo-cdd7e881200142738de3c4b97cdc3b77` dưới TEMP, giữ marker và khóa; GET `/ho-so` trả HTTP 200. Fixture hồ sơ `0125d755-e3c7-4135-943e-799c28ce4014`, bản lưu 1, gross 30.000.000. Không lưu thay đổi fixture.

## Kiểm ứng dụng và giới hạn

- Orca runtime ngoài sandbox `reachable=true`, ID `b30d84b9-34d0-4fed-9b1a-cb96597091a7`; trong sandbox `orca status --json` trả `runtime_access_denied` EPERM [k:01M8P13MR9MPRNXSRWGVYMH4Z7]. Tab QA riêng mở editor trên host mới.
- Trên editor, bấm thêm giai đoạn, nhập khoảng gốc 1–6 với gross 30.000.000 và khoảng thêm 7–12 với gross 35.000.000, Enter trong ô gross: URL `/Forecast?handler=Preview`, hai giá trị và nút bỏ giai đoạn còn trong DOM, trạng thái có thay đổi chưa lưu. Trước đó Enter khi giai đoạn thêm thiếu gross cũng gọi Preview và giữ giai đoạn, đồng thời hiển thị lỗi. Đây là kiểm ở viewport mặc định, chưa thay cho ma trận bàn phím/focus các kích thước. Đếm `.badge` ở trạng thái hai giai đoạn là 54 toàn DOM; không so trực tiếp với 48 trạng thái của fixture đủ ban đầu.
- Chrome tab synthetic: Ctrl+= từ mức suy ra 100% tới chỉ báo 110%, thêm bốn lần được cây accessibility báo `Thu phóng: 200%`; Ctrl+0 hoàn về 100% (chỉ báo zoom không còn). Tuy nhiên ảnh chụp màn hình thực tại 200% hiện URL chi tiết tháng, còn cây accessibility báo tiêu đề editor: không xác định được page affinity. Không đưa ảnh có thanh tab/dấu trang cá nhân vào báo cáo, không dùng kiểm này thay cặp ảnh 200% bốn màn. Không thay cài đặt JavaScript.
- Chưa hoàn thành no-JS thật, focus/che input khi cuộn, menu giao thanh hành động, cảnh báo và độ phủ/giới hạn tháng/năm, đối chiếu contrast và số panel/ghi chú hiển thị, ảnh 200% trước/sau. Không đủ cơ sở kết luận AC-1 hoặc AC-3 đạt. Chưa kiểm screen reader hay thiết bị thật.

## Sàn và kiểm chứng

`sh .agents/skills/b-ui/scripts/floor.sh ...` trong sandbox lỗi `CreateFileMapping ... Win32 error 5`; chạy ngoài sandbox thành công, quét được một CSS (không phân tích Razor), báo F1 1, R0 3, R5 3 candidates; F1 là `repeat(3,...)`, R5 là comment stamp, R0 là màu của Google sign-in và nền QR ngoài mẫu này. Đây là candidates, không phải kết luận toàn bộ sàn đạt.

Hallmark `sloplint.mjs` trên CSS và partial với `--scope app --genre modern-minimal` mã 1: 7 FAIL, 1 WARN, 1 NOTE; gồm literal/font của Google, nền QR, hai sticky top và cảnh báo justified trên `main p:not(.save-state)`. Kiểm thị giác và hành vi của từng candidate còn thiếu; scanner không chứng minh Razor runtime. Impeccable detector chưa chạy; rubric thủ công không phải detector pass. Chưa chạy lại benchmark hay bộ test toàn phần theo chỉ dẫn; phép đo 29/11 là 444,47 → 458,60 ms, 30/30 HTTP 200 đủ 1.000 hàng, 0 lỗi mỗi phía, không chứng minh hiệu năng những sửa đổi phiên khác sau đó.

Các ảnh trước/sau cũ, các con số màu/font/primary/status và phát hiện giới hạn còn trong hai báo cáo đã dẫn. Reviewer cần đối chiếu build hiện tại với fixture và từng ảnh mới trước khi đánh giá; review độc lập và quyết định thẩm mỹ của người dùng vẫn là các bước riêng.
