# Báo cáo duyệt UI — Forecast 01M8P0ZSNQBM8DSGX1NAFPE5AZ

Kết luận: **đạt trong phạm vi đã kiểm; reviewer độc lập cần đối chiếu**; F-01 đã được sửa và kiểm ở ba viewport. Implementer tự kiểm; reviewer độc lập cần đối chiếu. Phạm vi `/Forecast`: đầu trang, status và UX đọc form. Phương pháp Hallmark app và rubric Impeccable theo hợp đồng dự án, critique tuần tự cùng người kiểm; không nhận là hai assessment độc lập.

## Build và dữ liệu

- HEAD `80ec79eec2978b396f645573a8ac17c1bd3733de`; cây sản phẩm không đổi trong các lượt QA trước F-01. DLL từ build riêng `TEMP/taxmanager-forecast-01M9-build/bin/TaxManager.Web/debug/TaxManager.Web.dll`, build thành công 0 lỗi/0 cảnh báo; CSS/JS từ `src/TaxManager.Web` cùng HEAD.
- Lượt cuối: host riêng PID 2096, cổng 5097, launcher TEMP gọi `DemoApplication.Build` với DLL trên; kho synthetic mới, hồ sơ “Kiem chung UX”, revision 1, ID `9442807d-3507-4efb-95cd-03a2f3004a70`. Các ảnh `saved-*`, `dirty-*`, `error-*`, `scroll-320-*`, `region-*` dùng cùng host/fixture; `new-*` là hồ sơ mới trống từ lượt trước cùng DLL. Lỗi: nhập `abc`, Enter Preview; dữ liệu không được lưu. Orca embedded 1.4.257; viewport rộng 320/390/1440 CSS px; ảnh `new-320.png` và ảnh cuộn là 320 × 800. Không dùng host 5088 của người khác.
- Ảnh của vòng QA trước không phải so sánh lịch sử; reviewer vòng 5 chấp nhận N/A khi vòng đó không sửa sản phẩm. Vòng F-01 có ảnh trước/sau mới cùng fixture form mới trống, xem bên dưới. Ảnh `error-full-*` cũ bị Orca ghép lặp vì sticky header, không dùng để đánh giá toàn trang; thay bằng ảnh viewport `scroll-320-0` đến `scroll-320-11` và `region-390/1440-*`.

## Critique trước detector

Hành động chính: nhập lương theo giai đoạn, xem trước 12 tháng và lưu. Thứ tự: quay lại → H1 → đối tượng áp dụng → trạng thái → dữ liệu lương → thưởng → tháng → preview → người phụ thuộc → tổng quan → hành động. Đầu trang mới ngắn, mô tả và trạng thái tách dòng; tên hồ sơ được thêm vào H1 khi mở bản lưu. Ở 320/390 tên dài xuống dòng, ảnh được kiểm không cắt chữ. Vùng giải thích gross/net có ba đoạn dài tại mobile, nằm trong partial ngoài scope; đề xuất rà gọn riêng mà không bỏ định nghĩa và hướng dẫn tìm gross. Ô tên mới và heading kế tiếp khá sát; ở zoom 200% viền focus chạm heading (`chrome-focus-200.png`), chưa thấy mất thao tác, cần theo dõi.

Rút/gộp: mô tả cũ ghép đối tượng, trạng thái, cảnh báo Preview thành “Dành cho cá nhân cư trú có thu nhập từ một nơi trả lương.” và status riêng “Hồ sơ chưa lưu” / “Bản lưu 1” / “Có thay đổi chưa lưu”. H1/Title là “Thu nhập và thuế”, năm giữ trong context/tổng quan. Các ghi chú giữ vai trò: số không nhóm khi JS tắt; thưởng đã gồm gross tránh cộng trùng; ô gross tháng trống dùng lương giai đoạn; tháng ưu tiên và không xác nhận đăng ký phụ thuộc; tính năm dùng bản lưu, mỗi lần là kết quả riêng; lưu trước tính năm; Preview không lưu; nguồn chưa xác minh, dữ liệu thiếu không tự thành 0 và kết quả tham khảo; mô tả hai phân tích giúp chọn công việc. Cảnh báo Preview được giữ tại thanh hành động; sửa thẻ để hiện trên mobile, xem finding dưới.

Heuristic: trạng thái, ngôn ngữ, nhất quán, ngăn lỗi, nhận biết, phân cấp và phục hồi lỗi đã rà trên fixture; kiểm soát/thoát và hiệu quả đã rà qua luồng chính và bàn phím; hướng dẫn đúng lúc đã được kiểm lại tại ba độ rộng sau sửa cảnh báo Preview. Không giả định đã kiểm screen reader hay thiết bị touch thật.

## Audit và ma trận bằng chứng

| Trạng thái | 320 | 390 | 1440 | Bằng chứng |
|---|---|---|---|---|
| Mới | Đầu trang | Đầu trang | Đầu trang | `new-320/390/1440.png`, build và fixture lượt trước |
| Đã lưu | Đầu trang | Đầu trang | Đầu trang | `saved-320/390/1440.png`, Bản lưu 1 |
| Thay đổi | Đầu trang | Đầu trang | Đầu trang | `dirty-320/390/1440.png`, nhập 1.234.567, status chưa lưu |
| Lỗi | Đầu trang | Đầu trang | Đầu trang | `error-320/390/1440.png`, giữ `abc`, hướng dẫn đúng định dạng |
| Cuộn form | Đến cuối | Vùng tháng, phụ thuộc, tổng quan | Vùng tháng, phụ thuộc, tổng quan | ảnh `scroll-320-0..11`, `region-390/1440-1..3`; không dùng ảnh ghép |

Chrome QA profile riêng, zoom thật 200% bằng Ctrl+=: Chrome báo `Zoom: 200%`; CDP `Runtime.evaluate` đọc `innerWidth=518`, `innerHeight=369`, `visualViewport=511×369.5`, `devicePixelRatio=4`, outer 1050×832 CSS px; ảnh `zoom-200-current.png`. Lượt trước Tab qua ô tên và Shift+Tab về liên kết có ảnh `chrome-focus-200.png` và `chrome-shift-tab-200.png`. Đã khôi phục Ctrl+0, Chrome báo 100%.

Keyboard Chrome QA ở 1037×739 CSS px: CDP `Input.dispatchKeyEvent` Tab tới nút Lưu và liên kết xóa rồi 8 Shift+Tab, `keyboard-log.json` có 107 focusin: 107 `document.hasFocus=true`, 107 `keydown.isTrusted=true`, 107 `:focus-visible=true` và outline khác none. Lượt 90 Tab riêng `focus-log.json` lấy mẫu sau requestAnimationFrame: 89 control đến liên kết xóa đều focus-visible/outline, tâm control được `elementFromPoint` trúng; mục cuối là BODY khi chuyển ra chrome, không tính control. Kiểm này bao phủ nhánh đang mở, không chứng minh nhánh disclosure đóng hoặc mọi tổ hợp focus tại từng breakpoint. Orca Tab độc lập qua điều hướng và các trường lương xác nhận trang có focus và outline. Enter sau thêm giai đoạn trống đã kiểm lượt trước: Preview giữ giai đoạn và trả lỗi, không xóa. No-JS thật: DevTools Disable JavaScript, Chrome báo bị chặn, reload xuất hiện noscript; Preview `1234567,50` hiển thị `1.234.567,50 đ` 12 tháng, `abc` giữ giá trị và hiện lỗi; `chrome-nojs-error.png`. Đã Enable JavaScript và khôi phục zoom/đóng cửa sổ QA lượt trước.

Contrast đo computed style: mô tả/status rgb(82,96,87) trên nền rgb(243,246,243) **6,09:1**, trên trắng **6,63:1**; H1 rgb(26,31,27) trên nền **15,36:1**; nút Lưu trắng trên rgb(57,91,64) **7,65:1**; lỗi rgb(176,42,55) trên trắng **6,50:1**. Chỉ áp dụng các cặp đo, không khẳng định mọi trạng thái/theme. Đo `getBoundingClientRect` của control hiển thị ở ba viewport: chỉ link “Trở lại hồ sơ” 91×20 CSS px nhỏ hơn 24 ở một chiều, là link nội tuyến trong đoạn văn (ngoại lệ inline WCAG 2.5.8); các control còn lại trong fixture ≥24×24. Không kiểm touch thiết bị thật. `documentElement.scrollWidth` 305/375/1425 tại innerWidth 320/390/1440 trong nhánh lỗi, không chứng minh các nhánh chưa mở. Nguồn Unverified, thiếu khác 0, cảnh báo và hook giữ nguyên theo source; không thay dữ liệu để chụp.

| Chiều audit | Nhận định | Giới hạn |
|---|---|---|
| Accessibility | Có focus và contrast ở mẫu đo trước; cảnh báo hiện trên ba viewport sau sửa | Không kiểm screen reader hoặc mọi nhánh |
| Performance | Không đo | Không thay đổi asset/logic |
| Theming | Giữ token hiện có | Chỉ theme sáng đã quan sát |
| Responsive | Các trạng thái và vùng chính đã xem ở ba độ rộng | Đã kiểm lại thanh hành động F-01 ở zoom Chrome thực 200% |
| Implementation integrity | Hook/status và form giữ nguyên; Preview/no-JS đã thao tác | Không thay thế kiểm mọi dữ liệu thuế |

## Công cụ và phát hiện

Sàn b-ui: `sh .agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/Pages/Forecast.cshtml` exit 1, không nhận đuôi cshtml. Theo [k:01M9AD99HZ2RJW22DEHNZY03ED], quét bản sao nguyên byte đuôi html trong TEMP; lượt sửa status quét lại bản sao mới SHA-256 `8FD4AC160A11F129D0F33DE8C860EBB455B3DA2AE05F66E0F805DE78E5A29003` khớp nguồn, exit 0. Đây là source scan, không phải render. Bảng tóm tắt thật:

```text
F1	0	số liệu/lời chứng cần nguồn
F2	0	bỏ outline không có focus-visible cùng dòng
F3	0	div/span bấm được
F4	0	img thiếu alt
F4b	0	nút chỉ có icon (kiểm aria-label)
F5	39	ô nhập (kiểm nhãn)
F6	0	animation (kiểm nhánh reduced-motion)
F11	0	tràn ngang ở màn nhỏ
R0	0	màu literal (dự án có token thì dùng token)
R1	0	gradient chuyển sắc / chữ gradient
R2	0	glow, bóng màu, vệt mờ
R3	0	nhãn chữ HOA giãn chữ
R5	0	meta nối ' · ', mũi tên dính chữ
R6	0	đánh số 01/02/03
R9	0	chuyển động trang trí
R10	0	giá trị lẻ ngoài thang
R14	0	chữ quảng cáo / chấm than / lorem
R15	0	placeholder thay nội dung thật
R17	0	animate thuộc tính bố cục
R18	0	emoji làm icon / trang trí
```

F5=39 candidate: đối chiếu từng dòng, label `asp-for` cùng trường, textarea có label và ID tương ứng; nhánh đang hiển thị đã kiểm tree accessibility. Các input hidden không cần label; nhánh chưa render không được gọi là đã kiểm DOM. Không có FAIL F5 xác nhận từ candidate. R5 không còn ứng viên sau khi bỏ dấu phân cách trong status. F9 overlay N/A trong đầu trang; F10, F12 đo như trên; F13 status/lỗi có chữ; F14 mới/đã lưu/chưa lưu/lỗi và focus đã quan sát trong phạm vi fixture; F15 N/A LTR. Các kết quả chỉ đọc không quét bằng script và giới hạn nêu trên. Bằng chứng không phải phép đo toàn bộ theme hay mọi control động.

Hallmark 2.0.0 sloplint không nhận cshtml; quét bản sao nguồn báo 4 FAIL, 2 REFLEX, 4 WARN nhưng không hiểu Razor hoặc stylesheet/layout; focus và wrap được đối chiếu thực tế trong phạm vi đã nêu, không coi scanner này là pass. Impeccable detector chưa chạy vì launcher/reference không tìm thấy; đã dùng rubric hợp đồng, không gọi detector pass. Build và test HTTP hẹp của lượt F-01 được ghi bên dưới; không chạy full suite trong bước Bint.

| ID | Mức / trục | Bằng chứng và tác động | Hướng xử lý |
|---|---|---|---|
| F-01 | P1 / Spec — đã sửa và tái kiểm | Trước sửa `span.hint` bị ẩn ở 320/390; thay bằng `small` tại Forecast.cshtml:144, giữ nguyên câu, vị trí và hai nút. Ảnh và số đo trước/sau bên dưới. | Cảnh báo hiện ở 320/390/1440 và zoom Chrome thực 200%; hai nút nhận focus rõ, xem bằng chứng F-01 bên dưới. |

Không suy F-01 thành hồi quy do thay đổi copy đầu trang: quy tắc đã có sẵn; đây là khiếm khuyết đã xác nhận ảnh hưởng tiêu chí hiện tại. Ở 200% viền focus chạm heading được ghi như quan sát craft, không tự nâng thành lỗi chặn khi chưa chứng minh che chữ.

## Tái kiểm F-01 trên build mới

HEAD `80ec79eec2978b396f645573a8ac17c1bd3733de`; diff sản phẩm lượt này đúng một dòng `span.hint` → `small`. Build riêng `TEMP/taxmanager-forecast-f01-build`; DLL Web SHA-256 `DF7ABFBAFDC59D0FCD425C1E99228283F4390F586863CAEECBA4EB533D7FB3F7` khớp DLL host. Host synthetic riêng 5097, route `/Forecast`, form mới trống cùng trạng thái ở cả hai bản; kho sau `TEMP/taxmanager-web-demo-64313a0311ff4f69a480e38abe1c8648`. Build trước là `TEMP/taxmanager-forecast-r5-runtime` đã nêu ở trên, nguồn trước sửa. Ảnh viewport cùng fixture: `f01-before-320.png`, `f01-before-390.png`, `f01-before-1440.png`; sau tương ứng `f01-after-320.png`, `f01-after-390.png`, `f01-after-1440.png`. Các ảnh sau được chụp tại thanh hành động sau cuộn, không dùng ảnh ghép.

Computed display trước: none/none/block ở 320/390/1440; sau block/block/block. Cảnh báo 198×21 CSS px; hai nút lần lượt 204×44 và 133×44, đều nằm trong viewport; scrollWidth 305/375/1425 so với innerWidth 320/390/1440. Đã xem ba ảnh sau: 320/390 hiện đủ; ảnh Orca 1440 cắt mép phải của nút Lưu dù rect DOM nằm trong viewport. Ảnh thay thế `f01-chrome-1440.png` chụp Chrome trên build F-01, form mới trống, viewport giả lập 1440×766 CSS px, cho thấy trọn cảnh báo và hai nút; scrollWidth 1425, mép phải nhóm nút 1326,5 px. Chrome QA vòng 9 dùng cùng build F-01, `/Forecast`, form mới trống: Ctrl+= đưa chỉ báo Chrome lên 200%; viewport hiệu dụng `innerWidth=518`, `innerHeight=369`, visual viewport 511×369,5 CSS px, DPR 4, scrollWidth 511. Tab qua “Xem trước 12 tháng” → “Lưu hồ sơ”, Shift+Tab về “Xem trước 12 tháng”: CDP Input.dispatchKeyEvent ghi `document.hasFocus=true`, keydown `isTrusted=true`, `:focus-visible=true`, outline xanh 2px cho cả hai nút. Cảnh báo và nút nằm trọn viewport; ảnh `f01-zoom200-preview.png`, `f01-zoom200-save.png`, `f01-zoom200-shift-preview.png`, số đo và thứ tự trong `f01-zoom200-focus.json`. Ảnh được chụp CDP sau thao tác, không phải ảnh ghép. Phép kiểm dùng phím CDP, không khẳng định thao tác bàn phím vật lý.

`dotnet test ... --filter 'FullyQualifiedName~Default_submit_previews_without_removing_a_period|FullyQualifiedName~New_host_reopens_synthetic_store_and_saved_form|FullyQualifiedName~Forecast_page_offers_period_entry_and_preview'`: 3/3 đạt; hai cảnh báo xUnit2031 có sẵn trong test khác. Restore dùng cache, không tải gói.

## Bàn giao

AC1 đã ghi đạt từ lượt trước. AC2: sàn bổ sung bằng bản sao và rà candidate/luật áp dụng như trên; không giả nhận script nhận cshtml. AC3 đạt trong phạm vi fixture và thao tác được ghi; các bằng chứng .4 về viewport, trạng thái, cuộn, keyboard, Enter và no-JS vẫn áp dụng cho các vùng không đổi. F-01 đã sửa và kiểm ba viewport cùng zoom/focus; reviewer cần đối chiếu finding .5 và .8. Không sửa CSS, test frozen hoặc logic. Host/tab QA lượt F-01 được đóng; không thay zoom/JS của người dùng.

Lượt QA vòng 8: nguồn và DLL F-01 vẫn có SHA-256 lần lượt `4786F709BD97AD03840A11C614207F3FAE20C9CECF8508F33734D346AC083E59` và `DF7ABFBAFDC59D0FCD425C1E99228283F4390F586863CAEECBA4EB533D7FB3F7`; không build hoặc test lại. Host riêng PID 19652, Chrome profile TEMP riêng PID 9732, `/Forecast` form mới trống; ảnh `f01-chrome-1440.png` được chụp CDP sau cuộn, dùng viewport 1440×766 CSS px, cùng trạng thái trống với cặp mobile. Ảnh QA đầu trang trước đây không phải cặp so sánh thay đổi sản phẩm; cặp `f01-before/after-320` và `390` mới chứng minh cảnh báo trước ẩn, sau hiện. Ảnh 1440 cũ bị cắt không dùng để chứng minh nút Lưu.

Lượt QA vòng 9: Chrome QA riêng PID 12356, host PID 29664, cùng DLL và nguồn hash trên, không build hoặc chạy lại test. Trước thao tác `document.hasFocus=false`; `Page.bringToFront` đưa tab QA lên trước và đọc lại `true`. Orca hotkey Ctrl+= với `--restore-window` khi cần đưa Chrome từ 100% qua 110%, 125%, 150%, 175% tới chỉ báo `Zoom: 200%`; sau kiểm Ctrl+0, Chrome báo `Zoom: 100%`. Có lúc `window_not_focused`, chỉ tiếp tục khi cửa sổ QA nhận focus. Chrome QA và host riêng đã đóng; JS không đổi, tab người dùng được giữ. Chỉ báo zoom là từ cây accessibility Chrome; ảnh nội dung và phép đo lấy qua CDP. Bằng chứng .4/.5 vùng không đổi vẫn áp dụng; không lặp toàn form.

## Tái kiểm câu trạng thái mới

HEAD `80ec79eec2978b396f645573a8ac17c1bd3733de`; thay literal nhánh hồ sơ mới thành “Hồ sơ chưa lưu”, giữ `data-save-state`, `role=status` và các nhánh còn lại. Build Web thành công 0 lỗi, 0 cảnh báo với output TEMP `taxmanager-forecast-f01-build`; nguồn SHA-256 `8FD4AC160A11F129D0F33DE8C860EBB455B3DA2AE05F66E0F805DE78E5A29003`, DLL SHA-256 `BCAB5CC8C3F560A4C2C6899FBD996B3A4E1DF388354351E33E1B025F19278178`. Output F-01 cũ đã được build lại: hash cũ ở trên là provenance của ảnh và test F-01 trước đó, không còn là hash DLL hiện tại. CSS, JS và markup cảnh báo không đổi; bằng chứng F-01 và các vùng còn lại vẫn áp dụng.

Cặp đầu trang thực: `new-320.png` trước (build trước F-01, status cũ) và `status-after-320.png` sau (build mới), đều Orca embedded, `/Forecast`, form mới trống, viewport 320×800 CSS px, scale 1; cùng trạng thái hiển thị, kho synthetic riêng, không cùng database vật lý. Trước hiện “Hồ sơ mới · Chưa lưu”, sau hiện “Hồ sơ chưa lưu”; đã mở cả hai ảnh, đầu trang không cắt. Đây là cặp so sánh status; cặp `f01-before/after-320` riêng minh họa cảnh báo cuối form. Trên trang mới nhập thử tên cho thấy status chuyển “Có thay đổi chưa lưu”. Host synthetic riêng ở 5088 và tab QA đã đóng, không đổi zoom hoặc JS người dùng.

Test HTTP hẹp `Default_submit_previews_without_removing_a_period|New_host_reopens_synthetic_store_and_saved_form|Forecast_page_offers_period_entry_and_preview`: 3/3 đạt trên build mới. Sàn nguồn có bảng trên; F5=39 là các ứng viên đã đối chiếu trước, source không đổi ở các ô nhập; R5=0. AC1–4 được tự đánh giá đạt theo bằng chứng và giới hạn trên; chờ Bint/reviewer đối chiếu.
