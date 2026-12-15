# Feedback UI — tài liệu tham chiếu

Tài liệu này tổng hợp lựa chọn và yêu cầu UI để dùng khi thiết kế, sửa và review; không phải báo cáo tính năng đã hoàn thành. Ưu tiên **yêu cầu mới nhất của người dùng → tài liệu này → mặc định của skill**. Nếu một quyết định cũ mâu thuẫn phản hồi mới, dùng quyết định mới và ghi rõ sự thay thế.

Đối chiếu [kế hoạch redesign](2026-11-29-ui-ux-redesign-plan.md), [review bảng tháng](../reviews/2026-11-29-month-preview-visual.md) và [QA theme đợt 0](../reviews/2026-11-30-ui-theme-d0-qa.md) để biết bối cảnh và giới hạn bằng chứng. Ảnh, test và số đo trong các lượt trước chỉ chứng minh trạng thái đã kiểm; không tự coi giao diện hiện tại đã qua QA.

## Nền tảng và bố cục

- Quyết định ngày 15/12/2026: dùng mẫu Forecast của phiếu 8BMV78 để chốt hướng theme toàn app, rồi áp dụng qua Đ1–Đ4. Giữ Inter và xanh rừng làm điểm nhấn; cho phép điều chỉnh token màu theo vai trò, nền trung tính và chữ chính/phụ để tránh phủ xanh mọi vùng. Không còn ràng buộc giữ đúng 12 giá trị màu. Chi tiết hướng thiết kế và bộ kiểm gọn trong [quyết định theme toàn app](../reviews/2026-12-15-theme-direction.md). Hướng đã chốt, mẫu mới vẫn cần người dùng xem; dark mode chưa có yêu cầu mới.
- Giảm đường phân cách, viền, fieldset và panel lồng **về mặt thị giác** khi không cần; dùng khoảng cách và thứ bậc chữ để nhóm. Giữ nhóm ngữ nghĩa và vùng độc lập khi có vai trò thực sự.
- Mỗi màn có một hành động chính rõ ràng; hành động phụ có thứ bậc thấp hơn. Tách danh sách và editor để mỗi màn tập trung vào một công việc. Breadcrumb không lặp H1; dữ liệu mẫu thuộc Demo local, không trình bày như dữ liệu thật.
- Sidebar sticky; anchor và thứ tự mục khớp thứ tự nội dung, mục active theo vị trí cuộn. Các section thuộc cùng mục nằm liền nhau. Điều hướng trong editor phải giữ thay đổi chưa lưu; sidebar, menu và hành động không che input hoặc focus.
- **Quyết định mới đợt 0:** thanh hành động form nằm trong luồng trang, không phủ nội dung. Yêu cầu sticky cũ đã được điều chỉnh vì che input. Khi đổi vị trí nút Forecast, giữ Enter mặc định là Xem trước, không kích hoạt nút xóa/bỏ giai đoạn.

## Tương tác, chữ và trạng thái

- Viết tiếng Việt tự nhiên, dùng từ quen thuộc và nối các ý rõ ràng. Nhãn, nút
  nói ngắn gọn đúng việc; thông báo lỗi nêu vấn đề và cách sửa mà không trách
  người dùng. Giữ thuật ngữ thuế, mức độ chắc chắn và cảnh báo; không thêm lời
  quảng cáo hay xưng hô chỉ để tạo cảm giác thân mật.
- Căn đều hai lề các đoạn văn, note và lời giải thích trên toàn giao diện; không áp dụng cho input, nút, nhãn, tiêu đề hoặc giá trị bảng. Kiểm cách ngắt dòng ở mobile.
- Nút phụ đang bật dùng nền xanh nhạt, viền xanh và chữ đủ tương phản khi hover, có focus-visible rõ. Nút disabled không đổi kiểu khi hover, còn primary giữ nền xanh đặc.
- Viết note và lời giải thích bằng câu đầy đủ, tự nhiên, thuật ngữ rõ và hướng dẫn cụ thể. Hạn chế dấu chấm phẩy, tách câu ngắn và dùng nhãn–giá trị cho metadata thay chuỗi câu nối.
- Mẫu giải thích gross/net: “Lương gross là tổng thu nhập trước khi trừ bảo hiểm, thuế thu nhập cá nhân và các khoản khấu trừ khác. Lương net là số tiền thực tế người lao động nhận được sau khi đã trừ các khoản này, vì vậy có thể khác với mức lương ghi trên hợp đồng.”

  “Cách xác định lương gross: Nếu chỉ biết mức lương net, bạn có thể xem phiếu lương để tìm tổng thu nhập trước khấu trừ hoặc liên hệ đơn vị trả lương để xác nhận.”
- Hyperlink chỉ dùng để điều hướng hoặc mở tài nguyên thực sự. Nút, thẻ, menu hay icon đã rõ chức năng tự là điểm tương tác: không thêm link nhắc lại hoặc gạch chân trang trí. Phản hồi hover bằng màu/nền/viền và giữ focus bàn phím rõ.
- Giảm dropdown, disclosure và mũi tên không cần thiết; không giấu thông tin quan trọng để làm màn gọn. Dùng dấu mở/đóng cho phần mở rộng; nhãn trạng thái chỉ hiển thị thông tin.
- Khi ý nghĩa rõ, dùng icon thay chữ thừa cho Sửa, Chi tiết, hiện/ẩn mật khẩu; không thêm icon trang trí. SVG đồng bộ, vùng nhấn tối thiểu 44 × 44 px, có `aria-label`, `title` phù hợp và focus rõ. Trên mobile giữ gutter để icon và viền focus không bị cắt.
- Dùng thang cỡ chữ, độ đậm và tương phản nhất quán để phân cấp. Chữ phụ đạt tương phản tối thiểu 4,5:1 trên nền thực. Trong bảng tháng, không lặp nhãn “Thực tế” dưới từng giá trị. Chỉ hiện ngoại lệ “Dự kiến” và “Giả định”, giữ trạng thái đầy đủ cho trợ năng và phần chi tiết.
- Số tiền tăng/giảm dùng dấu, màu và ngữ nghĩa đúng khi cần phân biệt; không tô xanh/đỏ mọi giá trị. Dữ liệu thiếu khác giá trị 0 và phải được nhận biết bằng chữ.
- Mỗi form có một hướng dẫn chung cho quy ước nhập; lỗi và hướng dẫn riêng đặt ở ô cần chúng. Bỏ lời nhắc lặp, không lồng panel chỉ để chứa note. Giữ cảnh báo, phạm vi quyền dữ liệu và giới hạn kết quả ở nơi dễ thấy, không cắt chữ để làm gọn.

## Nhập liệu và bảng tháng

- Feedback đã duyệt ngày 30/11: desktop giữ hàng ngang gọn, số tabular căn phải và icon hành động bên phải. Tinh chỉnh duyệt ngày 01/12: tên tháng ở cả desktop và mobile dùng 16 px, độ đậm 500, màu #1A1F1B. Số 0 vẫn hiện rõ nhưng dịu hơn số phát sinh, ô thiếu vẫn ghi “Chưa nhập”. Cột có chiều rộng cân đối, không để cột người phụ thuộc chiếm khoảng trống quá lớn.
- Mobile dùng thẻ tháng dọc, tên tháng ở đầu và dữ liệu hai cột ở giữa. Hàng hành động ở cuối thẻ: “Xem chi tiết” bên trái, “Sửa” bên phải. Hai nút cùng chiều rộng, chiều cao ít nhất 44 px, cỡ chữ, độ đậm medium và bo góc. Căn hai cột trùng mép với cột Lương/Bảo hiểm, cách nhau ít nhất 16 px và vùng bấm không chồng nhau. Chỉ phân cấp bằng màu: Xem chi tiết nền xanh nhạt/chữ xanh đậm, Sửa nền xám pha xanh nhạt/chữ xám đậm đạt AA. Dùng chữ, không icon hay viền. Chỉ nút nhận thao tác, không biến toàn thẻ thành link. Nền đậm hơn khi nhấn, focus rõ, không thêm bóng hay animation. Tên tháng cùng độ đậm với desktop. Đây là phương án sau cùng được người dùng duyệt, thay cho cách phân cấp bằng độ đậm chữ trước đó.
- Bỏ hướng dẫn thường trực “Tách hàng nghìn bằng dấu chấm, phần lẻ bằng dấu phẩy. Ô trống là chưa nhập; nhập 0 khi khoản đó bằng 0.” Giữ tự định dạng khi gõ, ví dụ tại ô và lỗi đúng vị trí. Phần giải thích lương gross và lương net tách thành hai đoạn riêng, hướng dẫn xác định gross ở đoạn tiếp theo.
- Tinh chỉnh thẻ tháng được duyệt ngày 01/12: cả bốn nhãn mobile dùng 13 px/400/#647268, không kế thừa độ đậm từ giá trị. Giá trị giữ 16 px, số phát sinh 500/#1A1F1B, số 0 là 400/#526057. Hai nút giữ vùng bấm 44 px, nền nhìn thấy cao 36 px nhờ chừa 4 px trên và dưới trong vùng bấm. Xem chi tiết dùng chữ #395B40 trên #F0FAF2, Sửa dùng chữ #526057 trên #E9EFEA. Chỉ tăng độ tách biệt của Sửa bằng nền, không thêm viền. Giữ màu nhấn và focus hiện có.
- Định dạng tiền trực tiếp khi gõ: `123456789` → `123.456.789`; vi-VN dùng chấm nhóm nghìn, phẩy thập phân. Input tiền căn phải, chữ số tabular, đơn vị `đ`; ô trống là thiếu, không tự đổi thành 0.
- Form JavaScript định dạng phải gửi `AmountFormat=vi-VN` và chuyển cả input tiền tháng đang ẩn. Giữ cách hiểu giao thức cũ khi không có marker; không diễn giải lại dữ liệu cũ theo định dạng mới. Giữ chuỗi người dùng nhập và lỗi khi dữ liệu không hợp lệ.
- Trường tháng đủ gọn; giải thích gross/net ngắn ở nhóm lương. Dùng bulk apply/undo và editor để giảm nhập tay, đồng thời giữ chức năng tài khoản và dữ liệu hiện có.
- Mobile trình bày mỗi tháng thành hai cột, mỗi chỉ tiêu có nhãn, số và trạng thái ngay tại chỗ; không buộc vuốt ngang rồi nhớ tên cột. Desktop vẫn cần bảng so sánh dễ đọc.
- Bảng xem trước 12 tháng dùng hàng gọn, giấu nhãn Thực tế lặp về thị giác nhưng giữ trạng thái cho trợ năng; Dự kiến và Giả định vẫn hiện chữ. Số 0 rõ nhưng dịu hơn số phát sinh, khác với Chưa nhập. Trên mobile, đặt Xem chi tiết và Sửa cuối mỗi tháng; Xem mở dữ liệu của bản xem trước, không lưu ngầm.
- Bỏ câu hướng dẫn định dạng tiền lặp; giữ quy tắc nhập tiền và phân biệt ô trống với số 0. Giải thích gross và net thành hai đoạn riêng.
- Trình bày nguồn, ghi chú và ngày nhập theo cặp nhãn–giá trị (`dl`), không ghép thành câu bằng dấu chấm phẩy. Nguồn vắng ghi “Chưa bổ sung”; ghi chú vắng thì bỏ hàng. Không lặp cùng cảnh báo 12 lần; vẫn giữ cảnh báo nguồn chưa xác minh ở nơi cần quyết định.

## Forecast và danh sách hồ sơ

- Dùng tiêu đề **Thu nhập và thuế**, trình bày năm 2026 là kỳ riêng; mô tả “Dành cho cá nhân cư trú có thu nhập từ một nơi trả lương”. Trạng thái ngắn, riêng: “Bản lưu N” hoặc “Có thay đổi chưa lưu”; không lặp lời nhắc preview không lưu trong heading.
- Tên hồ sơ có thể đặt tùy ý, mặc định “Hồ sơ thuế N” với số cố định. Danh sách dùng chữ “Đổi tên” rõ nghĩa, nhấn tên để mở. Editor đặt thao tác đổi tên tại đầu trang, chỉ mở ô khi người dùng yêu cầu và giữ draft. Hiển thị ngày cập nhật thật và số lần lưu thay “Phiên bản”. Đổi tên có audit riêng, không tăng revision dữ liệu.
- Danh sách hồ sơ dùng hàng gọn: metadata sát tên, trạng thái và chữ Đổi tên thẳng hàng bên phải trên desktop. Mobile giữ trạng thái và thao tác gần nhau. Form đổi tên mở ngay dưới hồ sơ, chỉ có một chỉ báo mở/đóng và không tách thao tác thành khối nút lớn.
- Nhóm yêu cầu đặt tên/đổi tên hồ sơ **đang triển khai, chưa được nghiệm thu**; đây là mục tiêu, không phải khẳng định khả năng hiện tại.

## Lịch sử và kết quả năm

- **Feedback mới 07/12 — danh sách lịch sử:** ưu tiên giúp người dùng nhận biết, chọn và so sánh lần tính. Đưa kỳ thuế, thời điểm tính, kết quả chính nếu đã có và tình trạng dữ liệu có ý nghĩa lên trước. Mỗi trường ở danh sách cần phục vụ một quyết định cụ thể; không giữ metadata kỹ thuật ở tầng đầu chỉ vì model có trường đó.
- Các hành động “Mở hồ sơ”, “Danh sách hồ sơ”, “Mở lần tính” dùng recipe điều hướng/hành động phụ rõ ràng, có khoảng cách và vùng nhấn; bỏ gạch chân thường trực kiểu liên kết trong đoạn văn. Giữ anchor với đích thật, nhận biết tương tác bằng màu/nền/viền và focus-visible. Đây là yêu cầu cho nhóm hành động này, không phải bỏ gạch chân mọi link; liên kết trong văn bản và phương án “Quên mật khẩu?” đã chốt vẫn theo vai trò riêng.
- Tách nhãn và giá trị theo ý nghĩa thay vì ghép bằng dấu `/`: “Năm / bản dữ liệu: 2026 / 1” cần tách kỳ thuế khỏi thông tin bản dữ liệu, và chỉ đưa bản dữ liệu ra danh sách khi có ích cho việc đối chiếu. Độ phủ dùng cách nói rõ như “Nghĩa vụ: 12 trên 12 tháng”, “Khấu trừ: 12 trên 12 tháng”; trạng thái đầy đủ có thể viết gọn khi dữ liệu thực sự chứng minh. Ngày tháng vẫn giữ định dạng quen thuộc; không cấm dấu `/` trong dữ liệu có ý nghĩa.
- GUID dài và nhãn “Phiên bản luật: 1” không dẫn đầu mỗi hàng. Đưa ID, revision và phiên bản kỹ thuật vào phần chi tiết phục vụ tra cứu khi cần; giữ đầy đủ khả năng truy vết. Căn cứ pháp lý, kỳ áp dụng, cảnh báo chưa xác minh và giới hạn kết quả vẫn hiển thị đúng chỗ để người dùng quyết định, không bị gộp thành thông tin kỹ thuật có thể giấu.
- Trên mobile, thời điểm/kỳ thuế và hành động có thứ bậc rõ; metadata không cạnh tranh bằng cùng cỡ và độ nhấn. Rút mô tả đầu trang về thông tin cần cho màn này, vẫn giữ nhận biết Demo và ý nghĩa lịch sử được lưu sau khi xóa hồ sơ. Đây là feedback cần triển khai/kiểm lại, chưa phải xác nhận giao diện đã sửa.
- Ưu tiên kết quả và độ phủ; tách thu nhập, các khoản giảm trừ và thuế đã khấu trừ. Luôn để người đọc thấy Unverified, phạm vi áp dụng và dữ liệu thiếu/giới hạn liên quan đến quyết định.
- Nguồn và trạng thái nguồn độc lập với trạng thái Actual của dữ liệu. Giữ metadata snapshot đầy đủ; nội dung provenance và căn cứ pháp lý không bị sửa khi rút gọn giao diện. Khi các bậc có căn cứ khác nhau, giữ khoảng thu nhập và thuế suất tương ứng với từng nguồn.
- Căn cứ trình bày thành hàng nhãn–giá trị, bỏ nhãn rỗng; cho ID và URL dài xuống dòng. Căn lề cùng baseline, tránh padding lồng và khoảng cách quá lớn tới sidebar.

## Tài khoản và xác thực

- “Quên mật khẩu?” là liên kết văn bản gạch chân cạnh nhãn mật khẩu, không dùng nền hay viền nút và giữ focus bàn phím rõ.
- Màn đăng nhập ưu tiên input và hành động; không thêm note thường trực nếu nhãn đã đủ rõ, chỉ hiện lỗi khi phát sinh. Đặt Google và passkey dưới form mật khẩu theo bố cục đã chọn.
- Kiểm tra mật khẩu trực tiếp khi nhập, tối thiểu 8 ký tự trong phạm vi đã chốt. Người dùng chọn Authenticator mã 6 số và Google trước; đây là lựa chọn về trải nghiệm, không khẳng định tính năng đã hoàn thành hoặc được QA.
- Giữ thông tin và luồng Google, passkey, TOTP, khôi phục và các tính năng tài khoản đúng phạm vi hiện có; thay UI không tự đổi hành vi Auth, cảnh báo hoặc quyền dữ liệu.

## Cách làm và kiểm tra

Với mẫu đợt 0, trước khi đổi hình thức hãy đề xuất thứ tự thông tin theo việc
người dùng đang làm: nhập và đối chiếu tháng, nhận biết khoản thiếu, rồi chọn hoặc
đọc lần tính. Ví dụ, đưa “Khấu trừ tháng 12: Chưa nhập” gần độ phủ khấu trừ;
không thay bằng nhãn “Hoàn tất” hay giấu vào thông tin kỹ thuật. So sánh mẫu trước và sau
bằng cùng dữ liệu và thao tác; giữ các điều khiển quen thuộc khi chúng giúp hoàn thành
việc. Đánh giá tính đặc thù qua thông tin được ưu tiên, không ép đổi phông chữ, màu,
thêm trang trí hoặc cấu trúc lạ. Nghiên cứu và đề xuất cụ thể xem
`docs/reviews/2026-12-08-ui-anti-slop-research.md`; đó là phương án chờ người dùng
xem, chưa phải xác nhận giao diện đã được duyệt hay triển khai.

Chủ động rà hướng dẫn trên toàn luồng sau mỗi thay đổi UI, không chờ người dùng tìm từng câu thừa. Trước khi giữ một note, xác định quyết định hoặc lỗi cụ thể mà nó giúp tránh. Nếu nhãn, ví dụ trong ô, nút hoặc trạng thái đã truyền đạt đủ, bỏ note. Nếu nội dung chỉ cần khi có lỗi hoặc thiếu dữ liệu, hiện đúng lúc đó. Chỉ giải thích một quy ước ở một chỗ gần trường liên quan. Không dùng icon hoặc disclosure để che câu chữ không cần thiết. Giữ cảnh báo nguồn chưa xác minh, giới hạn kết quả, hành vi xóa/khôi phục, quyền dữ liệu và cách tránh mất quyền truy cập. Nội dung metadata và căn cứ pháp lý là dữ liệu cần tra cứu, không phải note để xóa cho gọn.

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


### Căn cột bảng tháng — 14/12/2026

Số tiền cùng cột cần thẳng mép phải ở cả Thực tế, Dự kiến và Giả định; trạng thái ngoại lệ có vùng riêng, cùng baseline và nhẹ hơn số. Mobile giữ thẻ hai cột và hành động “Xem chi tiết”/“Sửa” theo bố cục đã duyệt. Phải kiểm trên build mới với cùng số tiền ở ba trạng thái; thay đổi mã chưa thay thế ảnh và phép đo trên trình duyệt.
