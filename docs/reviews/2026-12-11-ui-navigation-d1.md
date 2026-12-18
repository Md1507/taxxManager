# Báo cáo duyệt UI — điều hướng Đ1

Kết luận tự kiểm: đã thu bằng chứng cho bốn tiêu chí; reviewer Bint cần xác nhận finding vòng 1 và cổng hoàn tất. Các phần trước mục “Đính chính và kiểm lại” là nhật ký lịch sử, có phương án và giới hạn đã được thay thế; kết quả hiện hành nằm ở hai mục cuối. Phương pháp: Hallmark phạm vi app và rubric Impeccable, critique tuần tự cùng reviewer.

## Build và dữ liệu

HEAD `45e3ad5`; diff lượt này giới hạn nhóm điều hướng hồ sơ trong `_Layout.cshtml`. Mẫu Đ0 và mẫu 8BMV78 đã được người dùng chốt theo trạng thái các phiếu phụ thuộc; quyết định ngày 15/12 tại `docs/reviews/2026-12-15-theme-direction.md`. Ảnh vòng 12 tại `docs/reviews/2026-12-11-ui-theme-d0-vong-12.md` dùng build và fixture cũ, không chứng minh menu trên build hiện tại. Lượt này không có browser theo giới hạn runner, không có ảnh, host, route hay fixture được kiểm trực quan.

## Critique trước detector

Người dùng cần đi tới danh sách hồ sơ hoặc công cụ; khi đang sửa hồ sơ, nhóm riêng đưa tới các phần của hồ sơ. Giữ hệ thống TaxManager, Inter, token và control hiện có. Nhóm section xuất hiện ngoài ngữ cảnh có thể dẫn tới một editor mới ngoài ý muốn; điều kiện mới chỉ hiển thị nhóm khi ở editor hoặc có hồ sơ. Chưa quan sát render nên chưa kết luận về mật độ, phân cấp, affordance hay hành vi bàn phím/mobile; không chấm 10 nhóm heuristic bằng suy luận từ markup.

## Audit và ma trận bằng chứng

| Màn/trạng thái | 320 | 390 | 1440 | Zoom 200% | Bằng chứng |
|---|---|---|---|---|---|
| Danh sách, công cụ, editor và kết quả năm | Chưa kiểm | Chưa kiểm | Chưa kiểm | Chưa kiểm | Runner không có browser; ảnh cũ không đại diện build này |

Chưa kiểm cuộn, focus, Enter thực, menu chồng thanh hành động, ô nhập bị che, JavaScript tắt thật, contrast, touch hoặc screen reader. Không suy từ HTTP rằng các điều này đạt. Các chiều accessibility, performance, theming, responsive và implementation integrity chưa đủ bằng chứng để chấm điểm. Không có thay đổi CSS, logic tính hay field trong lượt này.

## Công cụ và phát hiện

- Sàn b-ui: `sh .agents/skills/b-ui/scripts/floor.sh %TEMP%/taxx-layout-review.html` với bản sao nguyên byte Razor: không chạy, Git Bash báo `fatal error - CreateFileMapping ... Win32 error 5`. Chưa có bảng kết quả; chưa thể kết luận sàn đạt.
- Hallmark `sloplint.mjs` quét bản sao `.html` và `site.css`, không render: 9 FAIL, 2 REFLEX, 6 WARN, 1 NOTE. Hai FAIL trên bản sao là thiếu focus CSS và `overflow-x: clip`: scanner không nối stylesheet với Razor, còn `clip` bị yêu cầu phiếu cấm. CSS có các literal Google/QR và sticky selector có sẵn ngoài thay đổi này; cần reviewer đối chiếu ngữ cảnh, không gọi detector pass. Scanner hiểu cú pháp Razor như văn xuôi.
- Impeccable detector: chưa chạy, không thấy launcher `impeccable`; rubric không thay thế detector.
- Test và cổng Bint: probe `dotnet test ... --no-build --no-restore --filter FullyQualifiedName~NavigationAndContentBlackBoxTests` trả 22/25, ba ca menu toàn cục còn đỏ. Build incremental và lượt Bint chạy đồng thời nên chưa xác nhận output chứa Razor mới; rebuild chung gặp `MSB3061 Access denied` do tệp đang được giữ và đã dừng. `bint task check` đang chờ lần kiểm khác; `check-4.log` ghi build thành công, Core 209/209 và Data 340/340, Web chưa kết thúc. Các kết quả đó không chứng minh probe trên build mới đạt.

## Bàn giao

Các tiêu chí yêu cầu browser chưa đủ bằng chứng. Người kiểm mở `/ho-so`, `/sao-luu`, `/` và editor mới/cũ ở 320, 390, 1440: xác nhận chỉ editor hoặc hồ sơ đang xem có nhóm section; POST Preview rồi đổi section phải giữ URL/query, ghi chú và nháp. Với nhiều giai đoạn, nhấn Enter trong ô nhập phải Preview và không xóa giai đoạn. Cuộn tới thanh hành động, mở menu và kiểm menu ở trên, focus và ô nhập không bị che; kiểm nguồn, độ phủ và giới hạn năm khi disclosure đóng. Tắt JavaScript thật để kiểm menu/form; kiểm zoom trình duyệt 200% và khôi phục trạng thái sau thử. Không tự nhận các bước này đã chạy.

## Sửa theo review vòng 1

Reviewer đã kiểm app thật trên build trước lượt sửa này: menu và focus tại 320/390, Enter tại 390, kết quả năm tại 320/390/1440; tại 1440 xác nhận mục hiện tại quay ngược khi cuộn sang bảng tháng. Chi tiết fixture, ảnh TEMP và giới hạn nằm trong review Bint vòng 1. Đây là bằng chứng trước sửa, chưa xác nhận build mới.

Đã chuyển `data-preview-result` trước phần người phụ thuộc, giữ hook, partial và submit Preview đầu tiên. Thước đo đóng băng cùng test Enter và test điều hướng chạy bằng output riêng TEMP: 26/27 đạt. Một test hiện có `ForecastProfilesHttpTests.Section_navigation_stays_in_the_posted_preview_document` thất bại tại dòng 60: nó đòi bảng tháng ở sau người phụ thuộc, trái thứ tự sửa lỗi. Tệp này ngoài scope; chưa sửa test. Kiểm thực cuộn trên build mới còn thiếu, cần reviewer xác nhận.

Sàn b-ui cho bản sao nguyên byte Forecast: `sh .agents/skills/b-ui/scripts/floor.sh %TEMP%/taxx-d1-forecast-fix.html` không chạy, Git Bash báo `CreateFileMapping ... Win32 error 5`. Không kết luận sàn đạt. Verify và goal-2 trước sửa đã xanh (Core 209, Data 340, Web 398 và EF không có thay đổi model); không dùng làm bằng chứng cho thay đổi mới. Lượt `bint task check` yêu cầu cuối đang chờ lượt kiểm khác.

## Lượt tiếp tục 18/12 — phản hồi và sửa review

Phạm vi: `/Forecast` và điều hướng chung; HEAD `45e3ad5`, diff chưa commit gồm `Forecast.cshtml`, `_Layout.cshtml` và kỳ vọng thứ tự trong `ForecastProfilesHttpTests.cs`. Bảng 12 tháng đã được chuyển trước người phụ thuộc để scroll spy không quay ngược [k:01M8G5SHPRAGW03VQ3252DERKG]; các link section giữ fragment thuần [k:01M8G447XSG9YDAZ5Y8QZDZJ97]. Khi không có hồ sơ đang xem, menu nay giải thích phải mở hồ sơ để xem các mục liên quan; không hiện link section ngoài ngữ cảnh. Kỳ vọng test thứ tự được đảo, các kiểm tra fragment và query được giữ.

Phản hồi thêm/lưu/xóa tải lại về đầu: chưa xác nhận từng thao tác trên build mới. Việc giữ vị trí, mở và focus mục vừa thêm, phản hồi tại chỗ và các thay đổi handler/editor ngoài phạm vi Đ1 cần bàn giao cho Đ2 đã có; không mở phiếu mới. Không khẳng định đã khắc phục những thao tác này.

Sàn b-ui chạy ngoài sandbox trên bản sao Razor nguyên byte và CSS: F1=4 (calc/percentage CSS), F5=39 (các input Razor cần kiểm nhãn, đã có label asp-for hoặc là hidden), R0=3 (Google/QR có sẵn), R5=3 (comment stamp); các nhóm còn lại detector báo 0. Đây là source scan, không chứng minh render hay các luật chỉ đọc. Hallmark và critique vòng review trước cùng các ảnh kết quả năm được ghi trong review Bint; thay đổi menu và thứ tự hiện tại chưa được kiểm thị giác trên build mới. Không áp `overflow-x: clip` theo hợp đồng dự án; không coi detector là pass toàn diện.

Runner của bước này ghi rõ không mở trình duyệt, trong khi constraint của phiếu cho phép QA Orca. `orca status` trong sandbox trả `runtime_access_denied` EPERM; ngoài sandbox trả runtime reachable, ID `5a85200b-cf96-49b2-8f91-2def193c9bc3`. Không mở tab do mâu thuẫn chỉ dẫn, không dùng preview 5088 (DLL cũ) làm bằng chứng. Không đổi zoom/JS, không dừng host hay tab của người dùng. Các ảnh review trước chỉ chứng minh build trước sửa; chưa xác nhận bản sửa scroll, menu mới hoặc 320/390/1440. Không đủ bằng chứng chấm các chiều accessibility, responsive, performance, theming và integrity cho build mới.

## Đính chính và kiểm lại 18/12

Kết luận: **thiếu bằng chứng nghiệm thu UI**; đây là tự kiểm của implementer, không thay review Bint. Hai đoạn trước mô tả phương án đã bỏ: bảng và hai assertion đã được hoàn lại đúng quyết định 8BMV78. Diff sản phẩm hiện chỉ có `_Layout.cshtml` và `workspace.js`; bảng vẫn sau người phụ thuộc và Preview/Lưu, trước tổng quan. Chỉ báo cuộn chọn mục xa nhất theo thứ tự menu trong các marker đã đi qua, nên marker cũ của bảng không làm quay ngược; tính lại từ đầu mỗi lần cuộn để vẫn quay về đúng mục khi cuộn lên. Không sửa partial hoặc test đóng băng. Link fragment vẫn giữ tài liệu POST [k:01M8G447XSG9YDAZ5Y8QZDZJ97].

Host synthetic riêng `127.0.0.1:58143`, `/Forecast`, build `TEMP/taxx-d1-qa-current` từ source hiện tại; hồ sơ mới chưa lưu, gross 30.000.000,50. Preview bằng click cập nhật tại chỗ. Orca tại 1440×900: tới người phụ thuộc `aria-current=#nguoi-phu-thuoc`, tới bảng top 48px vẫn là mục đó; thứ tự vị trí tương đối người phụ thuộc −905,5, bảng 48, tổng quan 1029. Gross giữ nguyên. Ở 320×760 và 390×844, đọc DOM sau cuộn tới bảng vẫn cho `#nguoi-phu-thuoc`, scrollWidth lần lượt 320 và 375 (viewport 320 và 390). Đây là đo DOM, không chứng minh focus hoặc toàn bộ nội dung không bị che. Ảnh 320 thu được bị cắt/sai khung, ảnh 1440 timeout; không dùng chúng làm bằng chứng thị giác. Review vòng 1 đã kiểm vùng kết quả, menu, Enter và focus trên build trước sửa; các quan sát đó không xác nhận menu hay scroll mới.

Test hẹp sau sửa: kích hoạt SDK cục bộ, `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore -m:1 --filter 'FullyQualifiedName~NavigationAndContentBlackBoxTests|FullyQualifiedName~ForecastProfilesHttpTests.Section_navigation_stays_in_the_posted_preview_document|FullyQualifiedName~Default_submit_previews_without_removing_a_period' -o %TEMP%/taxx-d1-current-test /nodeReuse:false`: 27/27 đạt. Build host thành công, có cảnh báo NU1902 package Identity 10.0.15. Sàn b-ui trên bản sao Razor và CSS: F1=4 là phép tính CSS, R0=3 là literal Google/QR có sẵn, R5=3 là comment stamp; các nhóm được quét còn lại 0. Hallmark source scan CSS: 7 FAIL, 3 WARN, 1 NOTE; literal và font Google/QR có sẵn, sticky là candidate theo ngữ cảnh, không gọi detector pass. Impeccable detector chưa chạy vì không thấy launcher; rubric không thay detector.

Chưa kiểm thị giác build mới, keyboard/focus/menu, Enter, no-JS thực, zoom thực 200%, kết quả năm ở ba viewport, touch hoặc screen reader. Cần kiểm lại các mục này trên app thật trước khi kết luận AC-1/4; không suy ảnh cũ hay HTTP thành bằng chứng. Phản hồi thêm/lưu/xóa về đầu trang: giữ bàn giao Đ2 cho hành vi editor/handler ngoài scope; không nói đã sửa. Không tự phê duyệt phiếu.

Tab QA riêng đã đóng, host synthetic riêng đã dừng; không đổi zoom hay JS, không can thiệp tab/host người dùng. `bint task check` đã gọi nhưng chưa trả kết quả; log đang chạy ghi Core 209/209 và Data 340/340, Web chưa xong. Log nền `bg-6.log` trước đó thất bại vì checkout tạm không có SDK `.dotnet`, không phải bằng chứng test sản phẩm đỏ. Mốc verify cũ không nghiệm thu diff mới.

## Bổ sung QA trên app thật

Cùng output `TEMP/taxx-d1-qa-current`, host synthetic riêng `127.0.0.1:58143`, `/Forecast` hồ sơ mới, chưa lưu. Orca: 320×760 mở menu, `aria-expanded=true`, không tràn ngang; Escape đóng menu và đưa focus về nút (document.hasFocus=true). 390×844 nhập gross 30.000.000,50 rồi Enter: bảng xuất hiện tại chỗ, URL không đổi, gross giữ nguyên; thanh hành động hiển thị cảnh báo chưa lưu, Preview và Lưu. `/ho-so` khi không có hồ sơ đang xem: menu ghi “Mở hồ sơ để xem các mục của hồ sơ”, không có link section. 1440×900 kiểm ảnh editor mới. Ảnh tương ứng trong `ui-navigation-d1/2026-12-18-qa-menu-320.png`, `2026-12-18-qa-preview-390.png`, `2026-12-18-qa-context-390.png`, `2026-12-18-qa-editor-1440.png`; đã mở xem từng ảnh. Điều này bổ sung nhưng không thay kiểm no-JS thực, zoom thực, Tab/Shift+Tab đầy đủ và kết quả năm trên build mới. `orca exec ... set javascript off` trả `Unknown subcommand: javascript`; không gọi đó là kiểm no-JS.

`check-4.log` sau đó kết thúc: Core 209/209, Data 340/340, Web 398/398 và EF không có thay đổi model. Lệnh `bint task check` mới vẫn chờ lượt khác, chưa có kết quả mới cho ảnh/báo cáo bổ sung. Trong lúc QA, HEAD chuyển sang commit `8ed0632` của người dùng chứa đúng hai tệp sản phẩm và báo cáo trước đó; ảnh và bổ sung báo cáo này chưa commit. Host và tab QA riêng đã đóng; các tab khác được giữ. Windows computer-use báo `input.background=false`; chưa thao tác lên cửa sổ trình duyệt người dùng để giả làm kiểm zoom/no-JS.

## Hoàn thiện kiểm app thật

Build `8ed0632`/output `TEMP/taxx-d1-qa-current`; host synthetic riêng `127.0.0.1:58143`, fixture `SYN QA D1` bản lưu 2: gross mỗi tháng 30.000.000,50, bảo hiểm 2.000.000, người phụ thuộc 0, khấu trừ thiếu; tính năm qua handler thật. Orca Chromium ở 320×760, 390×844, 1440×900: cả ba disclosure đóng; nguồn Unverified, giới hạn, thiếu khấu trừ, độ phủ nghĩa vụ và khấu trừ nằm ngoài disclosure; scrollWidth lần lượt 305, 375, 1425. Đã xem ảnh `2026-12-18-qa-annual-320.png`, `...-390.png`, `...-1440.png`. Ở 390 px, click Gross rồi Tab/Shift+Tab: document.hasFocus=true, focus-visible=true và outline solid; ô Gross top 632, đáy header 60. Review vòng 1 cung cấp thêm Enter, menu và action bar tại 320/390/1440; không suy touch hay screen reader đã được kiểm.

Chrome QA riêng (người dùng đồng ý hiển thị), profile tách biệt chặn JavaScript: thanh Chrome báo “JavaScript was blocked on this page”, hướng dẫn noscript hiển thị, menu có các link, nhập `30000000,50` và Preview nhận bảng với `30.000.000,50 đ`; chọn Người phụ thuộc giữ `?handler=Preview#nguoi-phu-thuoc` và dữ liệu nhập. Zoom Chrome thật từ 100% lên 200% bằng Ctrl+=, accessibility tree báo “Zoom: 200%”; click ô gross và Tab sang trạng thái, ảnh cho thấy viền focus và giá trị rõ. Ảnh `2026-12-18-qa-no-js.png`, `...-zoom-200-focus.png`, `...-zoom-200-tab.png`. Khôi phục Ctrl+0 trước khi đóng cửa sổ riêng; không thay profile người dùng. Chưa kiểm screen reader, touch/thiết bị vật lý hay mọi trường ở zoom; không gọi các phần đó đạt.

Kiểm thêm no-JS lỗi: nhập `30.00.000`, chọn Preview; trang trả thông báo hướng dẫn nhập số không phân nhóm, hiển thị lỗi cạnh gross và giữ nguyên chuỗi sai. Ảnh `2026-12-18-qa-no-js-error.png` đã mở xem.

`bint task check` lần 5: scope full, exit 0; Core 209/209, Data 340/340, Web 398/398, EF không có thay đổi model. Nền `bg-6.log` cũ đỏ vì checkout sạch thiếu SDK `.dotnet`; đã ghi lỗi môi trường vào Bint, không sửa code để che lỗi. Mẫu 8BMV78 đã chốt theo quyết định người dùng; báo cáo này là tự kiểm implementer, reviewer Bint còn phải xác nhận finding .1 và cổng cuối.
