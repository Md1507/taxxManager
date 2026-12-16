# QA sau sửa skip link

Kết luận: lỗi đè logo đã được sửa và tái kiểm trên Chrome thực ở zoom 200%; bằng chứng cuối được bổ sung sau khi review vòng 3 kết thúc. Review còn finding .3: nhãn Thực tế bị ẩn trong bảng 12 tháng, cần implementer sửa. Đây là QA bổ sung của điều phối, không thay review Bint.

## Build và dữ liệu

Giữ worktree/host/kho synthetic trong qa-followup-20261216.md. Sau QA no-JS, revision 3/gross 31000000.50; không so số này với ảnh revision 1/2 như cùng dữ liệu. Sửa mới chỉ hai recipe skip-link của site.css, không đổi handler/JS/tiền. Verify-3 và goal-4 của Bint đã qua Core 209 + Data 340 + Web 373, EF không pending model changes. Mốc xanh 16/12/2026 03:51:13Z. Review tiếp theo bị usage limit của harness, không phải test đỏ.

## Critique và tái kiểm

Liên kết Đến nội dung vẫn cần cho người dùng bàn phím, nhưng trước đây fixed + z-index dialog khiến nó đè logo. Khi focus, bản sửa dùng position:relative/display:table và có hàng riêng trước app-shell. Khi blur, link ra ngoài khung nhìn; giữ href=#main, focus-visible và Enter. Không dùng ẩn accessibility để làm đẹp.

Đã reload host đúng CSS mới, click/Tab thật qua Orca và đo hộp layout. skip-final-layouts.json: viewport 320/390/1440, link bottom=56px; logo top=87/87/96px; focusVisible=true; không tràn ngang. Ảnh skip-fixed-320.png, skip-fixed-390.png, skip-fixed-1440.png. Enter thật đưa activeElement.id=main, hash=#main; link chuyển về absolute, top=-109px: skip-enter-final.json. Lỗi skip link che logo không tái hiện ở ba viewport đã kiểm.

keyboard-full-20261216.json: trước sửa skip CSS, 75 Tab từ gross qua các phần nhập, Preview/Lưu, region bảng, các hành động tháng tới lịch sử; 77 Shift+Tab trở về FromMonth. 152 focus records đều document.hasFocus=true và :focus-visible=true, rect nằm trong viewport 1440x960. Không có thay đổi form/JS giữa trace này và bản sửa skip link. Kiểm riêng skip link mới bằng Tab/Enter như trên; không gộp trace cũ thành thao tác zoom sau sửa.

No-JS đã kiểm thật trong qa-followup: noscript, lỗi -1, sửa 31000000,50, Preview, Save/native GET revision3, giữ Exceptions tháng ẩn/null khác 0. Bằng chứng này còn áp dụng vì sửa skip CSS không đổi form/JS.

Zoom Chrome 159 thực 200% sau sửa: qa-200-final-css-state.json ghi chỉ báo native “Thu phóng: 200%”; ảnh qa-200-skip-final-20261216.png cho thấy focus Đến nội dung ở hàng riêng phía trên logo, không che logo. qa200-final-metrics.json lưu output console QA200: innerWidth=359, innerHeight=153, devicePixelRatio=4, documentElement.scrollWidth=352, skip-link position=relative. Số đo được hẹn giờ 20 giây và thu khi DevTools đã đóng; không suy viewport CSS từ kích thước ảnh vật lý. Không tràn ngang trong cửa sổ hẹp/thấp đã đo. Bằng chứng này bổ sung phần còn thiếu mà review vòng 3 đã đọc ở phiên bản báo cáo trước.

Giới hạn còn giữ: ảnh qa-zoom-200-save-focus-short-window.png ở lượt trước cho thấy nút Lưu có phần focus nằm sau header khi cửa sổ thấp; nhãn/control vẫn đọc được, không bị che toàn bộ, ghi P2 cần theo dõi, không tuyên bố mọi chiều cao đều đạt. Ảnh qa-zoom-200-table-focus.png kiểm riêng hành động bảng ở cửa sổ lớn, focus thấy đầy đủ. Chưa kiểm screen reader hoặc thiết bị touch thật; không biến phép emulation thành bằng chứng thiết bị thật.

Đã đóng DevTools và Ctrl+0 sau lượt cuối, UIA xác nhận 100%; ảnh qa-100-restored-20261216.png. JavaScript đã bật lại và chạy được console ở lượt cuối. Giữ tab Chrome và host synthetic; DevTools device toolbar từng tạm tắt, chưa xác nhận đã khôi phục cấu hình đó.

## Phát hiện review vòng 3 và sửa cần giao

Finding 01M9JV7VR5ZN28YX8T9E8BMV78.3, bug/high, AC-2: _ForecastMonths.cshtml:14 có bốn nhánh Actual đưa chữ Thực tế vào span.visually-hidden. Reviewer chọn Actual bằng control thật rồi Preview, không Save: 12 hàng có 12 nhãn Actual bị clip còn 35 nhãn nhìn thấy trên tổng 47 trạng thái của fixture (một khấu trừ thiếu). Ảnh qa-actual-hidden-20261216.png đã được điều phối xem, xác nhận cột gross thiếu nhãn trong khi cột Planned hiện Dự kiến. Dữ liệu/revision không mất; đây là thiếu sót hiển thị có sẵn chưa đáp ứng yêu cầu giữ đầy đủ trạng thái, không kết luận là hồi quy mới.

Sửa nhỏ cần giao implementer: render Actual qua partial _ForecastStatus giống các trạng thái khác cho gross, bảo hiểm, người phụ thuộc và khấu trừ, giữ recipe nhẹ hiện có. Tái kiểm một fixture trộn Actual/Planned/Assumed: nhãn có hộp layout nhìn thấy, không clip, không lấn cột; đủ 48 nhãn khi dữ liệu đầy đủ, 47 ở fixture thiếu một trường hiện tại. Giữ thiếu khác 0, không Save fixture chỉ để làm ảnh, không sửa handler/service/logic tiền, test frozen hoặc verify command.

## Sàn b-ui sau sửa

Điều phối đã chạy thành công script nguyên bản từ cây chính qua Git Bash trên hai CSS worktree bằng đường dẫn tuyệt đối; output floor-skip-final.txt. Lỗi CreateFileMapping của implementer là giới hạn lượt đó, không còn là lý do thiếu scan cuối.

| Rule | Candidate | Verdict |
|---|---:|---|
| F1 | 4 | repeat(3) và 3 calc phần trăm độ rộng cột là CSS layout, không phải số liệu/lời chứng |
| R0 | 20 | 17 dòng định nghĩa palette token hợp lệ; 3 dòng Google/QR có sẵn ngoài scope, không thuộc hai dòng skip sửa |
| R5 | 3 | Comment Hallmark không render |
| Các rule script còn lại | 0 | Không có candidate mới |

Script chỉ quét CSS, không quét JS/Razor. Hai dòng CSS mới không thêm màu/font/animation, bỏ z-index dialog; giữ global focus-visible. Đọc thủ công phần đổi, label/route giữ nguyên; không gọi scanner là chứng minh zoom/focus toàn app. Hallmark source output sloplint-skip-20261216.txt giữ findings cũ ngoài skip; Impeccable detector chưa cài, không chạy/cài mới. Không chạy lại full suite vì chỉ thêm báo cáo/ảnh; mốc Bint xanh nêu ở trên.

## Bàn giao

AC-1 có bằng chứng sàn mới; AC-4 đã bổ sung no-JS thật, bàn phím, zoom thực sau sửa và viewport hiệu dụng, với giới hạn P2 cửa sổ thấp nêu rõ ở trên. AC-2 chưa đạt do finding .3; các bằng chứng QA không đóng finding này. Lượt review 3 dừng ở review_not_converging; chưa land vào cây chính. Chỉ bổ sung báo cáo/ảnh, không sửa sản phẩm hay chạy lại full suite. Không tự accept/force/land. Không rollout theme toàn app khi người dùng chưa duyệt mẫu. Reviewer đọc báo cáo này cùng qa-followup, không lấy các đoạn “chưa scan/chưa zoom” cũ làm trạng thái QA cuối.
