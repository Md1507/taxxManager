# Nghiên cứu anti-slop và đề xuất mẫu Đ0

**Đề xuất để người dùng xem, chưa phải mẫu được duyệt.** Người dùng nhận xét giao diện hiện tại vẫn mang cảm giác do AI tạo ra, dù đã cải thiện. Mục tiêu là giúp người dùng nhập và đối chiếu thuế dễ hơn, không tạo hình thức lạ để chứng minh tính độc đáo. Giữ Inter, 12 màu, cách ghi tiền, dữ liệu và nghiệp vụ hiện có. Báo cáo này không thay cho việc kiểm giao diện trên ứng dụng và không đóng các phát hiện .13/.14.

## Nguồn và độ tin cậy

Các nguồn dưới đây đã được người điều phối đọc qua HTTP/Algolia ngày 08/12/2026. Báo cáo này sử dụng kết quả được bàn giao, chưa truy cập lại từng trang. Bình luận phản ánh kinh nghiệm cá nhân, không phải nghiên cứu người dùng TaxManager. Các liên kết dẫn đến bài viết và thảo luận để người duyệt có thể kiểm tra:

1. [Impeccable Style trên Hacker News](https://news.ycombinator.com/item?id=46587284): lelandfe, comment 46632632, nhận xét cách làm gọn bản minh họa khiến phần giới thiệu tiếp thị lớn hơn biểu mẫu; b450, 46635642, cảnh báo thay một kiểu chung bằng chữ serif và nền giấy da khác có thể làm nội dung khó đọc hơn. Đây là phản biện demo thời điểm đó, không chứng minh phiên bản hiện tại lỗi.
2. [Hallmark trên Hacker News](https://news.ycombinator.com/item?id=49058547): mstkllah, 49059235, ghi nhận tính nhất quán và khả năng tiếp cận, nhưng cảnh báo các mẫu dễ giống nhau khi hướng thiết kế mơ hồ; ý kiến 49059338 nhấn mạnh việc định hướng và chỉnh sửa qua nhiều lượt. Là ý kiến kinh nghiệm, không phải kết quả thử nghiệm có đối chứng.
3. [Thảo luận về mẫu tham khảo](https://news.ycombinator.com/item?id=48601647): minimaxir, 48601971, khuyên đưa ra mẫu tham khảo rõ ràng và nói điều mình muốn tránh. [Thảo luận về dấu hiệu AI](https://news.ycombinator.com/item?id=47864393): simonw, 47864651, lưu ý đặc điểm thị giác không xác định cách sản phẩm được tạo. Bài [Design Slop](https://www.adriankrebs.ch/blog/design-slop/) cũng thừa nhận có thể nhận diện nhầm; một đặc điểm đơn lẻ không chứng minh sản phẩm do AI tạo.
4. [Quy trình tham chiếu cho landing page](https://raduan.xyz/blog/claude-code-for-landing) gom mẫu tham khảo, thiết lập hệ thống rồi sửa từng phần. Chỉ mượn cách đưa ví dụ và lặp theo từng khu vực; bối cảnh trang giới thiệu không chứng minh cách này hiệu quả với biểu mẫu thuế. [Bài về website gradient](https://prg.sh/ramblings/Why-Your-AI-Keeps-Building-the-Same-Purple-Gradient-Website) gợi ý đặt giới hạn và dùng mẫu tham khảo; không lấy lời khuyên cấm Inter, đổi font cực đoan, gradient hoặc motion làm yêu cầu TaxManager. Không suy ra nguyên nhân từ dữ liệu huấn luyện hay tự gán số đo hiệu quả cho các ý kiến này.
5. Hallmark 2.0.0 trong skill cục bộ: Floor/Reflex/Finish và phạm vi app; [Impeccable commit 900b47e](https://github.com/pbakaus/impeccable/tree/900b47e87d306230cf36efdabb8324bc9a5eb68a) đã được người điều phối đối chiếu các tài liệu audit, critique, critique-rubric, craft-floor, mode-operate. Sàn kỹ thuật và Operate hỗ trợ kiểm điều khiển, điều hướng và mật độ nội dung; không tự chọn hướng hay chứng nhận mẫu đẹp. Quy trình dự án đã điều chỉnh chúng cho ứng dụng.
6. GOV.UK Design System: [table](https://design-system.service.gov.uk/components/table/) dùng bảng để so sánh hàng/cột, tiêu đề cột rõ và số căn phải; [summary list](https://design-system.service.gov.uk/components/summary-list/) dùng nhãn–giá trị cho thông tin chính và hành động có ngữ cảnh; [check answers](https://design-system.service.gov.uk/patterns/check-answers/) cho thấy dữ liệu và hệ quả trước giao dịch. Đây là hướng dẫn thiết kế dịch vụ công, **không phải căn cứ pháp lý thuế Việt Nam**. Không biến dữ liệu dạng bảng thành `dl`, không thêm màn xác nhận hay ô chọn cho Xem trước/Lưu và không mô tả dự báo như nộp tờ khai.

Reddit `search.json` và Bluesky public search từng trả HTTP 403; không coi là đã đọc. Địa chỉ hướng dẫn nhập liệu từng trả 404 nên không trích. Không đánh đồng ý kiến cộng đồng, công cụ lint và bằng chứng kiểm người dùng thật.

## Chắt lọc theo công việc thuế

| Nguồn / nhận xét | Tác vụ, vấn đề và cơ chế giúp người dùng | Giới hạn hoặc xung đột | Quyết định và phép kiểm |
|---|---|---|---|
| 1, 2, 5: sàn không chọn hướng | Nhập nhiều tháng: ưu tiên ô đang sửa và nút tương ứng, giảm sự cạnh tranh của phần giải thích để trường cần nhập dễ tìm hơn. | Rút lời giải thích không được làm mất hướng dẫn cần thiết hoặc che lỗi. | **Bổ sung:** khi nhận xét, ghi vai trò từng vùng cùng ví dụ nên dùng và cần tránh; so sánh trước và sau bằng cùng bộ dữ liệu và thao tác. Chưa có bằng chứng thời gian thực hiện giảm. |
| 3, 4: mẫu tham khảo và điều cần tránh | Chọn lần tính: ảnh lịch sử đang mở chi tiết và kết quả năm có dữ liệu cho thấy điều cần giữ; ảnh lỗi thông tin kỹ thuật nhô sang phải là ví dụ cần tránh. | Ảnh là một trạng thái và kích thước màn hình, không chứng minh toàn trang. | **Bổ sung gọn:** gắn ví dụ với tác vụ và chỉ rõ thông tin nào còn tra được; không áp một phong cách từ ảnh tham chiếu. Kiểm trên giao diện đang chạy và bàn phím. |
| 3: một đặc điểm không chứng minh AI | Đọc số và trạng thái: bảng, các hàng giống nhau và điều khiển quen thuộc hỗ trợ đối chiếu. | Đổi điều khiển chỉ để “khác mẫu AI” có thể khiến giao diện khó làm quen và khó tiếp cận hơn. | **Không áp dụng** phép thử đổi tên ứng dụng như tiêu chí bắt buộc về sự mới lạ; chỉ hỏi thông tin thuế đã được ưu tiên đúng chưa. Không quy lỗi AI từ màu, phông chữ hay một đặc điểm đơn lẻ. |
| 5: Operate và Floor | Nhập số, nhận biết focus, điều hướng và trạng thái cần ổn định. | Công cụ quét và bảng đánh giá không chứng minh nội dung hữu ích hay theme được duyệt; kết quả quét tĩnh có thể nhận diện nhầm. | **Đã có:** ui-review bước 2–3 và sàn b-ui; giữ kiểm trên ứng dụng và đo tương phản, không thêm checklist lint trùng. |
| 6: table | Đối chiếu 12 tháng cần giữ tháng và chỉ tiêu cùng hàng/cột, số căn phải để dò chênh lệch. | Màn hình hẹp có thể dùng tổ chức theo tháng, nhưng phải giữ nhãn–giá trị và trạng thái; không cắt thông tin. | **Đã có:** feedback bảng tháng, cần kiểm thao tác và toàn bộ trạng thái ở kích thước đã yêu cầu. |
| 6: summary list | Xem nguồn, ngày nhập, phiên bản dữ liệu: cặp nhãn–giá trị giúp tra cứu thay chuỗi dấu phân cách. | Không dùng danh sách định nghĩa thay bảng so sánh; nguồn/chưa xác minh và giới hạn cần quyết định không được giấu cùng mã kỹ thuật. | **Đã có:** cách trình bày thông tin kỹ thuật trong ui-review; kiểm GUID đủ và đọc được khi mở chi tiết. |
| 6: check answers | Trước Xem trước/Lưu cần biết hành động làm gì và dữ liệu còn thiếu. | Forecast không phải giao dịch nộp thuế. Màn xác nhận mới làm chậm và đổi luồng. | **Chỉ giữ nguyên tắc:** dùng tên hành động rõ, thông tin quyết định gần kết quả; **không áp dụng** màn xác nhận mới. Kiểm Enter vẫn mở bản xem trước và bản nháp được giữ nguyên. |
| 1, 4: thay mẫu AI bằng phong cách khác | Hiển thị nghĩa vụ, thiếu khác 0, Thực tế/Dự kiến/Giả định và nguồn phải dễ đọc trên nền thực. | Tiêu đề quảng bá lớn, phông chữ lạ hay trang trí có thể lấn thông tin và trái lựa chọn người dùng. | **Không áp dụng:** đổi bảng màu hoặc Inter, hay ép giao diện phải lạ. Kiểm độ tương phản, phân cấp và tác vụ; quyết định thẩm mỹ thuộc người dùng. |

## Đề xuất cụ thể cho mẫu — chưa triển khai

Đây là sơ đồ thông tin, không mô phỏng pixel; các số dưới đây chỉ là dữ liệu giả đã ghi trong báo cáo QA. Các vùng và khoảng trắng cần được thiết kế thành mẫu thật để đánh giá ở kích thước thu nhỏ lẫn khi thao tác. Giữ điều hướng, tên/ID trường, handler, hook và cấu trúc ngữ nghĩa hiện có.

### Hồ sơ: chọn đúng công việc

Giữ tên hồ sơ là điểm mở, năm, cập nhật và trạng thái ngay cạnh trong một hàng trên máy tính; trên điện thoại xếp tên → năm/ngày → trạng thái và Đổi tên. Ví dụ: `Mẫu synthetic đợt 0` / `Năm 2026` / `Thiếu dữ liệu`. Không thêm dòng mô tả chung cạnh từng hồ sơ hoặc một khung lồng để chứa ngày. Phép thử: người dùng tìm đúng hồ sơ, thấy chưa đủ dữ liệu và mở/đổi tên bằng bàn phím; không suy việc nhìn gọn là đã thao tác được.

### Màn nhập liệu: nhập trước, giải thích đúng lúc

Ảnh màn nhập liệu ở 390 px hiện cho thấy ô gross và nhãn rõ, nhưng ba đoạn gross/net chiếm chiều cao lớn trước trường tiếp theo. Đề xuất giữ trình tự các trường và hai đoạn gross/net cùng hướng dẫn xác định gross như feedback đã duyệt; giảm cạnh tranh thị giác bằng bề rộng đọc, cấp chữ phụ và khoảng cách theo nhóm, không chèn thêm khung hay nền. Không tự giấu hoặc xóa đoạn được yêu cầu. Ví dụ nhãn `Lương gross mỗi tháng (đồng)` và giá trị `30.000.000 đ`; lỗi chỉ xuất hiện cạnh ô khi thực sự có lỗi. Nút **Xem trước** vẫn là nút gửi mặc định, các nút bỏ giai đoạn giữ riêng và bản nháp không bị mất.

### Tháng: đối chiếu theo tháng và sửa ngoại lệ

Trên máy tính, dùng bảng có tiêu đề cột rõ và số căn phải. Trên điện thoại, mỗi tháng có bốn cặp nhãn–giá trị; cuối tháng đặt **Xem chi tiết** và **Sửa** theo phương án đã duyệt. Ví dụ `Khấu trừ — Chưa nhập` khác `Khấu trừ — 0 đ`; `Dự kiến` và `Giả định` hiện chữ cạnh giá trị liên quan. Giữ đầy đủ trạng thái cho trợ năng và chi tiết, kể cả khi giảm lặp nhãn Thực tế trên màn hình. Không chỉ dùng màu để biểu thị dữ liệu thiếu.

### Lịch sử và kết quả năm: chọn lần tính rồi hiểu kết quả

Mỗi bản ghi dẫn bằng `Năm 2026`, thời điểm, `Nghĩa vụ thuế: 11.400.000 đ` và hai độ phủ có nhãn; hành động **Mở lần tính** gọn. `Chi tiết lần tính` mở ngay dưới bản ghi. Mã lần tính dài nằm ở hàng riêng; phiên bản dữ liệu và phiên bản luật được ghi rõ để tra cứu. Giữ nguyên toàn bộ mã, không đặt phần mở rộng cao và hẹp trong cột Thao tác hoặc biến thông tin thành nhãn giống nút.

Kết quả năm theo thứ tự: **nghĩa vụ ước tính** → cảnh báo nguồn chưa xác minh và giới hạn liên quan → độ phủ nghĩa vụ và khấu trừ riêng → thu nhập/giảm trừ/khấu trừ → giải thích và căn cứ có thể tra. Ví dụ thông tin quyết định `Khấu trừ tháng 12: Chưa nhập`; không biến thành `0 đ`, không gộp hai độ phủ thành một con số. Ngày nhập, nguồn, bản dữ liệu đã lưu và căn cứ vẫn tra được; bậc thuế khác nguồn phải giữ ánh xạ khoảng thu nhập/thuế suất với từng nguồn [k:01M8GWYZCSBZ4SA10T7WQ0HMJN]. Không tuyên bố nguồn đã thẩm định. Một trạng thái hiển thị chỉ là thông tin, không có nền/viền gợi hành động nếu không tương tác.

## Điều cần người dùng quyết định và giới hạn

- Cách giảm trọng lượng ba đoạn gross/net mà vẫn giữ nội dung đã duyệt; nên kiểm mẫu có nội dung dài ở 320/390 trước khi chọn.
- Mật độ hàng hồ sơ, bảng tháng và độ nổi hai nhóm độ phủ; giữ cách nào dễ dò nhất khi có dữ liệu thật và thiếu.
- Cách nhấn cảnh báo và trình bày chi tiết kết quả năm và lịch sử: nhìn rõ tại điểm quyết định, không thêm panel trang trí hoặc giấu thông tin nguồn gốc.

## Ví dụ biên tập trên giao diện

Đã rà danh sách hồ sơ, màn nhập Forecast, chi tiết tháng và lịch sử/kết quả năm.
Các nhãn ngắn, đoạn giải thích gross/net đã duyệt và cảnh báo nguồn chưa xác minh
được giữ nguyên. Bốn câu dưới đây đã được sửa trong mã, chưa được coi là nghiệm
thu thị giác:

- Lịch sử: “Demo dữ liệu giả. Mỗi kết quả giữ bản dữ liệu và căn cứ tại lần tính. Xóa hồ sơ hiện hành vẫn giữ các kết quả này.” → “Đây là dữ liệu giả dùng cho bản demo. Mỗi kết quả lưu lại dữ liệu và căn cứ tại thời điểm tính. Các kết quả này vẫn được giữ khi xóa hồ sơ hiện hành.” Chủ thể và thời điểm được nói rõ hơn; vẫn giữ thông tin về dữ liệu giả và lịch sử sau khi xóa hồ sơ.
- Kết quả năm: “Kết quả tham khảo, dữ liệu giả; tính lúc … từ bản dữ liệu …” → “Kết quả tham khảo từ dữ liệu giả, được tính lúc … từ bản dữ liệu …”. Câu liền mạch hơn, vẫn giữ thời điểm, múi giờ và phiên bản dữ liệu.
- Độ phủ khấu trừ: “Độ phủ khấu trừ: … tháng đã nhập; … tháng có khấu trừ thực tế. Khấu trừ được theo dõi riêng với nghĩa vụ.” → “Đã nhập khấu trừ cho … tháng, trong đó … tháng là khấu trừ thực tế. Độ phủ khấu trừ được theo dõi riêng với độ phủ nghĩa vụ.” Hai số và sự phân biệt với độ phủ nghĩa vụ vẫn còn.
- Chi tiết tháng: “Thuế năm được tính riêng từ tổng thu nhập và giảm trừ cả năm; không cộng thuế 12 tháng để thay nghĩa vụ năm.” → “Thuế năm được tính riêng từ tổng thu nhập và các khoản giảm trừ của cả năm. Không cộng thuế của 12 tháng để thay cho nghĩa vụ thuế năm.” Tách hai ý để dễ đọc, không đổi cách tính.

Lượt biên tập sửa ba tệp giao diện `ForecastAnnualHistory.cshtml`,
`ForecastMonth.cshtml`, `Shared/_AnnualResult.cshtml`, cùng phần mới trong
`ui-review.md`, `ui-review-template.md`, `ui-feedback.md` và báo cáo này. Không
đổi nội dung được trích dẫn nguyên văn từ nguồn hay thay các đoạn gross/net đã duyệt.

Đã xem ứng dụng qua Orca tại 390 × 844 CSS px với kho dữ liệu giả
`03a97206c1704c39a6af6cc31a8ee52c`, hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`,
bản dữ liệu 1 và kết quả năm `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`. Build từ cây
hiện tại tại HEAD `a6e6617` với các sửa đổi chưa commit nêu trên; SHA-256 Web DLL
`44451242747E5C9CFFE80AA435C97728EABFFDC85B820DAB5F2EDDB7CF78626E`. Ảnh sau:
[lịch sử](ui-theme-d0/2026-12-08-van-phong-history-390.png),
[kết quả năm](ui-theme-d0/2026-12-08-van-phong-annual-390.png),
[chi tiết tháng](ui-theme-d0/2026-12-08-van-phong-month-390.png). Ở ảnh năm và
tháng, nguồn chưa xác minh và giới hạn vẫn có mặt trong phần đã xem; ảnh không
chứng minh toàn trang, các kích thước khác hay thao tác bàn phím. Cuộn đến câu ở
tháng bằng DOM, không gọi đó là kiểm bàn phím. Tab và host riêng đã đóng.

Kiểm tra mục tiêu đóng băng qua 13/13; nhóm `AnnualHistoryPresentationBlackBoxTests`,
`AnnualSavedProfileBlackBoxTests`, `ForecastMonthHttpTests` qua 48/48. Sàn b-ui
quét ba bản sao nguyên byte có đuôi `.html` vì bộ lọc không nhận `.cshtml`: các
luật tự động đều 0 ứng viên, các luật chỉ đọc vẫn phải kiểm thủ công; đây là quét
nguồn Razor, không phải render. Lần chạy Git Bash trong sandbox lỗi
`CreateFileMapping ... Win32 error 5`; chạy lại ngoài sandbox thành công. Hallmark
sloplint trên bản sao annual báo 3 FAIL, 1 REFLEX, 1 WARN: dấu gạch ở khoảng ngày
có nghĩa, thiếu `:focus-visible`/`:active` vì partial không chứa stylesheet, và
quy tắc `overflow-x: clip` xung đột với yêu cầu dự án; cảnh báo dấu nháy là mã
Razor. Các kết quả này không chứng minh giao diện đạt hoặc lỗi focus. Detector
Impeccable chưa chạy; dùng rubric của quy trình, không báo detector đạt.

Mẫu mới, ảnh trước/sau cùng bộ dữ liệu, zoom trình duyệt 200%, bàn phím, chế độ tắt JavaScript, lỗi và dữ liệu thiếu, tương phản và số đếm/48 trạng thái vẫn cần hoàn thành theo phiếu. Báo cáo QA lượt trước ghi cụ thể bằng chứng hiện có; không gọi tài liệu này là kết quả kiểm UI. Verify và goal gần nhất xanh, benchmark cũ AC-5 444,47 → 458,60 ms, nhưng không thay các phép kiểm đó. Phát hiện .14 vẫn mở: ba tài liệu ngoài phạm vi xuất hiện trong commit tổ tiên nhưng diff Bint vẫn quy cho phiếu. Không sửa trạng thái, phạm vi hay tài liệu để che việc này. Đợt 1–4 chưa triển khai theo phiếu này.
