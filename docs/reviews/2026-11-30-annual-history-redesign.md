# Duyệt UI — Lịch sử tính thuế năm

**Kết luận: thiếu bằng chứng trên build cuối.** Tự kiểm của implementer, không thay review độc lập. Phạm vi là danh sách lịch sử, kết quả năm dùng chung Forecast/history và căn cứ. Phương pháp: Hallmark app, Impeccable Operate; critique tuần tự cùng người kiểm.

## Build và dữ liệu

- Build sau sửa danh sách: `dotnet build src/TaxManager.Web/TaxManager.Web.csproj --no-restore -m:1 -p:UseSharedCompilation=false -o %TEMP%/annual-history-fresh-01M98` thành công, 0 lỗi; Web DLL SHA-256 `33B250DE36F683C4538DD477471FE0ADDAE5FB7FC0903626FB7A30C0745079CA`. Diff gồm ForecastAnnualHistory.cshtml và recipe annual trong site.css; các thay đổi tài liệu khác của phiên khác được giữ nguyên.
- Fixture cũ: kho synthetic `TEMP/taxmanager-web-demo-cdd7e881200142738de3c4b97cdc3b77`, hồ sơ đã xóa `ed12cfb6-1c64-4cf4-99df-3a3d3c83a7a3`, record `7fd9f9d2-dee9-4483-990c-0cb147c0a644`, revision 1. Trước đó fixture có tháng Actual/Planned/Assumed, khấu trừ tháng 12 thiếu, tháng 1 bằng 0, URL dài và ghi chú; snapshot không bị thay đổi.
- Ngày 07/12 lượt này host riêng build cuối trả HTTP 500: `FileNotFoundException: .../taxmanager-web-demo-cdd7e881200142738de3c4b97cdc3b77/synthetic-key.json`. Kiểm ngoài sandbox xác nhận thư mục chỉ còn `accounts`, `data`, không có khóa. Không tạo lại khóa hoặc kho; host QA riêng đã dừng. Kho cũ được giữ nguyên; lượt tiếp theo dùng kho synthetic độc lập được tạo qua ứng dụng, không thay khóa hay snapshot cũ. Không khẳng định dữ liệu cũ bị hỏng từ lỗi này.
- Ảnh cũ áp dụng cho partial trước sửa danh sách, không nghiệm thu danh sách/build cuối. Mốc source partial `_AnnualResult.cshtml` blob `867b65773bdba9a9c26c44d936e07e632e714f99` trùng verify-2: kết luận trước cho rằng source redesign bị mất là sai.

## Critique trước detector

Người dùng cần chọn và so sánh các lần tính. Recipe mới đưa năm, thời điểm, nghĩa vụ và độ phủ thực tế lên hàng chính; ID, revision, phiên bản luật chuyển vào “Chi tiết lần tính”, giữ route record. Các anchor “Mở hồ sơ”, “Danh sách hồ sơ”, “Mở lần tính” dùng recipe nút hiện có. Hai nhãn nghĩa vụ và khấu trừ được tách và ghi “trên 12 tháng”. Phần kết quả/tháng/căn cứ giữ recipe đã thiết kế; cảnh báo và nguồn không chuyển vào metadata kỹ thuật. Ảnh danh sách mới cho thấy kỳ, thời điểm, nghĩa vụ và độ phủ có thể quét trước hành động; metadata kỹ thuật vẫn có disclosure để tra cứu. Nhận định áp dụng cho fixture và viewport đã chụp.

## Audit và ma trận bằng chứng

| Màn/trạng thái | 320 | 390 | 1440 | Chrome 200% | Bằng chứng và giới hạn |
|---|---|---|---|---|---|
| Danh sách history mới, fixture độc lập | Đã xem | Đã xem | Đã xem | Chưa kiểm | `final-list-{320,390,1440}.png`; DLL hash như trên, CSS hiện tại. Ảnh 1440 trước sửa cho thấy cột thao tác bị khuất; sau sửa bảng dùng layout cố định, nút hiện đủ. |
| History hỗn hợp và Forecast cùng snapshot, build trước | Đã xem | Đã xem | Đã xem | Chưa kiểm | `mixed-{width}-{result,1,5,9,12,basis}.png`, `mixed-forecast-{width}-{result,1,9,12,basis}.png`; từng ảnh đã mở xem. Text kết quả chuẩn hóa của hai trang bằng nhau, 8557 ký tự. Một số heading cuộn vào dưới thanh đầu trang, không dùng đoạn bị che làm bằng chứng heading. |
| Hồ sơ đã xóa, build trước | Đã xem | Đã xem | Đã xem | Chưa kiểm | `deleted-{width}.png`: trạng thái đã xóa, hai record và nghĩa vụ 11.400.000 đ còn hiện. |

Lượt fixture hỗn hợp trước đo scrollWidth 305/375/1425 tại 320/390/1440, URL dài xuống dòng, thiếu khấu trừ tháng 12 và Unverified hiện gần nghĩa vụ; trạng thái có chữ. Ảnh không chứng minh phần ngoài viewport. Trên Forecast, Enter ở ô gross mở Preview và giữ một giai đoạn [k:01M8G33DP7ZSB0MXMQ9PV1A68A].

Bàn phím: phép đo Orca trước đó có `document.hasFocus()=false`, nên `:focus-visible=false` không chứng minh lỗi CSS. Tại 390, native Tab có `keydown.isTrusted=true`, document và phần tử có focus, outline solid 2px; `focus-data-390.png` đã mở xem. Enter mở/đóng dữ liệu, Tab tới căn cứ. Ảnh căn cứ mất focus do cửa sổ khác lên trước; chưa chứng minh Enter căn cứ, Shift+Tab và focus 320/1440. Chrome từng được xác nhận foreground; zoom 200% chưa kiểm. Không dùng JS focus làm chứng cứ.

Contrast hai tổ hợp trước: chữ kết quả 15,36:1 và nhãn metadata 6,09:1 trên nền đo được; không suy mọi trạng thái đạt. Touch thật, screen reader và JS tắt chưa kiểm. Không có benchmark trong phạm vi. Accessibility và responsive chưa kết luận trên build cuối; theming giữ token; performance không thêm asset hay animation; implementation integrity chờ verify và QA cuối.

## Công cụ và test

- Sàn b-ui: `sh .agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/Pages/ForecastAnnualHistory.cshtml src/TaxManager.Web/Pages/Shared/_AnnualResult.cshtml src/TaxManager.Web/wwwroot/site.css` exit 0 ngoài sandbox (Git sh trong sandbox lỗi CreateFileMapping Win32 error 5). Quét một CSS, không hiểu Razor:

| Luật | Ứng viên | Đối chiếu |
|---|---:|---|
| F1 | 1 | `repeat(3,...)` là CSS grid, không phải số liệu sản phẩm. |
| R0 | 3 | Google/QR có sẵn ngoài recipe annual. |
| R5 | 3 | Comment stamp CSS, không hiển thị. |
| F2/F3/F4/F4b/F5/F6/F11/R1/R2/R3/R6/R9/R10/R14/R15/R17/R18 | 0 | Không có ứng viên máy quét; các luật chỉ đọc vẫn cần kiểm thủ công. |

- Hallmark sloplint app exit 1: 7 FAIL, 1 WARN, 1 NOTE trên stylesheet, liên quan literal Google/QR, sticky sidebar/thead, justify và gap Google; không sửa recipe ngoài scope và không gọi các candidate đó là pass. Scanner không đọc Razor. Impeccable detector chưa chạy; rubric thủ công không thay detector.
- Frozen `AnnualHistoryPresentationBlackBoxTests`: 11/11 qua trên output riêng sau sửa. `AnnualSavedProfileBlackBoxTests` và `ForecastReportHttpTests`: 31/31 qua với `dotnet test --no-build --no-restore` và output riêng. Lần chạy mặc định thất bại do DLL test bị testhost PID 5080 khóa; không dừng tiến trình chưa xác định. Verify-4 và goal-4 trước sửa danh sách đã qua Core 209/Data 340/Web 354 và EF; không coi là verify build cuối.
- Orca runtime reachable khi chạy ngoài sandbox; trong sandbox `orca status --json` trả `runtime_access_denied`/EPERM. Không sửa quyền hay restart Orca [k:01M8P13MR9MPRNXSRWGVYMH4Z7].

## Bàn giao

Hai AC chưa tự xác nhận: còn thiếu thao tác native/zoom theo ma trận. Tiếp tục bằng cửa sổ Chrome QA riêng với kho mới nêu dưới đây; kiểm Tab/Shift+Tab, Enter hai disclosure và Chrome 200%, không thay khóa hay snapshot kho cũ. Không sửa test frozen hoặc dữ liệu snapshot để vượt cổng. Bint chạy verify sau bước implement; ảnh ngoài project có thể làm selection nới full [k:01M8F671GP7FD4E6G4CVEW6E7R].

## Bổ sung kiểm build hiện tại 07/12

Host riêng cổng 5198 build từ source hiện tại, Web DLL SHA-256 `33B250DE36F683C4538DD477471FE0ADDAE5FB7FC0903626FB7A30C0745079CA`, CSS phục vụ từ cây hiện tại. Kho độc lập `TEMP/taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c` có marker và khóa do ứng dụng tạo; hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, record `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`, revision 1. Đây không phải kho cũ. Các ảnh danh sách `final-list-320.png`, `final-list-390.png`, `final-list-1440.png` đã mở xem sau sửa CSS. Lần tính hiện 11.400.000 đ, nghĩa vụ 4/12, khấu trừ 10/12; không suy ảnh này chứng minh các phần ngoài viewport.

Ở 1440 bảng trước sửa có cột thao tác bị khuất trong vùng cuộn; `.annual-history-list table` dùng layout cố định và ô cho phép xuống dòng, ảnh sau cho thấy nút và chi tiết hiện đủ. Sửa chỉ recipe bảng lịch sử; ảnh mobile sau sửa giữ bố cục xếp dọc. Test frozen `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-build --no-restore -p:OutputPath=<TEMP>/annual-history-tests-01M98/ --filter FullyQualifiedName~AnnualHistoryPresentationBlackBoxTests`: 11/11 qua sau sửa CSS. Sàn b-ui chạy lại exit 0, kết quả F1=1, R0=3, R5=3, các ứng viên còn lại 0; nhận định candidate giữ như bảng trên, script chỉ đọc CSS.

Chrome QA PID 11256, window 21498218 đã mở đúng URL record. `orca computer hotkey --app pid:11256 --window-id 21498218 --key Ctrl+Plus --json` trả `window_not_focused`; thử một lần với `--restore-window` trả `window_not_focused: keyboard input requires the target window to be focused; restoreWindow was requested but the target window is still not focused; bring it forward manually or check desktop permissions`. Vì vậy không khẳng định zoom 200% hoặc thao tác bàn phím trong cửa sổ này; phép thử chưa chứng minh lỗi sản phẩm. Native 390 từ lượt trước vẫn có giá trị trong phạm vi đã ghi. Cần đưa đúng cửa sổ QA lên trước và hoàn tất Tab/Shift+Tab, Enter hai disclosure cùng 200% thực, rồi đối chiếu partial Forecast/history trên build hiện tại. Test HTTP không thay các phép kiểm này.
