# Bổ sung định hướng sản phẩm và mẫu UI TaxManager

Ngày 08/12/2026. Bản bổ sung làm tài liệu làm việc cạnh `docs/design/2026-11-29-ui-ux-redesign-plan.md`; không thay thế, sửa hoặc tự đóng các tiêu chí và finding của phiếu Bint `01M8KGKWT5ESHVZ58D107M1S30`.

## Định hướng đã trao đổi

Sản phẩm học tập trước, dành cho người làm công ăn lương; có thể thử với người dùng khác sau khi đủ điều kiện. UX giúp hiểu tình hình năm và từng khoản với ít công sức; không giả định nhu cầu đã được kiểm chứng hoặc công bố tính năng độc quyền. Hai giả thuyết ưu tiên: (1) thấy thay đổi lương/thưởng ảnh hưởng thế nào tới ước tính; (2) truy từ số tổng, tỷ lệ tới từng tháng, số nhập, nguồn và trạng thái. Đối chiếu cùng chỉ tiêu/kỳ đã có, ưu tiên làm dễ tìm và dễ hiểu. Kịch bản thưởng giả định đã có, không mô tả là chức năng mới. Không triển khai lan rộng các đợt 1–4 khi mẫu đợt 0 chưa duyệt.

## Hợp đồng thiết kế mẫu

- Việc chính: người dùng xem nghĩa vụ TNCN năm ước tính, khấu trừ thực tế đã nhập và những tháng tạo nên con số; chuyển sang xem một so sánh kịch bản.
- Hành động: chọn tháng hoặc loại số để xem nguồn; chuyển sang so sánh, trở lại mà không mất ngữ cảnh. Prototype chỉ dùng dữ liệu synthetic và không tính thuế thật.
- Trạng thái: phân biệt thực tế/dự kiến/giả định/chưa nhập; bảo toàn 0; nguồn chưa xác minh và thiếu dữ liệu luôn cạnh số ảnh hưởng quyết định. Không mô tả khoản tự nhập là cơ quan thuế xác nhận đã nộp.
- Responsive: desktop có bảng tháng và vùng chi tiết cùng trục; điện thoại ưu tiên phần tổng ngắn rồi danh sách, không giấu thông tin cần quyết định hoặc cắt bảng.
- Hình thức: xanh rừng `#2E5133`–`#223D26`, nền trung tính, ưu tiên con số và hàng thẳng; không lặp card, bo tròn dày, neon, bóng phát sáng hoặc hiệu ứng vô nghĩa. Font có thể thử ngoài Inter nhưng phải hỗ trợ tiếng Việt và số; chưa chốt.
- Tỷ lệ so sánh = khấu trừ thực tế đã nhập / nghĩa vụ TNCN năm ước tính, chỉ hiện khi đủ điều kiện phép tính và mẫu số dương; nói rõ tử số/mẫu số và phạm vi. Đó không phải tỷ lệ hoàn tất nghĩa vụ. Thiếu khác 0, vượt 100% thể hiện đúng, không suy quyền hoàn.

## Bảo mật và phân quyền

Mặc định người dùng chỉ truy cập dữ liệu của mình; server kiểm quyền trên mọi hồ sơ, tháng, lịch sử, báo cáo, xuất/xóa và sao lưu/khôi phục. Không suy quyền từ giao diện hay ID. Prototype local đã có kho/khóa riêng nhưng chưa chứng minh sẵn sàng dữ liệu thật. Chia sẻ, vai trò quản trị, chứng từ và tích hợp eTax chỉ thiết kế khi có nhu cầu cụ thể; quyền vận hành không tự cho phép đọc dữ liệu thuế. Không yêu cầu mật khẩu/OTP eTax hoặc gửi dữ liệu sang AI mặc định. Trước thử công khai cần kiểm thử quyền chéo, session, mã hóa và vòng đời khóa, lưu/xóa/export/backup, log và review bảo mật độc lập. Xem thêm RF10/RF11 trong kế hoạch sản phẩm hiện có; không coi điều này đã hoàn thành.

## Thứ tự đề xuất

1. Dựng mẫu độc lập một màn năm có dữ liệu và một luồng so sánh; người dùng xem và phản biện về thông tin, thao tác, bố cục và chữ. Mẫu không phải mã sản phẩm hoặc bằng chứng AC-3.
2. Chọn các thao tác và điểm UI thực sự cần sửa trên app; đối chiếu plan/phiếu và giữ thay đổi phiên khác. Nếu phạm vi mới đòi thay backend hoặc tiêu chí, cập nhật tác vụ theo cơ chế Bint hợp lệ trước khi triển khai.
3. Kiểm chứng logic theo Core, giữ dữ liệu/kỳ/nguồn, frozen test và lịch sử; kiểm app thật theo `docs/process/ui-review.md`. Đo trạng thái, responsive và bàn phím thực tế; không dùng hình mẫu để gọi pass.
4. Kiểm bằng dữ liệu giả với người làm công ăn lương, so với cách họ thường dùng; chỉ mở rộng khi có phản hồi hữu ích. Tách review bảo mật và điều kiện dữ liệu thật khỏi nghiệm thu thị giác.

## Chưa chốt

Font; mức thông tin mặc định; vị trí phần kịch bản; độ hữu ích của tỷ lệ, tính năng truy ngược và công sức nhập liệu; nhu cầu chia sẻ dữ liệu. Cần người dùng xem mẫu và kiểm thử trước khi quyết định. Luật seed Unverified và finding/attribution Bint còn mở.

## Tự kiểm mẫu độc lập 08/12

Phạm vi: tệp `docs/reviews/2026-12-08-mau-tong-quan-thue-v2.html`, phục vụ thảo luận, không phải build ứng dụng. Reviewer: tự kiểm; chưa có review độc lập. Dữ liệu giả, số tổng và kịch bản là minh họa cố định; kịch bản không chạy Core. Không có baseline cùng fixture hoặc bằng chứng AC-3.

Critique: người dùng thấy hai số và 12 tháng; phần chi tiết giải thích nguồn theo tháng, không có card lặp. Số liệu giả còn đồng đều, chưa kiểm trạng thái thiếu, vượt 100%, mẫu số 0 và trường hợp chưa tính được; chưa có điều khiển sửa hoặc tính kịch bản thật. Mẫu chưa thay thế form, lịch sử, bảo mật và các luồng production. Quyền/phân quyền chỉ là phương án trong plan, chưa được kiểm.

Orca qua host tĩnh 127.0.0.1:5197: snapshot cho thấy 12 tháng; nhấn tháng 7 chuyển chi tiết sang Dự kiến / Kế hoạch lương; nhấn Thử thêm thưởng mở ví dụ cố định. Ảnh đã xem tại viewport thực đọc `innerWidth=923`, không phải 1440. Lệnh viewport 390 trả width=390 nhưng `innerWidth` vẫn 923, do đó không kết luận đã kiểm 390. Chưa kiểm 320, 1440, zoom thực, no-JS, keyboard native, focus, contrast, thiết bị cảm ứng hay screen reader; không kết luận các phần đó đạt.

Sàn: `sh .agents/skills/b-ui/scripts/floor.sh docs/reviews/2026-12-08-mau-tong-quan-thue-v2.html` quét bản trước chỉnh chữ: F1=1 (số giả gắn nhãn), F11=1 (ứng viên bảng cuộn), R0=1 (màu trong khối token), R5=1 (dấu phân cách); các ứng viên khác 0, các luật chỉ đọc chưa kiểm đầy đủ. Chưa rerun b-ui sau chỉnh chữ. Hallmark `node .../sloplint.mjs ... --scope app --genre modern-minimal` bản sau: 2 FAIL (thiếu stamp, yêu cầu `overflow-x:clip`), 33 REFLEX, 2 WARN; chưa đạt. Quy định dự án/người dùng cấm dùng clip để che lỗi, nên không thêm clip; thiếu stamp và các candidate còn lại chưa xử lý đủ. Impeccable detector chưa chạy. Không dùng kết quả này làm nghiệm thu app.

Kết luận: mẫu cần người dùng xem về nội dung và hướng bố cục; còn thiếu bằng chứng và kiểm kỹ thuật, finding Bint giữ nguyên.

## Tham khảo thư viện UI — 08/12

Người dùng đề xuất học từ thư viện UI. Dự án hiện là Razor Pages với `tokens.css`, `site.css`, các partial và JavaScript hiện có; chưa thấy `package.json` hay `components.json` trong kết quả tìm tệp. Không tự thêm framework hay thay stack.

Tham chiếu chính cho mẫu ứng dụng: [Carbon Data Table](https://carbondesignsystem.com/components/data-table/usage/) về mật độ, cấu trúc bảng, chọn hàng và mở chi tiết khi có mục đích; [Carbon Text Input](https://carbondesignsystem.com/components/text-input/usage/) về nhãn, giúp nhập và lỗi; [GOV.UK Error Summary](https://design-system.service.gov.uk/components/error-summary/) về đưa người dùng đến lỗi và giữ ngữ cảnh. Bootstrap là phương án thư viện HTML/CSS tương thích, nhưng dùng mặc định không đảm bảo bản sắc hoặc xử lý đúng hành trình đặc thù; cân nhắc phụ thuộc và xung đột CSS trước khi cài. Không sao chép nguyên thương hiệu hoặc mặc định thêm mọi tính năng bảng như sort/chọn nhiều khi không cần.

Mẫu tiếp: lấy recipe/thao tác có lý do từ Carbon, kiểm bằng nội dung và dữ liệu TaxManager; giữ sắc xanh rừng người dùng chọn, kiểm responsive, focus, lỗi, trạng thái và tính đúng nghĩa thuế. Tham khảo chưa thay thế review, bằng chứng app hoặc chốt thẩm mỹ. Chỉ cân nhắc tích hợp dependency sau khi đánh giá license, accessibility, kích thước, tương thích Razor và bảo trì qua một lát cắt nhỏ.

## Lát cắt tham khảo Carbon: bảng 12 tháng

Tệp `docs/reviews/2026-12-08-carbon-bang-12-thang.html` là mẫu HTML độc lập, không có build/route TaxManager và không thực hiện phép tính thuế; số kịch bản là minh họa cố định. Nó thử bảng có hàng được chọn, bộ lọc thực tế/dự kiến và chi tiết khoản/nguồn; nguồn tham khảo là Carbon Data Table chứ không tích hợp thư viện.

Tự kiểm: ở host tĩnh 127.0.0.1:5197, Orca snapshot có 12 tháng; chọn Dự kiến còn 6 tháng và hiển thị nguồn kế hoạch tháng 7; chọn tháng 12 cập nhật chi tiết; chuyển sang Thử thêm thưởng hiện bảng so sánh ví dụ. Ảnh đã xem tại viewport thực 923px cho thấy bảng bị cuộn ngang khi còn 2 cột; đổi breakpoint 1100px để bảng xếp một cột. Sau sửa, DOM đo `innerWidth=923`, bảng 842px và vùng chứa 842px. Đã giới hạn CSS ẩn cột thu nhập ở màn hẹp chỉ trong bảng tháng để không ẩn cột “Trước” của bảng kịch bản. Chưa xem ảnh sau sửa, chưa xác nhận mobile, zoom 200%, focus bàn phím thực, screen reader, contrast hoặc no-JS; mẫu không nghiệm thu app.

Sàn b-ui bản trước hai sửa CSS: F1=1 (số giả đã ghi nhãn), F11=1 (cần kiểm tràn), R0=1 (literal trong token); các ứng viên máy quét khác 0, các luật chỉ đọc chưa đầy đủ. Hallmark bản trước sửa: 2 FAIL (stamp, clip), 22 REFLEX, 3 WARN; không gọi đạt. Không dùng overflow-x:clip theo quy tắc dự án. Chưa chạy lại sàn sau sửa CSS, Impeccable detector chưa chạy. Đối chiếu mẫu với phiên bản cũ và app thật, nghiệm thu độc lập và finding Bint vẫn còn.

## Bổ sung nguồn component tham khảo — 09/12

Người dùng đồng ý bổ sung các nguồn có demo component, kể cả ngoài lĩnh vực thuế. Ưu tiên tham khảo [shadcn/ui Table](https://ui.shadcn.com/docs/components/table) và [Blocks](https://ui.shadcn.com/blocks) cho nhịp bảng, typography và cấu trúc màn; [Ant Design Table](https://ant.design/components/table) và [Form](https://ant.design/components/form) cho bảng nhiều trạng thái, form, validation và xử lý dữ liệu. Đối chiếu thêm [Mantine Table](https://mantine.dev/core/table/) và [Components](https://mantine.dev/core/package/) cho các biến thể; [Uber Base](https://base.uber.com/) cho ngôn ngữ hình thức và pattern; giữ Carbon và GOV.UK ở mục trên làm nguồn về bảng, hành vi và thông báo lỗi.

Khi dựng mẫu, ghi rõ component/thao tác tham khảo và lý do chọn; không ghép các phong cách thiếu nhất quán hoặc sao chép nhận diện thương hiệu. Giữ lựa chọn xanh rừng `#2E5133`–`#223D26`, nội dung và hành vi thuế của TaxManager. Thiết kế bảng, form, điều hướng và focus/error/empty theo tác vụ thực tế; chỉ thêm lọc, sort hoặc hiệu ứng khi hữu ích. Cho người dùng xem mẫu trước khi kết luận hướng thẩm mỹ.

Shadcn/ui, Ant Design và Mantine chủ yếu dành cho React; dự án đang dùng Razor Pages. Trước mắt dùng làm tham chiếu thiết kế và hành vi, không tự đổi stack hay cài phụ thuộc. Việc tích hợp thư viện nếu cần được đánh giá riêng về license, kích thước, accessibility, bảo trì và tương thích với hợp đồng hiện có; không coi demo thư viện thay cho kiểm thử app thật.
