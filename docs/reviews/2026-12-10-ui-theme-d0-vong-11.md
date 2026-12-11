# Mẫu Đ0 — sửa ô lương và bổ sung kiểm chứng vòng 11

**Kết luận: còn thiếu bằng chứng để chốt theme.** Tự kiểm implementer theo Hallmark app và rubric Impeccable Operate của dự án; chưa thay review độc lập. Người dùng chưa duyệt thẩm mỹ; không nhân rộng đợt 1–4.

## Build và dữ liệu

Đầu lượt cây sạch ở HEAD `3d73872359f7f80da93ccf8ddc3461d47dbfb518`. Build `TEMP/taxx-d0-qa-host-5199/host.csproj` bằng SDK local: `dotnet build --no-restore -p:UseSharedCompilation=false -m:1 -o TEMP/taxx-d0-v11-build`, thành công 0 lỗi và 0 cảnh báo. Web DLL SHA-256 `6B92C994F7AD1242CB09B6C5D01511F244CC6CC94D92385031EE5F663D8D36E7`. Các asset lấy từ cây làm việc: trước sửa site.css `30D37BC4FC3BD150839EC1F8C2A4BDF0E7F2F0A8E85D522D357DD88A7D9B2024`; sau sửa `EB71B27AFFA801863FC7BC9ACA9B05CBE1D598D1CAC347423C2C0288CDB64C24`; tokens.css `00765CC8D9239D3066C8A9C5447622FE9C80E2C7749D984671FB69FFB111AF7B`, workspace.js `E6C75A4105A210339E71B5884166FDB106B35C7BF64EC65753DB6EE02828E62A`. Chỉ sửa một breakpoint CSS, không thay DLL hoặc logic. Host được chạy từ thư mục dự án với `SyntheticDemo=true`, `SyntheticStore=%TEMP%/taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c` và `.dotnet/dotnet.exe %TEMP%/taxx-d0-v11-build/host.dll`; `/ho-so` trả 200. Kho giữ marker và khóa gốc, hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, revision 1, lần tính `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`.

## Phát hiện và sửa

Ở editor, hai ô tháng và ô gross nằm cạnh phần giải thích. Tại 1025 CSS px, phần giải thích chiếm chỗ khiến ô gross có 73 px cho chữ, trong khi `30.000.000` đo bằng canvas với font computed cần khoảng 87,63 px; [ảnh trước](ui-theme-d0/2026-12-10-v11-gross-before-1025.png) cho thấy số bị che. Sửa media query của `.salary-period-intro` từ 64rem sang 70rem: phần giải thích xuống dưới form sớm hơn. [Ảnh sau cùng fixture và viewport](ui-theme-d0/2026-12-10-v11-gross-after-1025.png) cho thấy đủ số và phần giải thích vẫn hiện ngay dưới. Đây là cặp trước/sau cho lỗi cụ thể, không phải baseline nguyên thủy toàn bộ đợt 0.

Sau sửa, chiều rộng dành cho chữ của `#Gross` lần lượt là 195 px ở 320, 265 ở 390, 372 ở 1025, 467 ở 1120, 129 ở 1121 và 256 ở 1440; phép đo trừ padding trái/phải khỏi `clientWidth`. Kết quả áp dụng cho chuỗi mẫu đã đo, không chứng minh mọi số dài tùy ý. `documentElement.scrollWidth` tại 320/390/1120/1121/1440 lần lượt là 305/375/1105/1106/1425 px. Giữ nguyên font, cách ghi tiền và hooks [k:01M8F49W9Q99372V01ZZBZV6NK].

## Bằng chứng bổ sung trước sửa CSS

Orca 1.4.257, viewport CSS cao 900. Những ảnh sau thuộc CSS `30D37BC4…`, **trước** thay đổi breakpoint ở lượt này; ảnh 390 và 1440 editor do thay viewport khi đang cuộn nên chụp vùng thưởng, không phải đầu trang. Ảnh không chứng minh phần ngoài khung nhìn.

| Màn | 320 | 390 | 1440 |
|---|---|---|---|
| Editor `/Forecast?id=2bea6b3b-aafb-4a9f-b246-8faf3d0434a7` | [ảnh](ui-theme-d0/2026-12-10-v11-editor-320.png) | [ảnh vùng thưởng](ui-theme-d0/2026-12-10-v11-editor-390.png) | [ảnh vùng thưởng](ui-theme-d0/2026-12-10-v11-editor-1440.png) |
| Tháng `/ho-so/2bea6b3b-aafb-4a9f-b246-8faf3d0434a7/thang/1?revision=1` | [ảnh](ui-theme-d0/2026-12-10-v11-month-320.png) | [ảnh](ui-theme-d0/2026-12-10-v11-month-390.png) | [ảnh](ui-theme-d0/2026-12-10-v11-month-1440.png) |

Tại màn tháng 1440, đếm phần tử trong `main` có hộp khác 0 giao viewport và `visibility=visible`: 64 phần tử, 5 giá trị màu chữ computed, một họ `Inter, system-ui, sans-serif`, một `.button.primary` “Sửa tháng 1”. Đây là số phần tử, không phải số màu theme hay số status của cả trang; chưa đo contrast hoặc các trạng thái hover/pressed.

Chrome cửa sổ QA riêng PID 11120, profile riêng dưới TEMP: dùng phím `Ctrl+=` tới khi cây accessibility ghi `Zoom: 200%`, [ảnh zoom](ui-theme-d0/2026-12-10-v11-editor-zoom200.png) có chỉ báo 200% và vùng xem trước tháng 2. Hộp dịch Chrome che một phần ảnh, không dùng ảnh này để kết luận mọi input/focus ở zoom 200%. Đây là trước sửa CSS, không phải zoom sau sửa hay ảnh các màn còn lại.

Thử `--disable-javascript` ban đầu không đủ bằng chứng: không thấy nội dung `<noscript>`. Sau đó vào `chrome://settings/content/javascript` của profile riêng và chọn chặn bằng điều khiển Chrome; ảnh trạng thái radio và accessibility tree xác nhận nội dung `<noscript>`: “Để nhập khi tắt JavaScript, dùng số không phân nhóm như 123456789,50.” Đặt gross `31000000` qua accessibility, nhấn **Xem trước 12 tháng**, URL thành `Forecast?handler=Preview`; cây accessibility có 12 ô `31.000.000 đ Thực tế`. [Ảnh Preview](ui-theme-d0/2026-12-10-v11-nojs-preview.png) hiện hướng dẫn no-JS, giá trị nháp và trạng thái chưa lưu. Không bấm Lưu; chưa kiểm toàn bộ menu/lỗi khi JS tắt. Đây là trước sửa CSS. Đã đặt `Ctrl+0`, bật lại “Sites can use JavaScript” trong profile riêng và đóng cửa sổ QA; tab Orca và host do lượt này tạo cũng đã đóng.

## Kiểm thử và bàn giao

`dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --filter FullyQualifiedName~ThemeSampleBlackBoxTests -p:UseSharedCompilation=false -m:1`: 13/13 qua; test đóng băng không sửa. Sàn `bash .agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/wwwroot/site.css` ngoài sandbox: exit 0, quét 1 tệp; F1 1 ứng viên là `repeat(3,...)` của CSS, không phải số liệu nội dung; R0 3 ứng viên là màu nút Google/QR hiện hữu ngoài thay đổi; R5 3 ứng viên là comment Hallmark, không phải metadata UI. F2/F3/F4/F4b/F5/F6/F11 và R1/R2/R3/R6/R9/R10/R14/R15/R17/R18: 0 ứng viên; các luật chỉ đọc F9/F10/F12–F15/R4/R7/R8/R11–R13/R16 không do script kiểm. Lần chạy trong sandbox lỗi Git Bash `CreateFileMapping ... Win32 error 5`; chạy ngoài sandbox thành công.

Hallmark `node C:/Users/LENOVO/.agents/skills/hallmark/scripts/sloplint.mjs src/TaxManager.Web/wwwroot/site.css --scope app --genre modern-minimal`: exit 1, **7 FAIL, 2 WARN, 1 NOTE** trên một CSS. Sáu FAIL là màu/font literal đã có của nút Google và nền QR; một FAIL báo sidebar và header bảng cùng sticky, chưa kiểm chồng thực tế trong lượt này. Hai WARN báo recipe container lặp và căn đều đoạn văn; NOTE là khoảng cách nút Google. Đây là kết quả nguồn toàn stylesheet, không thuộc dòng breakpoint vừa sửa; chưa coi các candidate là đã xử lý hay toàn app đạt. Ảnh tháng mobile cho thấy khoảng trắng giữa chữ ở đoạn giải thích khá rộng, cần reviewer cân nhắc riêng trong phạm vi typography. Impeccable detector chưa chạy; không gọi kiểm sàn là chứng nhận thẩm mỹ.

Vẫn thiếu bộ trước/sau bốn màn cùng fixture/source/assets và zoom 200% sau sửa; focus/error/missing, menu khi cuộn, contrast và các số đếm bắt buộc chưa đủ. Vòng 9 có Enter hai giai đoạn và 48 trạng thái DOM, trong đó 32 nhãn Thực tế ẩn thị giác; không coi là 48 nhãn nhìn thấy. Phép kiểm no-JS ở đây chỉ bao phủ một đường Preview, chưa đủ kết luận AC-4. Attribution ba tài liệu đầu vào vẫn mở theo provenance lịch sử: không sửa state, restore tài liệu hoặc nới scope. Benchmark 29/11 giữ mốc trước/sau 444,47/458,60 ms và 30/30 lượt đủ 1.000 hàng, không chạy lại cho sửa CSS. Các chiều audit chưa đủ chứng cứ để chấm toàn diện; người dùng cần xem mẫu trước khi quyết định.
