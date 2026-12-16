# Bổ sung QA trình duyệt — 8BMV78

Kết luận: cần sửa. Đây là bằng chứng bổ sung của phiên điều phối, không thay review Bint độc lập. Phạm vi: Forecast, form Preview/Lưu, bàn phím và zoom. Giữ mã sản phẩm; cập nhật dựa trên cùng worktree và host của qa-final-20261216.md.

## Build và dữ liệu

- Worktree bint/01M9JV7VR5ZN28YX8T9E8BMV78, HEAD db84439c8f7f0356341b3ebd770ca58fae9e5fc8. Mã UI giữ nguyên trong lượt QA này; đối chiếu manifest trước khi sửa tiếp.
- Host http://127.0.0.1:58143; hồ sơ synthetic ea05b789-859f-4da8-a076-8eac6b601611, giữ kho/khóa cũ. QA no-JS Save tạo revision 3, gross 31000000.50. Không so số revision 3 với ảnh revision 1/2 như cùng đầu vào.
- Chrome 159.0.0.0 do người dùng tự mở sau khi lệnh Start-Process bị automatic approval review từ chối: blocked by policy. Không thử cách khởi chạy khác. Thao tác cửa sổ hiện có qua Orca computer-use; không dùng tab khác.
- Windows nhiều lần trả window_not_focused dù restore-window; người dùng đưa Chrome lên trước. Chỉ ghi thành công sau khi có nội dung đọc lại/ảnh. Một số ảnh được chụp khi cửa sổ thấp; phân biệt với cửa sổ phóng to.

## Critique trước detector

Người dùng nhập số và đọc kết quả, cần focus dễ nhận ra mà không che nhận diện hoặc nội dung. Bảng trắng, số căn phải và hành động đã gọn vẫn được giữ. QA phát hiện liên kết Đến nội dung khi focus nằm cố định trên logo; người dùng xác nhận đây là phần bị chèn, không chỉ phàn nàn cỡ chữ do zoom. Cần giữ lối tắt bàn phím nhưng cho nó vùng bố cục riêng khi hiện, gọn và có focus rõ. Không xóa skip link hoặc chỉ giấu nó ở zoom cao.

## Audit và bằng chứng

- Không JS thật: dùng DevTools command Disable JavaScript, reload. Chrome báo JavaScript đã bị chặn trên trang này; noscript hiện hướng dẫn nhập số không phân nhóm. qa-nojs-enabled-20261216.png.
- Nhập gross -1, nhấp Preview: native POST tới /Forecast?handler=Preview, giữ -1, có lỗi tại ô và liên kết lỗi #Gross. qa-nojs-error-20261216.png. Lỗi console chrome-extension không phải lỗi app; không dùng nó làm finding.
- Sửa gross thành 31000000,50, Preview: bảng hiện 31.000.000,50 đ và bảo hiểm 2.000.000 đ. qa-nojs-preview-20261216.png. Save bằng nút thực, browser quay về GET và gross đọc lại 31000000.50. Fresh GET độc lập xác nhận revision 3; nojs-reopened-values-20261216.json ghi toàn bộ Exceptions tiền/tháng: bảo hiểm 2 triệu, một người phụ thuộc, khấu trừ tháng 1 bằng 0, tháng 12 vẫn thiếu. Không tạo lại fixture.
- JavaScript đã bật lại bằng Enable JavaScript, reload; Preview lại hiện thông báo Đã cập nhật xem trước tại chỗ. Không để JS tắt sau QA.
- Bàn phím Orca: click thật Gross, document.hasFocus=true, 75 lần Tab từ phần lương qua Preview/Lưu, region bảng và các hành động từng tháng tới lịch sử; 7 lần Shift+Tab ngược lại trước khi Chrome lấy focus và Orca dừng bằng browser_focus_guard_unavailable. keyboard-partial-20261216.json có 82 focus records, tất cả focused=true/focusVisible=true, hộp nằm trong viewport, viền 2px. Chưa gọi là toàn bộ luồng ngược đã hoàn tất.
- Zoom Chrome thực: Ctrl+0 rồi Ctrl+= theo nấc, UIA báo Thu phóng: 200%; zoom-native-200-state.json. Không dùng CSS zoom/resize thay thế. Chưa thu được số đo innerWidth/innerHeight khép kín, không suy screenshot thành số CSS px chính xác.
- 200%: Preview tiếp tục cập nhật tại chỗ, Tab tới Lưu, Shift+Tab về Preview, Tab tới region/nút bảng; ảnh qa-zoom-200-table-focus.png thể hiện nút Xem bản nháp có focus rõ và số thập phân đọc được ở cửa sổ phóng to. qa-zoom-200-save-focus-short-window.png cho thấy cửa sổ thấp khiến phần trên focus bị header che; cần tái kiểm khi sửa skip link/scroll.
- Đã trả zoom về 100%, UIA xác nhận Thu phóng: 100%. DevTools đã đóng; cấu hình mô phỏng thiết bị trong DevTools từng được tạm tắt, chưa xác nhận khôi phục toggle về trạng thái ban đầu. Không đóng tab người dùng.
- Responsive 320/390/1440 và scanner dùng bằng chứng qa-final vì mã chưa đổi. Không chạy lại full suite chỉ do thêm ảnh/báo cáo. Mốc verify Bint 16/12 02:51:05Z xanh và mã không đổi ở đầu lượt QA; chưa nghiệm thu mã sửa kế tiếp.

| Chiều audit | Kết luận trong lượt bổ sung |
|---|---|
| Accessibility | Cần sửa skip link che logo; no-JS đã có bằng chứng, chiều Tab ngược và số đo zoom còn thiếu |
| Performance | Không thay mã, không thêm benchmark |
| Theming | Giữ kết luận trước; không redesign thêm trong QA |
| Responsive | Giữ ảnh trước; zoom thực đã thao tác nhưng còn thiếu số đo và tái kiểm sau sửa |
| Implementation integrity | Native Preview/lỗi/Save giữ tiền thập phân, thiếu khác 0 và tháng ẩn |

## Công cụ và phát hiện

| ID | Mức | Vấn đề, bằng chứng | Vị trí và tái kiểm |
|---|---|---|---|
| QA-SKIP-OVERLAP | P2 / Spec | Skip link focus đè lên logo; qa-skip-link-overlap-user.png, người dùng xác nhận “ý là nó chèn cơ” | src/TaxManager.Web/wwwroot/site.css:46–47 đặt position:fixed và z-index dialog. Sửa recipe để có chỗ riêng khi focus; kiểm 100%/200%, Enter tới main, Tab/Shift+Tab, không che logo/nội dung |
| QA-SHORT-FOCUS | Cần tái kiểm | Ở cửa sổ thấp, header che phần trên focus Lưu; chưa kết luận mất hoàn toàn control | qa-zoom-200-save-focus-short-window.png; kiểm lại cuộn/focus ở zoom 200% sau sửa |

## Bàn giao

AC-4 vẫn chưa đạt: có lỗi bố cục đã xác nhận và phép kiểm còn thiếu; không đổi thành pass vì no-JS đã qua. Người dùng yêu cầu sửa phần chèn khi bổ sung QA. Bint đang review_rounds_exhausted; cần mở một vòng sửa bằng cơ chế người dùng của Bint, giữ test frozen và verify command. Không force/accept hoặc tự land khi chưa qua gate. Sau sửa: tái kiểm skip link, số đo zoom thực và chiều Shift+Tab, cập nhật báo cáo rồi review độc lập.
