# Báo cáo UI Đ2 — sửa focus và thanh hành động mobile

Kết luận tự kiểm: đã sửa mất focus sau Lưu, bổ sung bằng chứng browser và chỉnh thanh hành động theo ảnh người dùng ngày22/12/2026. Đây là tự kiểm triển khai sau lượt review đã ghi; không phải review độc lập lần hai hoặc phê duyệt Bint.

Phạm vi sửa lần này: workspace.js và recipe mobile trong site.css. Chế độ b-ui in-system; giữ Inter, token, xanh rừng, route/handler/payload và Preview đứng trước Lưu. Bảng vẫn sau toàn bộ đầu vào và Preview/Lưu, trước kết quả năm [k:01MA2GCBKHHK0JWENRGWNSHQWV]. Không sửa PageModel/service/schema/test frozen.

Phương pháp: Hallmark app, rubric Impeccable Operate trong quy trình dự án; critique tuần tự cùng người tự kiểm, không nhận là hai assessment cách ly.

## Build và dữ liệu

- HEAD: 696257d04171a1abbe951b1f725ae27ef5626dc6. Delta sản phẩm lượt sửa: workspace.js, site.css. Báo cáo cũ nói không có browser đã được thay bằng kết quả thực.
- Host synthetic riêng http://127.0.0.1:5097, Development; DLL src/TaxManager.Web/bin/Debug/net10.0/TaxManager.Web.dll build từ HEAD, Razor không đổi trong lượt sửa. SHA-256 DLL0C3EE00D56BDD8E112652E98F29CD8AD433ABFB4C3AD9DB852B84C565EAFCE16; build lại sau đó vẫn cùng hash.
- Static content từ src/TaxManager.Web/wwwroot. Hash cuối trong qa/build.json: JS240C5D9268E9E732AD7270742835573224C720FB26F018972FA4D13E95FC5C77, CSS20215F680EE9DB8F7CDC0EE02FA8D399CA7F4B2AE07DE612E8C5C87D68C555D7. Kiểm hẹp đối chiếu bytes JS qua HTTP với source, không chỉ dựa timestamp DLL.
- Fixture tổng hợp: A = 8b6b29f9-8d14-498e-87f4-c2b508a1cff5 và B = a856aee5-3b2f-45c1-bddb-fdaa890bf895, ghi trong qa/browser-qa.json. A có gross, thưởng tháng12, người phụ thuộc, zero tháng1, bảo hiểm tháng12 1.234,50, nguồn và note Unicode. Pending Save xác nhận revision chỉ tăng một lần. Fixture follow-up thanh hành động b516d616-ac00-4a4a-bcef-ddd23e831428 trong qa/focus-feedback.json.
- A/B được lưu/mở lại trong cùng host của bài tổng hợp. Các lần host follow-up tạo kho synthetic riêng cho kiểm focus/layout, không dùng chúng để tuyên bố mở lại A/B qua restart. Kiểm đổi host và ngày nhập nằm trong test HTTP hồi quy.
- Orca Electron45.6.1/Chrome156.0.8078.129 cho luồng chính; Chrome headless159.0.8154.110, profile TEMP riêng, cho native zoom/no-JS. Orca CLI chạy từ TEMP, giữ tab/app người dùng [k:01M8P13MR9MPRNXSRWGVYMH4Z7].
- Ảnh forecast-editor-* và forecast-table-* là mốc sau sửa focus đầu tiên, trước thay đổi riêng thanh hành động mobile; còn áp dụng cho editor/dữ liệu/container/vị trí bảng. Thanh hành động cuối dùng actions-aligned-*, keyboard-save-focus-390.png và ảnh native mới ngày22/12. Không dùng ảnh thanh hành động cũ nghiệm thu CSS cuối.

## Critique trước detector

Người dùng cần nhập dữ liệu, nhận ra đúng tháng ngoại lệ, Preview rồi Lưu mà không mất vị trí. Lưới tháng hiện ngay tháng đang sửa/đã nhập/chưa nhập; không cần cuộn hết bảng để chọn tháng trên phone. Grid thưởng/người phụ thuộc gọn ở desktop và xếp một cột trên mobile; container vẫn giới hạn ở1920.

Trước sửa, Save thay toàn bộ nội dung form làm tháo phần tử đang focus khỏi DOM. activeElement=BODY, Tab quay về FromMonth và cuộn từ1713 lên427. Sau sửa, focus trở về nút Lưu mới ngay, không đợi motion; giữ nút tại y546 dù scroll đổi từ1713 sang1857 do form cao hơn. Tab đi tiếp tới bảng. Fetch lỗi cũng bật lại control và trả focus về submitter còn kết nối. Bằng chứng focus-before.json, focus-after.json và focus-regression.mjs.

Preview mới xóa cả thông báo toàn cục và thông báo đặt cạnh hành động của lần trước. Lỗi Lưu không còn nằm cạnh nút khi Preview hợp lệ; Preview vẫn báo chưa lưu. Lỗi kết nối khi Lưu nói chưa nhận được kết quả, không khẳng định server chưa ghi dữ liệu.

Ảnh người dùng cho thấy Preview nằm riêng một hàng, Lưu và trạng thái chen hàng sau. Recipe mobile hiện đặt hai nút cùng chiều rộng trong một cột, trạng thái thành dòng dưới Lưu. Tại555px: hai nút rộng484px, cao44px, cùng x28 và cách12px. Từ769px giữ hai nút cùng hàng. Hướng dẫn Preview không lưu vẫn ở trên.

| Trước | Sau, thông tin giữ lại |
|---|---|
| Giải thích gross trống ở vùng tháng; giải thích thưởng đã gồm gross ở vùng thưởng | Một hướng dẫn chung trước dữ liệu: tháng trống dùng lương giai đoạn; chọn thưởng đã gồm gross khi đã nằm trong gross tháng nhận |
| Phản hồi Lưu chen cạnh nút trên phone | Cùng thông tin phản hồi, thành dòng dưới hai nút; không xóa lỗi, nguồn hoặc giới hạn |

Recipe text: số căn phải; Chưa nhập phân biệt0; trạng thái/nguồn gần số, lỗi tại ô và summary. Cảnh báo nguồn chưa xác minh, ngoại lệ ở đầu bảng. Không thêm panel hoặc link lặp. Ở320px, đoạn note căn đều còn khoảng chữ lớn: recipe cũ được ghi nhận, không coi là lỗi dữ liệu và không âm thầm mở rộng sửa.

Đã rà10 nhóm heuristic trong luồng này: trạng thái xử lý; ngôn ngữ tháng/lương; hủy xóa và undo; nhất quán control; chặn gửi trùng; nhận biết tháng; hiệu quả Enter/bàn phím; phân cấp nút/tiết chế note; giữ input và phục hồi focus khi lỗi; hướng dẫn tại hành động. Người mới nhận ra Preview không lưu; người dùng bàn phím tiếp tục đúng vùng. Không suy UX đạt chỉ từ lint.

## Audit và ma trận bằng chứng

| Màn/trạng thái | 320 | 390 | 1440 | 1920 | Native zoom200% |
|---|---|---|---|---|---|
| Editor/bảng tháng | Đã kiểm, không page overflow | Đã kiểm, không page overflow | Đã kiểm lưới/bảng | Đã kiểm container giới hạn | Nội dung/focus không tràn ở707×450 |
| Thanh Preview/Lưu cuối | Nút249×44, thẳng hàng | Nút319×44, thẳng hàng | Hai nút cùng hàng | Desktop recipe không đổi, ảnh container trước còn áp dụng | Đã kiểm CSS cuối, Save focus và Tab tiếp |
| Validation/mạng/chờ | Luồng chung; chưa có ảnh riêng mọi trạng thái tại320 | Đã kiểm input/focus/busy/mạng | Regression Save/Tab | N/A cho phép kiểm riêng lỗi tại1920 | Validation no-JS và Save có JS đã kiểm |

Ảnh trong qa/: forecast-editor-{320,390,1440,1920}.png, forecast-table-{320,390,1440,1920}.png; forecast-validation-390.png, forecast-network-error-390.png, monthly-bulk-undo-390.png. Ảnh cuối: actions-aligned-{320,390,555,1440}.png, keyboard-save-focus-390.png, native-nojs-{preview,error}-200.png, native-zoom200-{save-focus,tab}.png. JSON ghi viewport/URL/scroll; không suy ảnh chứng minh phần ngoài khung.

- Breakpoint555/768/769: tọa độ nút, thứ tự status, hướng dẫn hiện, không page overflow.320/390/555/768 dùng một cột,769 trở lên desktop.
- Bàn phím: Tab/Shift+Tab tới Save, Space lưu đúng một lần; Enter input tiếp tục Preview không xóa giai đoạn. document.hasFocus=true, :focus-visible=true, sự kiện Tab isTrusted=true; outline xanh2px trong viewport. Không dùng JS focus để tạo bằng chứng bàn phím [k:01M98MC8HDMHYC9MC3QNJE7QPG].
- 36 checks trong qa/browser-qa.json: thêm/bỏ giai đoạn, thêm thưởng/người phụ thuộc; chọn/xác nhận/hủy/xóa tháng; Save, validation, rejected fetch, busy/gửi trùng, revision, fragment/menu, A/B và bulk apply/undo. Fetch reject chỉ inject trong tab QA, không nhận là kiểm mọi sự cố server/mạng.
- 21 checks trong qa/focus-feedback.json: focus/bàn phím, status cũ được xóa, layout và contrast. Helper từng chọn sai nhãn, đo outline sau blur và một lượt Preview chưa đạt; đã thu trạng thái rồi chạy lại cùng assertion qua. Không đổi CSS để hợp thức hóa đo sai.
- No-JS thật: Chrome setting javascript=2, noscript/fallback hiện, không có money marker. POST Preview đủ12 tháng; chọn tháng12; nhập số thập phân không nhóm; Save; lỗi giữ attempted value và dữ liệu tháng khác. Sau đó bật JS=1 trong profile QA.
- Zoom thật: native Chrome settings API setDefaultZoom(2), API trả2; window1440×1000, viewport707×450, DPR2, CSS zoom1, visualViewport.scale1. Không dùng resize/CSS zoom/pinch thay browser zoom. Đây là headless CDP, không nhận là kiểm GUI của OS.
- Reduced-motion: media reduce cho transitionDuration0s. Recipe bình thường giữ token motion hiện hữu. Focus không có timeout/chờ animation.
- Contrast computed: Save trắng trên rgb(57,91,64)=7,65:1; hướng dẫn rgb(82,96,87) trên trắng=6,63:1; outline đang focus xanh trên trắng=7,65:1. Không suy thành contrast toàn app.
- Touch:12 nút tháng ở390 khoảng98,3×72px, nút Preview/Lưu cao44px; chưa thao tác thiết bị touch vật lý hoặc screen reader.
- Tiền tháng12 ẩn giữ1.234,50; tháng1 zero khác missing; metadata Unicode/nguồn giữ khi mở A; B không nhận dữ liệu A; undo giữ tháng sửa riêng. Không đổi parser/format [k:01M8F49W9Q99372V01ZZBZV6NK].

| Chiều audit | Nhận định trong phạm vi | Căn cứ/giới hạn |
|---|---|---|
| Accessibility |3| Focus/keyboard/labels/phản hồi/contrast action; chưa screen reader hoặc contrast toàn app |
| Performance | Rà mã, không chấm runtime toàn app | Vài lần đọc hình học mỗi submit; không thêm loop tháng, thư viện, animation layout hoặc asset; không benchmark riêng |
| Theming |3| Giữ token/Inter; literal Google/QR cũ còn tồn tại |
| Responsive |3| Viewport/hai phía breakpoint/native zoom; chưa touch vật lý |
| Implementation integrity |3| IDs/hooks/payload/fallback giữ; frozen không sửa; tự kiểm không thay review độc lập |

## Công cụ và phát hiện

Sàn source cuối: `sh .agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/Pages/Forecast.cshtml src/TaxManager.Web/wwwroot/site.css src/TaxManager.Web/wwwroot/workspace.js`. Script chỉ quét CSS, không hỗ trợ Razor/JS. Output đầy đủ qa/floor.txt; bảng tóm tắt thật:

```text
F1  4  số liệu/lời chứng cần nguồn
F2  0  bỏ outline không có focus-visible cùng dòng
F3  0  div/span bấm được
F4  0  img thiếu alt
F4b 0  nút chỉ có icon (kiểm aria-label)
F5  0  ô nhập (kiểm nhãn)
F6  0  animation (kiểm nhánh reduced-motion)
F11 0  tràn ngang ở màn nhỏ
R0  3  màu literal (dự án có token thì dùng token)
R1  0  gradient chuyển sắc / chữ gradient
R2  0  glow, bóng màu, vệt mờ
R3  0  nhãn chữ HOA giãn chữ
R5  3  meta nối ' · ', mũi tên dính chữ
R6  0  đánh số 01/02/03
R9  0  chuyển động trang trí
R10 0  giá trị lẻ ngoài thang
R14 0  chữ quảng cáo / chấm than / lorem
R15 0  placeholder thay nội dung thật
R17 0  animate thuộc tính bố cục
R18 0  emoji làm icon / trang trí
```

F1 cả4 là phép tính độ rộng CSS, không phải dữ kiện sản phẩm. R5 cả3 là comment không render. R0 là3 dòng Google/QR cũ, ngoài recipe editor/action thay đổi, được giữ nguyên và không nhận là toàn CSS sạch. Không có confirmed FAIL mới trong phần sửa. Luật chỉ đọc F9/F10/F12–F15/R4/R7/R8/R11–R13/R16 đối chiếu trong phạm vi control/trạng thái tại ma trận; chưa kiểm screen reader/toàn app. Scan không thay render.

Hallmark2.0.0: `node C:/Users/LENOVO/.agents/skills/hallmark/scripts/sloplint.mjs src/TaxManager.Web/wwwroot/site.css --scope app --genre modern-minimal`. qa/hallmark.txt ghi6 FAIL,3 WARN,1 NOTE:6 FAIL là literal màu/font Google/QR cũ; WARN viền annual-difference, container chung và justify; NOTE gap10px Google. Chúng còn tồn tại, không tuyên bố toàn stylesheet Hallmark pass. Recipe sửa dùng token; không thêm font/màu literal/gradient/panel/motion. Không áp hero/marketing hoặc overflow-x:clip trái hợp đồng app.

Impeccable detector chưa chạy vì không có launcher/reference package cài trong cây; chỉ dùng rubric của dự án, không gọi là detector pass, không cài thêm package.

Kiểm nền:

- `node --check src/TaxManager.Web/wwwroot/workspace.js`: qua.
- `bint test affected --run` sau activate SDK10.0.404 chọn module do docs/ảnh ngoài ecosystem; thực chạy Core209/209, Data340/340. Web build bị host QA12652 khóa DLL MSB3021/MSB3027. Đã dừng riêng host đó và build lại Web thành công. Không báo toàn lệnh affected xanh; log qa/affected-test.txt giữ kết quả và lỗi thật.
- Lượt Web trước bị người dùng yêu cầu stop: không tính pass. Lượt tiếp tục dùng `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-build --no-restore --disable-build-servers -m:1 --logger 'console;verbosity=normal' --blame-hang-timeout 180s`: **420/420 qua**, output qa/web-test.txt. EF has-pending-model-changes sau Web: **không có thay đổi model kể từ migration cuối**, qa/ef-model.txt. Không chạy lại Core/Data đã xanh.
- NU1902/NU1903 Identity10.0.15 và xUnit2031 có sẵn; giữ trong log, không đổi dependency ở phiếu UI. Mốc check-12/13 cũ không thay nghiệm thu cây cuối. Không đổi verify.command hoặc tự chạy task approve/verify/status.

| Finding đã ghi | Xử lý triển khai/tái kiểm |
|---|---|
|01M8KGKX8KZ8XGVGBHNNYWFDN7.1: Save mất focus| Sửa thành công/lỗi; regression trước đỏ/sau xanh; vị trí nút, Tab/Shift+Tab/Space được kiểm |
|01M8KGKX8KZ8XGVGBHNNYWFDN7.2: thiếu bằng chứng UI| Thu ảnh/browser/native zoom/no-JS/fixture thật; báo cáo thay khẳng định thiếu browser cũ. Không tự cập nhật verdict review |

Tri thức01MACSKGT80PD8J3SXWPPMA3TY về focus sau replace form đã ghi candidate, chưa duyệt.

## Bàn giao

AC-1: editor/grid/thứ tự bảng được đối chiếu ảnh, có note trước/sau. AC-2: fragment giữ document, menu đóng, ID/route A/B đúng; shell/no-JS hiện hữu giữ nguyên. AC-3: focus/vị trí/pending/success/error/Enter/reduced-motion được kiểm, chỉnh mobile theo ảnh người dùng. AC-4: browser và HTTP bảo vệ payload/tháng ẩn/zero/ngoại lệ/metadata/bulk undo. AC-5: có gói bằng chứng và output thật; công khai lỗi stylesheet cũ và giới hạn, không tự phê duyệt toàn app.

Chưa screen reader, touch vật lý hoặc GUI của OS; không có nhận định contrast cho mọi phần app. Bint Core vẫn quyết định cổng/trạng thái. Không commit/stage/stash/reset/push, không sửa frozen. Không ghi review lần hai.

Tab Orca do script tạo được đóng trong finally, viewport/media trả lại. Chrome QA riêng trả native zoom100% và bật JS trước khi đóng (qa/cleanup.json). Host5097 đóng sau khi thu bằng chứng; giữ preview5088 và host/tab người dùng.

### Trạng thái Bint sau đối chiếu ngày22/12

Đã cập nhật tự đánh giá cả5 AC bằng `bint task criteria 01M8KGKX8KZ8XGVGBHNNYWFDN7 ... met --evidence ...`; thay các mục AC-1/AC-3 unmet lỗi thời từ19/12. Đây không phải approval.

Bint vẫn `interrupted`, `flow_step=b-review`, `reason_code=runner_died`, `resume_from=in_review`. Danh sách done_blockers hiện chỉ còn “mã đã thay đổi sau lần kiểm chứng cuối”; hai finding review cũ vẫn mở để Bint xử lý, không bị tự đóng bằng kết quả tự kiểm. Không có bằng chứng lỗi sản phẩm mới còn chưa sửa trong phạm vi đã kiểm.

Trước khi chạy workflow tới hoàn tất cần giữ quyết định không commit: `.bint/config.yml:190` đang `workflow.commit: auto`, còn phiếu cấm commit/stage/stash/reset/push. CLI resume hiện không có cờ no-commit cho phiếu cũ. Không tự đổi cấu hình ngoài scope, không gọi approve/verify/status hoặc ghi review lần hai để vượt cổng. Cần cấu hình Bint giữ thay đổi chưa commit trước khi resume; lệnh tiếp tục bình thường là `bint run resume 01M8KGKX8KZ8XGVGBHNNYWFDN7` sau khi điều kiện đó đã được giải quyết. Giữ nguyên verify.command và frozen tests.
