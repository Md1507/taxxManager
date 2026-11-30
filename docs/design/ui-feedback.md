# Feedback UI — tài liệu tham chiếu

Tài liệu này tổng hợp lựa chọn và yêu cầu UI để dùng khi thiết kế, sửa và review; không phải báo cáo tính năng đã hoàn thành. Ưu tiên **yêu cầu mới nhất của người dùng → tài liệu này → mặc định của skill**. Nếu một quyết định cũ mâu thuẫn phản hồi mới, dùng quyết định mới và ghi rõ sự thay thế.

Đối chiếu [kế hoạch redesign](2026-11-29-ui-ux-redesign-plan.md), [review bảng tháng](../reviews/2026-11-29-month-preview-visual.md) và [QA theme đợt 0](../reviews/2026-11-30-ui-theme-d0-qa.md) để biết bối cảnh và giới hạn bằng chứng. Ảnh, test và số đo trong các lượt trước chỉ chứng minh trạng thái đã kiểm; không tự coi giao diện hiện tại đã qua QA.

## Nền tảng và bố cục

- Giữ palette xanh, Inter và 12 giá trị màu đã chốt. Dùng nền trắng trên nền trang xám pha xanh, giới hạn chiều rộng nội dung để dễ đọc. Dark mode phải dựa trên ảnh tham khảo và hệ thống đã chọn; không tự đổi theme tùy ý.
- Giảm đường phân cách, viền, fieldset và panel lồng **về mặt thị giác** khi không cần; dùng khoảng cách và thứ bậc chữ để nhóm. Giữ nhóm ngữ nghĩa và vùng độc lập khi có vai trò thực sự.
- Mỗi màn có một hành động chính rõ ràng; hành động phụ có thứ bậc thấp hơn. Tách danh sách và editor để mỗi màn tập trung vào một công việc. Breadcrumb không lặp H1; dữ liệu mẫu thuộc Demo local, không trình bày như dữ liệu thật.
- Sidebar sticky; anchor và thứ tự mục khớp thứ tự nội dung, mục active theo vị trí cuộn. Các section thuộc cùng mục nằm liền nhau. Điều hướng trong editor phải giữ thay đổi chưa lưu; sidebar, menu và hành động không che input hoặc focus.
- **Quyết định mới đợt 0:** thanh hành động form nằm trong luồng trang, không phủ nội dung. Yêu cầu sticky cũ đã được điều chỉnh vì che input. Khi đổi vị trí nút Forecast, giữ Enter mặc định là Xem trước, không kích hoạt nút xóa/bỏ giai đoạn.

## Tương tác, chữ và trạng thái

- Nút phụ đang bật dùng nền xanh nhạt, viền xanh và chữ đủ tương phản khi hover, có focus-visible rõ. Nút disabled không đổi kiểu khi hover, còn primary giữ nền xanh đặc.
- Viết note và lời giải thích bằng câu đầy đủ, tự nhiên, thuật ngữ rõ và hướng dẫn cụ thể. Hạn chế dấu chấm phẩy, tách câu ngắn và dùng nhãn–giá trị cho metadata thay chuỗi câu nối.
- Mẫu giải thích gross/net: “Lương gross là tổng thu nhập trước khi trừ bảo hiểm, thuế thu nhập cá nhân và các khoản khấu trừ khác. Lương net là số tiền thực tế người lao động nhận được sau khi đã trừ các khoản này, vì vậy có thể khác với mức lương ghi trên hợp đồng.”

  “Cách xác định lương gross: Nếu chỉ biết mức lương net, bạn có thể xem phiếu lương để tìm tổng thu nhập trước khấu trừ hoặc liên hệ đơn vị trả lương để xác nhận.”
- Hyperlink chỉ dùng để điều hướng hoặc mở tài nguyên thực sự. Nút, thẻ, menu hay icon đã rõ chức năng tự là điểm tương tác: không thêm link nhắc lại hoặc gạch chân trang trí. Phản hồi hover bằng màu/nền/viền và giữ focus bàn phím rõ.
- Giảm dropdown, disclosure và mũi tên không cần thiết; không giấu thông tin quan trọng để làm màn gọn. Dùng dấu mở/đóng cho phần mở rộng; nhãn trạng thái chỉ hiển thị thông tin.
- Khi ý nghĩa rõ, dùng icon thay chữ thừa cho Sửa, Chi tiết, hiện/ẩn mật khẩu; không thêm icon trang trí. SVG đồng bộ, vùng nhấn tối thiểu 44 × 44 px, có `aria-label`, `title` phù hợp và focus rõ. Trên mobile giữ gutter để icon và viền focus không bị cắt.
- Dùng thang cỡ chữ, độ đậm và tương phản nhất quán để phân cấp; tránh cả chữ phụ quá mờ lẫn mọi thứ đều đen đậm. Chữ phụ đạt tương phản tối thiểu 4,5:1 trên nền thực. Actual dùng xanh; Planned và Assumed có nhãn chữ và màu tương ứng, không truyền nghĩa chỉ bằng màu.
- Số tiền tăng/giảm dùng dấu, màu và ngữ nghĩa đúng khi cần phân biệt; không tô xanh/đỏ mọi giá trị. Dữ liệu thiếu khác giá trị 0 và phải được nhận biết bằng chữ.
- Mỗi form có một hướng dẫn chung cho quy ước nhập; lỗi và hướng dẫn riêng đặt ở ô cần chúng. Bỏ lời nhắc lặp, không lồng panel chỉ để chứa note. Giữ cảnh báo, phạm vi quyền dữ liệu và giới hạn kết quả ở nơi dễ thấy, không cắt chữ để làm gọn.

## Nhập liệu và bảng tháng

- Định dạng tiền trực tiếp khi gõ: `123456789` → `123.456.789`; vi-VN dùng chấm nhóm nghìn, phẩy thập phân. Input tiền căn phải, chữ số tabular, đơn vị `đ`; ô trống là thiếu, không tự đổi thành 0.
- Form JavaScript định dạng phải gửi `AmountFormat=vi-VN` và chuyển cả input tiền tháng đang ẩn. Giữ cách hiểu giao thức cũ khi không có marker; không diễn giải lại dữ liệu cũ theo định dạng mới. Giữ chuỗi người dùng nhập và lỗi khi dữ liệu không hợp lệ.
- Trường tháng đủ gọn; giải thích gross/net ngắn ở nhóm lương. Dùng bulk apply/undo và editor để giảm nhập tay, đồng thời giữ chức năng tài khoản và dữ liệu hiện có.
- Mobile trình bày mỗi tháng thành hai cột, mỗi chỉ tiêu có nhãn, số và trạng thái ngay tại chỗ; không buộc vuốt ngang rồi nhớ tên cột. Desktop vẫn cần bảng so sánh dễ đọc.
- Trình bày nguồn, ghi chú và ngày nhập theo cặp nhãn–giá trị (`dl`), không ghép thành câu bằng dấu chấm phẩy. Nguồn vắng ghi “Chưa bổ sung”; ghi chú vắng thì bỏ hàng. Không lặp cùng cảnh báo 12 lần; vẫn giữ cảnh báo nguồn chưa xác minh ở nơi cần quyết định.

## Forecast và danh sách hồ sơ

- Dùng tiêu đề **Thu nhập và thuế**, trình bày năm 2026 là kỳ riêng; mô tả “Dành cho cá nhân cư trú có thu nhập từ một nơi trả lương”. Trạng thái ngắn, riêng: “Bản lưu N” hoặc “Có thay đổi chưa lưu”; không lặp lời nhắc preview không lưu trong heading.
- Người dùng muốn tự đặt tên hồ sơ và đổi tên bằng icon bút; hiển thị ngày cập nhật thật và số lần lưu dữ liệu thay cho “Phiên bản”. Tên hiện tại là metadata: đổi tên có audit, không tăng revision dữ liệu. Tên fallback phải ổn định, không lộ UUID thô và không trùng nhau.
- Nhóm yêu cầu đặt tên/đổi tên hồ sơ **đang triển khai, chưa được nghiệm thu**; đây là mục tiêu, không phải khẳng định khả năng hiện tại.

## Lịch sử và kết quả năm

- Ưu tiên kết quả và độ phủ; tách thu nhập, các khoản giảm trừ và thuế đã khấu trừ. Luôn để người đọc thấy Unverified, phạm vi áp dụng và dữ liệu thiếu/giới hạn liên quan đến quyết định.
- Nguồn và trạng thái nguồn độc lập với trạng thái Actual của dữ liệu. Giữ metadata snapshot đầy đủ; nội dung provenance và căn cứ pháp lý không bị sửa khi rút gọn giao diện. Khi các bậc có căn cứ khác nhau, giữ khoảng thu nhập và thuế suất tương ứng với từng nguồn.
- Căn cứ trình bày thành hàng nhãn–giá trị, bỏ nhãn rỗng; cho ID và URL dài xuống dòng. Căn lề cùng baseline, tránh padding lồng và khoảng cách quá lớn tới sidebar.

## Tài khoản và xác thực

- Màn đăng nhập ưu tiên input và hành động; không thêm note thường trực nếu nhãn đã đủ rõ, chỉ hiện lỗi khi phát sinh. Đặt Google và passkey dưới form mật khẩu theo bố cục đã chọn.
- Kiểm tra mật khẩu trực tiếp khi nhập, tối thiểu 8 ký tự trong phạm vi đã chốt. Người dùng chọn Authenticator mã 6 số và Google trước; đây là lựa chọn về trải nghiệm, không khẳng định tính năng đã hoàn thành hoặc được QA.
- Giữ thông tin và luồng Google, passkey, TOTP, khôi phục và các tính năng tài khoản đúng phạm vi hiện có; thay UI không tự đổi hành vi Auth, cảnh báo hoặc quyền dữ liệu.

## Cách làm và kiểm tra

Dùng ui-ux-pro-max, frontend-design hoặc Hallmark trong design system đã chốt. Không áp dụng máy móc gợi ý Hallmark, clip nội dung hay thay theme chỉ để làm công cụ hết cảnh báo. Trước thay đổi cấu trúc lớn, mô tả ngắn bố cục dự kiến; nếu người dùng đã duyệt phương án thì tiếp tục, không hỏi lại cùng quyết định.

QA bằng ảnh và thao tác trên app thật tại 320, 390, 1440 px, zoom trình duyệt 200% và bàn phím; kiểm normal, focus, error, missing, nội dung dài, cuộn và menu tại vị trí giao thanh hành động. Đối chiếu trạng thái, cảnh báo và dữ liệu thực trong fixture; test HTTP hoặc markup không phải bằng chứng visual pass. Ghi rõ phần chưa kiểm và không dùng ảnh cũ để nghiệm thu bản mới.

## Checklist trước khi giao

- [ ] Áp dụng yêu cầu mới nhất, giữ palette, Inter, token và theme đã chốt.
- [ ] Một primary rõ; bố cục, khoảng cách, sidebar và thứ tự section dễ theo dõi, không che input hay focus.
- [ ] Link có đích thật; icon có tên trợ năng, vùng nhấn và focus đủ, không lặp hành động.
- [ ] Tiền vi-VN, marker và trường ẩn nhất quán; phân biệt thiếu với 0, dấu tăng/giảm đúng nghĩa.
- [ ] Mobile đọc từng tháng hai cột không cần nhớ cột; gutter không cắt chữ hoặc focus.
- [ ] Metadata, trạng thái, cảnh báo, độ phủ và căn cứ đầy đủ; không truyền nghĩa chỉ bằng màu.
- [ ] Giữ dữ liệu, luồng tài khoản, quyền và nội dung pháp lý; không loại cảnh báo để giảm chữ.
- [ ] Soát câu chữ Forecast và trạng thái lưu; không mô tả yêu cầu hồ sơ đang triển khai như đã nghiệm thu.
- [ ] Kiểm app thật ở các viewport, zoom và bàn phím nêu trên; ghi bằng chứng và giới hạn, không gọi test HTTP là visual pass.
