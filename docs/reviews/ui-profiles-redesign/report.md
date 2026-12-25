# Báo cáo duyệt UI — Hồ sơ thuế

## Bổ sung kiểm xung đột — 25/12/2026

Nhánh đổi tên xung đột hiện gắn lỗi với `ProfileName`; test HTTP đã được bổ sung tình huống gửi `NameVersion=-1`, kiểm liên kết summary, nhãn, nội dung người dùng vừa nhập và tên đã lưu không bị đổi. Lượt chạy test có kích hoạt SDK 10.0.404 nhưng chưa trả kết quả; không coi test bổ sung đã qua. `bint task check` dùng lại `check-75.log` thất bại do tiến trình kiểm không tìm thấy SDK, còn `bg-43.log` cũng dừng ở cùng lỗi SDK trong checkout tạm. Đây là kết quả môi trường của các tiến trình đó, không phủ nhận SDK local đã kích hoạt trong phiên chạy test.

Lượt `check-76.log` tiếp theo bị Bint bỏ qua vì shell Git for Windows không khởi động trong sandbox; không tính là kiểm hẹp đã qua. Bint cũng báo không ghi được bản đồng bộ `.bint/tasks` ở cây gốc do `Access is denied` và đã lưu để ghi bù.

Các ảnh và thao tác trình duyệt ghi bên dưới là bằng chứng từ lượt trước; lượt bổ sung test này không mở trình duyệt. Để đối chiếu lại trên app: mở `/ho-so` với hồ sơ synthetic, kiểm zoom trình duyệt 200% và thao tác tạo/mở/đổi tên; tắt JavaScript thật, tải lại và kiểm liên kết Đổi tên mở form dự phòng, sau đó khôi phục thiết lập. Ảnh desktop mới nhất ghi actual 1600px, không thay cho ảnh đúng 1440px.

## Kết quả triển khai và QA mới nhất — 25/12/2026

**Phạm vi build:** source hiện tại trong worktree này, DLL `46A3F2942C55796513FD72DF05ECA6B78BF7F5EB7013406EB2406B34C69697E0`; route `/ho-so`; host synthetic riêng `http://127.0.0.1:5088` dùng lại kho `C:\Users\LENOVO\AppData\Local\Temp\taxmanager-web-demo-f41a91983589456a94899cc37a114218`. Không sửa frozen goal test; SHA frozen vẫn `1769477E90D6E833BB61AC46ABCA0ED0EAA606F20B8964B21A28676A114352C9`.

**Thay đổi xử lý finding .17:** `ForecastProfiles.cshtml.cs` thêm lỗi đổi tên với khóa `nameof(ProfileName)`, nên server error summary có `href="#ProfileName"`; test `ForecastProfilesHttpTests` kiểm label/input/summary của lỗi tên quá dài và giữ route, ID, NameVersion.

**Kiểm tự động:** build Web thành công với SDK local `10.0.404` và `MSBuildEnableWorkloadResolver=false` ở cấp môi trường (chỉ còn cảnh báo NU1902/NU1903 có sẵn). `ForecastProfilesHttpTests`: 4/4 đạt. `ProfileListRedesignBlackBoxTests` đóng băng: 16/16 đạt. `ProfileNamesAcceptanceBlackBoxTests|ProtectedBackupTests`: 30/31 đạt; một test tài khoản dừng trước assertion do `CryptographicException: Access denied` khi `DemoHost.cs:30` nhập chứng thư HTTPS, ghi nhận là giới hạn quyền môi trường.

**Kiểm nền Bint:** log `bg-42.log` chạy ngoài worktree tạm: Core 209/209, Data 339/340, Web 437/437. Data còn đỏ duy nhất `AllSixPreviousMigrationFilesRemainByteIdentical` vì `20261122161649_AddMonthlyTaxRules.Designer.cs` có SHA `4504D3C4...` thay vì expected `307898C6...`; tệp migration này ngoài scope UI/protected của lượt này, không sửa hash hoặc nội dung. Đây là blocker checkout có sẵn, không phải hồi quy giao diện.\n\n**Sàn b-ui:** lệnh `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/Pages/ForecastProfiles.cshtml src/TaxManager.Web/Pages/Forecast.cshtml src/TaxManager.Web/Pages/Shared/_Layout.cshtml src/TaxManager.Web/wwwroot/site.css src/TaxManager.Web/wwwroot/workspace.js` chạy exit 0 ngoài sandbox. Bảng thật: `F1=8; F2=0; F3=0; F4=0; F4b=0; F5=0; F6=0; F11=0; R0=4; R1=0; R2=0; R3=0; R5=3; R6=0; R9=0; R10=0; R14=0; R15=0; R17=0; R18=0`. F1/R0/R5 là candidate theo floor, không có FAIL đã xác nhận; scanner chỉ quét CSS, Razor/JS và luật chỉ đọc đã được kiểm qua test/QA.

**QA browser thực:** FontFace Source Sans 3 ở trạng thái `loaded`, body dùng Source Sans 3 và canvas `rgb(244,244,244)`. 390 CSS px: `scrollWidth=390`, ba link menu mở bằng focus + Enter, menu `280px`, mỗi link `48px` và font `16px`; Escape đóng. 320 CSS px: `scrollWidth=320`, thẻ nằm `x=16`, rộng `288px`, không cắt tên dài. Đổi tên bằng Enter mở dialog native `:modal=true`, focus `name-2a1c4857-05ca-4637-b5ef-64db93d9134f`, Escape đóng và trả focus về link `Đổi tên Thu nhập chính`. Chrome profile TEMP riêng đã kiểm zoom trình duyệt thật `200%` (Chrome hiển thị `Zoom: 200%`, nội dung vẫn đọc được và CTA/card không bị mất khỏi luồng) và JavaScript tắt thật (Chrome Settings chọn `Don't allow sites to use JavaScript`, reload `/ho-so`, link `Đổi tên` native mở fallback form có nhãn, input, `Lưu tên`, `Hủy`). Đã khôi phục Chrome về zoom `100%` và bật lại JavaScript trước khi kết thúc. Ảnh đúng build đã lưu trong scope: [qa-20261225-320.png](qa-20261225-320.png), [qa-20261225-390.png](qa-20261225-390.png), [qa-20261225-desktop-requested-1440-actual-1600.png](qa-20261225-desktop-requested-1440-actual-1600.png), [qa-20261225-chrome-zoom-200.png](qa-20261225-chrome-zoom-200.png), [qa-20261225-chrome-js-off.png](qa-20261225-chrome-js-off.png).

**Giới hạn còn lại:** Orca built-in vẫn trả `innerWidth=1600` khi yêu cầu viewport 1440 nên ảnh đó không được coi là CSS 1440 chính xác. Touch thiết bị thật và screen reader chưa kiểm; không dùng thiếu hai phép kiểm này để suy usability.

**Critique QA:** người mới thấy tiêu đề, câu mục đích và CTA `Tạo hồ sơ`; người quay lại phân biệt tên, năm, cập nhật và `Đủ/Thiếu dữ liệu`; vùng tên mở native link, `Đổi tên` tách riêng. Empty state, mobile card và menu không tràn ở các kích thước đã kiểm. Zoom 200% và no-JS fallback đã kiểm trên Chrome profile TEMP; chưa kết luận usability ngoài các thao tác đã thực hiện.

## Đối chiếu review vòng 9 — 24/12/2026

**AC-3 vẫn thiếu bằng chứng.** Năm hash source và DLL mà reviewer vòng 9 đối chiếu khớp các mốc vòng 7 dưới đây; hash goal đóng băng vẫn `1769477E90D6E833BB61AC46ABCA0ED0EAA606F20B8964B21A28676A114352C9`. `verify-12.log` qua các lệnh module: Core 209/209, Data 340/340, Web 437/437. Đây không phải lượt chạy toàn script có EF; reviewer vòng 7 đã ghi một lượt chạy script đầy đủ và EF qua trên cùng source. Lỗi thiếu SDK ở `verify-11` là lịch sử, không phải lỗi sản phẩm hiện tại.

Reviewer vòng 9 dùng app thật, DLL `93C68CF6409B84EB81FE63FCD17509F065D80EAF931655D10EA7AFB1F90A3C1C`, kho synthetic `taxmanager-web-demo-f41a91983589456a94899cc37a114218` và khóa cũ. Các ảnh sau được chép nguyên byte từ TEMP, đối chiếu SHA-256 với ảnh reviewer: `/Forecast` [320](review9-forecast-320.png), [390](review9-forecast-390.png); `/` [320](review9-index-320.png), [390](review9-index-390.png). Reviewer ghi viewport đầu không tràn, `innerWidth=scrollWidth` ở 320/390, icon đổi tên Forecast có vùng 44px và hint không bị giới hạn chiều rộng. Đây là ảnh phần đầu viewport, không chứng minh toàn trang hay toàn luồng.

Trên `/ho-so` 390, reviewer ghi Enter mở modal và Escape đóng, trả activeElement về điều khiển đổi tên. Lần đọc đó `document.hasFocus=false` nên không dùng riêng kết quả activeElement làm chứng cứ focus-visible. Thử gửi `Control+plus` qua Orca gặp `browser_error: CDP Input.dispatchKeyEvent could not be routed directly to the browser page, so it was not sent`; không có thao tác zoom thật được gửi. JavaScript chưa được tắt thật rồi tải lại. Các kiểm zoom 200%, no-JS và hồi quy toàn luồng/theme chung vẫn cần thực hiện như hướng dẫn bên dưới; touch và screen reader vẫn chưa kiểm. Runner b-feat hiện hành cấm mở trình duyệt, vì vậy lượt này chỉ đối chiếu và lưu ảnh reviewer, không tự nhận đã chạy các phép kiểm còn thiếu.

Hai finding trung bình còn mở được đối chiếu, không thay mã trong lượt này: với .10, `workspace.js:414-419` đã thay nội dung dòng tiêu đề từ response sau Save thành công; QA host synthetic được ghi ở mục sửa review 5 xác nhận nút đổi tên xuất hiện sau Save AJAX. Với .11, `ForecastProfiles.cshtml:44` hiện không có `maxlength`; QA trước đã lưu thành công tên gồm 100 ký tự tổ hợp qua fill, nhưng không phải kiểm gõ từng phím. Các finding vẫn do reviewer/Bint quyết định đóng sau khi đối chiếu; không gọi trạng thái open là đã đóng.

## Đối chiếu review vòng 8 — 24/12/2026

`verify-11.log` thất bại trước test vì tiến trình Bint không tìm thấy SDK 10.0.404; không có assertion đỏ trong log này. Giả định cần kiểm là SDK không có trong worktree: kích hoạt `scripts/dev/activate-dotnet.ps1` thành công và các tiến trình `dotnet test` của Bint dùng `.dotnet/dotnet.exe` cùng SDK `10.0.404`. Vấn đề của `verify-11` là môi trường tiến trình chạy, không phải căn cứ đổi pin hoặc sửa test. Kết quả verify trực tiếp đầy đủ của reviewer vòng 7 trên cùng source vẫn được ghi ở phần tiếp theo; không coi đó là trạng thái verify của Bint.

Lượt này chạy `bint task check 01MA6ZRRCN2KXNN14RZJE3D5XB` sau kích hoạt SDK, ngoài sandbox để Git sh khởi động được. Sau hơn năm phút lệnh chưa trả kết quả, còn ở bộ Web; đã ngắt riêng lệnh check do lượt này khởi chạy, `check-67.log` chưa có kết quả. Một lượt kiểm nền khác của Bint đang chạy độc lập, không bị dừng. Không ghi check-67 đạt hay thất bại về sản phẩm. Không đổi mã sản phẩm, migration hoặc goal đóng băng trong lượt này.

Ảnh, floor và kiểm thao tác reviewer vòng 7 được giữ ở dưới. Zoom 200%, JavaScript tắt thật và hồi quy responsive các màn dùng theme chung vẫn chưa được kiểm; touch và screen reader cũng chưa kiểm. Runner bước này cấm mở trình duyệt, nên không có bằng chứng mới cho các ô đó. AC-3 và finding .15 chưa được xác nhận đã giải quyết.

## Đối chiếu review vòng 7 — 24/12/2026

**Kết luận: còn thiếu bằng chứng AC-3.** Reviewer độc lập đã kiểm một phần trên app thật, đúng source có hash ở mục ngay sau đây; lượt b-feat này chỉ đối chiếu hash và lưu ảnh reviewer, không tự chạy browser. Review vòng 7 dùng DLL `93C68CF6409B84EB81FE63FCD17509F065D80EAF931655D10EA7AFB1F90A3C1C`, `/ho-so` trên host synthetic loopback với kho `taxmanager-web-demo-f41a91983589456a94899cc37a114218` và khóa cũ. Năm ảnh dưới đây được sao chép từ ảnh reviewer trong TEMP và so SHA-256 với nguồn; không phải ảnh tạo lại trong lượt này.

| Route / trạng thái | 320 | 390 | 1440 | Giới hạn |
|---|---|---|---|---|
| `/ho-so`, nhiều hồ sơ, tên dài | [Ảnh 320](review7-profiles-320.png) | [Ảnh 390](review7-profiles-390.png) | [Ảnh 1440](review7-profiles-1440.png) | Reviewer đo không tràn ngang; ảnh không chứng minh màn rỗng hoặc zoom 200%. |
| `/Forecast` có hồ sơ | Chưa kiểm ở vòng 7 | Chưa kiểm ở vòng 7 | [Ảnh Forecast](review7-forecast-1440.png) | Reviewer kiểm phần đầu viewport, chưa kiểm toàn luồng responsive. |
| `/` | Chưa kiểm ở vòng 7 | Chưa kiểm ở vòng 7 | [Ảnh công cụ tháng](review7-index-1440.png) | Reviewer kiểm phần đầu viewport, chưa kiểm toàn trang. |

Reviewer ghi Source Sans 3 đã tải; trên `/ho-so`, menu 320 rộng 256px, link cao 48px; Enter mở menu, Escape đóng; Enter trên Đổi tên mở modal và focus ô tên, Escape trả focus; submit tên 101 ký tự hiển thị lỗi trong modal, label và đích lỗi trỏ ô tên, chuỗi nhập được giữ. Không suy ra từ đó rằng zoom 200%, JavaScript tắt, touch hoặc screen reader đã được kiểm. Reviewer xác nhận chưa kiểm hồi quy responsive và toàn luồng các màn dùng theme chung.

Floor reviewer chạy trên ForecastProfiles, Forecast, _Layout, site.css, workspace.js, exit 0; script chỉ quét một tệp CSS. Bảng thực: `F1=8; F2=0; F3=0; F4=0; F4b=0; F5=0; F6=0; F11=0; R0=4; R1=0; R2=0; R3=0; R5=3; R6=0; R9=0; R10=0; R14=0; R15=0; R17=0; R18=0`. Reviewer phân loại F1 là %/calc, R0 là token và literal Google/QR có sẵn, R5 là comment; không xác nhận FAIL mới từ các candidate. Razor/JS và luật chỉ đọc không được script này bao phủ.

Reviewer chạy trực tiếp `powershell -NoProfile -ExecutionPolicy RemoteSigned -File scripts/dev/verify-web-mvp.ps1` ngoài sandbox: exit 0, Core 209/209, Data 340/340, Web 437/437 và EF không có thay đổi model chờ migration. Đây là kết quả reviewer, không thay trạng thái Bint `verify-10.log` thất bại trước test do không tìm thấy SDK. Hash goal đóng băng vẫn `1769477E90D6E833BB61AC46ABCA0ED0EAA606F20B8964B21A28676A114352C9`.

**Phần còn cần kiểm trên đúng build:** (1) đặt zoom trình duyệt thật 200%, kiểm reflow, chữ và điều khiển trên `/ho-so`, `/Forecast` và `/`, chụp ảnh và trả zoom về ban đầu; (2) tắt JavaScript thật trong phiên QA riêng, tải lại `/ho-so`, tạo/mở hồ sơ, mở form đổi tên dự phòng, kiểm lưu/hủy và lỗi; trên `/Forecast` kiểm đổi tên và điều hướng không làm mất dữ liệu chưa lưu, rồi bật lại JS; (3) kiểm responsive và luồng chính của các màn dùng shell/theme chung ở 320/390/1440, gồm bàn phím/focus, không tràn hoặc cắt điều khiển. Dùng kho synthetic riêng, lưu route, fixture, build và kết quả mỗi ảnh; không ghi đạt khi chưa thao tác. Runner của bước này cấm mở browser nên các mục đó chưa được thực hiện.

## Đối chiếu review vòng 6 — source hiện tại

Các ảnh và kiểm thao tác ở những lượt trước không chứng minh build hiện tại: SHA-256 hiện tại của `site.css` là `B7A0CD3643C54C718C17E7B026AE93A9B431409FF07633526B7B527FB9AC103F`, `ForecastProfiles.cshtml` là `15C0B64AD458FCD5CAF6A013F431BBC5476A5C83771E0C9F42EF9028C2010A85`, `Forecast.cshtml` là `6BA78B21DE094A8719E95874CD0C7453105FA77E7097E40FABF442FB8DCB9BDC`, `_Layout.cshtml` là `F4436A772D24825D42342D7DEA9376C2D9D7E4A4500A8BC6D3A9178F574E5A1D` và `workspace.js` là `D0BBAB1C62D585ED176F650445C4BD49EA7DA38D1F4017200F57AE55A2CF8A7D`. Các mục QA cũ bên dưới là lịch sử, không phải nghiệm thu bản này.

Ở vòng 6 runner quy định **không có trình duyệt và không thử mở trình duyệt**. Khi đó chưa có ảnh hay kết quả thao tác khớp source; review vòng 7 bổ sung phần bằng chứng được nêu ở đầu báo cáo. AC-3 vẫn thiếu các kiểm còn lại được liệt kê ở đó.

Kiểm byte hiện tại cho `AddMonthlyTaxRules.Designer.cs` là `307898C6F2F913E8A49868C7FCBD5E69DC3A233F1B889F3EA379C12414F6937D`, còn `AddDataProtectionAndAudit.cs` là `E47461031B210F9F2906717ADEBCE15D4F271B29067335C743728123843EEE99`, đều khớp test kỳ vọng. Sau kích hoạt SDK local 10.0.404, test `AllSixPreviousMigrationFilesRemainByteIdentical` đạt 1/1. Log verify-9 không tìm thấy SDK vì chưa kích hoạt trong môi trường chạy; kết quả này không chứng minh verify đã qua. Không sửa migration trong lượt đối chiếu này. Git cảnh báo checkout sau có thể đổi LF sang CRLF; cần giữ byte khi Bint tạo checkout kiểm chứng [k:01M8BMXQFP0DJEQN52P2Y97AQZ].

Thử lại floor trên năm tệp UI bằng Git sh trong sandbox thoát 1 trước khi scanner chạy: `CreateFileMapping ... Win32 error 5`. Bảng floor ở lượt trước không tự chứng minh CSS hash hiện tại. Cần chạy lại floor trên đúng source ở môi trường cho phép và đối chiếu Razor/JS riêng; không ghi floor đạt cho lượt này.

Test goal `ProfileListRedesignBlackBoxTests` build lại với SDK local đạt 16/16, hash tệp goal vẫn `1769477E90D6E833BB61AC46ABCA0ED0EAA606F20B8964B21A28676A114352C9`. Nhóm `ForecastProfilesHttpTests`, `ProfileNamesAcceptanceBlackBoxTests` và test backup chọn lọc đạt 20/21; test tài khoản còn lại lỗi `CryptographicException: Access denied` khi `DemoHost.cs:30` nạp PFX trong sandbox, trước assertion. `bint task check` bỏ qua vì cùng lỗi Git sh, log `check-63.log`; verify nền gần nhất chưa qua. Các cảnh báo package NU1902/NU1903 cũng xuất hiện khi build test; chưa đánh giá hoặc sửa package trong phiếu UI.

## Sửa review vòng 5 — kiểm ngày 24/12

Kết luận tự kiểm: đã xử lý ba phát hiện; bằng chứng UI toàn bộ build cuối vẫn cần reviewer/Bint đối chiếu, không tự nhận hoàn tất AC-3. Theme chung tiếp tục dùng Source Sans 3 theo lựa chọn người dùng. Điều khiển nhập dùng `--border-strong` từ `css/tokens.css` (`#76867b`), tách khỏi viền thẻ `#e0e0e0`. Giữ giới hạn nghiệp vụ 100 ký tự, thể hiện trong nhãn; bỏ `maxlength` HTML vì đếm UTF-16 khác hợp đồng backend.

Sau Save AJAX thành công, thay nội dung dòng tiêu đề bằng response đã lưu để có điều khiển Đổi tên ngay cả khi trước đó là hồ sơ mới; các nút trong dòng vẫn liên kết với `forecast-form`, focus sau Save trở lại nút Lưu. Test hẹp sau build: `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 --filter 'FullyQualifiedName~ForecastProfilesHttpTests|FullyQualifiedName~ProfileNamesAcceptanceBlackBoxTests|FullyQualifiedName~ProfileListRedesignBlackBoxTests'` ngoài sandbox đạt 36/36. Lượt sandbox trước có 34/36: một lỗi quyền nạp PFX và một test phát hiện nhãn thiếu giới hạn; đã bổ sung nhãn rồi chạy lại. Frozen goal SHA-256 vẫn `1769477E90D6E833BB61AC46ABCA0ED0EAA606F20B8964B21A28676A114352C9`. `git diff --check` không báo lỗi khoảng trắng.

QA Orca trên host Development synthetic riêng, `/Forecast` và `/ho-so`, DLL `93C68CF6409B84EB81FE63FCD17509F065D80EAF931655D10EA7AFB1F90A3C1C`, kho `taxmanager-web-demo-f97f2c4c2590491b90cfdf3c83d19642`: tạo và Save hồ sơ mới bằng AJAX, URL chuyển đúng ID, tiêu đề hiện tên, icon Đổi tên xuất hiện và focus ở Lưu; viền computed `rgb(118, 134, 123)` trên trắng (tỷ lệ 3,84:1). Dialog Đổi tên mở modal, focus ô tên; nhập và lưu 100 ký tự tổ hợp (200 đơn vị UTF-16) thành công, tên xuất hiện trong danh sách. Đây là kiểm thực hiện bằng fill, không phải kiểm gõ từng phím. Đã đóng tab và dừng host do phiên này tạo. Chưa kiểm lại ma trận ảnh 320/390/1440, zoom 200%, JS tắt, touch và screen reader trên build sau delta; ảnh cũ bên dưới chỉ là lịch sử.

Sàn b-ui chạy ngoài sandbox trên Forecast.cshtml, ForecastProfiles.cshtml, _Layout.cshtml, site.css, workspace.js, exit 0, script thực tế chỉ quét CSS: `F1=8 F2=0 F3=0 F4=0 F4b=0 F5=0 F6=0 F11=0 R0=4 R1=0 R2=0 R3=0 R5=3 R6=0 R9=0 R10=0 R14=0 R15=0 R17=0 R18=0`. F1 là phần trăm CSS; R0 là token và màu Google/QR có sẵn; R5 là comment; không có FAIL xác nhận từ các ứng viên này. Script không kiểm Razor/JS hoặc các luật chỉ đọc. Trong sandbox Git sh báo `CreateFileMapping ... Win32 error 5`. Verify và review độc lập của Bint cần chạy trên source cuối; kết quả xanh cũ không chứng minh delta này.

## Sửa phát hiện review 5 — viền ô nhập

Đã bỏ khai báo `--border-strong:var(--profile-border)` khỏi `site.css`; stylesheet `css/tokens.css` được nạp trước cung cấp lại token điều khiển `#76867B`, còn thẻ hồ sơ tiếp tục dùng `--profile-border: #e0e0e0`. Tính theo WCAG trên nền trắng, viền điều khiển đạt 3,84168:1; Gray20 đạt 1,32008:1 và chỉ giữ cho thẻ. Đây là tính từ token và thứ tự stylesheet, chưa phải phép đo computed style hoặc ảnh render sau sửa. CSS SHA-256 `FDEEC201781B1893860ED0E52CEA378619D05AB67A7A006491E75BF7FBE850CC`.

Đã chạy `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh` trên ForecastProfiles, Forecast, _Layout, site.css và workspace.js, exit 0; scanner quét một tệp CSS. Bảng thực: `F1=8; F2=0; F3=0; F4=0; F4b=0; F5=0; F6=0; F11=0; R0=4; R1=0; R2=0; R3=0; R5=3; R6=0; R9=0; R10=0; R14=0; R15=0; R17=0; R18=0`. F1 là giá trị CSS; R0 là token gốc và các màu sign-in/QR có sẵn; R5 là comment. Không có FAIL xác nhận trong các ứng viên. Razor/JS và các luật chỉ đọc không được script quét. Ảnh và phép đo trước sửa không chứng minh bản CSS này; cần mở lại `/Forecast` và các form dùng chung trên build hiện tại để kiểm viền, focus và các trạng thái liên quan. Giới hạn browser và các kiểm chưa hoàn tất của AC-3 vẫn như phần dưới.

`bint task check` trả về bỏ qua do Git sh gặp `CreateFileMapping ... Win32 error 5` trong sandbox (check-59.log). Kiểm nền gần nhất được Bint báo thất bại: log bg-38.log ghi checkout tạm không tìm thấy SDK 10.0.404; SDK local của worktree vẫn có. Không coi các lượt đó là test sản phẩm thành công; Bint cần chạy lại cổng verify trong môi trường phù hợp.

Sau sửa, test goal đóng băng chạy riêng với SDK local và `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --no-build --filter 'FullyQualifiedName~ProfileListRedesignBlackBoxTests' --disable-build-servers -m:1`: đạt 16/16. Hash tệp goal vẫn `1769477E90D6E833BB61AC46ABCA0ED0EAA606F20B8964B21A28676A114352C9`.

## Đối chiếu sau gián đoạn — 24/12/2026

Source hiện tại có SHA-256: `site.css` `91F1A6667328877992C9E5BF01882EE35F401E00DD8A5BCF385F96D0A1DA5A2D`, `ForecastProfiles.cshtml` `7E8F500256E0D4FBDFD562426977365D4F370FBD29E8771C25A00A12945AF870`, `_Layout.cshtml` `F4436A772D24825D42342D7DEA9376C2D9D7E4A4500A8BC6D3A9178F574E5A1D`, `Forecast.cshtml` `EA95FFAB67237724209678FE16BC0666086D4F501A7136628BE553CD82C7F663`, `workspace.js` `202A8548BEBD384A63F1A59ED39869BF0EAA2703A4D4561D0908633C8848AF4A`. Rule menu mobile hiện đặt `min-height:3rem`; phép đo 48px và ảnh ở mục QA 24/12 bên dưới là bằng chứng của lượt trước, không phải phép đo mới trong phiên này. Các ảnh không tự chứng minh zoom 200%, JavaScript tắt, touch hay screen reader.

**Giới hạn đối chiếu:** `site.css` được ghi lúc 10:30, `_Layout.cshtml` lúc 10:17 và `Forecast.cshtml` lúc 10:25, sau ảnh 10:11–10:12 và log floor 10:11 ngày 24/12. Do đó không dùng ảnh hoặc số đo trước đó để kết luận đã kiểm source cuối; mục QA và kết luận đạt cũ bên dưới chỉ có giá trị lịch sử. Cần QA trên bản hiện tại trước khi đóng phát hiện review AC-3.

Đã chạy lại `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh` với ForecastProfiles, Forecast, _Layout, site.css và workspace.js ngoài sandbox sau khi Git sh trong sandbox báo `CreateFileMapping ... Win32 error 5`. Lệnh exit 0, scanner chỉ quét CSS hash ở trên: `F1=8; F2=0; F3=0; F4=0; F4b=0; F5=0; F6=0; F11=0; R0=4; R1=0; R2=0; R3=0; R5=3; R6=0; R9=0; R10=0; R14=0; R15=0; R17=0; R18=0`. Tám F1 là phần trăm CSS; R0 gồm khai báo token và ba dòng Google sign-in/QR có sẵn; ba R5 là comment. Không có FAIL xác nhận trong các ứng viên này. Razor/JS và các luật chỉ đọc F9, F10, F12–F15, R4, R7, R8, R11–R13, R16 không được script quét; không suy scanner đã kiểm chúng.

Kiểm bổ sung cần thực hiện trên build khớp các hash trên, với kho synthetic riêng: mở `/ho-so` ở 320, 390 và 1440 CSS px, kiểm rỗng và nhiều hồ sơ/tên dài, mở đúng hồ sơ bằng vùng nội dung, dùng bàn phím mở menu và dialog Đổi tên rồi hủy/Escape; gây lỗi đổi tên để kiểm liên kết lỗi và focus. Kiểm zoom trình duyệt 200%, tắt JavaScript thật để mở form đổi tên dự phòng, và rà các route dùng theme chung gồm `/` và `/Forecast`, bảo đảm điều hướng không làm mất dữ liệu đang nhập. Ghi ảnh, build, fixture và kết quả thực tế; các bước này chưa được phiên hiện tại kiểm bằng trình duyệt.

Hai migration hiện có hash lần lượt `307898C6F2F913E8A49868C7FCBD5E69DC3A233F1B889F3EA379C12414F6937D` và `E47461031B210F9F2906717ADEBCE15D4F271B29067335C743728123843EEE99`, khớp kỳ vọng được ghi trong phiếu. Các mô tả lỗi checkout ở phần lịch sử bên dưới phản ánh lượt kiểm cũ, không phải kết quả kiểm byte hiện tại; không suy từ hash rằng toàn bộ verify đã qua.

Sau khi kích hoạt SDK local, `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --no-build --filter 'FullyQualifiedName~ProfileListRedesignBlackBoxTests' --disable-build-servers` đạt 16/16; DLL test được build bởi lượt Bint check đang chạy. Hash tệp goal vẫn `1769477E90D6E833BB61AC46ABCA0ED0EAA606F20B8964B21A28676A114352C9`.

## Kết quả triển khai và kiểm tra mới nhất — 23/12/2026

**Kết luận lượt implement:** đã triển khai mẫu thẻ đã được người dùng chốt vào `/ho-so`, giữ chức năng hiện có và sửa hai lỗi QA đã tái hiện: navbar trên `/ho-so` chỉ còn ba điểm đến native cùng hàng, còn dialog Đổi tên sau POST lỗi được mở lại bằng `showModal()` và đặt focus vào ô tên. Bố cục header cuối vòng này đặt `Hồ sơ thuế` và `Tạo hồ sơ` cùng hàng, đưa câu mô tả ra hàng riêng toàn chiều rộng; thẻ mobile giữ footer trạng thái và `Đổi tên` cùng hàng, không thêm nút Mở hồ sơ riêng.

**Phạm vi và tính toàn vẹn:** các tệp sản phẩm đã sửa là `ForecastProfiles.cshtml`, `_Layout.cshtml`, `site.css`, `workspace.js`; test thường cập nhật là `ForecastProfilesHttpTests.cs`, `ProfileNamesAcceptanceBlackBoxTests.cs`, `ProtectedBackupTests.cs`; tài liệu mẫu ở thư mục này. Giữ `Id`, `NameVersion`, `ProfileName`, revision/concurrency, route `/Forecast?id=<ID>`, trạng thái đủ/thiếu và dữ liệu rỗng/nhiều hồ sơ/tên dài. Không hiển thị số lần lưu. Tệp goal đóng băng `ProfileListRedesignBlackBoxTests.cs` vẫn nguyên vẹn, SHA-256 `1769477e90d6e833bb61ac46abca0ed0eaa606f20b8964b21a28676a114352c9`; tệp untracked này là artifact Bint, không phải thay đổi của lượt implement.

**Build và test:** đã kích hoạt `scripts/dev/activate-dotnet.ps1`, SDK `10.0.404`. Build cuối dùng output tạm, `dotnet build src/TaxManager.Web/TaxManager.Web.csproj --no-restore --disable-build-servers -m:1 -p:UseSharedCompilation=false -o %TEMP%/taxmanager-profiles-build-20261223-final`, thành công 0 lỗi, cảnh báo NU1902 Identity 10.0.15 có sẵn; Web DLL SHA-256 `7194B9308ACCAD32F32AC5350689E040BE621D6D4658293D7F8F5BAEBFE7215D`. Kiểm hẹp build output riêng: 26/26 đạt gồm frozen goal, `ForecastProfilesHttpTests`, rename/error summary, profile names và backup stale-form. Một lượt rộng hơn 36 test có 35 đạt, 1 lỗi `CryptographicException: Access denied` tại `DemoHost.cs:30` khi nạp PFX cho test account; đây là giới hạn quyền môi trường, không phải assertion UI. `git diff --check` không báo lỗi khoảng trắng. Kiểm nền `bg-37.log` chạy từ checkout tạm đạt Core 209/209 và Web 437/437; Data 339/340 còn đỏ duy nhất tại `20261122161649_AddMonthlyTaxRules.Designer.cs` do byte checkout/hash `4504D3C4...` khác expected `307898C6...`. Tệp này nằm ngoài scope allow của lượt UI và không được tự sửa protected path; đây là blocker migration có sẵn, không phải hồi quy UI.

**Dialog lỗi:** server error summary nằm bên trong dialog; khi `ModelState` có khóa `ProfileName`, cả `label[for]`, `input#ProfileName`, `aria-describedby` và link summary `href="#ProfileName"` cùng trỏ tới ô tên. Link fallback `?rename=<id>` và form POST vẫn dùng được khi tắt JavaScript. Điều này giữ quyết định hành vi đã nghiệm thu trước khi đổi bố cục [k:01MA2GCBKHHK0JWENRGWNSHQWV].

**Sàn b-ui trên source cuối:** đã chạy `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/Pages/ForecastProfiles.cshtml src/TaxManager.Web/Pages/Shared/_Layout.cshtml src/TaxManager.Web/wwwroot/site.css src/TaxManager.Web/wwwroot/workspace.js` bằng quyền shell ngoài sandbox; scanner quét 1 tệp CSS theo giới hạn của script, exit 0. Bảng thật: `F1=8; F2=0; F3=0; F4=0; F4b=0; F5=0; F6=0; F11=0; R0=4; R1=0; R2=0; R3=0; R5=3; R6=0; R9=0; R10=0; R14=0; R15=0; R17=0; R18=0`. F1/R0/R5 là ứng viên theo floor.md, không có FAIL đã xác nhận; Razor/JS không được scanner quét nên đã kiểm thủ công bằng browser và test. Output lưu tại `%TEMP%/taxmanager-profiles-qa-floor-20261223-source-final.txt`.

**QA browser trên đúng build cuối:** host synthetic riêng phục vụ output `C:\Users\LENOVO\AppData\Local\Temp\taxmanager-profiles-build-20261223-final` tại `http://127.0.0.1:5088/ho-so`, kho `taxmanager-web-demo-f41a91983589456a94899cc37a114218`; hash HTTP của `site.css` `AF202460127495FD4AFCD045C4BDB8CE66765D2D72C58A4F49C8DA194042F795`, `workspace.js` `202A8548BEBD384A63F1A59ED39869BF0EAA2703A4D4561D0908633C8848AF4A` và Source Sans 3 `042FE2CC0B933E328410D7ACBD0AA6A1873DCA5AEF81875F4BC214B08825C7B9` khớp source; FontFace Source Sans 3 `loaded`. Ảnh đúng build: 320 `C:\Users\LENOVO\AppData\Local\Temp\orca-browser-screenshots\ebe6cc21-da5c-491b-bd0c-0d62468c5c58-screenshot.png`, 390 `C:\Users\LENOVO\AppData\Local\Temp\orca-browser-screenshots\31fbc63b-6f3f-4d43-99dd-1e3245517c3d-screenshot.png`, 1440 CSS px `C:\Users\LENOVO\AppData\Local\Temp\orca-browser-screenshots\be51150e-b08c-4a9f-bc89-d89acd12062f-screenshot.png` (Orca viewport 1296×900 ở scale 0,9 cho innerWidth 1440). Cả ba không tràn ngang (`scrollWidth` bằng innerWidth); 320 card 288px, 390 card 358px, desktop card hai cột. Menu mobile mở bằng Enter, rộng 280px ở 390 và link 44px/16px; Escape đóng và trả focus về nút. Đổi tên bằng Enter mở dialog `:modal=true`, focus ô tên; Escape đóng và trả focus về link. Hover card đổi toàn bề mặt sang Gray10; Red60/Green60 contrast lần lượt 5,00/5,02 trên trắng và 4,55/4,56 trên hover. Chưa kiểm zoom trình duyệt 200%, tắt JavaScript thật, touch device hoặc screen reader; không suy pass cho các phần đó.

**QA bổ sung sau review vòng 4 — build 24/12:** sau khi sửa recipe `.profiles-shell .sidebar nav a` thành `min-height:3rem` trong media mobile, build Web mới vẫn có DLL SHA-256 `7194B9308ACCAD32F32AC5350689E040BE621D6D4658293D7F8F5BAEBFE7215D`. Trên host synthetic dùng đúng source `wwwroot`, 390 CSS px đo được ba link menu cao `48px`, font `16px`, nav rộng `280px`, `scrollWidth=innerWidth=390`; Enter mở và Escape đóng menu. 320 đo `scrollWidth=innerWidth=320`, thẻ rộng `288px`. Ảnh bền trong scope: [qa-final-320.png](qa-final-320.png), [qa-final-390.png](qa-final-390.png), [qa-final-1440.png](qa-final-1440.png). Floor chạy lại sau patch, exit 0 với cùng bảng `F1=8, F2=0, F3=0, F4=0, F4b=0, F5=0, F6=0, F11=0, R0=4, R1=0, R2=0, R3=0, R5=3, R6=0, R9=0, R10=0, R14=0, R15=0, R17=0, R18=0`; output `%TEMP%/taxmanager-profiles-floor-20261224-final.txt`. Zoom 200%, JS tắt thật, touch và screen reader vẫn chưa kiểm.

**Migration:** `src/TaxManager.Data/Migrations/20261123034403_AddDataProtectionAndAudit.cs` vẫn đúng SHA-256 `E47461031B210F9F2906717ADEBCE15D4F271B29067335C743728123843EEE99`; không đổi nội dung, hash kỳ vọng hay test migration [k:01M8BMXQFP0DJEQN52P2Y97AQZ]. Kiểm nền vẫn phát hiện byte sai ở `20261122161649_AddMonthlyTaxRules.Designer.cs`, file ngoài scope allow/protected của lượt này; không tự khôi phục file đó.

Các phần lịch sử bên dưới giữ lại critique, nguồn tham khảo và mẫu cũ để truy nguyên; chúng không thay thế bằng chứng của build cuối này.

## Đổi tên cạnh tên hồ sơ trong editor — 24/12/2026

Theo phản hồi mới, màn `/Forecast` không còn một mục `Đổi tên` đứng riêng ở dưới tiêu đề. Thao tác hiện là biểu tượng bút chì cạnh tên hồ sơ; phần tử `details/summary` native giữ nhãn truy cập `Đổi tên hồ sơ`, form `ProfileName`/`NameVersion`, nút `Lưu tên`/`Hủy` và fallback khi tắt JavaScript. Kiểm hẹp `ForecastProfilesHttpTests`: 4/4 đạt; sàn b-ui chạy trên source cuối exit 0, không có FAIL xác nhận. Một test account trong nhóm rộng hơn vẫn lỗi quyền PFX môi trường tại `DemoHost.cs:30`, không liên quan thay đổi này.

## Hợp nhất theme toàn ứng dụng — 24/12/2026

Theo chỉ đạo mới, theme của Hồ sơ thuế là mốc chung cho các màn còn lại. `site.css` đưa Source Sans 3, canvas `#f4f4f4`, surface trắng, xanh rừng, active/hover xanh nhạt, trạng thái Carbon, viền Gray20 và bo góc điều khiển vào token chung; sidebar và điều hướng các route khác dùng cùng nền `#fafbf9`, pill active và focus. Logo dùng nền xanh rừng và nét biểu tượng trên surface để không bị tối khi đặt trên shell sáng. Không đổi logic, route, nội dung nghiệp vụ hay bố cục riêng của các màn. Kiểm browser trên build theme mới xác nhận `/ho-so` và `/` cùng dùng Source Sans 3, canvas `rgb(244,244,244)`, active `rgb(226,237,227)` và nav pill `999px`; sidebar hai route cùng dùng surface theme chung sau patch cuối. Các giới hạn zoom 200%, JS tắt thật, touch và screen reader vẫn chỉ ghi một dòng vì chưa kiểm, không dùng để kết luận đạt.
## Kết quả triển khai mới nhất — 22/12/2026

**Phạm vi:** mẫu thẻ đã được người dùng đồng ý chuyển sang triển khai sau khi chỉnh empty state. Ứng dụng `/ho-so` hiện dùng thẻ hai cột trên desktop và một cột trên mobile; tên cùng vùng thông tin là liên kết native mở `/Forecast?id=<ID>`, còn `Đổi tên` là điều khiển riêng mở dialog cùng trang. Dialog điền tên hiện tại, có `Hủy`/`Lưu tên`, lỗi gắn với ô và trả focus về nút mở khi đóng. Không hiển thị số lần lưu; `Revision` và `NameVersion` vẫn đi qua store/handler để giữ concurrency.

**Thay đổi:** `ForecastProfiles.cshtml` thêm heading mô tả, empty state gọn, thẻ/card và dialog; `_Layout.cshtml` chỉ gắn shell Source Sans 3 và preload font khi route là `/ForecastProfiles`; `site.css` sửa recipe danh sách tại vị trí sở hữu, dùng canvas `#f4f4f4`, surface/card trắng, Gray20, trạng thái Carbon, vùng mở phủ toàn thẻ bằng pseudo-element và menu mobile không vượt viewport. `workspace.js` chỉ quản lý mở/đóng dialog và trả focus; không thay logic nhập tiền hay điều hướng section. CSS `p.hint` và `empty-state>p` được nới theo container chung, giữ nguyên các giới hạn prose có ý nghĩa khác.

**Kiểm chứng tự động:** `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --no-build --filter FullyQualifiedName~ProfileListRedesignBlackBoxTests` — 16/16 đạt; `... --filter FullyQualifiedName~ForecastProfilesHttpTests` — 3/3 đạt. SDK được kích hoạt bằng `scripts/dev/activate-dotnet.ps1` và xác nhận `10.0.404`. `git diff --check` không có lỗi khoảng trắng. Đây là kiểm hẹp trên build hiện tại; chưa gọi full `verify-web-mvp.ps1` trong bước này.

**Kiểm tra UI:** lệnh bắt buộc `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/wwwroot/site.css docs/reviews/ui-profiles-redesign/mau-the.html` không khởi động được Git sh vì `CreateFileMapping ... Win32 error 5`, nên không có bảng sàn và không ghi là đạt. Hallmark `sloplint.mjs` trên mockup báo 2 FAIL trước khi chỉnh; `overflow-x: clip` vẫn giữ nguyên là ngoại lệ xung đột quy tắc dự án, còn `100vw` đã đổi thành `100dvw`; các REFLEX/WARN còn lại được ghi như candidate, không coi là pass. Chưa có browser runtime trong lượt này nên chưa tuyên bố đã kiểm ảnh 320/390/1440, zoom 200%, focus thật, dialog thật hoặc contrast render. Reviewer cần kiểm các trạng thái đó trên app đúng build/fixture.

**Giới hạn ngoài phạm vi:** các ghi chú lịch sử bên dưới từng mô tả hash migration còn mở trong giai đoạn mẫu; đó là trạng thái cũ của điều phối, không phải phát ngôn người dùng và không còn là trạng thái hiện tại. Byte đã được khôi phục đúng nguồn đã đối chiếu như nêu trên; frozen goal test vẫn không bị sửa. Các ảnh PNG lịch sử bên dưới không phải bằng chứng cho bản triển khai này. Phần nghiên cứu nguồn và critique trước đây được giữ để truy nguyên, nhưng không dùng thay bằng chứng app hiện tại.

## Sửa menu mobile sau review vòng 2

Trong mẫu tĩnh, ba shell dùng `details`/`summary` với biểu tượng SVG và tên truy cập “Mở menu điều hướng”; nội dung menu nêu ba điểm đến và chỉ dẫn về các phần minh họa, không điều hướng app thật. `details` giữ trạng thái mở/đóng native; CSS quy định viền focus và menu xuất hiện ở mobile. Chưa kiểm click, bàn phím, tên/state truy cập hoặc render do giới hạn browser của runner; cần kiểm ở 320/390 cùng ba fixture, gồm Tab, Enter/Space và các điểm đến. Ảnh trước vòng này không chứng minh menu mới. Không thay shell sản phẩm.

## Chỉnh tổng thể mẫu — 22/12/2026

**Critique trước detector:** Hai ảnh phản hồi cho thấy người quay lại cần chọn đúng hồ sơ theo tên, năm, ngày cập nhật và độ đủ dữ liệu; người mới cần biết vì sao tạo hồ sơ. Ở ảnh thẻ, underline và nền hover chỉ ở phần trên khiến chân Đổi tên trông như khối tách rời; diện tích trống lớn và các mảng xanh xám làm từng phần cùng nặng. Ở ảnh rỗng, tiêu đề, hai câu và nút cùng nhắc tạo hồ sơ, trong khi nút cách thông báo. Đây là nhận xét từ ảnh phiên bản cũ, không phải kết quả thử usability.

**Hợp đồng thiết kế:** b-ui mode redo trong hệ TaxManager: Inter, xanh rừng và token nền/chữ/viền hiện có, giữ shell C. Màn có dữ liệu ưu tiên tên bằng chữ đậm màu chữ chính; năm và cập nhật giúp phân biệt, tình trạng giúp biết dữ liệu nhập còn thiếu. Vùng tên và metadata là liên kết native; Đổi tên là nút riêng mở dialog. Giảm khoảng đệm, không gạch chân tên; hover thay nền và viền cả thẻ bằng sắc độ nhẹ, focus giữ outline tức thì, reduced-motion tắt transition. Nền nội dung dùng surface trắng thay mảng xanh xám đồng loạt. Màn rỗng có một tiêu đề, một câu nêu tình trạng và mục đích, một CTA đặt ngay bên dưới. Giữ diễn giải đủ dữ liệu, không suy nghĩa pháp lý. Ví dụ một/nhiều, tên gần giống, tên dài và thiếu ngày cập nhật vẫn dùng dữ liệu synthetic.

**Kiểm tĩnh vòng này:** `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh docs/reviews/ui-profiles-redesign/mau-the.html` thoát 1 với `CreateFileMapping ... Win32 error 5`, trước khi scanner chạy; không có bảng sàn và không ghi đạt. Hallmark `sloplint.mjs ... --scope app --genre modern-minimal` báo 1 FAIL, 5 REFLEX, 2 WARN. FAIL yêu cầu `overflow-x: clip` trái ràng buộc phiếu nên không áp dụng, không gọi là pass; ba REFLEX về padding 10px giữ từ mẫu, hai REFLEX về active/disabled cần kiểm trạng thái thực khi triển khai. Hai WARN là text-wrap và meta description của tài liệu thử, không chứng minh lỗi tác vụ. Detector không thay kiểm render. Impeccable: accessibility và responsive chưa kiểm trình duyệt; performance chưa đo, thay đổi chỉ ở mẫu tĩnh; theming đối chiếu token, chưa kiểm ảnh; implementation integrity chưa kiểm sản phẩm. Không chấm điểm khi thiếu bằng chứng.

**Giới hạn:** Đây là HTML mẫu, chưa triển khai sản phẩm và chưa được duyệt. Các PNG cũ trong thư mục không phải ảnh của lần sửa này. Runner quy định “KHÔNG có mạng ra ngoài ... và KHÔNG có trình duyệt. Đừng thử cài dependency hay mở trình duyệt rồi thử lại khi hỏng”; vì vậy chưa thể render mẫu mới ở 320/390/1440, kiểm contrast bằng render, hover, bàn phím hoặc dialog. Không suy ra khả năng sử dụng từ mã nguồn. Cần kiểm các bước thủ công ở phần dưới trên đúng phiên bản mới; sau duyệt còn phải kiểm app thật, đúng ID và persistence. Không thay shell, route, handler hoặc dữ liệu sản phẩm.

## Cập nhật mẫu hộp thoại — 22/12/2026

**Trạng thái:** mẫu mới chưa được duyệt; chưa sửa ứng dụng hoặc test. Các ảnh `mau-the-1440.png`, `mau-the-320.png` và `mau-the-390-doi-ten.png` thuộc bản trước, không phải bằng chứng của mẫu này. Mẫu `mau-the.html` là HTML tĩnh dùng fixture synthetic, không phải build `/ho-so`.

Mẫu mới dùng một liên kết native bao quanh tên, năm, ngày cập nhật và tình trạng; nút Đổi tên là phần tử riêng ngoài liên kết. Đổi tên mở dialog cùng trang với tên hiện tại, Hủy và Lưu tên; bản mẫu chỉ đổi chữ tại chỗ, không lưu hồ sơ. Tên và năm giúp nhận ra hồ sơ; ngày cập nhật giúp phân biệt bản gần giống; đủ/thiếu nói về dữ liệu nhập 12 tháng, không xác nhận pháp lý. Màn rỗng giải thích tạo hồ sơ để bắt đầu; màn một và nhiều hồ sơ giữ cùng cách chọn. Tên dài được phép xuống dòng. Không hiển thị số lần lưu; revision và hành vi sản phẩm chưa được thay đổi.

So sánh hàng/bảng/thẻ cùng fixture vẫn ở `mau-so-sanh.html`; sau phản hồi mới, đề xuất là thẻ hai cột trên desktop, một cột trên mobile. Viền xác định vùng thẻ, không thêm vạch ngăn trang trí. Shell giống nhau để tách lựa chọn bố cục nội dung khỏi sidebar. Phần mẫu không chứng minh người mới hay người quay lại hiểu thao tác; cần phản hồi và kiểm tác vụ thực tế.

**Nguồn Google do điều phối cung cấp:** [Xem và mở tệp trong Drive](https://support.google.com/drive/answer/2423485?hl=vi) hướng dẫn nhấp đúp mở tệp; [Sắp xếp tệp](https://support.google.com/drive/answer/2375091?hl=vi) hướng dẫn chế độ danh sách để phân biệt tên tương tự. Hai nguồn này không chứng minh giao diện thẻ hiện tại hay dialog đổi tên, và lượt này không quan sát tài khoản Google. Chỉ tham khảo ý tưởng tài nguyên có tên rõ; đề xuất TaxManager mở bằng một lần chọn liên kết, không sao chép tương tác chọn nhiều hoặc nhấp đúp. Các ví dụ sản phẩm và hướng dẫn khác được ghi ở phần nghiên cứu trước; không bổ sung nguồn mạng chưa đọc.

**Kiểm tĩnh:** Python `HTMLParser` xác nhận ba liên kết hồ sơ, ba nút đổi tên riêng không lồng trong liên kết, một dialog và ID duy nhất. Đây không phải kiểm hoạt động trình duyệt. `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh docs/reviews/ui-profiles-redesign/mau-the.html` thoát 1, Git sh báo `fatal error - CreateFileMapping ... Win32 error 5`; không có bảng tóm tắt cho mẫu này, không kết luận floor đạt. Môi trường bước ghi rõ: “KHÔNG có mạng ra ngoài ... và KHÔNG có trình duyệt. Đừng thử cài dependency hay mở trình duyệt rồi thử lại khi hỏng”. Vì vậy chưa chụp hoặc kiểm render/focus/keyboard mẫu mới, không dùng ảnh cũ thay thế.

**Cần kiểm thủ công khi có môi trường browser:** mở mẫu tại 320, 390 và 1440 CSS px, chụp đúng phiên bản và fixture; kiểm rỗng/một/nhiều, tên dài và thiếu dữ liệu. Dùng Tab/Shift+Tab và Enter kiểm liên kết cùng menu chuột phải/mở tab mới; Đổi tên chỉ mở dialog của đúng thẻ, focus vào ô, Tab nằm trong dialog, Escape/Hủy trả focus đúng nút. Kiểm tên rỗng có lỗi gắn ô, nhập lại giữ dữ liệu, Lưu tên chỉ thay mẫu. Kiểm zoom 200%, JS tắt và focus hiển thị. Sau khi duyệt và triển khai, lặp các thao tác tạo/mở đúng ID/đổi tên và lỗi trên app thật; đối chiếu handler, NameVersion, missing khác 0. Chưa có bằng chứng usability hay nghiệm thu của người dùng.

**Cập nhật sau phản hồi 22/12/2026:** mẫu và nhận định hàng ở phần báo cáo ban đầu bên dưới là lịch sử, đã được thay bằng phần cập nhật cuối tài liệu. Người dùng thích thẻ hơn và yêu cầu bỏ số lần lưu; chưa chốt mẫu thẻ chi tiết.

Kết luận: **chưa nghiệm thu, chờ người dùng xem/chốt mẫu**. Phạm vi là so sánh bố cục danh sách `/ho-so`; ứng dụng và hành vi sản phẩm chưa sửa. Reviewer: agent tự kiểm; chưa có review độc lập hoặc thử usability với người dùng. Phương pháp: đối chiếu Hallmark app và Impeccable Operate theo quy trình dự án.

## Build và dữ liệu

- Mốc worktree: `bb44bf13ee`; diff sản phẩm không có. Mẫu là `mau-so-sanh.html` mở bằng `file://` trong Orca, không phải bản build ứng dụng. Không có ảnh trước/sau ứng dụng trong lượt này.
- Fixture synthetic gồm hai hồ sơ cùng năm 2026: một đủ, một thiếu, một tên dài và thiếu ngày cập nhật; ba phương án dùng cùng dữ liệu. Có thêm hình mẫu rỗng và một hồ sơ.
- Orca 1.4.313, viewport yêu cầu 390×844 CSS px; ảnh `mau-390.png` là ảnh toàn trang của mẫu tĩnh, không chứng minh hành vi app. Nội dung vùng client đo được 375 px khi đặt viewport 390 do thanh cuộn. CSS mẫu dùng cùng giá trị màu theme; font Inter cục bộ chưa xác nhận nạp được qua file URL trong Orca.
- `orca full-screenshot` ở 320 và 1440 báo `browser_error: Screenshot timed out — the browser page did not draw a frame.` Chưa có ảnh hai cỡ đó, chưa kiểm zoom thật; tab kiểm riêng đã đóng, không thay đổi JS hoặc zoom của người dùng.

## Critique trước detector

Người dùng cần hiểu màn dùng để lưu dữ liệu thu nhập, tạo hồ sơ đầu tiên hoặc tìm đúng hồ sơ đã lưu. Giữ shell C, hành động tạo và tên hồ sơ làm điểm mở; năm, ngày cập nhật và tình trạng giúp phân biệt, số lần lưu để ở mức phụ. “Đủ dữ liệu” vẫn giữ giải thích 12 tháng, không ngụ ý quyết toán hay xác nhận pháp lý.

Ba cách dùng cùng fixture: hàng gom thông tin theo từng hồ sơ và xếp lại trên mobile; bảng dễ đối chiếu cột ở desktop nhưng phải cuộn ngang trên mobile; thẻ tách từng hồ sơ nhưng dùng nhiều chiều cao. Đề xuất hàng cho cả hai kích thước, với đổi tên riêng khỏi tên. Đây là nhận định thiết kế, chưa chứng minh người dùng thực hiện tác vụ thành công. Shell giống nhau ở cả ba mẫu để so riêng bố cục nội dung; không đề xuất đổi sidebar.

Mã hiện có cho thấy `/` là công cụ tính tháng; đăng nhập có ReturnUrl, có thể có xác nhận dữ liệu thử. Đề xuất `/ho-so` làm đích mặc định cần xử lý riêng ngoài scope; không thay auth, route, PageModel hay store. Deep link phải giữ đúng đích. Chưa kiểm luồng entry thực trên browser.

## Audit và ma trận bằng chứng

| Màn/trạng thái | 320 | 390 | 1440 | Zoom thật 200% | Ảnh/thao tác/kết quả |
|---|---|---|---|---|---|
| Mẫu tĩnh: hàng, bảng, thẻ, rỗng, một | Chưa có ảnh: timeout | Ảnh toàn trang mẫu; client 375 px | Chưa có ảnh: timeout | Chưa kiểm | `mau-390.png`; các control trong hình minh họa không tương tác. |
| App `/ho-so` | Chưa kiểm | Chưa kiểm | Chưa kiểm | Chưa kiểm | Chờ chốt mẫu và triển khai. |

Chưa kiểm focus thật, Tab/Shift+Tab, Enter, tạo/mở/đổi tên, lỗi, JS tắt, touch, screen reader hay contrast của app sau triển khai. Ảnh mẫu cho thấy bảng cần cuộn ngang; chưa chứng minh bàn phím truy cập được vùng cuộn. Không tuyên bố điểm audit, usability hay accessibility đạt.

## Công cụ và phát hiện

- Sàn b-ui chạy `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh docs/reviews/ui-profiles-redesign/mau-so-sanh.html`, exit 0, quét 1 tệp. Các dòng khác 0 dưới đây là số ứng viên, không phải số lỗi:

```text
== Tóm tắt (luật, số ứng viên, mô tả)
F1  0  số liệu/lời chứng cần nguồn
F2  0  bỏ outline không có focus-visible cùng dòng
F3  0  div/span bấm được
F4  0  img thiếu alt
F4b 0  nút chỉ có icon (kiểm aria-label)
F5  0  ô nhập (kiểm nhãn)
F6  0  animation (kiểm nhánh reduced-motion)
F11 2  tràn ngang ở màn nhỏ
R0  1  màu literal (dự án có token thì dùng token)
R1  0  gradient chuyển sắc / chữ gradient
R2  0  glow, bóng màu, vệt mờ
R3  0  nhãn chữ HOA giãn chữ
R5  0  meta nối ' · ', mũi tên dính chữ
R6  0  đánh số 01/02/03
R9  0  chuyển động trang trí
R10 0  giá trị lẻ ngoài thang
R14 0  chữ quảng cáo / chấm than / lorem
R15 0  placeholder thay nội dung thật
R17 0  animate thuộc tính bố cục
R18 0  emoji làm icon / trang trí
```

- F11 hai dòng là `min-width` của bảng nằm trong vùng cuộn chủ đích, cần kiểm keyboard khi thành UI thật; không kết luận pass cho app. R0 là giá trị theme khai báo trong `:root` cho mẫu tĩnh, giữ để mở được qua file URL. Các luật chỉ đọc F9, F10, F12–F15, R4, R7, R8, R11–R13, R16 chưa hoàn tất audit.
- Hallmark `sloplint.mjs` chạy trên phiên bản mẫu trước bổ sung token nội tuyến: báo 11 FAIL, 2 REFLEX, 3 WARN, trong đó thiếu stamp, spacing token và yêu cầu `overflow-x: clip`; quy trình dự án không cho dùng `clip`. Kết quả không phải pass của bản cuối; chưa chạy render. Impeccable detector chưa chạy; không coi rubric thủ công là detector pass.
- Chưa chạy test app: không có mã ứng dụng được sửa. Kiểm hẹp và verify do Bint điều phối, kết quả ghi riêng khi có.

## Bàn giao

AC-1 và AC-4 chưa hoàn thành vì chưa có phản hồi/chốt mẫu; AC-2 và AC-3 chưa chứng minh trên sản phẩm sau triển khai. Cần người dùng xem mẫu desktop/mobile và xác nhận phương án hoặc yêu cầu điều chỉnh trước khi sửa sản phẩm; tiếp theo cần kiểm browser và báo cáo lại trên đúng build/fixture. Không bịa kết quả usability.

## Cập nhật sau phản hồi — mẫu thẻ

Người dùng yêu cầu bỏ số lần lưu khỏi phần hiển thị, bỏ các vạch tạo cảm giác AI, thiên về thẻ và muốn khảo sát ví dụ thật. `mau-the.html` có hai phương án trên cùng fixture: thẻ hai cột/một cột mobile và thẻ gọn toàn chiều ngang; cả hai chỉ hiển thị tên, năm, cập nhật, trạng thái và Đổi tên. Không có vạch phân tách trang trí hay khối trạng thái giả nút. Tên là điểm mở; Đổi tên mở disclosure riêng với input có nhãn. Nút lưu bị vô hiệu trong mẫu: không có dữ liệu thực bị thay đổi. Trạng thái rỗng và một hồ sơ dùng cùng kiểu thẻ hai cột. Tên dài và ngày cập nhật thiếu có trong fixture.

Đề xuất thẻ hai cột ở desktop và một cột ở mobile; chưa coi là được duyệt. Thẻ gọn tiết kiệm chiều dọc nhưng nút phụ cạnh tên có thể làm tên dài hẹp hơn. Đây là đánh giá của agent, không phải đo lường hoặc thử người dùng.

### Nguồn đã đọc ngày 22/12/2026

- [GitHub — trang Microsoft](https://github.com/microsoft): HTTP 200; HTML công khai có các `pinned-item-list-item` trong lưới hai cột desktop, mỗi mục có tên repository là liên kết và metadata theo đối tượng. Ví dụ này chứng minh một sản phẩm lớn dùng thẻ, không chứng minh cách đó tối ưu cho người dùng TaxManager; không mang ngôn ngữ, thống kê hay chức năng GitHub sang mẫu.
- [IBM Carbon — Tile](https://www.carbondesignsystem.com/building-blocks/core/components/tile/guidelines): HTTP 200; tile gom nội dung liên quan, có thể dùng để điều hướng, và tài liệu phân biệt tile đơn giản với card nhiều hành động. Áp dụng việc tổ chức nội dung theo từng hồ sơ; không sao chép component hoặc cho toàn thẻ thành link có lồng điều khiển.
- [USWDS — Card](https://designsystem.digital.gov/components/card/): HTTP 200; card tập hợp nội dung và hành động về một chủ đề, làm điểm vào thông tin chi tiết. Áp dụng tên, năm, ngày và trạng thái trên từng hồ sơ; không thêm hình ảnh hay số liệu để lấp thẻ.
- Tra Figma Community trả HTTP 403; đường Figma best practices thử trước trả 404. Trang Google Drive thử trả nội dung mua dung lượng, không chứng minh bố cục thẻ; các nguồn này không được dùng làm căn cứ. Các nguồn trên là hướng dẫn và ví dụ công khai, không phải bằng chứng usability với người dùng TaxManager.

### Kiểm mẫu và giới hạn

Trên cùng worktree `bb44bf13ee`, Orca 1.4.313 mở mẫu `file://`; `mau-the-1440.png` chụp viewport 1440×900, `mau-the-320.png` chụp viewport 320×800 và `mau-the-390-doi-ten.png` chụp viewport 390×844 khi disclosure đầu tiên mở. Ảnh chỉ là vùng nhìn của mẫu tĩnh, chưa phải ảnh app/build sản phẩm; sau ảnh chỉ thêm `aria-label` phân biệt tên từng disclosure, không thay hiển thị. Đã xem cả ba ảnh. Orca click vào Đổi tên ở thẻ đầu báo `expanded=true`, hiện textbox đúng nhãn và nút Lưu tên disabled. Chưa kiểm bàn phím thật, focus trang, zoom, touch, contrast hoặc mở đúng ID của app. Tab riêng đã đóng; chưa thu thập phản hồi usability.

Sàn b-ui chạy trên cả `mau-the.html` và `mau-so-sanh.html`, exit 0:

```text
== Tóm tắt (luật, số ứng viên, mô tả)
F1	0	số liệu/lời chứng cần nguồn
F2	0	bỏ outline không có focus-visible cùng dòng
F3	0	div/span bấm được
F4	0	img thiếu alt
F4b	0	nút chỉ có icon (kiểm aria-label)
F5	0	ô nhập (kiểm nhãn)
F6	0	animation (kiểm nhánh reduced-motion)
F11	2	tràn ngang ở màn nhỏ
R0	2	màu literal (dự án có token thì dùng token)
R1	0	gradient chuyển sắc / chữ gradient
R2	0	glow, bóng màu, vệt mờ
R3	0	nhãn chữ HOA giãn chữ
R5	2	meta nối ' · ', mũi tên dính chữ
R6	0	đánh số 01/02/03
R9	0	chuyển động trang trí
R10	0	giá trị lẻ ngoài thang
R14	0	chữ quảng cáo / chấm than / lorem
R15	0	placeholder thay nội dung thật
R17	0	animate thuộc tính bố cục
R18	0	emoji làm icon / trang trí
```

F11 chỉ báo hai dòng của bảng cuộn trong bản so sánh cũ, không thuộc mẫu thẻ mới; chưa kiểm truy cập bàn phím của bảng. R0 là token nội tuyến trong hai mẫu tĩnh. R5 là dấu phân cách trong hai tiêu đề **tài liệu so sánh**, không nằm trong giao diện hồ sơ. Luật chỉ đọc vẫn chưa được audit đủ, không kết luận app đạt sàn.

Hallmark `sloplint.mjs mau-the.html --scope app --genre modern-minimal`: 2 FAIL (thiếu stamp và yêu cầu `overflow-x: clip`), 4 REFLEX (hai khoảng padding, trạng thái active/disabled), 2 WARN; dự án cấm `overflow-x: clip`, và stamp không là bằng chứng kiểm app. Chưa chạy Impeccable detector hoặc Hallmark render; chưa có kết quả Floor/Reflex cho app.

Rủi ro rõ ràng trước triển khai: `tests/TaxManager.Web.Tests/Forecasting/ForecastProfilesHttpTests.cs:112` đang yêu cầu chuỗi `1 lần lưu`. Yêu cầu mới bỏ hiển thị số lần lưu mâu thuẫn trực tiếp với assertion này, trong khi phiếu giữ test frozen. Không thay test hoặc tuyên bố cổng xanh; cần giải quyết mâu thuẫn trước khi triển khai/hoàn tất. Việc giữ dữ liệu revision trong store không bị ảnh hưởng bởi mẫu.

AC-1 chưa đạt vì mẫu desktop/mobile chưa được chốt. AC-2–AC-4 chưa được chứng minh trên sản phẩm; cần kiểm đầy đủ sau khi mẫu được duyệt và mâu thuẫn test được xử lý. Không tự sửa route, handler, dữ liệu hoặc app shell.

## Cập nhật tiếp theo — lời hướng dẫn và điểm mở

Bản hiện tại của `mau-the.html` thay các ảnh mẫu thẻ phía trên; những ảnh đó thuộc phiên bản cũ và không chứng minh bản này đã được render. Hai bố cục vẫn dùng cùng hai hồ sơ synthetic có tên gần giống, trong đó một tên dài và thiếu ngày cập nhật; thêm trạng thái rỗng và một hồ sơ. Các nút tạo và mở là minh họa, không tạo hay mở dữ liệu thật. Phương án đề xuất vẫn là hai cột desktop, một cột mobile, chưa được chốt.

- Câu dưới tiêu đề giải thích có thể tạo để lưu dữ liệu thu nhập hoặc mở để tiếp tục tính thuế. Trạng thái rỗng chỉ dẫn đến nút Tạo hồ sơ đã có, không lặp một CTA.
- Tên giúp nhận diện; năm phân biệt kỳ, ngày cập nhật là manh mối bổ sung (có cả trường hợp chưa có thông tin); tình trạng đủ/thiếu nói về dữ liệu đã nhập, với giải thích 12 tháng như ứng dụng hiện có, không xác nhận nghĩa vụ pháp lý. Không hiển thị số lần lưu.
- Mỗi thẻ có một nút Mở hồ sơ riêng và một disclosure Đổi tên riêng; tên không còn là một điểm mở thứ hai, không lồng vùng bấm. Nhãn truy cập của từng nút mở phân biệt hai tên tương tự. Viền thẻ giúp nhận diện phạm vi hồ sơ; không có vạch ngăn trang trí lặp.
- Với một hồ sơ, vẫn có nút mở rõ; nhiều hồ sơ và tên dài cho phép đối chiếu trước khi mở. Đây là phân tích tĩnh, chưa xác nhận cách xuống dòng, focus hay lựa chọn đúng qua thao tác thật; thiếu và số 0 vẫn phải kiểm ở sản phẩm, không suy ra từ fixture minh họa.

Đối chiếu bằng mã nguồn `ForecastProfiles.cshtml`: route, handler, ID, `NameVersion`, dữ liệu và logic chưa được sửa; lưu ý assertion `1 lần lưu` ở `ForecastProfilesHttpTests.cs:112` phải đối chiếu manifest frozen trước khi sửa sản phẩm, theo chỉ dẫn điều phối mới, không mặc định kết luận test đó frozen. Không thay đổi app shell hoặc entry/deep link. Các quan sát nguồn GitHub, IBM Carbon và USWDS tại phần trước thuộc lần đọc được ghi nhận trước đó; không có truy cập mạng mới trong lượt này. Áp dụng UI/UX Pro Max cho nhãn input và tên truy cập, frontend-design cho câu hướng dẫn theo tác vụ, b-ui và Hallmark app theo hệ Inter/xanh rừng có sẵn; chưa coi đó là kết quả kiểm render hay usability.

Kiểm lượt này: `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh docs/reviews/ui-profiles-redesign/mau-the.html` không khởi động được Git sh: `CreateFileMapping ... Win32 error 5`. Không có bảng sàn cho bản mới; bảng trước không còn là bằng chứng của bản này. Phiên này không có trình duyệt theo giới hạn bước, nên chưa có ảnh hay walkthrough bản mới ở 320/390/1440, bàn phím, focus hoặc zoom. Chưa kiểm app; không có test sản phẩm được chạy cho thay đổi tài liệu. Cần chạy lại floor và kiểm mẫu sau khi có môi trường phù hợp, rồi chụp và kiểm app đúng build/fixture sau khi triển khai. Không thay kết quả tự kiểm bằng kết luận usability.

Kiểm tay đề nghị: mở mẫu tại 320, 390 và 1440; ở trạng thái rỗng tìm Tạo hồ sơ; ở một/nhiều hồ sơ đọc tên, năm, cập nhật và trạng thái rồi chọn Mở hồ sơ tương ứng; thử Đổi tên, Tab/Shift+Tab/Enter và focus, đặc biệt tên dài. Sau khi mẫu được chốt và sản phẩm được sửa, lặp trên `/ho-so` với dữ liệu synthetic, xác minh mở đúng ID, đổi tên và lỗi; kiểm thiếu khác 0 và deep link theo phạm vi bị ảnh hưởng.

## Cập nhật lời chỉ dẫn — lượt tiếp theo

Mẫu `mau-the.html` bổ sung chỉ dẫn chọn theo tên và năm trước danh sách; câu mở đầu nói rõ tạo hồ sơ để lưu và quay lại chọn hồ sơ để tiếp tục. Trạng thái rỗng giải thích có thể lưu để tiếp tục sau. Mỗi nhãn truy cập của nút Mở hồ sơ chứa nguyên tên thẻ và năm để phân biệt hai tên gần giống; Đổi tên vẫn là disclosure riêng. Đây là đề xuất nội dung, chưa có bằng chứng người mới hiểu hoặc chọn đúng. Không có sản phẩm, handler hay dữ liệu nào được sửa.

Kiểm tĩnh bằng Python `html.parser`: ID duy nhất, năm nhãn input có đích và năm nút mở có tên/năm; không thay thế kiểm trình đọc màn hình hay tương tác. `floor.sh` không khởi động: Git sh báo `CreateFileMapping ... Win32 error 5`, không có bảng sàn cho bản này. Hallmark sloplint tĩnh: 1 FAIL (34 đòi `overflow-x: clip`, xung đột lệnh cấm của dự án), 5 REFLEX (ba khoảng padding, trạng thái active/disabled của mẫu tĩnh), 2 WARN (cân dòng tiêu đề và meta description); chưa xác minh render. Không coi kết quả này là sàn b-ui đạt.

Ảnh cũ không chứng minh mẫu hiện tại. Lượt chạy có chỉ dẫn rõ “KHÔNG có mạng ra ngoài ... và KHÔNG có trình duyệt. Đừng thử cài dependency hay mở trình duyệt rồi thử lại khi hỏng”, mâu thuẫn với quyền QA Orca trong phiếu: chưa có ảnh 320/390/1440 mới, chưa kiểm thao tác/focus, chưa đọc thêm nguồn sản phẩm trên mạng. Ba skill `.agents/skills/ui-ux-pro-max/SKILL.md`, `.agents/skills/b-ui/SKILL.md`, `.agents/skills/frontend-design/SKILL.md` không hiện diện trong worktree; không tuyên bố đã đọc chúng trong lượt này. Hallmark app đã đối chiếu theo quy trình dự án. Các nguồn đã đọc trước đây và giới hạn của chúng được giữ ở phần trên; không coi HTTP 200 là bằng chứng giao diện.

Trước khi hỏi chốt mẫu, cần môi trường cho phép render mẫu hiện tại và đọc thêm nguồn sản phẩm chính thức: chụp 320/390/1440, kiểm rỗng, một/nhiều hồ sơ, tên dài, Đổi tên và Tab/Shift+Tab/Enter; ghi fixture và kết quả thật. Chỉ sau khi người dùng chốt mẫu mới sửa sản phẩm và kiểm `/ho-so` trên build synthetic đúng, gồm tạo/mở đúng ID, đổi tên, thiếu khác 0 và hành vi lỗi.

## Rà lại điều kiện kiểm chứng

`bint task check` trả lại kết quả kiểm hẹp ngày 22/12: không qua vì tiến trình không tìm thấy SDK 10.0.404; log là `check-15.log`. `D:/Project/taxxManager/.dotnet/dotnet.exe --list-sdks` cho thấy máy có SDK 10.0.404 ở cây gốc, nhưng worktree chưa có `.dotnet` theo `scripts/dev/activate-dotnet.ps1`. Đây là thông tin chuẩn bị môi trường, không phải kết quả test sản phẩm. Bint báo lần kiểm nền gần nhất qua, nhưng không có log được in để đối chiếu phạm vi hoặc cây chạy; không coi đó là bằng chứng kiểm hẹp đã qua.

Lượt này vẫn bị chỉ dẫn sandbox cấm mở trình duyệt và mạng; chưa thể bổ sung ảnh hiện hành hay kiểm các nguồn sản phẩm chính thức mới. Không dùng các ảnh cũ để đại diện cho mẫu hiện tại. Cần chạy lại kiểm chứng trong môi trường có SDK/cache hợp lệ và thực hiện QA mẫu ở môi trường được phép mở trình duyệt trước khi hỏi chốt thiết kế.

## Mẫu hiện tại — liên kết thẻ và hộp thoại

Phần này thay các mô tả tương tác cũ ở trên: `mau-the.html` dùng tên và vùng thông tin làm một liên kết mở; nút Đổi tên là phần tử riêng ngoài liên kết, mở hộp thoại trong trang. Câu đầu ở trạng thái một/nhiều hồ sơ chỉ rõ chọn tên để tiếp tục hoặc tạo hồ sơ mới; khi rỗng, câu hướng dẫn dẫn tới Tạo hồ sơ. Tên và năm giúp phân biệt, ngày cập nhật bổ sung manh mối, đủ/thiếu chỉ mô tả dữ liệu nhập. Viền xác định phạm vi thẻ; không dùng các đường kẻ trang trí hoặc hiển thị số lần lưu. Mẫu dùng hai hồ sơ synthetic tên gần giống, một tên dài, một ngày cập nhật thiếu; chưa chứng minh lựa chọn đúng trong sử dụng thực.

Đổi tên điền tên hiện tại, có Hủy, Lưu tên và thông báo khi tên trống; thay đổi chỉ nằm trong trang mẫu. Mã mẫu gọi `showModal()` và trả focus về nút mở khi đóng, nhưng Escape, vòng focus, tên truy cập, lỗi và thao tác bàn phím **chưa được kiểm trên trình duyệt**. Liên kết mẫu chỉ dẫn đến ghi chú giới hạn, không mở ID thật. Nút Tạo hồ sơ là minh họa. Chưa có bằng chứng chức năng sản phẩm hoặc usability.

Nguồn Google do điều phối cung cấp: [Xem và mở tệp](https://support.google.com/drive/answer/2423485?hl=vi) hướng dẫn nhấp đúp để mở tệp; [Sắp xếp các tệp](https://support.google.com/drive/answer/2375091?hl=vi) đề cập chế độ danh sách để phân biệt tên tương tự. Hai nguồn không chứng minh thiết kế thẻ hay dialog hiện tại, và lượt này không truy cập tài khoản Google. TaxManager đề xuất một lần nhấp liên kết native, không sao chép cơ chế chọn hay nhấp đúp của Drive. Những ví dụ sản phẩm và hệ thống thiết kế đã đọc ở các mục trước giữ nguyên giới hạn bằng chứng của chúng.

Chỉ dẫn runner lượt này cấm mở trình duyệt và mạng, dù phiếu cho phép QA Orca; vì vậy không có ảnh 320/390/1440 của phiên bản hiện tại, không kiểm focus, zoom, touch hay tương tác thực, cũng không khảo sát thêm website. Ảnh cũ và kết quả scanner cũ không đại diện bản này. `check-19.log` báo không tìm thấy SDK 10.0.404 trong môi trường kiểm; `probe-check-1.log` báo thiếu SDK tại `.dotnet` worktree. Không coi đó là test xanh hay lỗi nghiệp vụ. Bốn skill được giao đã đọc từ cây gốc và Hallmark từ thư mục người dùng trong lượt này; không gọi việc đọc rubric là kiểm render.

Trước khi xin chốt, người kiểm cần mở mẫu hiện tại ở 320/390/1440, chụp đúng fixture; thử tạo ở trạng thái rỗng, nhận diện tên gần giống/tên dài, chọn liên kết, mở Đổi tên và kiểm Tab, Shift+Tab, Enter, Escape, Hủy, lỗi tên trống và focus trở lại nút đúng. Sau khi người dùng chốt mới triển khai, kiểm trên `/ho-so` bằng build và kho synthetic xác định, gồm mở đúng ID, đổi tên, thiếu khác 0 và lỗi. Phần app và test frozen chưa sửa.

Kiểm tĩnh PowerShell trên mẫu hiện tại: có ba liên kết mẫu, hai lời hướng dẫn và mã gọi mở dialog/trả focus; đây chỉ là kiểm chuỗi, không chứng minh HTML render hoặc tương tác. `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh docs/reviews/ui-profiles-redesign/mau-the.html` dừng trước khi chạy với `CreateFileMapping ... Win32 error 5`, không có bảng sàn. `bint task check` báo bỏ qua kiểm hẹp do cùng lỗi, log `check-21.log`; kết quả nền được báo qua nhưng không kèm log nên không xác nhận phạm vi hay cây đã kiểm.

## Đối chiếu review độc lập vòng 1

Reviewer đã mở chính mẫu dialog ở viewport 320×800 bằng Orca 1.4.313, không phải app sản phẩm: Đổi tên trên thẻ thứ hai mở đúng tên và không điều hướng; ô tên nhận focus. Tab đến Hủy, Shift+Tab về ô, với `document.hasFocus=true` và `:focus-visible=true`; Escape và Hủy đóng dialog, trả focus đúng nút. Tên trống hiện lỗi và `aria-invalid`; sửa rồi lưu chỉ đổi thẻ đã chọn trong mẫu. Một chuỗi ba lần Tab đưa focus ra browser chrome, vì vậy chưa chứng minh vòng focus hoàn chỉnh. Ảnh reviewer chỉ là tệp tạm, không phải bộ ảnh bàn giao 320/390/1440; các PNG `mau-the-*` trong thư mục vẫn là bản disclosure cũ. Các kiểm này không chứng minh mở đúng ID, lưu thật hay usability.

Reviewer chạy lại sàn b-ui trên hai HTML: Git sh dừng với `CreateFileMapping ... Win32 error 5` trước khi scanner chạy, không có bảng kết quả cho mẫu hiện tại. Hallmark tĩnh báo 3 FAIL, 6 REFLEX, 5 WARN trên hai HTML; hai FAIL yêu cầu `overflow-x: clip` trái quy tắc dự án, một liên quan stamp tài liệu so sánh. Không đồng nhất kết quả đó với sàn b-ui. Impeccable detector, zoom 200%, no-JS, touch, screen reader và ảnh hiện tại ở ba viewport vẫn chưa kiểm.

Log `verify-1.log` dừng tại thiếu SDK 10.0.404, không có assertion test đỏ; `goal-2.log` cũng dừng tại `activate-dotnet.ps1` vì worktree thiếu SDK. SDK đúng phiên bản và cache có ở cây gốc, nhưng chưa chuẩn bị được môi trường worktree hoặc chạy lại test trong lượt này. Không thay pin hay ghi cổng xanh. Chỉ dẫn runner ghi rõ “KHÔNG có mạng ra ngoài ... và KHÔNG có trình duyệt. Đừng thử cài dependency hay mở trình duyệt rồi thử lại khi hỏng”, mâu thuẫn với quyền QA Orca trong phiếu; lượt này không mở browser hoặc đọc mạng. Cần môi trường được phép để có bộ ảnh và kiểm bổ sung trước khi trình mẫu chốt; sau đó mới triển khai và kiểm hợp đồng sản phẩm.


## Vòng mẫu mới — thanh sáng và thẻ trung tính (22/12/2026)

### Critique trước detector

Người mới cần nhận ra nơi tạo hồ sơ; người quay lại cần chọn đúng hồ sơ theo tên, năm, cập nhật và tình trạng. Ảnh phản hồi cho thấy nút tạo quá nặng, thanh điều hướng xanh đặc cạnh tranh với nội dung, viền bao và ô trắng Đổi tên chia thẻ thành hai bề mặt khi hover. Những lựa chọn đó làm khó quét danh sách dù các dữ kiện cần thiết đã có. Giữ tên và vùng thông tin là liên kết native; Đổi tên là nút riêng, không nằm trong liên kết.

### Quyết định mẫu

- Thanh sáng giữ tên sản phẩm màu xanh rừng; mobile có nút menu SVG mở danh sách điều hướng mẫu. Nút Tạo hồ sơ gọn hơn, vẫn là hành động nổi bật. Các điểm đến chỉ là minh họa.
- Thẻ dùng nền xám trung tính, không viền bao, đổi sắc độ cả thẻ khi hover; nút Đổi tên trong suốt và có phản hồi riêng nhẹ, không có ô trắng. Focus vẫn có outline rõ; reduced-motion bỏ transition.
- Tên, năm, ngày cập nhật và đủ/thiếu giúp phân biệt hồ sơ; giải thích đủ dữ liệu giữ nghĩa nhập liệu, không kết luận pháp lý. Màn rỗng giữ một thông báo và một điểm tạo. Dialog chỉ đổi chữ trong mẫu, không lưu dữ liệu.
- Tham khảo [Notion Marketplace](https://www.notion.com/templates): orchestrator đã cung cấp ảnh desktop trước/sau hover thật và ảnh mobile không đăng nhập. Ảnh cho thấy thẻ danh mục nền xám không viền, hover đổi nền toàn thẻ, thanh desktop sáng và menu mobile dạng icon. Không đo màu, contrast hay thời gian chuyển của Notion; không suy ra hành vi tài khoản. Áp dụng nguyên tắc bề mặt và thứ bậc, không sao chép nội dung marketing. Các nguồn Google/GitHub và giới hạn quan sát ghi ở phần trước.

### Kiểm chứng và giới hạn

Đây là mẫu HTML synthetic, chưa phải build sản phẩm và chưa được duyệt. Chỉ dẫn runner của lượt này ghi rõ: “KHÔNG có mạng ra ngoài ... và KHÔNG có trình duyệt. Đừng thử cài dependency hay mở trình duyệt rồi thử lại khi hỏng”; vì vậy không mở Orca, không có ảnh 320/390/1440 hoặc kiểm hover, contrast, menu, dialog, bàn phím/zoom thực cho bản này. Các ảnh cũ không chứng minh bản mới. Cần mở mẫu ở ba độ rộng, kiểm trạng thái rỗng/một/nhiều, tên dài, menu, liên kết native và hộp thoại (Tab, Escape, Hủy, lỗi, trả focus) trước khi nghiệm thu; chưa có usability test. Không thay sản phẩm, test frozen hoặc migration. Verify-4/goal-4 trước đó đỏ do hash migration checkout CRLF; điều phối quyết định giữ scope UI và không mở scope sửa migration; không coi cổng đã qua.

Kiểm tĩnh lượt này: Python `html.parser` ghi nhận 3 menu details, 1 dialog và không có button/form/anchor lồng trong anchor; `git diff --check -- docs/reviews/ui-profiles-redesign` không báo lỗi. Đây không chứng minh hành vi trình duyệt. `sh D:/Project/taxxManager/.agents/skills/b-ui/scripts/floor.sh docs/reviews/ui-profiles-redesign/mau-the.html` thoát 1: `CreateFileMapping ... Win32 error 5`; không có bảng sàn thật cho bản này.

Hallmark `sloplint.mjs ... --scope app --genre modern-minimal` thoát 1: 1 FAIL, 5 REFLEX, 2 WARN. FAIL đòi `overflow-x: clip`, bị quy trình dự án cấm; không áp dụng để che tràn. REFLEX gồm khoảng đệm 10px ở menu và dialog, cùng thiếu rule active/disabled; đây là mẫu tĩnh và chưa có trạng thái disabled, cần đánh giá thao tác thật trước khi kết luận. WARN là thiếu text-wrap balance và meta description cho tài liệu mẫu. Detector không thay render/contrast; Impeccable detector chưa chạy.


## Vòng mẫu navbar sau phản hồi — 22/12/2026

### Critique trước detector

Ảnh navbar trắng bị phản hồi là cứng và không nổi bật: thương hiệu cùng ba nhãn nằm thành một hàng chữ gần đồng trọng lượng; trạng thái hiện hành chỉ khác độ đậm và màu. Người dùng cần nhận ra vị trí hiện tại, chuyển giữa ba công việc và vẫn thấy hồ sơ là trọng tâm. Trang rỗng cần điểm tạo; trang có dữ liệu cần tên, năm, cập nhật và trạng thái để chọn. Giữ thẻ trung tính và đổi tên riêng.

### Phương án

Mẫu nhóm dấu nhận diện và tên TaxManager riêng, tiếp theo là ba vùng điều hướng có biểu tượng và nhãn; mục Hồ sơ thuế có nền xanh nhạt, các mục khác có nền hover nhẹ. Mobile giữ nút menu và cùng thứ tự, có chỉ báo trang hiện tại. Các đích ngoài mẫu là minh họa. Từ [Google Flights](https://www.google.com/travel/flights), ảnh do điều phối cung cấp trước/sau hover cho thấy nhóm thương hiệu tách nhóm điều hướng, mỗi đích có icon và vùng bấm, đích hiện tại có nền nhấn; ảnh hover cho thấy mục khác đổi sắc độ. Áp dụng thứ bậc này cho ba đích TaxManager, không sao chép chức năng du lịch hoặc viền từng mục. Không đo màu, contrast hay thời gian chuyển của nguồn.

Font Inter: kết quả điều phối qua HTTP localhost cho biết FontFace `loaded`, `document.fonts.check(16px Inter)=true`, font HTTP 200; ảnh file URL cũ dùng fallback dù computed font-family ghi Inter. Vì vậy không kết luận Inter gây cảm giác AI; typography còn phụ thuộc cỡ, độ đậm, khoảng cách và thứ bậc. Mở mẫu qua `http://127.0.0.1:8769/docs/reviews/ui-profiles-redesign/mau-the.html` khi server điều phối còn chạy.

### Giới hạn bàn giao

Đây là HTML mẫu, chưa sửa app. Runner của lượt này ghi “KHÔNG có mạng ra ngoài ... và KHÔNG có trình duyệt. Đừng thử cài dependency hay mở trình duyệt rồi thử lại khi hỏng”; không có ảnh mới 320/390/1440, kiểm hover, focus, menu hoặc dialog thực. Ảnh Inter do điều phối cung cấp là bản trước chỉnh navbar, không đại diện bản này. Cần kiểm ba viewport, Tab/Shift+Tab, Enter, menu, liên kết mở native, đổi tên/Escape/trả focus, zoom và contrast trước nghiệm thu. Không có usability test.

Verify-4/goal-4 đỏ tại `AllSixPreviousMigrationFilesRemainByteIdentical`: byte checkout migration CRLF khác hash gốc LF; điều phối quyết định giữ scope UI và không mở scope sửa migration. Đây không phải lỗi thiếu SDK hay bằng chứng hồi quy mẫu. Không sửa migration hoặc test frozen. Mẫu chờ người dùng xem/chốt; không coi các tiêu chí sản phẩm, sàn và QA là đạt.

Kiểm tĩnh HTML bằng `html.parser`: 3 navbar desktop, 6 liên kết báo trang hiện tại cho desktop/mobile, 1 dialog, không có anchor/button/form lồng trong anchor; không chứng minh hành vi. `floor.sh` dừng trước khi chạy với `CreateFileMapping ... Win32 error 5`, không có bảng sàn. Hallmark sloplint mẫu hiện tại: 1 FAIL (đòi `overflow-x: clip`, trái quy tắc dự án), 7 REFLEX (khoảng cách ngoài thang 4px, thiếu active/disabled), 2 WARN (text-wrap và meta description); khoảng cách là lựa chọn mẫu cần đánh giá qua render, disabled không có chức năng tương ứng, active chưa kiểm thực. Impeccable detector chưa chạy. Không xem detector là QA.


## So sánh hai bề mặt thẻ — 22/12/2026

### Critique trước detector

Ảnh thẻ xám hiện tại có tên nổi rõ nhưng bề mặt lớn và khoảng trống dưới trạng thái tạo cảm giác nặng; chữ tên khá đậm. Ảnh panel Google Flights người dùng gửi có nền xanh nhạt, một viền cùng tông và chữ nhẹ hơn. Đây là panel thông tin, không phải bằng chứng rằng Google dùng cùng mẫu cho hồ sơ hoặc trạng thái tương tác. Người dùng cần phân biệt hai hồ sơ bằng tên, năm, ngày cập nhật và đủ/thiếu, rồi mở hồ sơ hoặc đổi tên riêng.

### Hai phương án cùng dữ liệu

Trong `mau-the.html`, A giữ thẻ trung tính không viền; B dùng nền xanh rừng rất nhạt, một viền mảnh, tiêu đề bớt đậm và giảm khoảng trống quanh trạng thái và thao tác. Cả hai lặp đúng hai hồ sơ synthetic cùng dữ liệu, thứ tự, nhãn và dialog; không thêm icon, không dùng màu để biểu thị lựa chọn. Vùng tên và thông tin vẫn là liên kết native, Đổi tên là nút riêng. Nền hover của B đổi trên toàn thẻ; focus dùng outline hiện có. Hai phương án là đề xuất để nhìn và chọn, không kết luận cái nào tốt hơn khi chưa render và chưa có phản hồi.

Màu navbar và panel được khai báo trong `:root`; nền chữ dấu thương hiệu cũng dùng token, không còn `color:white` ngoài root. Typography vẫn là Inter: điều phối đã xác nhận tải thật qua HTTP ở vòng trước; xem tại `http://127.0.0.1:8769/docs/reviews/ui-profiles-redesign/mau-the.html` nếu server còn chạy.

### Giới hạn

Chưa kiểm ảnh hay thao tác bản này ở 320/390/1440, hover/focus, contrast, bàn phím hoặc dialog: runner cấm trình duyệt. Ảnh các vòng trước không đại diện hai phương án mới. Cần kiểm những nội dung này trước nghiệm thu và không suy kết quả usability. Chỉ chỉnh mẫu và báo cáo, chưa sửa sản phẩm, migration hoặc test frozen; verify-4/goal-4 vẫn đỏ do hash migration checkout, theo kết quả đã ghi ở trên.

Kiểm tĩnh Python: nội dung hai cặp hồ sơ giống nhau; mỗi thẻ có một liên kết và nút đổi tên riêng, không lồng phần tử tương tác trong liên kết; không có màu hex, hàm màu hoặc `color:white/black` ngoài khối token CSS. Không chứng minh render hay tương tác. `floor.sh` dừng với `CreateFileMapping ... Win32 error 5`, không có bảng kết quả. Hallmark sloplint: 1 FAIL (yêu cầu `overflow-x: clip` trái hợp đồng dự án), 8 REFLEX (khoảng cách ngoài thang, thiếu active/disabled), 2 WARN (text-wrap, meta description). Khoảng cách là đề xuất cần kiểm render, mẫu không có trạng thái disabled; chưa kiểm active thật. Không gọi kết quả này là sàn b-ui đạt.


## Mẫu hướng B với Source Sans 3 — 22/12/2026

Người dùng chọn hướng B và yêu cầu đổi font để xem trước; đây chưa phải duyệt triển khai. Mẫu hiện chỉ trình bày panel xanh nhạt, một viền mảnh, ở trạng thái nhiều và một hồ sơ. Tên và thông tin là liên kết mở; Đổi tên là nút riêng mở dialog. Các giá trị là synthetic; màu panel không biểu thị chọn hồ sơ.

Source Sans 3 variable được điều phối cung cấp từ [Google Fonts, ofl/sourcesans3](https://github.com/google/fonts/tree/main/ofl/sourcesans3); bản sao và giấy phép SIL Open Font License 1.1 nằm trong `fonts/`. Mẫu dùng một font qua token `--font-ui`, `@font-face` local và `font-display: swap`; title thẻ 600, điều hướng 500/600, metadata 15px. Đây là ngoại lệ do yêu cầu mới của người dùng đối với quy ước Inter, chỉ áp dụng cho mẫu. Độ đậm và khoảng cách là đề xuất chưa kiểm render, không khẳng định font mới tốt hơn từ mã nguồn.

Runner cấm trình duyệt: chưa xác nhận font tải thật, ảnh 320/390/1440, ngắt dòng, hover, menu, dialog, bàn phím và contrast của phiên bản này. `font-display: swap` có thể hiển thị font dự phòng trước khi tải; cần kiểm `document.fonts` sau `ready` khi xem qua HTTP, không dựa vào computed font-family. Không dùng ảnh cũ làm bằng chứng bản Source Sans 3. Chưa sửa sản phẩm, migration hoặc test frozen; verify và các finding cũ giữ nguyên.

Kiểm tĩnh Python: bản sao font 646340 byte và OFL 4579 byte khớp byte nguồn điều phối; ba thẻ đều là panel, có một dialog và không lồng control trong anchor. SHA-256 font `042fe2cc0b933e328410d7acbd0aa6a1873dca5aef81875f4bc214b08825c7b9`. Không chứng minh font tải qua trình duyệt hoặc tính dễ đọc. Sàn b-ui dừng trước khi chạy do `CreateFileMapping ... Win32 error 5`, không có bảng sàn. Hallmark sloplint: 1 FAIL yêu cầu `overflow-x: clip` trái hợp đồng dự án; 8 REFLEX về khoảng cách và active/disabled, 2 WARN về text-wrap và meta description. Khoảng cách và active cần kiểm render; mẫu không có trạng thái disabled. Impeccable detector chưa chạy.


## Tinh chỉnh trạng thái và nút — 22/12/2026

Người dùng nhận xét mẫu Source Sans 3 ổn hơn và đề nghị chữ Thiếu dữ liệu màu đỏ. Mẫu dùng token `--danger` riêng, không đổi màu warning của lỗi dialog. Nút Tạo hồ sơ, Đổi tên và nút dialog cùng bo 8px; input cũng bo 8px. Các đích navbar giữ pill 22px như một nhóm điều hướng, khác hình dạng có chủ đích theo vai trò. Hover Đổi tên dùng nền xanh alpha 4% nhẹ hơn, focus-visible giữ nguyên. Không đổi hành vi hay màu biểu thị lựa chọn.

Điều phối đã kiểm bản Source Sans 3 trước tinh chỉnh qua HTTP: font loaded, desktop 1440 và mobile 390 không tràn ngang; bằng chứng đó không chứng minh bản vừa sửa. Lượt này runner cấm trình duyệt nên chưa kiểm render, menu, dialog, focus, hover, zoom hoặc contrast thực của bản mới. Mẫu dùng dữ liệu synthetic, chưa chốt triển khai. Verify và finding migration trước vẫn giữ; điều phối quyết định giữ scope UI, không sửa migration.

Tính contrast theo WCAG từ giá trị sRGB token: `#a12e35` trên `#f3f8f4` là 6,61:1 và trên `#e9f3eb` là 6,25:1, đều trên 4,5:1 cho chữ thông thường; đây là phép tính màu, chưa kiểm render. Kiểm tĩnh xác nhận bốn control dùng token 8px, navbar desktop giữ pill 22px và hover riêng. Probe đầu bắt nhầm selector `.panel-card .rename`, probe điều chỉnh chọn rule độc lập đã qua; không phải lỗi sản phẩm. `floor.sh` dừng do `CreateFileMapping ... Win32 error 5`, không có bảng sàn. Hallmark sloplint: 1 FAIL đề nghị `overflow-x: clip` trái hợp đồng dự án, 8 REFLEX về khoảng cách/active/disabled và 2 WARN về text-wrap/meta description; chưa kiểm active thực, không có trạng thái disabled. Impeccable detector chưa chạy.

`bint task check` cuối dùng lại `check-29.log`, không qua vì tiến trình không tìm thấy SDK 10.0.404; SDK đã được chuẩn bị ở worktree nhưng lần check này không nhận được môi trường đó. Bint báo kiểm nền qua không kèm log, không dùng thay bằng chứng kiểm cây hiện tại. Không chạy full suite trong vòng chỉ sửa mẫu.


## Điều chỉnh sắc đỏ — 22/12/2026

Theo phản hồi màu đỏ cũ chưa hợp nền, chữ Thiếu dữ liệu chuyển sang đỏ gạch `#8f3d32` và độ đậm 500; trạng thái đủ, nền, bo góc và hover được giữ. Tính từ token sRGB: contrast 6.78:1 trên nền thường và 6.41:1 trên nền hover, đều trên 4,5:1; phép tính không thay cho kiểm render hoặc đánh giá chữ 500 trong thực tế. Mẫu chưa được chốt, dữ liệu synthetic; chưa kiểm browser trong lượt này.


## Bảng màu Carbon IBM cho panel — 22/12/2026

Theo yêu cầu bắt chước bảng màu có sẵn, mẫu áp dụng token từ [Carbon Design System — Color tokens](https://carbondesignsystem.com/guidelines/color/tokens/), nguồn đã được mở qua HTTP: nền panel trắng, Gray10 `#f4f4f4` cho hover, Gray20 `#e0e0e0` cho viền, Gray100 `#161616` cho chữ, Gray70 `#525252` cho chữ phụ, Red60 `#da1e28` cho Thiếu dữ liệu và Green60 `#198038` cho Đủ dữ liệu. Carbon chỉ áp cho nội dung/card; xanh thương hiệu, Source Sans 3, bố cục, navbar pill và thao tác giữ nguyên. Không tuyên bố đã khảo sát một ứng dụng IBM cụ thể.

Đây là delta token tối thiểu, không thêm badge, icon, trạng thái chọn hoặc biến thể mới. Mẫu dùng dữ liệu synthetic và vẫn chờ người dùng chốt; không sửa sản phẩm, migration hay test frozen.


Kiểm tĩnh delta Carbon: các mã màu mới nằm trong `:root`, không có raw color ngoài token. Tính contrast sRGB trên nền trắng: Red60 `#da1e28` 5,00:1; Green60 `#198038` 5,02:1; Gray100 `#161616` 18,10:1; Gray70 `#525252` 7,81:1. Không chạy lại full scan/test theo yêu cầu delta tối thiểu; đây là phép tính token, chưa thay thế kiểm render.


## Nới chú thích theo chiều rộng thẻ — 22/12/2026

Theo phản hồi người dùng, chú thích “Đủ dữ liệu” không còn giới hạn `max-width:72ch`; recipe dùng `width:100%` trong thẻ để tận dụng vùng đọc. Container của thẻ vẫn quyết định độ rộng và media query hiện có giữ việc tự xuống dòng trên mobile. Bảng màu Carbon, Source Sans 3, bố cục và thao tác không đổi. Đây là delta mẫu nhỏ, chưa triển khai sản phẩm.


## Giữ canvas xám nhạt — 22/12/2026

Theo phản hồi người dùng, giữ canvas ngoài `#f4f4f4` để nền không chói; bề mặt màn, navbar và thẻ vẫn trắng, viền vẫn Gray20 `#e0e0e0`. Mẫu hiện đã có đúng các token này nên không tạo thêm thay đổi thị giác. Kiểm tĩnh xác nhận `--background:#f4f4f4`, `--surface:#ffffff`, `--card:#ffffff`, `--panel-surface:#ffffff` và `--panel-border:#e0e0e0`; các phần tử dùng token tương ứng. Mẫu chờ người dùng xem/chốt, chưa triển khai sản phẩm.


## Canvas màn và menu mobile — 22/12/2026

Theo phản hồi mới, `.screen` bên trong mockup dùng canvas `var(--background)` `#f4f4f4`; card, menu và navbar tiếp tục dùng surface trắng. Menu mobile được nới tối đa `min(280px, calc(100vw - 32px))`, nhãn 16px và mỗi hàng tối thiểu 48px; desktop không đổi. Đây là delta mẫu, không sửa sản phẩm hay logic.


## Containment menu mobile ở 320px — 22/12/2026

Hậu kiểm 320px cho thấy menu tối đa 280px vẫn có thể lấn vùng app vì khoảng đệm hai phía. Rule mobile dùng `width:min(280px,calc(100vw - 64px)); min-width:0`; chữ 16px và hàng 48px được giữ. Desktop không đổi. Canvas screen vẫn `#f4f4f4`, card/menu trắng. Đây là delta containment mẫu, chưa triển khai sản phẩm.


