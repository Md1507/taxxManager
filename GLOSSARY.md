# Thuế TNCN từ tiền lương, tiền công

Thuật ngữ của dự án trong phạm vi thuế TNCN từ tiền lương, tiền công và các khoản liên quan.

## Language

**Quy định áp dụng**:
Quy định thuế phù hợp với kỳ thuế và trường hợp đang tính, xét cả hiệu lực, sửa đổi và điều khoản chuyển tiếp.
_Avoid_: Quy định mới nhất (khi chỉ nói về ngày xuất bản)

**Bộ quy tắc thuế**:
Một phiên bản các quy tắc dùng để tính thuế trong phạm vi và kỳ áp dụng xác định, kèm căn cứ văn bản tương ứng.
_Avoid_: Luật hiện tại (khi không xác định phiên bản và kỳ áp dụng)

**Đề xuất cập nhật thuế**:
Thay đổi bộ quy tắc do AI tìm nguồn, phân tích và đề xuất, kèm bằng chứng về nội dung và kỳ áp dụng.
_Avoid_: Quy định đã được xác minh (khi mới có đề xuất)

**Kiểm tra tự động căn cứ thuế**:
Quá trình AI đối chiếu nội dung, đối tượng và kỳ áp dụng với văn bản nguồn, kết hợp kiểm tra chéo độc lập và kiểm thử phép tính. Kết quả thể hiện mức kiểm tra tự động đã hoàn tất, không phải xác nhận của người thẩm định pháp lý.
_Avoid_: Thẩm định pháp lý bởi con người

**Kích hoạt bộ quy tắc**:
Việc đưa một phiên bản bộ quy tắc đã vượt các điều kiện kiểm tra tự động vào sử dụng cho phạm vi và kỳ áp dụng xác định.
_Avoid_: Áp dụng ngay khi tìm thấy văn bản mới

**Tính lại**:
Một lần tính mới cho kỳ đã có kết quả, tạo bản ghi riêng để đối chiếu với kết quả và căn cứ của lần trước.
_Avoid_: Ghi đè kết quả cũ

**Đối chiếu số liệu thuế**:
So sánh số liệu từ các nguồn cho cùng cá nhân, kỳ, phạm vi thu nhập và chỉ tiêu, kèm thời điểm ghi nhận của từng nguồn. Đối chiếu phát hiện chênh lệch, không tự xác định nguồn nào đúng pháp luật.
_Avoid_: Xác nhận công ty hoặc cơ quan thuế tính sai

**Chênh lệch đối chiếu**:
Phần khác nhau giữa hai số liệu có cùng ý nghĩa và phạm vi so sánh. Chênh lệch chưa được giải thích không đồng nghĩa với sai sót, số thuế phải nộp thêm hay quyền được hoàn thuế.
_Avoid_: Tiền được hoàn (khi chỉ có chênh lệch giữa hai nguồn)

**Số liệu dự kiến**:
Số liệu người dùng chủ động nhập theo kế hoạch cho phần chưa phát sinh. Kết quả sử dụng số liệu này là dự báo, có thể thay đổi khi có dữ liệu thực tế.
_Avoid_: Số liệu thực tế (khi chỉ sao chép từ lương thường kỳ hoặc năm trước)

**Số liệu thực tế**:
Số liệu người dùng ghi nhận cho khoản đã phát sinh, kèm nguồn và kỳ tương ứng. Trạng thái này không xác nhận chứng từ, cách phân loại thu nhập hoặc việc áp dụng pháp luật đã được thẩm định.
_Avoid_: Số liệu đã xác minh pháp lý

**Số liệu giả định**:
Số liệu ứng dụng điền hoặc suy ra để hoàn thiện một kịch bản, kèm cách hình thành giả định. Số chưa biết chưa có giá trị thay thế không phải là số 0.
_Avoid_: Số liệu dự kiến do người dùng nhập

**Kịch bản dự báo thuế năm**:
Một tập dữ liệu thực tế, dự kiến và giả định dùng để ước tính thuế cho một năm trong phạm vi được hỗ trợ. Kết quả phụ thuộc các đầu vào của kịch bản, không tự bảo đảm nghĩa vụ cuối cùng hoặc quyền được hoàn thuế.
_Avoid_: Kết quả quyết toán chính thức

**Hồ sơ thuế cá nhân**:
Tập số liệu người dùng lưu cho các kỳ thuế, kèm nguồn, trạng thái, ghi chú và thời điểm ghi nhận. Việc người dùng tự giữ hồ sơ không tự làm các nguồn trở nên độc lập hoặc được xác minh.
_Avoid_: Hồ sơ đã được kiểm chứng độc lập

**Giảm trừ gia cảnh**:
Khoản được trừ vào thu nhập chịu thuế trước khi tính thuế, gồm giảm trừ cho bản thân và người phụ thuộc theo điều kiện, mức và kỳ áp dụng. Mức luật định không tự xác định quyền hưởng của từng cá nhân.
_Avoid_: Miễn trừ gia cảnh

**Thời gian đủ điều kiện giảm trừ người phụ thuộc**:
Khoảng thời gian người phụ thuộc đáp ứng các điều kiện giảm trừ theo quy định áp dụng và hoàn cảnh được khai. Thời gian này được phân biệt với tình trạng đăng ký và thời gian nơi trả thu nhập đã áp dụng giảm trừ.
_Avoid_: Tháng đăng ký (khi chỉ thời điểm bắt đầu đủ điều kiện)

**Giảm trừ đã được nơi trả thu nhập áp dụng**:
Khoản giảm trừ được nơi trả thu nhập sử dụng khi tính khấu trừ thuế cho kỳ trả thu nhập, theo thông tin được ghi nhận. Việc đã áp dụng không tự chứng minh đủ điều kiện pháp lý.
_Avoid_: Giảm trừ đã được cơ quan thuế xác nhận

## Bảo mật và vận hành

**Mô hình đe dọa**:
Tập hợp các tác nhân, tài sản, đường tấn công và giới hạn bảo vệ được chốt cho một phạm vi phát hành. Mô hình này phân biệt rủi ro có thể kiểm thử trong ứng dụng với rủi ro thuộc máy chủ, thiết bị hoặc vận hành bên ngoài.
_Avoid_: Ứng dụng an toàn tuyệt đối

**Cổng phát hành bảo mật**:
Điều kiện kiểm tra bắt buộc phải đạt trước khi cho phép dùng dữ liệu thật hoặc mở ứng dụng ra ngoài phạm vi local synthetic, gồm kiểm thử, review độc lập và bằng chứng vận hành cần thiết.
_Avoid_: Đã bảo mật (khi chỉ có test kỹ thuật)

**Dữ liệu thật**:
Dữ liệu cá nhân hoặc tài chính phát sinh từ người dùng thực, khác với fixture synthetic được tạo để kiểm thử. Việc có tài khoản hoặc mã hóa không tự làm dữ liệu trở thành dữ liệu synthetic.
_Avoid_: Dữ liệu production (khi chưa có môi trường production được chốt)

**Đánh giá bảo mật độc lập**:
Việc một người hoặc công cụ không trực tiếp viết thay đổi kiểm tra threat model, mã nguồn, cấu hình, test và bằng chứng phát hành theo tiêu chí đã chốt. Kết quả là bằng chứng review, không phải chứng nhận pháp lý.
_Avoid_: Chứng nhận bảo mật

**Phạm vi ngoài đe dọa**:
Các tình huống được ghi rõ là không được ứng dụng bảo vệ hoặc chưa cam kết trong một cổng, chẳng hạn máy chủ/process/DB administrator đã bị chiếm, người có cả DB và key, thiết bị người dùng bị nhiễm hoặc forensic erasure.
_Avoid_: Không có rủi ro
