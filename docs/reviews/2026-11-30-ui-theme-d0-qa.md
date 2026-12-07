# QA theme đợt 0 — đối chiếu ngày 30/11/2026

AC-3 của phiếu 01M8KGKWT5ESHVZ58D107M1S30 **chưa đủ bằng chứng**. Lượt trước kiểm tra tài liệu và mã tại HEAD `518fc126cce17402186bb39925c14a266ce827d4`, không chụp ảnh, không thao tác Chrome và không kiểm trực quan mới. Nhận định trước đây rằng môi trường không có trình duyệt chưa được kiểm chứng; xem kết quả kiểm Orca bên dưới. Kho synthetic cũ `taxmanager-web-demo-cdd7e881200142738de3c4b97cdc3b77` vẫn tồn tại dưới TEMP; sự tồn tại của thư mục không chứng minh host mở được kho. Không tạo lại kho hoặc khóa.

## Bằng chứng đã có và giới hạn

- `2026-11-29-ui-theme-d0.md` mô tả ảnh trước/sau ở 1440, 390, 320 và các trạng thái focus, error, missing; ảnh chỉ là viewport và một số ảnh sau đã cũ do sửa giao diện tiếp theo. Không dùng ảnh cũ làm bằng chứng giao diện hiện tại.
- `2026-11-29-month-preview-visual.md`, mục “Lượt sửa lề và focus mobile” và “Lượt sửa trình bày nguồn và ghi chú”, ghi ảnh `month-preview-visual/gutter-*.png`, `sources-{1440,390,320}.png` trên cùng hồ sơ synthetic. Báo cáo ghi 12 hàng, 48 trạng thái, 2 thao tác mỗi tháng; tại 320/390 viền vùng bảng 2 px và offset -2 px, icon focus 2 px offset 4 px. Các ảnh chỉ chứng minh vùng và trạng thái đã chụp; fixture không có thưởng hoặc giai đoạn người phụ thuộc.
- Báo cáo visual ghi tương phản tính theo sRGB của Actual `#246647` trên trắng 6,85:1; Planned `#365C85` 6,94:1 và Assumed `#895600` 6,19:1 theo token, fixture chỉ hiển thị Actual. Metadata `#526057` trên `#f3f6f3` là 6,09:1. Chưa kiểm tất cả cặp chữ phụ và trạng thái trên giao diện hiện tại.
- Báo cáo theme cũ ghi palette 12 màu, Inter, và số màu chữ/nền hiển thị trước → sau của danh sách 6 → 6, editor 7 → 7, tháng 6 → 6; `.primary` 1 → 1 ở mỗi màn, `.badge` 0 → 0, 48 → 48, 5 → 5. Đây là phép đếm tại trạng thái cũ, không phải số đo mới; số panel/nền và ghi chú nhìn thấy trước/sau còn thiếu.
- Enter từng được kiểm trực tiếp trên một giai đoạn; báo cáo visual ghi test hẹp có `Default_submit_previews_without_removing_a_period` đạt, nhưng không thay thế kiểm bàn phím trên build hiện tại. Benchmark 1.000 hồ sơ và 864 test cùng EF là bằng chứng các lượt trước, không chạy lại trong lượt này.

## Đối chiếu tĩnh bổ sung

`rg` trên Razor hiện tại tìm thấy `_ForecastMonths.cshtml:7` có câu nguồn do người dùng nhập chưa xác minh; `_AnnualResult.cshtml:21,35,55,76` có cảnh báo nguồn Unverified có điều kiện, số tháng phủ khấu trừ và giới hạn khi thiếu khấu trừ; `ForecastMonth.cshtml:26-28,80-83` có trạng thái thiếu và cảnh báo Unverified có điều kiện. `Forecast.cshtml:137-138` có thông báo thiếu dữ liệu tính năm. Đây là bằng chứng mã nguồn, không chứng minh điều kiện fixture kích hoạt, vị trí hiển thị hoặc khả năng đọc khi cuộn.

`Forecast.cshtml:12,19` khai báo form Preview và hướng dẫn nhập không phân nhóm trong `noscript`; `_Layout.cshtml:24` có nút menu ban đầu `hidden`; `workspace.js:1` nêu ý định giữ gửi form tự nhiên. Chưa thực hiện thao tác tắt JavaScript: không kết luận menu, nhập tiền, gửi form hay Preview không-JS đã hoạt động.

## Các bước kiểm còn thiếu trên trình duyệt

Dùng hai bản trước `d6a31f31e7d7f546035e969fc017e77d265f4de6` và bản hiện tại, mở cùng kho và hồ sơ synthetic cũ; xác nhận host và dữ liệu trước khi chụp. Không ghi đè bộ ảnh cũ. Trên từng màn danh sách, editor, tháng và kết quả năm có dữ liệu:

1. Chụp trước/sau tại 1440, 390, 320 cho các trạng thái normal, focus, error, missing tương ứng; đối chiếu ảnh mới với giao diện tháng hiện tại. Ghi rõ viewport, trạng thái và phần nằm ngoài ảnh.
2. Trong Chrome, ghi zoom ban đầu, đặt zoom **trình duyệt** 200%, xác nhận chỉ báo 200% của Chrome, chụp và rà các màn; sau đó trả zoom về ban đầu. CSS zoom, resize và các chỉ số viewport đơn lẻ không chứng minh zoom trình duyệt. Lượt 29/11 báo `window_not_focused` ngay cả với `--restore-window`; lượt hiện tại không thử lại do giới hạn của bước chạy.
3. Ở 320/390/1440 và 200%, mở các disclosure, dùng Tab/Shift+Tab và cuộn qua form; kiểm từng input và viền focus không bị che/cắt, kể cả khi giao thanh hành động với menu. Mở/đóng menu bằng chuột và bàn phím; kiểm link điều hướng ở vị trí giao nhau thực tế. Kiểm Enter tại Gross với nhiều giai đoạn, xác nhận Preview và không bỏ giai đoạn.
4. Tắt JavaScript trong tab thử, tải lại editor, xác nhận hướng dẫn, menu điều hướng và gửi Preview với số không phân nhóm; kiểm kết quả và lỗi rồi bật lại JavaScript.
5. Với fixture đủ và thiếu, kiểm cảnh báo nguồn Unverified, độ phủ và giới hạn ở editor, tháng, năm; chụp cả vị trí đầu trang lẫn cảnh báo thực tế, xác nhận khả năng nhìn thấy khi cần quyết định. Kiểm thêm fixture Planned/Assumed và thưởng/giai đoạn người phụ thuộc.
6. Đếm trước/sau màu và font computed, primary, status, vùng nền/panel và ghi chú **nhìn thấy**, nêu selector và trạng thái; kiểm đủ 48 trạng thái trên preview. Đo tương phản các cặp chữ phụ thực tế trên nền tương ứng.

Không có skill `verify-*` trong `.bint/skills` ở lượt này. Các bước giao diện trên chưa được kiểm qua app hay test trong lượt này. Chỉ đánh dấu AC-3 phiếu gốc đạt sau khi đủ ảnh và bằng chứng thực; không suy từ sự có mặt của markup hoặc test HTTP.

Cần phiên có trình duyệt để thực hiện các bước trên. Chrome đã được chọn; nếu phiên đó vẫn báo `window_not_focused`, đề nghị người dùng đưa Chrome lên foreground và mở một tab trống trước khi tiếp tục. Giữ các tab khác và khôi phục zoom của tab thử.

## Đính chính kiểm tra Orca ở lượt tiếp tục

Từ thư mục TEMP, `orca skills get orca-cli --reference references/browser.md --json` thành công. `orca status --json` trong sandbox trả `runtime_access_denied` (`EPERM`); chạy lại lệnh trạng thái ngoài sandbox cho `runtime.reachable=true`, `state=ready`, runtime ID `56c4380e-a493-4381-a977-5d4e7223c495`, app 1.4.257. `orca tab list --json` trong sandbox trả thành công với cùng runtime ID và `tabs: []` tại thời điểm gọi. Do đó không thể kết luận máy không có trình duyệt hay runtime Orca không chạy; kết quả trạng thái không chứng minh đã mở hay điều khiển được trang synthetic. [k:01M8KHZ5EVWJKAYN4K1V2ENFHT]

Giới hạn riêng của bước Bint hiện tại yêu cầu không mở trình duyệt; vì vậy lượt này không có thao tác ứng dụng, ảnh mới hoặc phép đo giao diện. Các bước kiểm tay ở trên vẫn cần phiên cho phép chạy trình duyệt; đặc biệt chưa xác nhận zoom 200%, no-JS, focus/menu khi cuộn và các cảnh báo trên app hiện tại. Chưa đủ bằng chứng để đánh dấu AC-3 đạt. Không chạy lại benchmark hoặc bộ test; không thay đổi mã, test hay dữ liệu synthetic.

## Kiểm trực tiếp tiếp theo — 30/11

Đính chính: đoạn trên nói bước Bint cấm mở trình duyệt là nhận định sai; chỉ dẫn tác vụ cụ thể cho phép QA qua Orca và Chrome. Host PID 276 chạy DLL `.dotnet/ui-redesign-verification/bin/TaxManager.Web/debug/TaxManager.Web.dll` ở 5088, Development và SyntheticStore cũ; log xác nhận đường dẫn kho. Tab Orca mở `/Forecast?id=0125d755-e3c7-4135-943e-799c28ce4014`, hiển thị bản lưu 1 và gross 30.000.000. Không tạo lại kho/khóa hoặc lưu hồ sơ.

- Tại viewport Orca 320 × 800, sau reload và đặt lại viewport, bấm menu mở: snapshot báo `expanded=true`, chín liên kết; bấm lần nữa báo `expanded=false`. Ảnh `ui-theme-d0-qa/editor-menu-320.png` cho thấy trạng thái mở. Đây là kiểm ở đầu trang, chưa kiểm giao với thanh hành động hay bàn phím ở các kích thước khác. Trước reload, hai lần click trên ref cũ cho `unchanged`; không coi đó là kiểm thành công hay kết luận lỗi sản phẩm.
- Cùng trang, `orca eval` đếm 48 `.badge`, document rộng 305 px trên viewport 320 px; scroll đến câu nguồn được nhập chưa xác minh, hộp ở x=16–289, y=342–390. Ảnh `ui-theme-d0-qa/editor-source-320.png` thể hiện câu này và hai tháng đầu; không chứng minh các cảnh báo khác hoặc toàn bộ vị trí cuộn.
- Chrome PID 5196 đã nhận Ctrl+T và mở tab synthetic riêng. Một `Ctrl+=` cho chỉ báo Chrome `Thu phóng: 110%`, sau bốn lần nữa `orca computer get-app-state --query '%'` ghi `Thu phóng: 200%`; ảnh màn hình tạm cho thấy đầu editor, chưa rà form và không lưu ảnh vào báo cáo vì chứa thanh tab/dấu trang của người dùng. `Ctrl+0` trả chỉ báo 100%; một vòng 110% rồi `Ctrl+-` xác nhận lại 100%. Mức trước lần tăng đầu được suy từ bước 110% và 100% sau khôi phục, không có ảnh/chỉ báo mức ban đầu trước thao tác. Đây là zoom trình duyệt thật, chưa có cặp ảnh trước/sau 200% hay các màn còn lại; không phải nghiệm thu toàn bộ zoom.
- Kiểm giới hạn không chạy script: proxy HTTP riêng ở TEMP chuyển tới host 5088 và thêm CSP `script-src 'none'`. Trên tab 5090, DOM báo nút menu có `hidden=true`, snapshot có navigation, gross nguyên dạng `30000000`, không có marker AmountFormat. Bấm `Xem trước 12 tháng` trả `/Forecast?handler=Preview`, trạng thái “Bản xem trước chưa lưu”, gross vẫn `30000000`; `effects.consoleErrors` xác nhận workspace.js và citation.js bị CSP chặn. Ảnh `ui-theme-d0-qa/editor-csp-preview.png` là viewport sau POST. CSP không làm trình duyệt chuyển chế độ JavaScript disabled: `noscript` không được kiểm bằng phương pháp này; chưa kiểm lỗi, thao tác tháng và menu mobile không JS.

Còn thiếu: cặp ảnh 200% trên cả bốn màn trước/sau; rà input và focus mọi vị trí cuộn, menu giao thanh hành động và bàn phím trên 320/390/1440; Enter với nhiều giai đoạn trên build hiện tại; kiểm no-JS thật và thông báo `noscript`; nguồn Unverified, độ phủ, giới hạn ở tháng/năm với fixture kích hoạt; số panel/ghi chú nhìn thấy và tương phản còn lại. Cần tiếp tục bằng chính Chrome đã chọn và cùng synthetic store; không cần hỏi chọn lại trình duyệt. Không suy một kết quả zoom hay CSP thành AC-3 đạt. Benchmark và full test không chạy lại theo yêu cầu.

## Đối chiếu lượt 7/12

Trong sandbox, `orca status --json` từ TEMP trả `runtime_access_denied` (`EPERM`); cùng lệnh ngoài sandbox trả `runtime.reachable=true`, `state=ready`, runtime ID `b30d84b9-34d0-4fed-9b1a-cb96597091a7`. Điều này xác nhận Orca có thể truy cập ngoài sandbox, không chứng minh trang hay Chrome đã được kiểm trong lượt này. Bước Bint hiện tại quy định không mở trình duyệt; không có ảnh hoặc kiểm ứng dụng mới trong lượt này. [k:01M8P13MR9MPRNXSRWGVYMH4Z7]

DLL `.dotnet/ui-redesign-verification/bin/TaxManager.Web/debug/TaxManager.Web.dll` dùng trong QA trước có thời gian ghi 29/11 20:56; `site.css` và `_AnnualResult.cshtml` trong cây hiện tại có thay đổi chưa commit của phiên khác, thời gian ghi 7/12 16:01 và 16:06. `git diff --stat` cũng xác nhận cả hai tệp cùng `ForecastAnnualHistory.cshtml` đang khác HEAD. Chưa chứng minh build cũ khớp cây hiện tại; không dùng ảnh cũ để nghiệm thu build hiện tại, không sửa hay khôi phục các tệp này. Thư mục ảnh `ui-theme-d0` hiện có 44 PNG; số tệp không chứng minh đầy đủ tổ hợp trạng thái.

Để hoàn tất, trong phiên được phép dùng Chrome và cùng kho synthetic cũ, đối chiếu build với cây cần nghiệm thu rồi thực hiện các bước trình duyệt trong mục trên: chụp cặp trước/sau ở zoom Chrome 200% cho bốn màn; rà focus và che khuất khi cuộn tại 320/390/1440 và 200%, menu và Enter khi có nhiều giai đoạn; tắt JavaScript thật để kiểm `noscript`, menu, Preview và lỗi; kích hoạt và kiểm nguồn Unverified, độ phủ và giới hạn tháng/năm; đếm panel/ghi chú nhìn thấy và đo tương phản. Trả zoom và JavaScript về trạng thái ban đầu. Không coi CSP hoặc CSS zoom là thay thế. AC-3 vẫn thiếu bằng chứng; benchmark và các test đã qua không chạy lại trong lượt này.
