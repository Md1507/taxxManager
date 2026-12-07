# Mẫu theme đợt 0 — vòng sửa 08/12

**Chưa đủ để chốt.** Tự kiểm implementer; chờ review độc lập và người dùng xem mẫu. Tiếp dụng các báo cáo trước, không nhân rộng đợt 1–4. Finding attribution .7 vẫn mở: ba tài liệu ngoài scope thuộc commit 518fc126cce17402186bb39925c14a266ce827d4 là tổ tiên HEAD; chưa có cơ chế CLI hợp lệ để loại attribution, không sửa tài liệu hoặc state.

## Hợp đồng thiết kế

Việc cần làm: chọn và so sánh lần tính, đọc nghĩa vụ và mức đầy đủ của dữ liệu. Hành động chính là tính lại; mở lần tính và hồ sơ là điều hướng phụ. Trạng thái thiếu và Unverified vẫn hiển thị gần kết quả; metadata truy vết chỉ mở khi cần. Mobile xếp thông tin theo bản ghi, không giấu mã; desktop dùng cùng disclosure ngay dưới bản ghi. Tránh căn đều, nhãn trạng thái trông như nút và các panel trang trí lồng nhau.

Giữ Inter, 12 màu gốc, số và format tiền, nguồn/giới hạn, native details và các liên kết. Đổi: metadata khỏi cột thao tác sang hàng riêng; kết quả năm căn trái, bối cảnh và giải thích có cấp chữ phụ; status không viền. Lựa chọn thẩm mỹ còn chờ người dùng xem, không suy lời duyệt tiếp tục là duyệt mẫu. Alias tháng dùng các màu sẵn có, cần kiểm hover/pressed và contrast trên cả ba màn trước khi chốt.

## Build, fixture và critique

Baseline review: HEAD fbbb46e19d7d8774b9d366c0d903c047036e2d10, DLL SHA-256 33B250DE36F683C4538DD477471FE0ADDAE5FB7FC0903626FB7A30C0745079CA, dữ liệu synthetic 03a97206c1704c39a6af6cc31a8ee52c; ảnh [lịch sử mở 800 trước](ui-theme-d0/2026-12-07-history-before-open-800.png) và [năm 390 trước](ui-theme-d0/2026-12-07-annual-before-390.png) từ review vòng 3. Sau: build từ source hiện tại bằng `dotnet test ... -o TEMP/taxx-d0-tests-1208b`, DLL B0F2518F46F1FCB0FD096DC0114C09098F43173D086DEA47E1F5D18A3DB1CB8A; CSS phục vụ trực tiếp từ cây. Cùng kho synthetic, hồ sơ 2bea6b3b-aafb-4a9f-b246-8faf3d0434a7, record 0d1f2160-ecb7-42d9-aed4-51fad8a5b827, route `/ForecastAnnualHistory?id=...&record=...`. Có kết quả 11.400.000 đ, khấu trừ tháng 12 thiếu. Ảnh mở history được chụp build trước thay class bối cảnh annual và chỉnh căn trái đoạn mở đầu history; khác biệt đó không tác động cấu trúc metadata, nhưng không coi là ảnh build cuối bất biến.

Ảnh sau: [800 mở](ui-theme-d0/2026-12-08-history-after-open-800.png), [320 mở](ui-theme-d0/2026-12-08-history-after-open-320.png), [390 mở](ui-theme-d0/2026-12-08-history-after-open-390.png), [960 mở](ui-theme-d0/2026-12-08-history-after-open-960.png), [1440 mở](ui-theme-d0/2026-12-08-history-after-open-1440.png), [annual 390](ui-theme-d0/2026-12-08-annual-after-390.png). Mở details bằng DOM để đo, không coi là kiểm bàn phím. Tại 800 GUID rộng 601 px cao 21 px, trước 8,4 px cao 756 px; 320/390 lần lượt 161/231 px, 63/42 px cao; 960/1440 rộng 612,5 px cao 21 px. `max-height` vùng bảng là none; không có tràn ngang tài liệu tại các viewport đã đo. Chưa kiểm bằng chứng zoom200 thực, đóng/mở bằng bàn phím, no-JS, focus khi cuộn; chưa kết luận accessibility.

## Audit và ma trận

| Màn/trạng thái | 320 | 390 | 1440 | Zoom thực 200% | Giới hạn |
|---|---|---|---|---|---|
| History metadata mở | ảnh/đo | ảnh/đo | ảnh/đo | chưa kiểm | thêm 800/960; DOM mở, không phải bàn phím |
| Annual thiếu | chưa kiểm sau | ảnh sau | chưa kiểm sau | chưa kiểm | Unverified, giới hạn, thiếu tháng 12 có trong DOM/ảnh 390 |
| Hồ sơ, editor, tháng; focus/error | chưa kiểm | chưa kiểm | chưa kiểm | chưa kiểm | chưa có cặp cùng fixture mới |

Chưa đo contrast và số đếm computed primary/status/font đủ trạng thái, chưa kiểm 48 trạng thái với fixture đủ. Regex token: 12 mã hex duy nhất; annual computed Inter và text-align left ở 390. Không suy kiểm tĩnh thành nghiệm thu render. Chưa kiểm touch/screen reader. Điểm accessibility/responsive/theming/integrity chưa chấm do ma trận chưa đầy đủ; performance chỉ có mốc cũ.

## Công cụ và phát hiện

Sàn b-ui `sh .agents/skills/b-ui/scripts/floor.sh ...site.css ...tokens.css`: F1=1 là `repeat(3,...)`, R0=3 là literal Google/QR ngoài mẫu, R5=3 là comment stamp; các luật quét khác 0. Không quét Razor và các luật chỉ đọc; không kết luận toàn sàn đạt. Hallmark sloplint scope app: 7 FAIL (6 literal Google/QR ngoài mẫu, 1 sticky sidebar/thead cần kiểm ngữ cảnh), 1 WARN justify chung, 1 NOTE Google; annual đã có override căn trái nhưng phần khác còn justify. Impeccable detector chưa chạy. Không dùng scanner thay review thị giác.

Test đóng băng ThemeSampleBlackBoxTests 13/13 sau sửa; lần đầu output chung lỗi MSB3027/MSB3021 vì DLL đang bị tiến trình khác giữ, dùng output TEMP riêng. Build song song đầu tiên lỗi CS2012 do tranh chấp obj; không dừng tiến trình khác. Bint chạy verify cuối. Benchmark cũ 30 GET mỗi phía 200 đủ 1000 dòng, 0 lỗi, 444,47 → 458,60 ms (1,032); không chạy lại và không chứng nhận thay đổi khác.

Finding .8 đã đổi cấu trúc và đo responsive, còn thiếu bàn phím/zoom và review; .9 đã sửa căn trái/status và phân cấp một phần, còn cần chốt bố cục theo mẫu; .10 token hiện 12 màu, còn kiểm tương phản/tương tác. .6 thiếu ma trận và số đếm; .7 còn attribution. AC-1/3 chưa đạt; AC-2 chưa đủ kiểm trên ba màn; AC-4 chờ test hồi quy/kiểm thao tác; AC-5 giữ bằng chứng cũ. Orca runtime reachable khi ra ngoài sandbox [k:01M8P13MR9MPRNXSRWGVYMH4Z7]. Không thay zoom hoặc JS Chrome. Không đóng app/tab người dùng.

Bổ sung vòng này: `dotnet test TEMP/taxx-d0-tests-1208b/TaxManager.Web.Tests.dll --filter FullyQualifiedName~AnnualHistoryPresentationBlackBoxTests|FullyQualifiedName~AnnualSavedProfileBlackBoxTests|FullyQualifiedName~Default_submit_previews_without_removing_a_period` qua 40/40; test goal sau sửa CSS qua 13/13. Chrome tab synthetic riêng mở đúng route qua UIA; menu zoom không cung cấp giá trị trong cây và mức gốc chưa xác định, nên không đổi zoom hoặc xem ảnh resize là zoom thật; tab QA đã đóng. Host riêng do lượt này tạo đã dừng khi kết thúc. Không thay JS.
