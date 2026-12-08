# Mẫu Đ0 — điều chỉnh hướng thiết kế

**Đề xuất để xem, chưa chốt theme.** Phạm vi: danh sách hồ sơ, editor Forecast, chi tiết tháng và kết quả năm; không mở rộng đợt 1–4. Đây là tự kiểm implementer, chưa phải review độc lập. Cây có sẵn thay đổi từ các lượt trước; không hoàn tác hoặc ghi đè chúng.

## Hướng thứ hai sau phản hồi của người dùng

Người dùng nhận xét bản đầu gần như không thay đổi. Đã làm rõ hơn khung làm việc
trên bốn màn mẫu: điều hướng xanh đậm với trạng thái hiện tại nổi rõ, tiêu đề
lớn hơn trên desktop, vùng số nghĩa vụ nổi bật và nhóm giải thích nằm cạnh trường
nhập trên màn rộng. Chỉ dùng các token màu hiện có; trên điện thoại vẫn xếp dọc.
Các thay đổi này là phương án để xem, không chứng minh đã đạt gu thẩm mỹ của người dùng.

Ảnh bản mới nhất, cùng host, hồ sơ và bản tính bên dưới. CSS có SHA-256
`40E6D602D0F977F47EEFD4B3B180E6E5C15D429B14C562F0ABDF6033B0872CC8`; DLL vẫn là
`30E591886527038AD09402D4440190A398BA44EBCDEEEDBCCAD216500EEE075E`.

| Màn | Trước 390 | Mới 320 | Mới 390 | Mới 1440 |
|---|---|---|---|---|
| Hồ sơ | [trước](ui-theme-d0/2026-12-08-qa-5199-profiles-390.png) | [320](ui-theme-d0/2026-12-08-direction2-profiles-320.png) | [390](ui-theme-d0/2026-12-08-direction2-profiles-390.png) | [1440](ui-theme-d0/2026-12-08-direction2-profiles-1440.png) |
| Editor | [trước](ui-theme-d0/2026-12-08-qa-5199-editor-390.png) | [320](ui-theme-d0/2026-12-08-direction2-editor-320.png) | [390](ui-theme-d0/2026-12-08-direction2-editor-390.png) | [1440](ui-theme-d0/2026-12-08-direction2-editor-1440.png) |
| Tháng | [trước](ui-theme-d0/2026-12-08-qa-5199-month-390.png) | [320](ui-theme-d0/2026-12-08-direction2-month-320.png) | [390](ui-theme-d0/2026-12-08-direction2-month-390.png) | [1440](ui-theme-d0/2026-12-08-direction2-month-1440.png) |
| Năm | [trước](ui-theme-d0/2026-12-08-qa-5199-annual-390.png) | [320](ui-theme-d0/2026-12-08-direction2-annual-320.png) | [390](ui-theme-d0/2026-12-08-direction2-annual-390.png) | [1440](ui-theme-d0/2026-12-08-direction2-annual-1440.png) |

Ảnh phần năm được cuộn bằng DOM; không coi là kiểm bàn phím. Ảnh trước lấy từ
báo cáo qa-5199 với build cũ, cùng fixture và trạng thái; không đủ chứng minh
ma trận trước/sau của toàn phiếu. Các ảnh `redesign-*` phía dưới là vòng thử
trung gian, không đại diện CSS mới nhất.

## Hướng thiết kế

Người dùng cần chọn hồ sơ, nhập và đối chiếu số, nhận biết phần thiếu rồi đọc kết quả cùng giới hạn. Giữ Inter, bảng 12 màu, các control, thao tác và nội dung gross/net đã chọn. Bố cục mới tách vùng thao tác khỏi lời giải thích, dùng nhịp hàng và phân cấp số liệu để dễ quét; tránh khung lồng và hình trang trí. Trên màn rộng, vùng nhập lương và giải thích đứng cạnh nhau; trên điện thoại chúng xếp dọc. Kết quả năm đưa số chính và thông tin quyết định thành một vùng chung, hai cột trên màn rộng và một cột trên điện thoại. Hồ sơ có hàng rõ, tên dễ nhận ra; chi tiết tháng nhóm theo kết quả, dữ liệu và căn cứ. Không dùng việc khác lạ làm tiêu chí tự đạt.

## Build và dữ liệu

HEAD `a6e6617721cafff8621c893defa76931c497c00e` cùng các thay đổi chưa commit; ảnh sau từ host riêng cổng 5201, kho synthetic `taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c`, hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, revision 1, bản tính `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`. Host gọi `DemoApplication.Build` với Development, port 5201, contentRoot `src/TaxManager.Web`, cấu hình SyntheticStore trỏ kho trên; build qua SDK 10.0.404 dùng cache local. Web DLL SHA-256 `30E591886527038AD09402D4440190A398BA44EBCDEEEDBCCAD216500EEE075E`, CSS `D2CEAA93FCC0EA443D88BD7B6294A4C774BC04353AF5B9BD2EE36C7D1B637C1A`. CSS phục vụ từ cây; hash tại thời điểm chụp. Ảnh trước trong báo cáo qa-5199 dùng cùng kho, nhưng build/CSS trước thay đổi; đó là baseline cho lượt này, không phải baseline gốc của toàn phiếu.

## Nhận xét và ảnh

Bản đầu màn rộng để trạng thái bên dưới cả hai cột, tạo khoảng trống lớn; đã chuyển trạng thái vào cùng cột với các ô nhập. Số nghĩa vụ năm dẫn đầu, nguồn chưa xác minh và giới hạn vẫn ở sát kết quả. Cách nhấn và độ dài giải thích cần người dùng xem, không coi đã duyệt về thẩm mỹ.

| Màn | Trước 390 | Sau 320 | Sau 390 | Sau 1440 |
|---|---|---|---|---|
| Hồ sơ | [trước](ui-theme-d0/2026-12-08-qa-5199-profiles-390.png) | [sau](ui-theme-d0/2026-12-08-redesign-profiles-320.png) | [sau](ui-theme-d0/2026-12-08-redesign-profiles-390.png) | [sau](ui-theme-d0/2026-12-08-redesign-profiles-1440.png) |
| Editor | [trước](ui-theme-d0/2026-12-08-qa-5199-editor-390.png) | [sau](ui-theme-d0/2026-12-08-redesign-editor-320.png) | [sau](ui-theme-d0/2026-12-08-redesign-editor-390.png) | [sau](ui-theme-d0/2026-12-08-redesign-editor-1440.png) |
| Tháng | [trước](ui-theme-d0/2026-12-08-qa-5199-month-390.png) | [sau](ui-theme-d0/2026-12-08-redesign-month-320.png) | [sau](ui-theme-d0/2026-12-08-redesign-month-390.png) | [sau](ui-theme-d0/2026-12-08-redesign-month-1440.png) |
| Năm | [trước](ui-theme-d0/2026-12-08-qa-5199-annual-390.png) | [sau](ui-theme-d0/2026-12-08-redesign-annual-320.png) | [sau](ui-theme-d0/2026-12-08-redesign-annual-390.png) | [sau](ui-theme-d0/2026-12-08-redesign-annual-1440.png) |

Ảnh là phần đầu trang, riêng năm cuộn bằng DOM tới kết quả; không coi là kiểm bàn phím. Tại 320, `innerWidth/scrollWidth`: hồ sơ 320/320, editor/tháng/năm 320/305. Chưa kiểm đầy đủ cuộn, focus, Enter nhiều giai đoạn, lỗi, no-JS, zoom 200% thật hoặc screen reader trên build này. Không dùng ảnh cũ để chứng minh phần chưa kiểm. Kiểm touch chỉ là viewport giả lập. Cảnh báo Unverified, giới hạn và thiếu khấu trừ tháng 12 có trong ảnh năm 390.

## Công cụ và kiểm chứng

Sàn b-ui: `sh .agents/skills/b-ui/scripts/floor.sh site.css <4 bản sao Razor .html>` quét 5 tệp: F1=1 (repeat(3), không phải số liệu), F5=41 ứng viên input cần đọc theo ngữ cảnh Razor, R0=3 (màu Google/QR ngoài mẫu), R5=4 (3 dòng comment stamp, một chuỗi trạng thái cũ); các luật tự động khác 0. Các luật chỉ đọc không được scanner chứng nhận, F5 chưa xác minh toàn bộ; không gọi toàn sàn đạt. Razor được sao nguyên byte thành .html vì scanner không nhận .cshtml [k:01M9AD99HZ2RJW22DEHNZY03ED]. Hallmark/Impeccable áp dụng phạm vi app theo quy trình; detector runtime chưa chạy. Không đổi thước đo đóng băng.

Nhóm test goal/Enter/history trước điều chỉnh nhỏ cuối qua 25/25; build host sau điều chỉnh cuối thành công. `bint test affected --run` không chạy được: “bgraph đòi chạy cả bộ test nhưng chưa có eval.test_command”; ảnh ngoài project làm selection mở rộng full [k:01M8F671GP7FD4E6G4CVEW6E7R]. Cổng Web MVP chạy riêng sau đó: xem kết quả được báo kèm lượt làm việc; lỗi quyền sandbox không được ghi thành pass. Benchmark cũ giữ phạm vi báo cáo 29/11, không đo lại.

Các finding Bint .18 thiếu ma trận ảnh/số đếm, .19 attribution ba tài liệu và .20 cổng test host crash vẫn chưa tự đóng. Bint hiện failed do xung đột thread đang có writer; mã và ảnh lượt này cần được đưa qua vòng review/verify phù hợp, không gọi là hoàn tất phiếu. Dừng để người dùng xem mẫu.
