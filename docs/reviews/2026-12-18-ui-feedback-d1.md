# Phản hồi khi xem preview Đ1 — 18/12/2026

Phiếu: `01M8KGKX1J18Z3BPZKAJDGYB95` (ZKAJDGYB9).
Nguồn: phản hồi trực tiếp của người dùng sau khi xem preview local.

## Nguyên văn

> note lại: sao tôi ấn vào phần hồ sơ thuế và công cụ là bị mất hết vậy(thì ra nó chỉ hiện hồ sơ đang xem), ngoài ra các nút thêm khoản,lưu, xoá hay gì toàn bị nhảy về đầu trang thôi, tại sao không tự mở thêm hay có hiệu ứng gì chứ cứ thêm hay gì là lại tự load lại về đầu trang
> xong chạy tiếp tục phiếu đi

Ảnh người dùng: [menu tại trang Hồ sơ thuế](ui-navigation-d1/2026-12-18-user-feedback-navigation.png).
Preview được dựng riêng từ mã đang sửa, dùng hồ sơ synthetic “SYN - Xem thử giao diện Đ1”; chưa phải bản nghiệm thu cuối.

## Các điểm cần giữ trong bàn giao

1. **Ngữ cảnh điều hướng chưa dễ hiểu.** Rời editor sang Hồ sơ thuế hoặc Công cụ làm nhóm “Hồ sơ đang xem” biến mất, khiến người dùng ban đầu tưởng nội dung bị mất. Người dùng sau đó nhận ra nhóm này chỉ thuộc hồ sơ đang xem. Cần làm rõ phạm vi điều hướng và đường trở lại hồ sơ; chưa có bằng chứng dữ liệu bị xóa. Không suy phản hồi này thành yêu cầu luôn hiện các liên kết section khi chưa mở hồ sơ, vì phiếu có thước đo độc lập cho trường hợp đó.
2. **Thao tác làm mất vị trí làm việc.** Theo người dùng, thêm khoản, lưu, xóa hoặc thao tác tương tự tải lại trang và đưa lên đầu. Cần kiểm riêng từng hành động: giữ vị trí phù hợp, đưa focus tới nội dung vừa thêm hoặc vùng kết quả/lỗi, tự mở vùng mới khi cần và có phản hồi hoàn tất tại chỗ. Hiệu ứng chỉ hỗ trợ nhận biết thay đổi; tôn trọng reduced-motion. Không thay phản hồi trạng thái bằng animation.

Đây là phản hồi người dùng, chưa phải kết luận đã tái hiện mọi nút hay xác định nguyên nhân. Agent cần ghi thao tác, URL trước/sau, build, trạng thái dữ liệu và vị trí/focus khi kiểm lại.

## Xử lý trong chuỗi phiếu hiện có

- Tiếp tục phiếu Đ1 theo yêu cầu người dùng; đối chiếu hai điểm trên với phần điều hướng và thanh hành động trong scope.
- Ghi rõ phần đã xử lý và phần còn lại trong báo cáo Đ1. Phần thuộc editor/tương tác của Đ2 hoặc cần sửa handler, PageModel hay service ngoài scope được bàn giao có dẫn chiếu, không âm thầm mở rộng sang thay đổi nghiệp vụ.
- Giữ draft, POST Preview, Enter=Preview, tiền vi-VN cả tháng ẩn, thiếu khác 0, dữ liệu đã lưu và nguồn/giới hạn. Không bỏ fallback khi JavaScript tắt.
- Giữ nguyên bộ kiểm mục tiêu đóng băng và các cổng Bint. Phản hồi này không tự duyệt mẫu, bỏ kiểm chứng hay nghiệm thu các mục chưa có bằng chứng.

## Đính chính sau khi người dùng nhắc lại vị trí xem trước

Người dùng hỏi: “tôi nhớ có phiếu nào là tôi đã yêu cầu chỉnh lại vị trí phần xem trước 12 tháng và đã xong rồi mà nhỉ”.

Đã tra đúng phiếu mẫu `01M9JV7VR5ZN28YX8T9E8BMV78`, trạng thái done. AC-5 tại `.bint/tasks/01M9JV7VR5ZN28YX8T9E8BMV78/requirement.md` quy định bảng sau toàn bộ phần nhập liệu, ngay dưới cụm Preview/Lưu và trước kết quả năm; Preview/Enter cập nhật tại chỗ, không tải lại/nhảy đầu. Báo cáo `docs/reviews/01M9JV7VR5ZN28YX8T9E8BMV78/qa-final-20261216.md` và `qa-merge-20261216.md` xác nhận triển khai, kiểm và gộp về cây chính.

Phương án Đ1 vừa chuyển bảng lên trước người phụ thuộc để sửa chỉ báo cuộn đã bỏ sót quyết định này. Orchestrator đã đính chính constraint và ngắt lượt đang chạy để giao lại: giữ bố cục đã chốt, sửa cách nhóm/mapping section hoặc chỉ báo cuộn. Không đổi test yêu cầu bảng sau người phụ thuộc chỉ để hợp thức hóa bố cục trái yêu cầu; nếu lượt dở đã sửa assertion đó thì chỉ hoàn lại phần chính nó vừa đổi. Giữ bộ test mục tiêu đóng băng.

## Bài học và cách ngăn tái diễn

Lỗi của orchestrator là chấp nhận phương án đổi vị trí và cho phép đổi assertion trước khi tra quyết định người dùng đã nghiệm thu. Bố cục đang có và test thất bại là tín hiệu phải đối chiếu hợp đồng hành vi, không đủ căn cứ kết luận test đã lỗi thời. Một lượt kiểm xanh sau khi đổi cả hành vi lẫn kỳ vọng không chứng minh đã giữ đúng yêu cầu.

- Trước khi đổi bố cục hoặc tương tác hiện có, tra phiếu đã hoàn thành và báo cáo nghiệm thu liên quan; đưa quyết định cần giữ cùng nguồn vào constraint của phiếu đang làm. Nếu yêu cầu cũ và mới xung đột, nêu rõ xung đột trước khi thay hành vi.
- Với lỗi chỉ báo cuộn, kiểm cách nhóm vùng và mapping section trước. Giữ bảng 12 tháng sau toàn bộ ô nhập, ngay dưới Preview/Lưu và trước kết quả năm theo AC-5 của 8BMV78.
- Khi test chặn phương án sửa, đối chiếu yêu cầu trước khi đề nghị sửa assertion. Giữ kiểm thứ tự trong `Section_navigation_stays_in_the_posted_preview_document`; chỉ đổi hợp đồng khi có quyết định mới của người dùng. Không chỉnh thước đo đóng băng.
- Nghiệm thu trên đúng build: kiểm riêng vị trí bảng, thứ tự chỉ báo khi cuộn và Preview/Enter tại chỗ. Báo rõ hành động nào đã kiểm và hành động nào còn bàn giao; không dùng kết quả build cũ để xác nhận bản sửa mới.

Biện pháp hiện tại: đã giao lại constraint cho Đ1 và Đ2; giữ kiểm thứ tự có sẵn làm cổng hồi quy, không tạo thêm test trùng hành vi đó. Bài học cần phán đoán được đề xuất vào Bint knowledge ở trạng thái chờ người duyệt; không sửa tay khối AGENTS.md do Bint quản lý.
