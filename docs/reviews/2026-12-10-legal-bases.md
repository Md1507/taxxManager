# Báo cáo duyệt UI — Căn cứ áp dụng tháng

Kết luận: đã sửa nội dung; thiếu bằng chứng nghiệm thu đầy đủ về zoom và focus thực.
Phạm vi: `/ho-so/{id}/thang/6?revision=1`, partial căn cứ và nhãn liên kết nguồn dùng chung.
Reviewer: Codex tự kiểm, không phải review độc lập.
Phương pháp: hợp đồng Hallmark app và rubric Impeccable Operate trong quy trình dự án.

## Build và dữ liệu

- HEAD nền: `c36687911b566743ea71fca3443aa7fbe0711b88`. Diff: `BasisView.cs`, `ForecastMonth.cshtml`, `_ForecastBasis.cshtml`, `_LegalSources.cshtml`, `ForecastMonthHttpTests.cs`.
- Ảnh ban đầu do người dùng gửi cho thấy mã nội bộ và các trường văn bản trống. Không chứng minh được build/viewport của ảnh đó.
- Build solution thành công bằng `scripts/dev/verify-web-mvp.ps1`. Host riêng từ `src/TaxManager.Web/bin/Debug/net10.0/TaxManager.Web.dll`, Development, SyntheticDemo=true, cổng 5088.
- Fixture synthetic riêng: `taxmanager-web-demo-934b7530156b400b8e4caac19a906e4a`, hồ sơ `d4593386-f5e2-4b11-9d98-573d9be4f8b9`, bản 1. Tháng 6: gross 30 triệu, bảo hiểm 3 triệu, một người phụ thuộc, thưởng cộng thêm 3 triệu.
- Ảnh trong `legal-bases-2026-12-10/`: 1440×1000, 390×844 và phần tra cứu mở ở 320×844. Ảnh khớp mã sản phẩm trước sửa nhãn kỹ thuật “Kỳ ghi trong dữ liệu nguồn” thành “Kỳ tham chiếu”; phần căn cứ và phép tính không đổi. Bản cuối đã build lại; không dùng ảnh cũ để nghiệm thu nhãn kỹ thuật mới ở 320.
- Orca embedded browser, trang riêng `2983f96b-5bf5-4a98-927d-b28644ecae2c`. Không can thiệp tab người dùng ở cổng 5199.

## Critique trước detector

Người đọc cần hiểu vì sao phép tính trừ một khoản tiền, áp dụng bậc nào và đọc văn bản gốc ở đâu. Bản trước có nhóm theo chỉ tiêu nhưng thay trích dẫn bằng mã như `personal-2026`, lại in “Văn bản ; điều 10, khoản , điểm .”. Người mới không xác định được tên văn bản hoặc học được cách tính.

Chế độ b-ui: in-system. Giữ palette xanh, Inter, token và recipe `annual-meta` sẵn có. Hợp đồng: giúp đọc căn cứ của tháng; hành động chính là đọc nguồn, thứ cấp là mở metadata; thiếu nguồn nói rõ phần thiếu; cột metadata xuống dòng trên mobile; không tạo thêm panel lồng nhau.

Sau sửa, mỗi chỉ tiêu có lời giải thích dựa trên số và bộ quy tắc thực tế: mức giảm trừ bản thân, mức mỗi người phụ thuộc, số đã trừ, công thức thu nhập tính thuế và nguyên tắc lũy tiến từng phần. Không biến số tự khai thành xác nhận đủ điều kiện. Không đổi thuật toán hoặc trạng thái nguồn.

Tên Luật Thuế TNCN, Văn bản hợp nhất 112/VBHN-VPQH và Nghị định 253/2026/NĐ-CP được nhận diện từ đúng URL đã có trong catalog. Căn cứ: `docs/legal-source-status.md`, trang toàn văn Chính phủ truy cập HTTP 200 trong lượt này và metadata mô tả trên trang. Đây là nhãn nguồn, chưa phải đối chiếu toàn văn và kỳ áp dụng. Các điều 10, 8, 9 và điều khoản thưởng lấy nguyên từ basis đã dùng tính.

Giữ cảnh báo gần đầu phần căn cứ; giải thích “chưa xác minh” liên quan nội dung, hiệu lực, chuyển tiếp. Bỏ trường khoản/điểm trống. Mã/phiên bản/kỳ kỹ thuật chuyển vào một disclosure sau danh sách nguồn. Mỗi URL chỉ có một liên kết có tên rõ; các tên văn bản tại từng chỉ tiêu là văn bản thường.

Điểm còn cần quan sát: tên luật và trạng thái lặp ở từng căn cứ để giữ khả năng đối chiếu riêng. Đoạn văn theo recipe justify sẵn có giãn khoảng trắng khá nhiều trên mobile; lượt này không đổi typography toàn ứng dụng. Chưa có review độc lập.

## Audit và ma trận bằng chứng

| Màn/trạng thái | 320 | 390 | 1440 | Zoom thực 200% | Bằng chứng |
|---|---|---|---|---|---|
| Căn cứ tháng đủ dữ liệu, nguồn Unverified | DOM không tràn ngang; ảnh phần cuối | Ảnh đã xem, không tràn ngang | Ảnh đã xem, không tràn ngang | Chưa kiểm | Ba ảnh trong thư mục báo cáo; eval `scrollWidth > innerWidth` đều false |
| Metadata tra cứu | Enter mở, Space đóng; ảnh mở | Không chụp riêng | Không chụp riêng | Chưa kiểm | Native details/summary; mã còn tra được |

- Bàn phím: Enter/Space thay đổi state của details. Tab/Shift+Tab trả về summary, nhưng `document.hasFocus()` và `:focus-visible` đều false khi Orca chạy trong nền; không coi đây là bằng chứng focus nhìn thấy. CSS toàn cục có `:focus-visible`.
- JavaScript: nội dung và disclosure native được server render, không thêm handler. Chưa tắt JS thật và tải lại, không báo đã qua phép kiểm này.
- Touch, thiết bị thật, screen reader và zoom thực: chưa kiểm. Không thêm motion, form hoặc cơ chế loading; các trạng thái tương ứng N/A trong phần sửa.
- Đã đọc semantics: h2/h3, dl có cặp nhãn/giá trị, summary có tên, nguồn dùng HTTPS qua bộ lọc sẵn có. Không thêm màu/font/control riêng.
- Contrast và kích thước vùng bấm thực: chưa đo; giữ token/recipe đang dùng. Không dùng DOM để suy đã kiểm contrast.
- Dữ liệu: giữ tiền vi-VN và phân biệt thiếu/0; không thay input, binding, snapshot hoặc catalog. Kiểm HTTP giữ cảnh báo Unverified, số tính, nguồn, metadata, đường sửa tháng và xung đột revision.
- Hiệu năng: không thêm asset, request ngoài, script hoặc phép tính; không chạy benchmark vì không đổi đường tính.

| Chiều audit | Đánh giá | Căn cứ/giới hạn |
|---|---|---|
| Accessibility | Chưa đủ bằng chứng | Semantics đã đọc; chưa chứng minh focus thực/contrast/zoom |
| Performance | Không thấy thay đổi gây chi phí mới | Chỉ server markup và nhãn nguồn |
| Theming | Giữ hệ thống | Không sửa CSS/token/font |
| Responsive | Đã kiểm ba chiều rộng | Ảnh và đo DOM; giới hạn nhãn technical ở build trước đã ghi trên |
| Implementation integrity | Cổng test đã qua | Chỉ thay trình bày; không nâng Verified |

## Công cụ và phát hiện

`floor.sh` và Hallmark sloplint không nhận `.cshtml`. Lượt gọi source trả “không có tệp giao diện nào để quét”; không tính là pass. Quét thêm section HTML thực lấy qua HTTP vào `%TEMP%/taxmanager-legal-bases-rendered.html`.

Lệnh: `sh .agents/skills/b-ui/scripts/floor.sh <rendered-section.html>`.

```text
b-ui floor: quét 1 tệp
F1  0  số liệu/lời chứng cần nguồn
F2  0  bỏ outline không có focus-visible cùng dòng
F3  0  div/span bấm được
F4  0  img thiếu alt
F4b 0  nút chỉ có icon (kiểm aria-label)
F5  0  ô nhập (kiểm nhãn)
F6  0  animation (kiểm nhánh reduced-motion)
F11 0  tràn ngang ở màn nhỏ
R0  0  màu literal (dự án có token thì dùng token)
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

Không có candidate trong scan. Các luật đọc tay và kiểm thực được ghi trong ma trận; scan này không bao gồm CSS toàn trang.

Đã quét bổ sung cả ba Razor source bằng bản sao nguyên byte đuôi `.html` trong `%TEMP%/taxmanager-legal-razor-source/`, theo [k:01M9AD99HZ2RJW22DEHNZY03ED]. Lệnh `sh .agents/skills/b-ui/scripts/floor.sh <ba-bản-sao>` báo quét 3 tệp; toàn bộ luật và số candidate giống bảng trên (đều 0). Đây là source scan, không phải render.

Hallmark 2.0.0: `node <hallmark>/scripts/sloplint.mjs <rendered-section.html> --scope app --genre modern-minimal` trả 3 FAIL, 1 REFLEX:

- 19: dấu gạch khoảng ngày. Giữ: khoảng áp dụng là dữ liệu nghiệp vụ theo quy trình dự án.
- 26a: thiếu focus-visible trong fragment. Scanner không thấy CSS toàn cục; CSS có rule, kiểm focus thực còn thiếu như trên.
- 34: thiếu `overflow-x: clip`. Hợp đồng dự án cấm dùng clip để che bố cục; đã đo không tràn ngang.
- 26b: thiếu active trong fragment. Không thêm control tùy biến; dùng link và native details. Không sửa CSS để tạo stamp cho fragment.

Không gọi detector này là pass. Impeccable detector chưa chạy: không có local package/launcher được phát hiện; dùng rubric quy trình dự án, không tự cài.

## Test và bàn giao

`bint test affected --run` không chạy vì ảnh ngoài project làm scope thành full và `eval.test_command` trống; đã xác nhận bằng `bint test affected --json`. Giữ nguyên ảnh của phiên khác và cấu hình. Áp dụng [k:01M8F671GP7FD4E6G4CVEW6E7R], chạy script kiểm đầy đủ thay thế.

Lượt full đầu đã qua Core 209 và Data 340; Web bị dừng để giải phóng DLL trước build cuối. Lượt focused đầu lỗi MSB3027 do testhost của chính lượt full giữ DLL; không sửa logic để né lỗi. Chỉ dừng host/test do lượt này tạo.

Lượt cuối chạy trọn `scripts/dev/verify-web-mvp.ps1`, kết thúc 22:34 ngày 10/12/2026: build thành công, 0 warning/0 error; **Core 209/209, Data 340/340, Web 354/354 pass**, không skip. EF `has-pending-model-changes` trả “No changes have been made to the model since the last migration.” Log đầy đủ trong `legal-bases-2026-12-10/verify-final.log`. Cổng kiểm mã đã qua; các giới hạn nghiệm thu UI ở ma trận vẫn giữ nguyên.

Lượt focused cuối: `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 --filter FullyQualifiedName~ForecastMonthHttpTests --logger 'console;verbosity=normal'`: **9/9 pass**. Build cuối thành công. Log: `%TEMP%/taxmanager-legal-review-focused-final.log`.

Host 5088 đã dừng; tab kiểm riêng đã đóng. Không đổi zoom/JS của người dùng. Ghi một warning về tên nguồn cho catalog cũ bằng `bint knowledge add --origin agent`: `01M9G8MNBV2570S842622DAJ32`, trạng thái candidate, chưa tự có hiệu lực.

Chưa nghiệm thu toàn bộ UI vì thiếu zoom thực, focus thực và một số ô trong ma trận. Phần bổ sung nguồn vẫn Unverified; hai nguồn 2026 đã có nên chưa yêu cầu người dùng tìm lại. Không coi trạng thái này là bằng chứng văn bản sai hoặc không tồn tại.
