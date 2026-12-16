# Báo cáo duyệt UI — Forecast 01M9JV7VR5ZN28YX8T9E8BMV78

Kết luận: thiếu bằng chứng; chưa thể nghiệm thu. Implementer tự kiểm; reviewer độc lập là bước Bint tiếp theo. Phương pháp: Hallmark app và Impeccable Operate, chưa tuyên bố chạy critique upstream độc lập.

## Build và dữ liệu

- HEAD db84439c8f7f0356341b3ebd770ca58fae9e5fc8; worktree ban đầu sạch; site.css tại cây gốc có thay đổi phiên khác, không sửa cây gốc. Hai tài liệu tham chiếu 09/12 chỉ đọc.
- Route /Forecast; host synthetic riêng 127.0.0.1:5088, store `TEMP/taxmanager-web-demo-e6af0533df9442cfb02de412e3a4a96e`, hồ sơ synthetic ea05b789-859f-4da8-a076-8eac6b601611 revision 1. Fixture: gross 30 triệu/tháng, bảo hiểm 2 triệu, một người phụ thuộc, khấu trừ tháng 1 bằng 0, tháng 2–11 mỗi tháng 1 triệu, tháng 12 thiếu, trạng thái dự kiến; nghĩa vụ 3.780.000 đ. Kết quả được tính lại cùng dữ liệu nên thời điểm tạo snapshot khác.
- Trước: build Debug từ HEAD trước sửa, SHA-256 DLL ADFCFEF3CB0D228F452F411828AF38866528EDF8267B06814FDA33B19471F885. Sau: build Debug source đã sửa, SHA-256 DLL 53FEB23E85AD5FE1AC56B6519E8DAAFE3543BB27E372A7A8A359C2F4BD2EEDC2. CSS được phục vụ từ worktree tương ứng; chưa xác minh so sánh mọi asset bằng hash.
- Orca browser tab riêng; viewport 1440×900, 390×900, 320×900, device scale 1; zoom thực 200% chưa kiểm. Ảnh chỉ chứng minh phần xuất hiện trong viewport.

## Critique trước detector

Người dùng cần so sánh nghĩa vụ và khoản khấu trừ, nhận ra tháng thiếu và xem nguồn. Baseline hiển thị nghĩa vụ nổi bật, nhưng số khấu trừ nằm sau phần độ phủ và thu nhập. Mẫu đưa khấu trừ đã nhập ngay sau thông báo chênh lệch/thiếu, đặt hai độ phủ cạnh nhau trên desktop; giữ nguyên nguồn Unverified và giới hạn. Bảng 12 tháng dùng tiêu đề rõ, đường phân cách hàng và căn số; mobile tiếp tục nhóm theo tháng. Không tạo số hoặc hành động mới. Các đoạn được chuyển nguyên nội dung; chưa rút/gộp câu nghiệp vụ. Thay đổi chưa được người dùng duyệt theme, không triển khai Đ1–Đ4.

## Audit và ma trận bằng chứng

| Màn/trạng thái | 320 | 390 | 1440 | Zoom thực 200% | Ảnh/thao tác/kết quả |
|---|---|---|---|---|---|
| Bảng 12 tháng, thiếu tháng 12 và 0 tháng 1 | Có ảnh | Có ảnh | Có ảnh | Chưa kiểm | before/after-bang-thang-{320,390,1440}.png; ảnh chỉ vùng đầu bảng trên mobile |
| Kết quả năm, thiếu khấu trừ, Unverified | Có ảnh | Có ảnh | Có ảnh | Chưa kiểm | before/after-annual-result-{320,390,1440}.png |

Sau sửa tại 320: innerWidth 320, document scrollWidth 305; 12 hàng; nghĩa vụ 3.780.000,00 đ, khấu trừ thực tế 0 đ, dự kiến 10.000.000 đ, nêu thiếu tháng 12 và Unverified. Chưa kiểm đầy đủ 48 trạng thái, dữ liệu đủ/missing khác, lỗi, focus bằng phím thật, Enter, no-JS, contrast, touch, reduced motion, sidebar che hành động hay bảng thuế dùng chung. `document.hasFocus()` true chỉ xác nhận trang có focus, không chứng minh focus-visible. Chưa kiểm JS/zoom thật và không thay đổi chúng. Không tuyên bố đạt AC-4.

| Chiều audit | Kết quả | Căn cứ/giới hạn |
|---|---|---|
| Accessibility | Chưa kiểm | Cần kiểm bàn phím, focus, contrast, semantic và lỗi trên browser |
| Performance | Không yêu cầu benchmark riêng | Quyết định ngày 15/12 bỏ AC-5; chưa có dấu hiệu hiệu năng cụ thể cần đo thêm |
| Theming | Đã xem một phần | Ảnh sau ba viewport, token #2E5133 vùng thay đổi; theme chưa được duyệt |
| Responsive | Đã xem một phần | Ảnh 320/390/1440 và phép đo 320; chưa kiểm zoom thật |
| Implementation integrity | Chưa kiểm đầy đủ | Test hẹp 30/30; gate Bint dừng ở hash migration trước Web và EF |

## Công cụ và phát hiện

- Floor: `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/wwwroot/site.css src/TaxManager.Web/wwwroot/css/tokens.css <TEMP>/AnnualResult.html`. Worktree thiếu `.agents/skills`, nên đường dẫn đúng như AC-1 chưa chạy được; script từ cây gốc chạy read-only. Bản AnnualResult.html là bản sao nguyên byte Razor, chỉ là source scan; không chứng minh render. F1 một dòng CSS `repeat(3,...)`, không phải số liệu hiển thị; R0 ba dòng màu recipe Google/QR có sẵn, ngoài vùng sửa; R5 ba dòng là comment stamp có sẵn. Các luật chỉ đọc chưa được kiểm đầy đủ.
- Hallmark sloplint source CSS: 7 FAIL, 1 REFLEX, 3 WARN, 1 NOTE: các FAIL là literal/style Google, QR và detector hai sticky sidebar/thead đã tồn tại; chưa xác nhận tương tác sticky thực. WARN viền trái ở `.annual-difference` là phần mới. REFLEX ở tokens là detector nhầm giá trị font-size thành font family. Không báo detector qua.
- Impeccable detector chưa chạy; rubric audit chỉ kiểm phần ghi rõ ở trên.
- Test: `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 --filter ...` gồm Enter mặc định, thứ tự section và AnnualSavedProfileBlackBoxTests: 30/30.
- `bint task check` check-3: Core 209/209, Data 339/340; `HistoryMigrationTests.AllSixPreviousMigrationFilesRemainByteIdentical` sai SHA-256. Worktree designer `20261122161649_AddMonthlyTaxRules.Designer.cs` CRLF hash 4504D3C4..., còn git blob và cây gốc LF hash 307898C6... đúng expected. Chưa sửa protected migrations hoặc expected. Cổng không qua; Web toàn bộ và EF chưa chạy trong lượt đó.
- Restore cảnh báo NU1902/NU1903 cho Microsoft Identity 10.0.15; không thay pin package.

Bảng tóm tắt thật floor:

```text
== Tóm tắt (luật, số ứng viên, mô tả)
F1	1	số liệu/lời chứng cần nguồn
F2	0	bỏ outline không có focus-visible cùng dòng
F3	0	div/span bấm được
F4	0	img thiếu alt
F4b	0	nút chỉ có icon (kiểm aria-label)
F5	0	ô nhập (kiểm nhãn)
F6	0	animation (kiểm nhánh reduced-motion)
F11	0	tràn ngang ở màn nhỏ
R0	3	màu literal (dự án có token thì dùng token)
R1	0	gradient chuyển sắc / chữ gradient
R2	0	glow, bóng màu, vệt mờ
R3	0	nhãn chữ HOA giãn chữ
R5	3	meta nối ' · ', mũi tên dính chữ
R6	0	đánh số 01/02/03
R9	0	chuyển động trang trí
R10	0	giá trị lẻ ngoài thang
R14	0	chữ quảng cáo / chấm than / lorem
R15	0	placeholder thay nội dung thật
R17	0	animate thuộc tính bố cục
R18	0	emoji làm icon / trang trí

Số ứng viên chưa phải số lỗi: xác nhận từng dòng theo floor.md. Luật chỉ đọc được (F9, F10, F12–F15, R4, R7, R8, R11–R13, R16) không quét: tự đọc phần đã sửa.
```

## Bàn giao

Chưa xác nhận AC nào đạt. Cần xử lý byte checkout migration theo phạm vi/quyền được phép, chạy lại cổng Bint; hoàn thành xác nhận sàn và các phép kiểm browser còn thiếu theo quyết định ngày 15/12; không yêu cầu benchmark riêng. Chỉ tắt host do lượt này tạo, giữ kho synthetic và tab khác; ảnh là bằng chứng một phần, không phải kết luận nghiệm thu.

## Bổ sung bàn giao lượt sửa lõi 11/12

`bint task check 01M9JV7VR5ZN28YX8T9E8BMV78` dùng lại check-4: Core 209/209, Data 339/340; test byte migration vẫn đỏ (expected `307898C6…`, actual `4504D3C4…`). Bint báo kiểm nền gần nhất mã 0, nhưng không thay thế kết quả kiểm hẹp trên checkout này. Tệp designer có CRLF trong worktree và blob Git có LF; migration ngoài scope và là đường dẫn bảo vệ, cần người có quyền xử lý checkout rồi chạy lại check. Không đổi hash kỳ vọng.

Lượt này runner cấm mở browser và không có mạng; ảnh đã có là bằng chứng của lượt trước, không phải bằng chứng cho các thao tác chưa thực hiện. Người kiểm tiếp tục trên host synthetic riêng, giữ nguyên tab/app khác, ghi build, fixture, ảnh và trạng thái zoom/JS ban đầu:

1. Mở `/Forecast` với fixture đã ghi ở trên, lần lượt ở 1440, 390 và 320 px; cuộn hết bảng 12 tháng và kết quả năm, kiểm tháng 1 bằng 0 khác tháng 12 thiếu, nghĩa vụ, khấu trừ thực tế, dự kiến, nguồn Unverified và giới hạn hiển thị đúng.
2. Dùng Tab và Shift+Tab thật qua các ô, nút và liên kết; xác nhận focus nhìn thấy và thứ tự hợp lý. Nhập sai tiền, Preview và kiểm lỗi gắn đúng ô, giữ chuỗi đã nhập. Nhấn Enter trong ô và xác nhận Preview, không xóa tháng hoặc giai đoạn.
3. Tắt JavaScript thật trong tab kiểm, tải lại và nhập/Preview, kiểm thông báo và lỗi; khôi phục JS ban đầu. Kiểm zoom thực 200%, menu mobile và bảng bậc thuế dùng CSS chung khi cuộn ngang; khôi phục zoom ban đầu.
Các bước trên là hướng dẫn kiểm tiếp, chưa phải kết quả kiểm. Sàn và các thao tác browser còn nêu trên vẫn thiếu bằng chứng; mẫu chưa được duyệt theme.

### Khôi phục checkout theo quyết định người dùng

Lượt tiếp theo chỉ khôi phục byte `src/TaxManager.Data/Migrations/20261122161649_AddMonthlyTaxRules.Designer.cs` trong worktree riêng: so sánh xác nhận nội dung trước đó chỉ khác CRLF; SHA-256 sau khôi phục là `307898C6F2F913E8A49868C7FCBD5E69DC3A233F1B889F3EA379C12414F6937D`, khớp blob HEAD và kỳ vọng test. Không đổi hash hoặc cây chính. Lệnh kiểm đầu tiên dùng lại check-6 cũ vì Git không nhận thay đổi byte đã chuẩn hóa; cần chạy lại Bint trên mốc báo cáo này.

### Gỡ lỗi checkout ngày 15/12/2026

Theo yêu cầu người dùng giải quyết để tiếp tục triển khai, đã đối chiếu cả sáu migration cũ với hash test hiện có. Riêng AddDataProtectionAndAudit.cs trong worktree chỉ khác xuống dòng so với cây chính; byte cây chính khớp expected E47461031B210F9F2906717ADEBCE15D4F271B29067335C743728123843EEE99. Khôi phục đúng byte của riêng tệp đó trong worktree, giữ cây chính, nội dung và hash test; cả sáu tệp sau đó khớp expected.

Đã chạy dotnet test tests/TaxManager.Data.Tests/TaxManager.Data.Tests.csproj --no-restore --disable-build-servers -m:1 --filter FullyQualifiedName~AllSixPreviousMigrationFilesRemainByteIdentical --verbosity minimal trong worktree với SDK local: 1/1 passed. Đây là kiểm hẹp xác nhận gỡ lỗi checkout, chưa thay cổng verify toàn phiếu. Yêu cầu mới nằm tại docs/reviews/2026-12-15-theme-direction.md và requirement/plan/tasks cập nhật; bỏ benchmark AC-5 cũ, bộ kiểm gọn theo phần ảnh hưởng.
### Phạm vi kiểm tiếp theo quyết định 15/12

Ảnh và phép kiểm đã ghi giữ nguyên giá trị trong phạm vi build, fixture và viewport được mô tả; chưa thể suy ra các trạng thái hoặc thao tác chưa kiểm. Runner lượt hiện tại cấm mở trình duyệt, nên các bước kiểm tay ở trên vẫn cần người kiểm thực hiện; không thay đổi JS hoặc zoom trong lượt này. Không còn yêu cầu benchmark AC-5. Mẫu chưa được người dùng duyệt và chưa rollout Đ1–Đ4.

Kiểm Bint check-8 trong sandbox: build thành công, Core 209/209 và Data 340/340; Web đang chạy nhưng đã ghi lỗi `CryptographicException: Access denied` khi nhập chứng chỉ và lỗi bind Kestrel. Không coi cổng đã qua; Bint cần chạy kiểm chứng trong môi trường có quyền phù hợp. Các cảnh báo NU1902/NU1903 vẫn xuất hiện.

### Sửa bảng theo phản hồi ngày 15/12

Baseline bổ sung của phiên điều phối tại `TEMP/taxmanager-8BMV78-qa-evidence-20261215`: 1025 CSS px, badge lương tràn 26,45 px, bảo hiểm tràn 46,80 px; nền header và trang đều rgb(243,246,243). CSS mới đưa badge xuống dòng dưới số, căn phải trên desktop; bảng desktop có chiều rộng tối thiểu 60rem và cuộn trong vùng bảng khi không đủ chỗ, mobile giữ hai cột. Header dùng token nền trung tính riêng và đường phân cột ở header; không thay số, hook hay nút. Diễn đạt lại giới hạn người phụ thuộc để phân biệt câu giới hạn với nhãn kết quả, giữ nguyên ý.

Ảnh sau trong bảng ở trên thuộc build trước nhóm sửa này, **không** chứng minh sửa tràn đã đạt. Runner hiện tại cấm browser; phiên điều phối cần dùng host và fixture synthetic đã có, build lại đúng source và chụp 1440/390/320 cùng breakpoint 1025, kiểm cả 30.000.000 đ, 2.000.000 đ, 1.000.000 đ và Dự kiến/Giả định không chồng nhau hoặc che nút; kiểm cuộn tới cột thao tác. Thực hiện thêm các bước bàn phím, Enter, lỗi, no-JS, zoom và nguồn/giới hạn đã liệt kê; trả trạng thái JS/zoom ban đầu. Chưa có kết quả các phép kiểm này cho build mới.

Quét lại `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/wwwroot/site.css src/TaxManager.Web/wwwroot/css/tokens.css` thất bại `CreateFileMapping ... Win32 error 5`, không có output mới. Bảng floor cũ không đại diện cho diff mới; cần chạy lại cả CSS và bản sao nguyên byte đuôi html của Razor, xác nhận từng candidate và luật chỉ đọc. `node C:/Users/LENOVO/.agents/skills/hallmark/scripts/sloplint.mjs src/TaxManager.Web/wwwroot/site.css src/TaxManager.Web/wwwroot/css/tokens.css --scope app --genre modern-minimal`: 7 FAIL, 1 REFLEX, 3 WARN, 1 NOTE; các literal Google/QR và hai sticky là candidate có sẵn, REFLEX font là nhận nhầm token cỡ chữ; chưa xác nhận sticky bằng render. Detector Impeccable và render scanner chưa chạy. Không tuyên bố qua sàn.

Lần đầu chạy `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 --filter FullyQualifiedName~ForecastRedesignInputBlackBoxTests --verbosity minimal`: 18/19; ca loại người phụ thuộc tìm nhầm số nghĩa vụ 7.060.000 thay vì 43.400.000 vì cụm nhãn xuất hiện trước trong câu giới hạn. Sau khi diễn đạt lại câu giới hạn, chạy lại cùng lệnh thêm `-p:OutDir=<TEMP>/taxmanager-8bmv78-test-output/`: 19/19 passed. Đầu ra riêng tránh DLL bị khóa bởi lượt kiểm khác; không sửa test đóng băng. `bint task check` được gọi nhưng chờ lượt kiểm khác, chưa có kết quả mới tại thời điểm ghi. Chưa có bằng chứng đủ để kết luận AC-1, AC-2 hoặc AC-4 đạt; verify của Bint vẫn cần chạy trên cây mới.

### Bổ sung Preview tại chỗ — lượt 15/12

Build cần QA lại: source worktree sau khi chuyển `bang-thang` xuống sau phần nhập người phụ thuộc và cụm Preview/Lưu, trước `tong-quan`; ảnh `after-*` phía trên không đại diện build này. Handler Preview được gọi bằng POST có antiforgery qua `FormData`; form gốc giữ nguyên, chỉ cập nhật bảng và độ đầy đủ khi phản hồi hợp lệ. DraftToken được lấy từ phản hồi; lỗi xác thực hiện trong biểu mẫu, lỗi mạng có thông báo và cho thử lại; khi dữ liệu đổi trong lúc chờ, yêu cầu xem trước lại. Không tự lưu. Submit mặc định và POST native khi tắt JS vẫn giữ. Trạng thái đang chờ chặn submit trùng và dùng `aria-busy`/live status. Điều hướng vùng bảng theo mục người phụ thuộc để thứ tự scroll spy không quay ngược. Header dùng nền trung tính sáng, badge xuống dòng có giới hạn chiều rộng; giữ mobile hai cột.

Kiểm hẹp SDK local: `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 -p:OutDir=<TEMP>/taxmanager-8bmv78-preview-tests/ --filter "FullyQualifiedName~ForecastRedesignInputBlackBoxTests|FullyQualifiedName~Section_navigation_stays_in_the_posted_preview_document|FullyQualifiedName~Default_submit_previews_without_removing_a_period" --verbosity minimal`: 21/21 passed. Test đóng băng giữ nguyên; test thứ tự thông thường sửa theo chỉ dẫn mới. `node --check src/TaxManager.Web/wwwroot/workspace.js`: thành công. Các test HTTP không kiểm được thao tác fetch, bàn phím hoặc layout. Bint sẽ chạy verify, chưa coi cổng toàn bộ đã đạt.

Sàn `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/wwwroot/site.css src/TaxManager.Web/wwwroot/css/tokens.css src/TaxManager.Web/wwwroot/workspace.js`: thất bại `CreateFileMapping ... Win32 error 5`, không có bảng output cho diff mới; chưa xác nhận candidate hoặc các luật chỉ đọc. Hallmark 2.0.0 source scan: 7 FAIL (6 literal/font Google/QR có sẵn, 1 candidate hai sticky cần kiểm thực), 1 REFLEX (đếm nhầm token cỡ chữ thành font), 3 WARN (viền trái annual, recipe container, căn lề), 1 NOTE (khoảng cách Google có sẵn). Chưa xác nhận sticky trên browser; không gọi sàn đạt. Impeccable detector và render scanner chưa chạy.

Bàn giao QA cho phiên điều phối: build lại ra output riêng từ đúng source hiện tại, mở host synthetic và fixture cũ. Chụp trước/sau tương ứng 1440/390/320 và breakpoint 1025; đo số 30.000.000 đ, 2.000.000 đ, 1.000.000 đ và Dự kiến/Giả định không lấn cột/nút; kiểm đầy đủ 48 trạng thái, thiếu/0, nguồn và giới hạn. Thử Preview success, loading, click đôi, sửa input khi đang chờ, invalid (kể cả tháng ẩn), mất mạng rồi thử lại, Enter và Save sau Preview; kiểm không reload/nhảy, focus và scroll, DraftToken/ngày nhập, vi-VN tháng ẩn. Kiểm no-JS thực, zoom 200%, phần bảng thuế dùng chung và phục hồi JS/zoom. Các thao tác này **chưa kiểm trong runner**; ảnh cũ không chứng minh build mới. Mẫu chưa được người dùng duyệt, chưa rollout Đ1–Đ4.

### Chỉnh header và cột thao tác theo phản hồi 22:32

Header dùng token nền `#E4EAF0`, chữ `#26384A`, cỡ 14px/600 và separator riêng; cột thao tác còn 7,25rem thay 24%, hai nút giữ kích thước 44px và liên kết Bản lưu có thể xuống hàng. Quy tắc separator header trùng đã gộp. Đây là thay đổi CSS; chưa có ảnh hay phép đo trên build sau thay đổi này. Cần phiên điều phối kiểm thực ở 1440/1025/390/320, gồm cả hồ sơ có Bản lưu, số dài và trạng thái, rồi cập nhật ảnh/bằng chứng trước khi kết luận.

Phiên điều phối báo bằng chứng `TEMP/taxmanager-8BMV78-qa-evidence-20261215/async-success.json` trên build trước chỉnh CSS: loading, click đôi một fetch, success không reload, scroll 2841 giữ 2841, input giữ cùng node và lỗi mạng phục hồi nút. Các trường hợp invalid, Enter, Save sau Preview và no-JS vẫn cần đối chiếu trên app; không suy ra từ báo cáo này.

Quét lại `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/wwwroot/site.css src/TaxManager.Web/wwwroot/css/tokens.css src/TaxManager.Web/wwwroot/workspace.js` trong runner trả `fatal error - CreateFileMapping ... Win32 error 5`, exit 1, không có bảng candidate cho diff hiện tại. Cần chạy lại ngoài runner với cả bản sao Razor và xác nhận từng candidate; không coi output cũ là kết quả mới. Hallmark sloplint source sau sửa: 7 FAIL, 1 REFLEX, 3 WARN, 1 NOTE; sáu literal/font Google/QR có sẵn, candidate sticky cần kiểm browser, REFLEX nhận nhầm token cỡ chữ. Render scanner và Impeccable detector chưa chạy. `node --check src/TaxManager.Web/wwwroot/workspace.js` và `git diff --check` cho hai CSS đều thành công.

Test mục tiêu đóng băng sau chỉnh CSS: `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 --filter FullyQualifiedName~ForecastRedesignInputBlackBoxTests --verbosity minimal` với output riêng trong TEMP: 19/19 passed. Cảnh báo NU1902/NU1903 cho package Identity vẫn còn; test này không thay thế cổng verify hoặc phép kiểm thị giác.

### Recipe bảng sau phản hồi mới nhất 15/12

Hướng Mantine: một bề mặt trắng viền mảnh, header trung tính `#EEF1F4`, hàng xen kẽ rất nhẹ và separator ngang; bỏ viền xanh đầu bảng và mọi vạch dọc. Số/tháng 14px/500, nhãn trạng thái 13px/400, Dự kiến trung tính `#475569`; giữ toàn bộ nội dung và mobile hai cột. Năm cột dữ liệu chia đúng phần rộng sau khi trừ cột thao tác 7,25rem; hai icon căn phải, Bản lưu có thể xuống dòng. Các quy tắc cũ liên quan đã gộp. Đây là chủ đích thiết kế, chưa phải kết luận từ render. Recipe giới hạn `.monthly-preview`, không đổi bảng bậc thuế dùng chung.

Phiên điều phối cung cấp output thực [floor-output-css.txt](floor-output-css.txt), script `D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh`, quét hai CSS trước chỉnh recipe cuối; cần quét lại diff cuối và cả Razor/JS trước khi kết luận AC-1. Từng candidate trong output: F1 dòng `reconciliation-period` là hằng số bố cục ba cột, không phải số liệu; R0 ba dòng là màu Google/QR có sẵn ngoài recipe; R5 ba dòng là chú thích stamp Hallmark, không hiển thị UI. Các luật chỉ đọc F9, F10, F12–F15, R4, R7, R8, R11–R13, R16 chưa được xác nhận đầy đủ trong lượt này. Không kết luận sàn đạt từ output cũ.

Hallmark source scan sau chỉnh: 7 FAIL candidate (6 literal/font Google/QR cũ, 1 sticky sidebar/header cần render), 1 REFLEX nhận nhầm token cỡ chữ thành font, 3 WARN, 1 NOTE; detector render và Impeccable chưa chạy trong runner. Không đồng nhất detector với UX.

Bằng chứng tương tác điều phối cung cấp cho build trước CSS: Enter nhập gross 31 triệu cập nhật tại chỗ, Save thành công revision 2; `async-success.json` ghi loading, click đôi chỉ một fetch, scroll/input giữ nguyên, lỗi mạng phục hồi. Không suy ra kết quả invalid/no-JS hay layout mới. Cần build đúng source sau thay đổi, cùng fixture, chụp 1440/1025/390/320; kiểm 30.000.000, 2.000.000, 1.000.000 cùng Dự kiến/Giả định, cả Bản lưu, không chồng/lấn; xác nhận 48 trạng thái, ba việc chính, thiếu/0 và nguồn/giới hạn. Kiểm invalid, lỗi mạng/thử lại, no-JS, zoom, focus, phần dùng chung và khôi phục cấu hình trình duyệt. Chưa có ảnh render build này; mẫu chưa được duyệt và chưa rollout Đ1–Đ4.

Sau sửa CSS: test đóng băng ForecastRedesignInputBlackBoxTests qua 19/19 với output riêng TEMP/taxmanager-8bmv78-css-tests; git diff --check hai CSS thành công. Cảnh báo NU1902/NU1903 của package Identity còn hiện; đây không phải cổng verify toàn bộ.

### Điều chỉnh cuối: header trắng và bản lưu

Theo phản hồi mới nhất, header dùng nền `--surface`, chữ `--text-muted` 14px/600 và đường đáy nhẹ; không có vạch dọc. Cột thao tác rộng 7,25rem cho hai nút, chuyển thành 12rem khi bảng có `.month-saved-action`; năm cột còn lại chia theo đúng phần còn lại. Giữ nguyên link Bản lưu, control và bố cục mobile. Đây là thay đổi CSS sau các ảnh và phép đo trước, chưa có ảnh hoặc phép đo xác nhận trạng thái cuối.

Phiên điều phối đã cung cấp `TEMP/taxmanager-8BMV78-qa-evidence-20261215/async-invalid.json`: lỗi nhập được hiển thị, giữ `-1`, có lỗi tại ô và không điều hướng. `redesign-measurements.json` ghi trước chỉnh cuối: tại 1025/390/320 không tràn ô, 12 hàng, 47 trạng thái và một ô thiếu; hai nút đạt chiều cao 44px. Bằng chứng này chưa xác nhận cột có Bản lưu hoặc màu header mới. Cần phiên điều phối kiểm GET hồ sơ đã lưu và Preview ở 1440/1025, xác nhận ba control cùng hàng và chiều cao hàng khoảng 56–61px; kiểm lại 390/320, chụp ảnh đúng build, đối chiếu nội dung nguồn/giới hạn. Không suy kết quả từ CSS.

Output `TEMP/taxmanager-8BMV78-qa-evidence-20261215/floor-output.txt` do phiên điều phối cung cấp chỉ quét hai CSS, chưa bao gồm Razor/JS và chưa đại diện chỉnh cuối. Các candidate F1=1, R0=3, R5=3 đã đối chiếu ở trên; các luật chỉ đọc vẫn cần xác nhận. Chưa đủ căn cứ kết luận sàn hoặc review UI đạt; phần no-JS, zoom, focus và ảnh cuối cần đối chiếu bằng chứng thực tế. Benchmark 100 khoản thưởng/30 lượt đã được bỏ theo quyết định trong requirement, không phải điều kiện AC-5 hiện hành. Mẫu vẫn chờ người dùng xem trước rollout Đ1–Đ4.

### Đối chiếu lượt 16/12

Hai chỉnh sửa CSS cuối đã hiện diện khi bắt đầu lượt: `--table-header: var(--surface)`, `--table-header-text: var(--text-muted)` và cột thao tác 7,25rem, tăng lên 12rem khi có `.month-saved-action`. Không sửa thêm CSS hoặc thay đổi behavior trong lượt này; `git diff --check` đối với hai CSS thành công. Các ảnh và phép đo trước đó chưa xác nhận thiết kế cuối: cần đo GET hồ sơ lưu và Preview tại 1440/1025, chụp 1440/390/320, kiểm chiều cao hàng và ba điều khiển cùng dòng. Chưa có browser trong sandbox bước này; các phần thiếu bằng chứng, floor toàn phạm vi, no-JS và zoom vẫn như mục trên. Không xem benchmark đã bỏ là điều kiện AC-5.

Test đóng băng `ForecastRedesignInputBlackBoxTests` với SDK local 10.0.404, `dotnet test ... --no-restore --disable-build-servers -m:1 --filter FullyQualifiedName~ForecastRedesignInputBlackBoxTests`, output riêng trong TEMP: 19/19 passed. Có cảnh báo NU1902/NU1903 cho package Identity; không suy cổng verify toàn bộ đã đạt.
