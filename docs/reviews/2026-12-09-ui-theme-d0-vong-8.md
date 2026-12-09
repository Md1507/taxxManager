# Mẫu Đ0 — bổ sung sau review vòng 8

**Kết luận: vẫn thiếu bằng chứng để chốt mẫu.** Đây là tự kiểm của implementer theo Hallmark phạm vi app và rubric Impeccable Operate của TaxManager; không thay review độc lập. Mục tiêu là nhập và đối chiếu số, nhận ra dữ liệu thiếu và chọn lần tính. Giữ Inter, palette, thông tin thuế và luồng hiện có; không mở rộng đợt 1–4.

## Build và fixture

HEAD `50f1bd363099c2b5313220230eb3f0fb7a9f55ee`; không có diff tracked trước lượt. Có các tệp untracked của phiên khác, giữ nguyên. Dùng lại host và kho trong `2026-12-09-ui-theme-d0-tiep.md`: DLL Web SHA-256 `125C84E08393F9410B81B8515D3BB18011B048DE6F50E6FECA2321F0D8BF3A7A`, `site.css` `40E6D602D0F977F47EEFD4B3B180E6E5C15D429B14C562F0ABDF6033B0872CC8`, `tokens.css` `00765CC8D9239D3066C8A9C5447622FE9C80E2C7749D984671FB69FFB111AF7B`. Đã đối chiếu lại hash trước và sau; asset đọc từ cây hiện tại. HTTP `/ho-so` trả 200. Fixture `taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c`, hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, revision 1, lần tính `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`. Không đổi khóa hoặc lưu bản nháp.

## Ảnh sau và nhận xét

Ảnh là đầu trang ở zoom mặc định, cao 900 CSS px, không chứng minh phần ngoài khung nhìn và không phải cặp trước/sau. Ảnh 390 của cùng build và fixture ở báo cáo trước.

| Màn | 320 px | 1440 px |
|---|---|---|
| Hồ sơ | [320](ui-theme-d0/2026-12-09-v8-profiles-320.png) | [1440](ui-theme-d0/2026-12-09-v8-profiles-1440.png) |
| Editor | [320](ui-theme-d0/2026-12-09-v8-editor-320.png) | [1440](ui-theme-d0/2026-12-09-v8-editor-1440-on-dinh.png) |
| Tháng 1 | [320](ui-theme-d0/2026-12-09-v8-month-320.png) | [1440](ui-theme-d0/2026-12-09-v8-month-1440-on-dinh.png) |
| Lịch sử/năm | [320](ui-theme-d0/2026-12-09-v8-annual-320.png) | [1440](ui-theme-d0/2026-12-09-v8-annual-1440-on-dinh.png) |

Ở 320, các ô giai đoạn xếp dọc và tiền vẫn đọc được; lịch sử cho thấy kỳ, thời điểm, nghĩa vụ và hai độ phủ trước chi tiết. Ở 1440, kết quả năm và cảnh báo nguồn/giới hạn cùng xuất hiện trong ảnh. Phần giải thích gross/net và đoạn lịch sử vẫn chiếm nhiều không gian ở điện thoại; đây là nhận xét để người dùng cân nhắc, không tự coi là lỗi hoặc yêu cầu thay đoạn đã duyệt. Chưa đánh giá được trước/sau cùng fixture.

Ba ảnh `2026-12-09-v8-{editor,month,annual}-1440.png` chụp ngay sau đổi viewport có vùng phải chưa render, **không dùng nghiệm thu**. DOM lúc kiểm `innerWidth=1440`, main rộng 1100 và `elementFromPoint(1200,500)` trả nội dung; ảnh chụp lại sau khi render ổn định như bảng trên hiển thị đủ. Điều này cho thấy ảnh đầu không đủ chứng cứ xác nhận lỗi bố cục; không dùng ảnh cắt để suy lỗi CSS.

## Trạng thái lỗi và đếm

Trên editor, nhập `abc` vào gross rồi nhấn Xem trước: điều hướng tới `Forecast?handler=Preview`, giữ `abc`, hiện lỗi định dạng và ví dụ `30.000.000,50`. [Thông báo 390](ui-theme-d0/2026-12-09-v8-editor-error-390.png), [ô sai sau cuộn](ui-theme-d0/2026-12-09-v8-editor-error-field-390.png). Tại vị trí cuộn đó, hộp input x=32–343, y=201,5–245,5; `elementFromPoint` tại tâm trả chính input. Đây chỉ kiểm một vị trí và một lỗi, không chứng minh mọi input/focus đều không bị che.

Đếm tại đầu trang 390×900: lọc `body *` bằng `checkVisibility()`, `visibility=visible`, hộp có diện tích và giao viewport; lấy các giá trị computed `color`, `backgroundColor`, `borderTopColor`, bỏ nền trong suốt. Đây là tập màu của ba thuộc tính, không phải số token hay toàn bộ màu trên trang. Primary đếm `button.primary,a.primary`, trạng thái đếm `.badge,[role=status]` theo cùng lọc; phần tử chỉ giao một phần viewport vẫn được tính, chưa thử che khuất.

| Màn | Màu | Chuỗi font | Primary trong viewport | Status trong viewport |
|---|---:|---|---|---|
| Hồ sơ | 6 | Inter, system-ui, sans-serif | 1: Tạo hồ sơ | 0 |
| Editor | 7 | Inter, system-ui, sans-serif | 0 | 1: Bản lưu 1 |
| Tháng | 7 | Inter, system-ui, sans-serif | 1: Sửa tháng 1 | 1: Thực tế |
| Năm | 6 | Inter, system-ui, sans-serif | 1: Tính lại từ hồ sơ đã lưu | 0 |

Không suy các nút ngoài viewport không tồn tại. Số đếm này chưa bao gồm mọi trạng thái hover/pressed/error và không thay số đếm 48 trạng thái preview trong báo cáo `qa-5199`.

## Browser và giới hạn còn lại

Chrome profile QA riêng PID 29068 đã mở đúng route tháng. Cây accessibility sau `Ctrl+=` lần lượt ghi 110%, 125%, 150%, 175%, 200%; document khớp URL tháng. Ảnh cửa sổ bị cửa sổ khác che nên không lưu hoặc dùng làm bằng chứng thị giác ở 200%. `Ctrl+0` sau đó được cây Chrome xác nhận 100%; cửa sổ QA không còn trong danh sách. Không đổi JavaScript. Tab Orca và host riêng đã đóng; tab và app khác được giữ.

Trước đó `Ctrl+Plus` bị Orca trả `Unsupported key: Plus`; `Ctrl+=` là phím được chấp nhận. Trên tab lỗi, hai lần Orca báo click menu thành công nhưng `aria-expanded` vẫn false và trang không đổi; chưa xác định nguyên nhân nên chưa kết luận lỗi sản phẩm hoặc menu đạt. Không dùng thao tác đó làm bằng chứng bàn phím [k:01M98MC8HDMHYC9MC3QNJE7QPG].

Còn thiếu ảnh trước/sau đồng bộ, ảnh zoom thực có thể nhìn, focus bàn phím, Enter nhiều giai đoạn, no-JS thật, menu, các trạng thái và số đếm/contrast đầy đủ. `goal-10.log` của Bint sau lượt trước đã qua Core 209, Data 340, Web 354 và EF không có thay đổi model; thay thế kết quả crash cũ của `goal-9`. Test đóng băng riêng 13/13 và benchmark giữ theo báo cáo trước; lượt tài liệu/ảnh này không tự chạy lại toàn bộ. `check-16.log` cũng ghi 903 test và EF qua; `bg-20.log` chạy ở checkout tạm thiếu SDK `.dotnet` nên không qua bước chuẩn bị, không phải bằng chứng test sản phẩm đỏ. Sàn b-ui, Hallmark scanner và detector không chạy lại vì không đổi mã UI. Finding attribution ba tài liệu ngoài scope vẫn mở theo provenance review vòng 8; không sửa state, tài liệu đầu vào hoặc scope. AC 1–4 chưa đủ bằng chứng; AC 5 giữ kết quả benchmark trước. Người dùng chưa chốt theme.
