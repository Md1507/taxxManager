# Bằng chứng bổ sung Đ0 sau review vòng 9

**Kết luận: chưa đủ bằng chứng để chốt mẫu.** Đây là tự kiểm implementer theo quy trình TaxManager, Hallmark app và Impeccable Operate; không thay review độc lập. Mục đích là kiểm nhập và đối chiếu số, điều hướng, và mức chắc chắn của dữ liệu.

## Build, fixture và phạm vi

Khi bắt đầu, HEAD `50f1bd363099c2b5313220230eb3f0fb7a9f55ee` có thay đổi đã stage của phiên sửa bảng tháng. Trong lượt, phiên đó commit thành `c36687911b566743ea71fca3443aa7fbe0711b88`; tiếp đó các tệp căn cứ tháng lại có thay đổi chưa commit của phiên khác. Không sửa hoặc hoàn tác các thay đổi đó. Kiểm bằng host `TEMP/taxx-month-sticky-20261210/build/host.dll`, Web DLL SHA-256 `A1D12D7934E4F4783EF0E2F924AE7C54905F7B1BBF136BF178A16B8421BF7184`, CSS `30D37BC4FC3BD150839EC1F8C2A4BDF0E7F2F0A8E85D522D357DD88A7D9B2024`; build và diff bảng tháng được mô tả trong `2026-12-10-month-tax-brackets-sticky.md`. Tại thời điểm kiểm, host 5199 mở kho `TEMP/taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c`, hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, revision 1; HTTP `/ho-so` 200. Sau đó CSS vẫn cùng hash, nhưng các thay đổi căn cứ tháng chưa được build/kiểm trong lượt này. Ảnh và số đo dưới đây không xác nhận cây đã thay đổi sau thời điểm kiểm.

## Thao tác đã kiểm

Tại editor 390×900, sửa bản nháp thành hai giai đoạn: tháng 1–6 gross 30.000.000, tháng 7–12 gross 32.000.000. Click vào gross giai đoạn hai, `document.hasFocus()=true`, rồi `orca keypress --key Enter`: điều hướng `Forecast?handler=Preview`, không có alert; cả hai giai đoạn và các giá trị còn nguyên, một nút bỏ giai đoạn vẫn còn, bảng có 12 hàng. Không nhấn Lưu. Đây là một trường hợp Enter thực, chưa phải mọi viewport hay mọi trường.

Sau Preview, click gross đầu rồi Tab và Shift+Tab. Hai sự kiện `keydown` có `isTrusted=true`, `document.hasFocus()=true`; Tab chuyển tới Status, Shift+Tab về Gross; cả hai có `:focus-visible` và outline xanh solid 2 px. [Ảnh Tab](ui-theme-d0/2026-12-10-v9-editor-tab-390.png), [ảnh Shift+Tab](ui-theme-d0/2026-12-10-v9-editor-shifttab-390.png). Phép kiểm này không chứng minh toàn bộ thứ tự focus hoặc mọi vị trí cuộn [k:01M98MC8HDMHYC9MC3QNJE7QPG].

Menu 390 mở bằng click: `aria-expanded=true`, vùng điều hướng hiện và tâm liên kết Hồ sơ thuế nhận đúng liên kết. [Ảnh menu](ui-theme-d0/2026-12-10-v9-editor-menu-390.png). Thử lại tại thanh hành động sau cuộn chưa chứng minh xếp lớp: thao tác click đưa trang về vị trí khác và `aria-expanded=false`; không gọi trường hợp chồng thanh hành động là đạt [k:01M8GXPW6H7X8PSSBGG03S0VAF].

Trong cùng bản nháp, mở tháng 12, nhập khấu trừ `0` rồi Preview, không Lưu. `#bang-thang tbody` có 12 hàng, 48 ô dữ liệu đầu mỗi hàng, 48 ô có `.badge` hoặc `.visually-hidden`, 0 ô “Chưa nhập”. Tháng 12: gross 32.000.000 Dự kiến, bảo hiểm 0 Giả định, người phụ thuộc 0 Thực tế, khấu trừ 0 Dự kiến. Phân loại nhãn: **12 Dự kiến và 4 Giả định hiện chữ, 32 Thực tế dùng `.visually-hidden`**. Đây là số đếm DOM/ngữ nghĩa, không phải bằng chứng 48 nhãn được nhìn thấy; reviewer cần đối chiếu tiêu chí và cách nhận biết trạng thái với ảnh trên giao diện.

## Giới hạn và công cụ

Chrome profile riêng `TEMP/taxx-d0-chrome-qa-v9-unique`, PID 24384, mở đúng route tháng. `Ctrl+0` rồi `Ctrl+=` cho chỉ báo 110%, 125%, 150%; sau đó `orca computer hotkey --key 'Ctrl+=' --restore-window` trả `window_not_focused: keyboard input requires the target window to be focused; restoreWindow was requested but the target window is still not focused; bring it forward manually or check desktop permissions`. Nút Reset cũng trả `window_not_focused: window activation did not focus the target window; no pointer input was sent`. Không có ảnh zoom 200% của lượt này và không xác nhận trả zoom 100%; PID riêng không còn khi kiểm lại, profile tạm có thể giữ mức 150%. Không đổi zoom hay JavaScript của profile người dùng.

`orca exec --command 'set javascript off'` trả `Unknown subcommand: javascript` và liệt kê `viewport, device, geo, geolocation, offline, headers, credentials, auth, media`; không kết luận đã tắt JavaScript. Lệnh Orca đọc tiếp trạng thái ban đầu bị auto-review lỗi 502 `Previous response owner account is unavailable`; không chạy. Lệnh đóng tab QA sau đó không trả nội dung; không xác nhận được tab đã đóng. Host riêng không còn lắng nghe 5199 khi kiểm lại. Không đụng các tab khác.

Thiếu cặp ảnh trước/sau đồng bộ, ảnh zoom 200% nhìn được, no-JS thật, focus/menu ở các viewport và vị trí còn lại, contrast/count đầy đủ và đánh giá 48 trạng thái hiển thị. `goal-11.log` ghi Core 209, Data 340, Web 354 đều qua và EF không có thay đổi model; đó là mốc trước các thay đổi chưa commit vừa xuất hiện. Không chạy lại benchmark; tiêu chí 5 giữ kết quả cũ. Finding attribution ba tài liệu ngoài scope vẫn mở theo review vòng 9; không sửa state, restore tài liệu hoặc nới scope. Theme chưa được người dùng chốt.
