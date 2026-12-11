# Mẫu Đ0 — bàn giao ảnh và bằng chứng vòng 12

**Kết luận: cần thêm bằng chứng trước khi nghiệm thu; theme chưa được người dùng chốt.** Tự kiểm của implementer theo quy trình Hallmark app và Impeccable Operate; review độc lập còn tiếp theo. Phạm vi là danh sách hồ sơ, editor, tháng và kết quả năm, chưa nhân rộng đợt 1–4.

## Mẫu để xem

Giữ Inter, bảng màu gốc, điều hướng và cách nhập quen thuộc. Trong mẫu năm, kết quả và cảnh báo được ưu tiên trước số liệu chi tiết; metadata lịch sử nằm dưới bản ghi để tra cứu. Trạng thái là thông tin, không phải nút. Khi xem mẫu, cần quyết định mức mật độ và phân cấp chữ, nhất là phần giải thích tháng và kết quả năm; nghiên cứu và ví dụ chữ ở [báo cáo anti-slop](2026-12-08-ui-anti-slop-research.md). Không coi việc qua lint là phê duyệt thẩm mỹ.

Bốn cặp đại diện 390 px: [hồ sơ trước](ui-theme-d0/2026-12-11-v12-before-profiles-390.png) / [sau](ui-theme-d0/2026-12-11-v12-after-profiles-390.png); [editor trước](ui-theme-d0/2026-12-11-v12-before-editor-390.png) / [sau](ui-theme-d0/2026-12-11-v12-after-editor-390.png); [tháng trước](ui-theme-d0/2026-12-11-v12-before-month-390.png) / [sau](ui-theme-d0/2026-12-11-v12-after-month-390.png); [năm trước](ui-theme-d0/2026-12-11-v12-before-annual-390.png) / [sau](ui-theme-d0/2026-12-11-v12-after-annual-390.png).

Các cặp này so sánh **riêng sửa breakpoint vòng 11**, không phải trước/sau toàn redesign. CSS chỉ khác 64rem → 70rem; nhiều ảnh trùng byte vì viewport không thuộc vùng thay đổi. Cặp thể hiện lỗi thực tế ở 1025 px: [trước](ui-theme-d0/2026-12-10-v11-gross-before-1025.png) / [sau](ui-theme-d0/2026-12-10-v11-gross-after-1025.png). Số 30.000.000 trước bị che, sau có đủ chỗ; phép đo và giới hạn ở [vòng 11](2026-12-10-ui-theme-d0-vong-11.md).

## Build, fixture và ma trận

HEAD `3d73872359f7f80da93ccf8ddc3461d47dbfb518`, diff sản phẩm chưa commit chỉ đổi breakpoint `site.css`. Host v12 build từ source đó bằng SDK local: `dotnet build %TEMP%/taxx-d0-v12-host/host.csproj --no-restore -p:UseSharedCompilation=false -m:1 -o %TEMP%/taxx-d0-v12-host/build`, 0 lỗi, 0 cảnh báo. Web DLL `6B92C994F7AD1242CB09B6C5D01511F244CC6CC94D92385031EE5F663D8D36E7`; runtime manifest snapshot sau `C48DBA5C3840888848A1788546611593E72AEF94BFAD8DE1FDCC7F6FD8B423CD`. Hai snapshot `TEMP/taxx-d0-v12-snapshots/{before,after}` cùng DLL và chín asset, chỉ `site.css` khác: trước `30D37BC4FC3BD150839EC1F8C2A4BDF0E7F2F0A8E85D522D357DD88A7D9B2024`, sau `EB71B27AFFA801863FC7BC9ACA9B05CBE1D598D1CAC347423C2C0288CDB64C24`; hash CSS trả qua HTTP được đối chiếu trước khi chụp. `tokens.css` là `00765CC8D9239D3066C8A9C5447622FE9C80E2C7749D984671FB69FFB111AF7B`, `workspace.js` là `E6C75A4105A210339E71B5884166FDB106B35C7BF64EC65753DB6EE02828E62A`.

Host `TEMP/taxx-d0-v12-host/build/host.dll`, cổng 5199, `SyntheticDemo=true`, `SyntheticStore=%TEMP%/taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c`, `D0_SNAPSHOT_ROOT` lần lượt trỏ snapshot trước/sau; `DemoApplication.Build` dùng biến đó làm content root. Kho và khóa được giữ nguyên. Hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, revision 1, lần tính năm `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`. Orca 1.4.257, viewport cao 900 CSS px; ảnh chỉ chứng minh phần trong khung.

| Màn normal | 320 trước/sau | 390 trước/sau | 1440 trước/sau | Zoom thực 200% |
|---|---|---|---|---|
| Hồ sơ | [trước](ui-theme-d0/2026-12-11-v12-before-profiles-320.png) / [sau](ui-theme-d0/2026-12-11-v12-after-profiles-320.png) | [trước](ui-theme-d0/2026-12-11-v12-before-profiles-390.png) / [sau](ui-theme-d0/2026-12-11-v12-after-profiles-390.png) | [trước](ui-theme-d0/2026-12-11-v12-before-profiles-1440.png) / [sau](ui-theme-d0/2026-12-11-v12-after-profiles-1440.png) | Chưa có cặp v12 |
| Editor | [trước](ui-theme-d0/2026-12-11-v12-before-editor-320.png) / [sau](ui-theme-d0/2026-12-11-v12-after-editor-320.png) | [trước](ui-theme-d0/2026-12-11-v12-before-editor-390.png) / [sau](ui-theme-d0/2026-12-11-v12-after-editor-390.png) | [trước](ui-theme-d0/2026-12-11-v12-before-editor-1440.png) / [sau](ui-theme-d0/2026-12-11-v12-after-editor-1440.png) | Chưa có cặp v12 |
| Tháng 1 | [trước](ui-theme-d0/2026-12-11-v12-before-month-320.png) / [sau](ui-theme-d0/2026-12-11-v12-after-month-320.png) | [trước](ui-theme-d0/2026-12-11-v12-before-month-390.png) / [sau](ui-theme-d0/2026-12-11-v12-after-month-390.png) | [trước](ui-theme-d0/2026-12-11-v12-before-month-1440.png) / [sau](ui-theme-d0/2026-12-11-v12-after-month-1440.png) | Chưa có cặp v12 |
| Năm | [trước](ui-theme-d0/2026-12-11-v12-before-annual-320.png) / [sau](ui-theme-d0/2026-12-11-v12-after-annual-320.png) | [trước](ui-theme-d0/2026-12-11-v12-before-annual-390.png) / [sau](ui-theme-d0/2026-12-11-v12-after-annual-390.png) | [trước](ui-theme-d0/2026-12-11-v12-before-annual-1440.png) / [sau](ui-theme-d0/2026-12-11-v12-after-annual-1440.png) | Chưa có cặp v12 |

Chrome QA riêng thử phím zoom kể cả `--restore-window` trả `window_not_focused`; không dùng resize hay CSS zoom làm thay thế. Ảnh zoom thực vòng 11 chỉ là trước sửa và bị hộp dịch che một phần. Cần một lượt Chrome nhận focus thật, chụp bốn màn trước/sau cùng snapshot ở 200%, rồi khôi phục zoom. Đây là thiếu chứng cứ, chưa chứng minh lỗi sản phẩm.

## Trạng thái và số đo

- Editor sau sửa 390: [focus](ui-theme-d0/2026-12-11-v12-after-editor-focus-390.png), [lỗi](ui-theme-d0/2026-12-11-v12-after-editor-error-field-390.png), [thiếu](ui-theme-d0/2026-12-11-v12-after-missing-390.png). Tab tới Status và Shift+Tab về Gross có `document.hasFocus()=true`, Shift+Tab `isTrusted=true`, `:focus-visible=true`, outline 2px. Khi nhập `abc`, Preview giữ giá trị và hiện lỗi; sau cuộn tâm input trả chính input qua `elementFromPoint`. Chưa bao phủ mọi vị trí và viewport.
- [Menu khi cuộn](ui-theme-d0/2026-12-11-v12-after-menu-overlap-390.png): tại điểm tâm nút Preview giao menu, `elementFromPoint` trả link Đối chiếu nguồn; menu nằm trên action. Enter hai giai đoạn đã có ở vòng 9; no-JS thật và Preview trước sửa ở vòng 11. Chưa kiểm đầy đủ menu/lỗi no-JS sau sửa. Áp dụng [k:01M98MC8HDMHYC9MC3QNJE7QPG] và [k:01M8GXPW6H7X8PSSBGG03S0VAF].
- [Preview đủ dữ liệu](ui-theme-d0/2026-12-11-v12-after-complete-390.png): 12 hàng, 48 ô mang thông tin trạng thái, gồm 38 nhãn Thực tế ẩn thị giác, 6 Dự kiến và 4 Giả định hiện theo class. Đây là đếm DOM toàn bảng, không phải 48 nhãn đồng thời nhìn thấy. Trường khấu trừ tháng 12 nháp được nhập 0 để đối chiếu với [thiếu](ui-theme-d0/2026-12-11-v12-after-missing-390.png); không lưu nháp.

Đếm computed ở đầu trang sau sửa, viewport 390×900, selector `main *`, loại `details:not([open])`, `checkVisibility`, hộp ít nhất 2×2 giao viewport; primary là `.primary`, status là `.badge,[role=status]`. Màu là số giá trị `color` khác nhau; nền gồm cả transparent, không phải số token. Một họ computed `Inter, system-ui, sans-serif` ở cả bốn màn.

| Màn | Màu chữ / nền | Primary nhìn trong vùng đo | Status nhìn trong vùng đo |
|---|---|---|---|
| Hồ sơ | 5 / 3 | 1 Tạo hồ sơ | 0 |
| Editor | 3 / 2 | 0 | 1 Bản lưu 1 |
| Tháng | 5 / 4 | 1 Sửa tháng 1 | 1 Thực tế |
| Năm | 6 / 3 | 1 Tính lại từ hồ sơ đã lưu | 3 Thực tế, Dự kiến, Giả định |

Các số này không bao gồm phần ngoài viewport và không chứng minh hover/pressed. Phép cũ trên mẫu trước/sau redesign ghi 12 màu gốc và mapping ở [báo cáo ban đầu](2026-11-29-ui-theme-d0.md). Contrast đã đo một cặp chữ phụ `rgb(82,96,87)` trên `rgb(243,246,243)` là 6,09:1 ở mẫu cũ; chưa đủ contrast computed ở trạng thái mới, hover và lỗi. Nguồn, độ phủ và giới hạn chưa được kiểm đầy đủ tại mọi vị trí cuộn; không suy từ ảnh đầu trang rằng luôn nhìn thấy.

## Provenance và cổng

Với .28, lần trước so từng dòng thêm/bớt của `bint task diff` với `git diff 518fc126^ 518fc126` theo từng tệp: UI plan 24/24 dòng, product plan 191/191 và roadmap 4/4 đều giống nhau. Metadata hunk commit lần lượt UI `+2,+1,-1/+1,+19`, product `+191`, roadmap `+4`; `git merge-base --is-ancestor 518fc126 HEAD` trả 0. `bint runs get 01M8KS33AM49GZBYC7T0VCY1Y9 --json` ghi task khác `01M8KNWXJRD07W25M5JDZCHWB2` modified cả ba. Bằng chứng chứng minh diff được liệt kê khớp commit lịch sử, không chứng minh tác giả từng dòng hay cho phép tự gỡ attribution. `bint task diff --help` không có thao tác loại attribution; lần này `bint task diff --stat` trong sandbox lỗi `insufficient permission for adding an object to repository database .git/objects`. Reviewer cần đánh giá provenance trên diff hợp lệ sẵn có, không quy việc mới vượt scope chỉ từ metadata. Không sửa tài liệu/state hoặc nới scope.

Goal đóng băng và verify gần nhất `goal-13.log`, `verify-12.log` đều qua; vòng 11 chạy riêng 13/13 goal test. Không chạy lại benchmark hoặc full suite cho báo cáo: kết quả hợp lệ cũ 444,47 → 458,60 ms, 30/30 request mỗi phía đủ 1.000 hàng, 0 lỗi. Sàn b-ui và Hallmark, kể cả candidate và giới hạn, ghi ở báo cáo vòng 11; detector Impeccable chưa chạy. Không chấm điểm audit tổng thể khi thiếu chứng cứ. Tab và host v12 riêng đã đóng; không lưu nháp hay thay zoom/JS trong lượt v12.

AC-1/3 còn thiếu baseline toàn redesign cùng fixture, cặp zoom thật và các trạng thái/contrast cần thiết; AC-2 còn thiếu computed hover/pressed toàn mẫu; AC-4 còn thiếu no-JS/menu sau sửa. Các khoảng trống ảnh hưởng quyết định nghiệm thu, không tự chứng minh bug mới. AC-5 giữ kết quả đo cũ. Reviewer xem gói này và provenance trước khi quyết định bước còn lại; người dùng vẫn là người chốt mẫu.
