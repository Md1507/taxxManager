# Khảo sát sản phẩm: TaxManager cho người làm công ăn lương

Ngày 08/12/2026. Mục tiêu: dự án học tập có chất lượng giao diện, logic và kiến trúc; tìm 2–3 trải nghiệm đáng thử với người dùng. Khảo sát khám phá, không phải nghiên cứu đại diện thị trường. Các trang được xem công khai qua Orca, không đăng nhập, không thử dữ liệu thật; không suy tính năng vắng mặt chỉ vì chưa thấy.

## Đối chiếu có bằng chứng

| Sản phẩm | Đã quan sát / nguồn | Giới hạn kết luận |
|---|---|---|
| eTax Mobile | [Danh mục chức năng](https://dulieuphapluat.vn/cong-cu/so-tay-ke-toan/etax-mobile/cac-nhom-chuc-nang-etax-mobile.html) mô tả nộp và tra cứu thuế, nghĩa vụ, thông báo, tờ khai gợi ý, tra cứu phản ánh đã gửi và công cụ tính. [Hướng dẫn phản ánh](https://vietnamnet.vn/huong-dan-5-buoc-phan-anh-khi-phat-hien-bi-khai-khong-thu-nhap-qua-etax-mobile-2503195.html) nêu cách xem chi tiết và gửi thông tin. | Bài đầu là nguồn thứ ba; chưa dùng tài khoản thật và chưa đối chiếu từng phiên bản. Không cho rằng TaxManager có dữ liệu chính thức hay khẳng định eTax thiếu chức năng nào. |
| TopCV | [Công cụ thuế TNCN](https://www.topcv.vn/tinh-thue-thu-nhap-ca-nhan): trang công khai có lựa chọn kỳ, gross, bảo hiểm, vùng và người phụ thuộc. | Chưa thử tất cả kết quả và tính năng sau đăng nhập; không kết luận thiếu lịch sử. |
| Truzand | [Công cụ PIT](https://truzand.com/personal-income-tax/): đã mở chế độ annual, có lương × tháng hoặc tổng năm, khoản thưởng, khấu trừ và người phụ thuộc; có lựa chọn kỳ, hướng dẫn và căn cứ. | Quan sát đầu vào, chưa kiểm phép tính/nguồn pháp lý và chưa thử hồ sơ hay kịch bản. Tính năm, tiền thưởng và khấu trừ không phải điểm mới tự thân. |
| IRS | [Tax Withholding Estimator](https://www.irs.gov/individuals/tax-withholding-estimator) mô tả chuẩn bị chứng từ, thu nhập và thông tin liên quan, kết quả giúp điều chỉnh khấu trừ. | Công cụ Mỹ: tham khảo hành trình, không áp dụng quy định sang Việt Nam. |
| Chatbot | Phù hợp hỏi một lần và giải thích mở theo câu hỏi người dùng. | Chưa có benchmark so sánh thực tế với một chatbot cụ thể; không giả định chatbot không lưu/không tính được. |

Nhu cầu thực tế có dấu hiệu: [VnExpress 13/05/2026](https://vnexpress.net/rac-roi-vi-no-thue-tren-troi-roi-xuong-5073185.html) thuật lại người thấy thu nhập lạ, đã liên hệ/phản ánh nhưng gặp khó khăn; là câu chuyện cá nhân, không đo tần suất. eTax đã có kênh phản ánh, không gọi đó là khoảng trống đã chứng minh. Những câu hỏi kiến thức của sinh viên có thể được chatbot hoặc bài viết giải quyết nhanh; không suy thành nhu cầu phần mềm.

## Có sẵn trong TaxManager

README, `docs/product-roadmap.md`, `docs/design/forecast-scenarios.md`, `docs/design/forecast-reconciliation.md` và code Core: hồ sơ 2026, lương theo giai đoạn và ngoại lệ, khấu trừ theo tháng cùng trạng thái/nguồn, tính năm và lịch sử, báo cáo, thử một khoản thưởng giả định, đối chiếu thủ công gross/bảo hiểm/khấu trừ với một nguồn và cùng kỳ. Kịch bản và phép đối chiếu chưa lưu. Giao diện một nơi trả lương; mô hình `ForecastMonth` chỉ có một số khấu trừ mỗi tháng. Catalog được kiểm kê Unverified; bản demo local dữ liệu giả. Không có cơ sở từ các tài liệu trên để nhận định đã tích hợp eTax chính thức, hỗ trợ mọi thu nhập hay sẵn sàng công khai.

## Đề xuất trải nghiệm có thể nổi bật — giả thuyết để thử

1. **Từ thay đổi lương đến lý do kết quả đổi.** Nhập mức nền một lần, sửa tháng thay đổi, thêm thưởng giả định và xem cùng ngữ cảnh: đầu vào thay đổi gì, nghĩa vụ năm thay đổi bao nhiêu, phần nào là giả định. Thưởng thêm đã có; so sánh nguyên nhân giữa snapshot/lương thay đổi chưa chứng minh có, phải thiết kế và kiểm tra. Không nói sản phẩm khác không có.
2. **Truy từ số tổng đến khoản góp thành số đó.** Kết quả hiển thị khấu trừ thực tế theo từng tháng/nguồn, tách dự kiến và thiếu; tỷ lệ so với thuế năm ước tính chỉ là so sánh, không là xác nhận đã nộp hay hoàn thành. Tổng, tháng, nguồn đã có; tỷ lệ và tương tác là đề xuất mới. Chưa chứng minh người dùng sẽ chịu nhập liệu.
3. **Đối chiếu rõ chỗ chưa khớp, không phán quyết.** Từ hồ sơ chuyển sang một phép so cùng chỉ tiêu/kỳ với số từ công ty hay eTax, hiện nguồn, dấu chênh lệch và phần thiếu. Đã có nhập tay không lưu; có thể thử cải thiện cách tiếp cận/đọc kết quả trước khi cân nhắc lưu nhiều nguồn. eTax đã cho xem và phản ánh; đây không phải tính năng phản ánh độc quyền.

Ưu tiên kiểm 1–2 trước vì dùng nền hiện có; 3 là chức năng nền sẵn có để đánh giá nhu cầu. Hướng xuất cảnh tạm dừng: chatbot giải thích được, eTax/nguồn nhà nước phù hợp kiểm tình trạng chính thức, TaxManager không nên tự khẳng định an toàn.

## Chuẩn kỹ thuật và UX làm nền

- Luật theo đúng kỳ, nguồn và trạng thái xác minh; giữ snapshot cho kết quả cũ. Không tự kích hoạt luật chỉ vì tìm thấy văn bản hoặc gắn nhãn chính thức.
- Kết quả ước tính tách khỏi tình trạng nộp/hoàn chính thức; Actual là người dùng khai, không mặc nhiên xác minh; thiếu khác 0, tỷ lệ vượt 100% không tự suy hoàn thuế, mẫu số 0 thì không chia.
- Giữ các ranh giới Core tính toán, Data lưu/snapshot, Web nhập và hiển thị. Tác vụ phát triển mới phải định nghĩa hành vi/kiểm thử và model dữ liệu khi cần, không nhúng tính thuế vào CSS/JS hoặc để UI là nguồn sự thật.
- Theo `docs/process/ui-review.md`: ưu tiên thao tác cụ thể, bàn phím, contrast, mobile, lỗi gần trường, giữ dữ liệu. Màu xanh đậm người dùng chọn, không lạm dụng thẻ đồng dạng, viền bo, hiệu ứng phát sáng hoặc animation trang trí. Inter và palette cũ đã được người dùng cho phép xem lại; phải xem mẫu thật trước chốt.
- Prototype, ảnh, kiểm HTTP và Bint review là các loại bằng chứng khác nhau. Không gọi checklist hay test xanh là nghiệm thu UX. Đợt 0 còn finding và attribution ngoài phạm vi chưa xử lý.

## Thử nghiệm nhỏ trước khi mở rộng

Với 3–5 người làm công ăn lương sẵn lòng thử, dùng dữ liệu giả cho ba tác vụ: (a) nhập lương ổn định, tăng lương và một khoản thưởng; (b) giải thích số khấu trừ thực tế gồm những tháng nào; (c) đối chiếu cùng kỳ với chứng từ giả. Cho họ làm bằng công cụ họ thường dùng rồi thử TaxManager; ghi bước, thời gian, nhầm lẫn, phần phải nhập lại và hỏi có muốn quay lại hay không. Đây là kế hoạch, không phải kết quả hay mẫu đại diện. Tạm hoãn yêu cầu dữ liệu thật và phát hành công khai cho đến khi có thiết kế, review và điều kiện bảo vệ dữ liệu.

## Hướng đã thống nhất và bảo mật, phân quyền

Người dùng chốt 08/12/2026: ưu tiên dự án học tập với UI/UX có chủ đích, luồng hợp lý, logic và thiết kế hệ thống tốt; đồng thời thử hai trải nghiệm “hiểu thay đổi thuế năm” và “truy ngược số tổng đến từng khoản”. Đối chiếu cùng kỳ là khả năng đã có, cần cải thiện UX theo nhu cầu. Các giả thuyết giá trị và mẫu giao diện cụ thể vẫn cần người dùng xem và kiểm thử; chốt hướng không đồng nghĩa chấp nhận các mẫu cũ, kết quả tính chưa xác minh, finding Bint hay phát hành.

Bảo mật/quyền riêng tư là yêu cầu xuyên suốt, không chỉ là một màn đăng nhập. Baseline đề xuất cho bản cá nhân: mặc định mỗi tài khoản chỉ đọc/sửa/xuất/xóa dữ liệu của mình; mọi route, truy vấn, báo cáo, lịch sử, sao lưu và khôi phục kiểm quyền ở máy chủ; không suy quyền từ việc ẩn nút hay ID khó đoán. Chỉ tạo vai trò cộng tác/quản trị và chia sẻ nếu nhu cầu được xác định; quyền quản trị vận hành không mặc nhiên là quyền đọc số thuế người dùng.

Theo `docs/design/local-accounts.md`, bản local synthetic đã có kho và khóa riêng theo tài khoản; các chức năng tài khoản, sao lưu và xóa được mô tả theo từng mốc trong `docs/product-roadmap.md`. Đây là baseline prototype và các kết quả ở phạm vi được báo cáo, không phải kết luận đã an toàn khi dùng dữ liệu thật. Trước thử nghiệm công khai cần thiết kế và review độc lập: định danh, phiên và khôi phục tài khoản; quyền đối tượng và cách ly người dùng; mã hóa và vòng đời khóa; nhật ký không lộ dữ liệu thuế; xuất/xóa và phạm vi bản sao; bảo vệ giao tiếp, hạ tầng, backup và khôi phục. Nếu chuyển sang kho dùng chung, phải thiết kế ownership và kiểm thử quyền chéo, không giả định tính cách ly theo kho riêng tự bảo toàn.

Không thu mật khẩu/OTP eTax, không gửi dữ liệu thuế tới chatbot hay analytics theo mặc định. Bất kỳ tích hợp, chia sẻ, lưu chứng từ hoặc dùng dữ liệu thật nào đều cần yêu cầu, thiết kế và kiểm thử riêng. Hướng này bổ sung cho kế hoạch bảo mật hiện có, không thay thế RF10/RF11 hoặc xác nhận các cổng đã đạt.
