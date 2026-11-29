# Hoàn thiện TaxManager thành sản phẩm quản lý thuế dùng được lâu dài

Ngày 29/11/2026. **Kế hoạch bổ sung theo yêu cầu người dùng, chưa triển khai các chức năng mới hoặc cấp quyền vận hành dữ liệu thật.** Đây là chặng cuối sau redesign/theme trong `2026-11-29-ui-ux-redesign-plan.md`; mỗi phần việc dưới đây có thể thành một tác vụ riêng.

## 1. Đánh giá UI và phạm vi sản phẩm

UI hiện tại đã giúp truy cập và thực hiện nhiều chức năng, nhưng chưa có bằng chứng đủ để gọi là tối ưu cho người dùng. Rà code/ảnh cho thấy điều hướng trộn phạm vi ứng dụng với phần của form, bảng tháng ở sâu, thanh thao tác che nội dung mobile và thông tin cần đánh giá kết quả nằm trong disclosure. Các phép đo cụ thể nằm ở báo cáo redesign. Chưa có thử tác vụ với người dùng mục tiêu để xác nhận mức dễ dùng.

Cảm giác sidebar trống còn phản ánh một khoảng trống nghiệp vụ: đã có nhập, tính, xuất và đối chiếu thử; chưa có một vòng công việc liền mạch để biết cần bổ sung gì, tiếp tục xử lý chênh lệch và kết thúc rà soát năm. Bổ sung menu chỉ có ý nghĩa khi đích đến có dữ liệu và hành động thực.

Đích đầu tiên: **sản phẩm theo dõi và dự báo thuế TNCN từ lương cho cá nhân trong phạm vi engine đã hỗ trợ**. Hoàn thiện vòng cập nhật tháng → rà dữ liệu/nguồn → đối chiếu → rà soát năm → giữ và mở lại hồ sơ. Không cam kết hỗ trợ mọi loại thu nhập, tự nộp tờ khai hoặc xác nhận đủ điều kiện pháp lý.

Hai mốc nghiệm thu độc lập:

- **Hoàn thiện sản phẩm trong môi trường thử:** luồng có ích, số liệu nhất quán, dữ liệu synthetic, người dùng thử hoàn thành được tác vụ.
- **Sẵn sàng vận hành dữ liệu thật:** thêm kiến trúc host/storage/key, quyền riêng tư, kiểm bảo mật, backup/restore và vận hành đạt cổng riêng. Đạt mốc thứ nhất không tự đạt mốc thứ hai.

## 2. Điểm xuất phát đã kiểm tra

| Bằng chứng hiện tại | Hệ quả đối với kế hoạch |
|---|---|
| `_Layout.cshtml:27–37`: 6 đích khi chưa mở hồ sơ, 9 khi có ID; ba mục là fragment trong Forecast. | Thiết kế IA theo công việc và ngữ cảnh; không đặt mục tiêu thêm số lượng menu. |
| `ForecastProfiles.cshtml:19`: tên dòng cố định Hồ sơ năm 2026; forecast chỉ hỗ trợ hồ sơ năm 2026. | Cần phân biệt hồ sơ bằng thông tin có nghĩa; không dựng năm khác hoặc số liệu giả. |
| `workspace.js:323–342`: đã có dirty state và beforeunload; PageModel có revision/draft token. | Giữ cơ chế hiện có; kiểm lỗi nhiều tab, hết phiên và khôi phục nhập liệu thay vì mặc định viết lại. |
| `docs/design/forecast-reconciliation.md:3–14`: đối chiếu không lưu, không nhận file hoặc tài khoản eTax. | Lưu nguồn/kết quả/chênh lệch là tính năng mới; phải thiết kế persistence, quyền và lifecycle. |
| `docs/product-roadmap.md`, mục phạm vi: metadata nguồn đã có, chưa lưu file gốc; phụ thuộc mới có số lượng theo giai đoạn. | Làm danh mục chứng từ trước; upload file và hồ sơ từng người là các tác vụ riêng, có điều kiện. |
| `docs/design/forecast-report.md:12`: checklist chỉ kiểm dữ liệu. | Quy trình cuối năm phải phân biệt đã rà dữ liệu với đủ điều kiện quyết toán/nộp tờ khai. |
| `DemoApplication.cs:30–36`: chặn ngoài Development/SyntheticDemo, chỉ loopback, logging providers bị xóa, Data Protection ephemeral. | Chưa có host vận hành thật; cần kiến trúc riêng. Không tháo guard demo để deploy. |
| `docs/design/account-sign-in-options.md`: Google, email recovery, passkey, mã dự phòng và TOTP đã có trong synthetic; một số thiết bị/dịch vụ thật chưa nghiệm thu. | Tái sử dụng và kiểm luồng thật; không lập lại tính năng tài khoản như thể chưa có. |
| Không có `.github/workflows` trong workspace khi rà. | Cần kiểm CI thực tế và bổ sung pipeline nếu chưa có ở hệ thống khác; tài liệu nói sẽ có CI không phải bằng chứng đang chạy. |

Các nhận xét trên là hiện trạng hoặc giới hạn được ghi nhận, không phải kết quả audit bảo mật đầy đủ. Inventory tài khoản trong báo cáo UI trước là snapshot cũ; trước triển khai phải cập nhật danh mục route/state theo mã mới, gồm cả khôi phục và 2FA.

## 3. Nguyên tắc tổ chức sản phẩm

- Đầu trang luôn nhận ra hồ sơ/năm/revision đang dùng. Điều hướng ứng dụng tách khỏi các công việc của hồ sơ đang mở; cùng tên và thứ tự trên desktop/mobile.
- Tổng quan trả lời ba câu: dữ liệu đang ở đâu, việc nào cần làm, bấm đâu để tiếp tục. Chỉ dùng số và việc suy ra được; không thêm biểu đồ hoặc tiến độ phần trăm thiếu định nghĩa.
- Thu nhập, giảm trừ, nguồn và kết quả là các đối tượng có kỳ, trạng thái và nguồn gốc. Không biến nhãn trạng thái dữ liệu thành chứng nhận pháp lý.
- Phân biệt bản nhập chưa lưu, bản lưu, bản đã rà và bản kết quả tính. Xem trước/đối chiếu không âm thầm lưu, sửa hoặc xác nhận số liệu gốc.
- Ghi chú một lần đúng chỗ; lỗi cạnh ô; thông tin để quyết định luôn thấy. Giữ quy tắc hyperlink/nút, focus và bố cục đăng nhập đã được người dùng chọn: mật khẩu trước, Google/passkey dưới form.
- Chỉ hiển thị mục menu khi có chức năng. Search/filter/pagination chỉ thêm khi dữ liệu và thử tác vụ chứng minh cần; không tạo màn CRUD rỗng cho đầy sidebar.
- Giữ phạm vi một nơi trả lương/năm được hỗ trợ đến khi có tác vụ mở rộng engine/catalog riêng. Tên hồ sơ hoặc thay năm trên UI không tự tạo năng lực tính mới.

## 4. Các phần việc độc lập và tiêu chí hoàn thành

Ưu tiên **A**: cần cho vòng quản lý đầu tiên; **B**: nâng chiều sâu theo nhu cầu được kiểm chứng; **V**: điều kiện trước vận hành dữ liệu thật. Đây là ID kế hoạch, chưa phải phiếu Bint đã tạo hoặc đã done.

| ID | Ưu tiên | Phần việc / đầu ra | Hoàn thành khi | Phụ thuộc |
|---|---|---|---|---|
| RF00 | A | Chốt người dùng, phạm vi phát hành, sơ đồ tác vụ và trạng thái; cập nhật inventory route/state và baseline sau redesign. | Có tình huống bắt đầu năm, cập nhật tháng, thưởng, thiếu nguồn, khác số và cuối năm; từng trạng thái có dữ liệu/hành động thật; phân biệt đã có với mới. | Redesign 0–4 đạt cổng; khảo sát/đọc code có thể chuẩn bị trước. |
| RF01 | A | Tổng quan công việc theo hồ sơ/năm: tháng/chỉ tiêu thiếu, trạng thái dự kiến/giả định, nguồn thiếu, kết quả cũ và đường tiếp tục. | Bộ đếm khớp dữ liệu đọc cùng revision; bấm tới đúng tháng/ô/vùng; rỗng có một bước bắt đầu; không gọi số liệu đầy đủ là hồ sơ pháp lý đầy đủ. | RF00; bổ sung nguồn việc RF04/05/07 khi chúng được triển khai. |
| RF02 | A | Hồ sơ dễ nhận biết: tên tự đặt, phạm vi/năm hỗ trợ, danh sách có metadata hữu ích; quyết định trường nào thật sự cần thu. | Hai hồ sơ cùng năm phân biệt được, đổi tên không đổi ID/lịch sử; thông tin mới lưu/mở lại/backup/export/xóa đúng phạm vi. Không bắt nhập MST/giấy tờ nếu chưa có chức năng sử dụng chúng. | RF00, RF10A. |
| RF03 | A | Hoàn thiện cập nhật tháng và phục hồi nhập: giữ dirty guard, xử lý nhiều tab/revision cũ, phiên hết hạn và submit lỗi/chậm. Đặc tả bản nháp riêng nếu cần lưu nháp. | Không mất hoặc ghi đè âm thầm dữ liệu; xung đột có cách tiếp tục; retry không tạo bản ghi ngoài ý muốn; draft không bị coi là dữ liệu thực tế đã lưu. | RF00, RF10A; dùng ngữ cảnh RF02 khi đã có. |
| RF04A | A | Lưu số nguồn và lần đối chiếu: source, kỳ, chỉ tiêu, trạng thái, thời điểm, revision và kết quả so lúc đó. | Mở lại sau restart giữ đúng số/bối cảnh; dữ liệu nguồn và hồ sơ không tự ghi đè nhau; sửa hồ sơ không làm bản đối chiếu cũ tự thay đổi; auth/backup/export/xóa bao phủ bản ghi mới. | RF02, RF10A; đặc tả service và schema riêng. |
| RF04B | A | Theo dõi xử lý chênh lệch: cần kiểm tra/đang xử lý/đã rà, ghi chú lý do và liên kết tới lần đối chiếu. | Trạng thái công việc không đồng nghĩa xác nhận bên nào đúng; có bằng chứng/lý do khi đánh dấu đã rà; thay revision/nguồn mới làm việc cần rà lại đúng phạm vi. | RF04A. |
| RF05A | A | Danh mục nguồn/chứng từ bằng metadata: loại, nơi cung cấp, kỳ, ngày nhận, tham chiếu số liệu, đang thiếu/đã có/đã rà. | Gắn đúng kỳ và số liệu; tìm được nguồn còn thiếu từ tổng quan; không yêu cầu file gốc hoặc giấy tờ nhạy cảm để dùng chức năng cơ bản; dữ liệu mới theo đủ lifecycle. | RF02, RF10A. |
| RF05B | B, V | Kho file chứng từ nếu nhu cầu được xác nhận: upload/download/replace/delete, storage riêng, quyền và retention. | Chốt thay đổi phạm vi đang không giữ file gốc và cập nhật nội dung quyền dữ liệu; hoàn tất thiết kế rủi ro trước upload; file có ownership và biên kích thước/loại; nội dung nguy hiểm không thực thi trong app; storage bảo vệ, tải xuống kiểm quyền; backup/restore/export/xóa thống nhất và được thử. | RF05A, RF10A, RF11A; kiểm RF10B trước dùng thật. |
| RF06 | B | Hồ sơ từng người phụ thuộc và mốc thời gian, phân biệt thông tin tự khai/đăng ký; thiết kế ánh xạ về số lượng engine hỗ trợ. | Không cộng trùng người/khoảng tháng, nguồn và lịch sử còn truy được; bản cũ không bị tính lại theo hồ sơ mới; trường nhạy cảm chỉ thu khi có nhu cầu rõ; chưa xác minh nghiệp vụ thì chưa tự suy quyền giảm trừ. | RF02, RF08, RF10A; quyết định có cần cho đợt đầu qua RF00/RF09. |
| RF07 | A | Quy trình rà soát năm: danh sách việc từ thiếu dữ liệu, nguồn, chênh lệch, thưởng và kết quả; lưu tiến trình công việc gắn revision. | Có đường đi từ việc còn thiếu → sửa → tính lại → báo cáo; thay đổi dữ liệu làm bước liên quan cần rà lại; đánh dấu hoàn tất chỉ là hoàn tất rà dữ liệu trong phạm vi app. | RF01, RF03, RF04B, RF05A, RF08. |
| RF08 | A | Niềm tin và phạm vi kết quả: kỳ/phiên bản luật, nguồn/trạng thái kiểm tra, đầu vào có/thiếu, snapshot và so hai lần tính đã lưu. | Giải thích số đổi do dữ liệu hay luật; không nâng Unverified, không dùng luật sai kỳ hoặc tính lại lịch sử; trường hợp không hỗ trợ có hướng xử lý rõ. Chức năng cập nhật luật AI là tác vụ riêng. | RF00; dùng dịch vụ/catalog/snapshot hiện có, không đổi công thức vì redesign. |
| RF09 | A | Nghiệm thu UX/a11y/thiết bị bằng tác vụ thật; sửa các điểm nghẽn; hướng dẫn khởi đầu ngắn và trợ giúp theo ngữ cảnh. | Đạt tiêu chí mục 6, có bản ghi vấn đề và lần kiểm lại; giữ no-JS, zoom, screenreader, keyboard, tiền vi-VN và bố cục auth đã chọn. | Những phần A trong RF01–08; kiểm từng phần trong lúc triển khai. |
| RF10A | V | Thiết kế ranh giới dữ liệu và threat model cho các phần mới; mapping quyền, mã hóa/khóa, lưu giữ/xóa và phụ thuộc bên thứ ba. | Có quyết định cho từng dữ liệu/đường vào; mỗi yêu cầu an toàn có kiểm tra dự kiến và người chịu trách nhiệm; phần không áp dụng có lý do. | RF00; làm trước các tác vụ ghi thêm dữ liệu. |
| RF10B | V | Kiểm độc lập bảo mật/quyền riêng tư trên bản tích hợp; kiểm các luồng tài khoản hiện có với thiết bị/dịch vụ thật trong môi trường thử thích hợp. | Không còn phát hiện cao/nghiêm trọng chưa xử lý; có ma trận yêu cầu–bằng chứng; kiểm quyền chéo, phiên, CSRF, file nếu có, log và xóa/export. Nội dung dữ liệu thử không bị dùng như thông báo dữ liệu thật đã thẩm định. | RF10A, các chức năng thuộc phạm vi phát hành, RF11A. |
| RF11A | V | Chặng cận cuối: dựng môi trường Vercel Container + Neon PostgreSQL Free, chuyển persistence và quản lý khóa; giữ .NET/Razor. Các phần việc ở mục 7. | Demo vẫn có guard; host vận hành riêng; migration PostgreSQL và quyền sở hữu dữ liệu được kiểm; dữ liệu/khóa bền ngoài TEMP; kiểm được qua restart/redeploy/nhiều instance. | RF10A; thiết kế storage sớm, tích hợp sau RF09; RF05B nếu chọn phải theo kiến trúc này. |
| RF11B | V | Cùng chặng cận cuối: CI, kiểm dung lượng Free, hiệu năng, health/monitoring, backup/restore, rollback và xử lý sự cố. | Đạt mục 7, gồm báo cáo dung lượng và số người có thể mời thử dựa trên số đo; có bằng chứng restore host mới, upgrade/rollback đã thử, cảnh báo quota/chi phí. | RF11A, các chức năng thuộc phạm vi phát hành. |
| RF12 | V | Thử nghiệm giới hạn, chốt mô tả sản phẩm/phạm vi hỗ trợ và nghiệm thu phát hành. | Gói bằng chứng ở mục 8 đầy đủ; chủ sản phẩm duyệt phạm vi/dữ liệu/môi trường cụ thể; còn việc mở được công khai trong release notes. Không triển khai công khai từ việc duyệt plan. | RF09, RF10B, RF11B. |

Các phần B có thể giao sau vòng quản lý đầu tiên. Nếu chưa có kho file hoặc hồ sơ từng người, UI phải nói đúng phạm vi metadata/số lượng; không dựng điểm đến giả. Quyết toán/tờ khai chính thức, nhiều nơi trả lương, nhiều năm, nhập Excel/OCR và nhiều loại thu nhập cần phạm vi/luật/test riêng, không mặc định bắt buộc để kết thúc chặng này.

## 5. Thứ tự giao và phạm vi kỹ thuật

1. **Xác định sản phẩm:** RF00 + thiết kế RF10A; chưa thu thêm dữ liệu chỉ để lấp màn hình.
2. **Vòng sử dụng thường xuyên:** RF02, RF01 bản đầu, RF03. Kiểm tạo/mở/cập nhật/khôi phục trước khi thêm bảng nghiệp vụ mới.
3. **Làm tròn việc quản lý:** RF04A → RF04B; RF05A; RF08; RF07. Sau mỗi phần nối nguồn việc vào RF01, không chờ một đợt dashboard lớn cuối cùng.
4. **Chiều sâu theo nhu cầu:** RF06 và đặc tả RF05B chỉ sau khi chốt nhu cầu. Nếu chọn RF05B trong phạm vi phát hành, tích hợp kho file sau RF11A ở chặng cận cuối rồi kiểm UX bổ sung; bản metadata không phải chờ kho file. Mỗi phần có thể tách tiếp UI/service/schema/lifecycle/kiểm chứng; không gộp hai module vào một migration lớn.
5. **Chứng minh dùng được:** RF09; sửa theo tác vụ quan sát được. Có thể chuẩn bị yêu cầu và ca kiểm kỹ thuật RF11 sớm, nhưng chỉ tích hợp theo phụ thuộc.
6. **Cận cuối — đưa nền tảng lên môi trường triển khai:** RF11A/B theo mục 7; Vercel Container + Neon PostgreSQL Free là hướng đã chọn. Hoàn tất RF05B nếu thuộc phạm vi, kiểm lại RF09 với mọi thay đổi UX và chạy RF10B trên bản tích hợp. Thiết kế/khảo sát nền tảng có thể làm sớm; chuyển lưu trữ và nghiệm thu triển khai nằm ở chặng này.
7. **Cuối — thử nghiệm giới hạn và nghiệm thu phát hành:** RF12 sau RF09, RF10B và RF11B; kiểm luồng trên môi trường đích, chốt nhóm người dùng/dữ liệu/giới hạn. Kế hoạch này không yêu cầu làm RF05B để nghiệm thu bản dùng metadata.

Phạm vi tệp được xác định trong đặc tả của từng RF: UI trong `TaxManager.Web/Pages` và `wwwroot`; nghiệp vụ/lưu trữ mới qua service và model phù hợp trong Core/Data; test tương ứng Web/Data/Core. Bổ sung schema bằng migration mới, giữ byte migration cũ. Không gộp service ghi dữ liệu vào view hoặc dùng ID từ client làm bằng chứng sở hữu.

Đối với dữ liệu mới, từng tác vụ phải kiểm đủ: tạo → đọc → sửa theo revision → mở lại bằng host mới → backup/restore → xuất dữ liệu → ordinary delete/account delete/purge theo hợp đồng tương ứng. Ordinary delete vẫn giữ lịch sử và audit; không thêm cascade để thay quy trình purge. [k:01M85QH0MMV8Y56ZK918ZB7QBV]

Lịch sử tính tiếp tục qua service, đọc snapshot và giữ bản ghi riêng mỗi lần tính lại. [k:01M85R5FV73D0YXHBS25P7X4XA] Lưu/mở lại dữ liệu mã hóa giữ kiểm khóa/sentinel, kể cả truy vấn không có kết quả. [k:01M85QGMTJVNX37D5XYH5161KM]

## 6. Nghiệm thu UX có quan sát

Thử bằng dữ liệu giả với người làm công ăn lương, gồm người chưa quen thuật ngữ thuế và người tự rà số hằng tháng. Dự kiến vòng đầu 5 người để phát hiện điểm nghẽn; đây là ngân sách khảo sát nhỏ, không phải mẫu chứng minh nhu cầu thị trường hoặc tỷ lệ thành công của mọi người dùng. Không tự liên hệ người ngoài; chủ sản phẩm tổ chức tuyển người thử.

| Tác vụ không hướng dẫn chỗ bấm | Kết quả quan sát cần đạt |
|---|---|
| Bắt đầu và chọn đúng hồ sơ/năm | Nhận ra phạm vi, tạo/mở đúng hồ sơ, không nhầm năm hiển thị với năm được hỗ trợ. |
| Nhập lương nền, tăng lương và thưởng | Biết tháng nào bị ảnh hưởng, giữ ngoại lệ, không cộng trùng thưởng đã gồm gross. |
| Cập nhật một tháng từ phiếu lương | Không phải gõ lại các tháng khác; phân biệt trống/0 và actual/planned/assumed. |
| Tìm việc còn thiếu | Từ tổng quan tới đúng chỉ tiêu/nguồn; biết điều gì đang chặn bước tiếp theo. |
| So một số nguồn và xử lý chênh lệch | So đúng chỉ tiêu/kỳ, mở lại lần đối chiếu đã lưu, biết việc nào chưa xử lý. |
| Đọc kết quả năm và một lần tính cũ | Nói đúng số nghĩa vụ khác khấu trừ, biết dữ liệu/nguồn còn giới hạn; nhận ra snapshot cũ. |
| Rà năm và lấy báo cáo | Biết việc đã rà/còn thiếu, chọn đúng CSV hay backup, không hiểu checklist là xác nhận nộp tờ khai. |
| Khôi phục hoặc tiếp tục sau lỗi | Biết bản nào đã lưu, xử lý phiên hết hạn/xung đột mà không ghi đè hoặc mất số âm thầm. |

Ghi completion không gợi ý, thời gian, lần quay lại, lỗi số liệu và cách người dùng hiểu trạng thái. Mục tiêu ban đầu: ít nhất 4/5 người hoàn thành mỗi tác vụ thường xuyên không cần chỉ chỗ bấm; nếu không đạt thì sửa và kiểm lại. Mọi lỗi mất dữ liệu, lộ dữ liệu, mở sai hồ sơ hoặc hiểu nhầm bản xem trước là đã lưu phải xử lý trước phát hành, dù đạt tỷ lệ trên. Chưa có dữ liệu quan sát thì không báo phần trăm cải thiện hoặc gọi UI tối ưu.

Mục tiêu accessibility là WCAG 2.2 AA trên các trang/luồng thuộc phạm vi phát hành. Lập ma trận riêng cho tương phản (1.4.3), reflow (1.4.10), focus (2.4.7/2.4.11), target size (2.5.8), lỗi và ngăn lỗi dữ liệu tài chính (3.3.1/3.3.4), nhập lặp (3.3.7), xác thực dễ tiếp cận (3.3.8). Touch target 44 px là mục tiêu riêng của dự án; không gán đó là ngưỡng AA của mọi control. Kết quả quét tự động phải được bổ sung bằng keyboard, zoom/reflow, screenreader và toàn bộ quy trình. [WCAG 2.2](https://www.w3.org/TR/WCAG22/)

Kiểm desktop/mobile thật, bàn phím ảo, password manager, Google/passkey/TOTP và bản không JS theo chức năng hỗ trợ. Giữ paste/autofill mật khẩu. Đánh giá timeout cùng cách hồi phục nhập liệu và chính sách bảo mật; không hứa giữ token đăng nhập vô thời hạn để giải quyết mất draft. Trợ giúp cần giải thích tình huống, không bổ sung nhiều panel ghi chú hoặc tour dài.

## 7. Điều kiện vận hành như sản phẩm thật

### RF10: an toàn và quyền riêng tư

Chọn mục tiêu kiểm chứng OWASP ASVS 5.0.0 Level 2 và lập applicability matrix theo kiến trúc thực. Mỗi yêu cầu có version/ID, cách kiểm, bằng chứng hoặc lý do không áp dụng; không gọi là đạt ASVS chỉ vì bật 2FA hoặc qua scanner. [OWASP ASVS](https://asvs.owasp.org/)

Rà các ranh giới hiện có và mới: đọc/ghi chéo tài khoản, phiên bị thu hồi, revision, file, export/restore, nguồn hiển thị, CSRF/XSS, giới hạn request và thông báo lỗi không làm lộ tài khoản. Ghi log sự kiện cần điều tra nhưng không ghi tiền, chứng từ, token, OTP, mật khẩu hoặc khóa. Phản hồi hỗ trợ có mã sự cố thay stack trace/dữ liệu người dùng.

Chốt dữ liệu cần thu, mục đích, thời gian giữ, cách người dùng truy cập/xuất/xóa, bản sao còn giữ và bên thứ ba thực sự nhận dữ liệu. Rà nội dung/thủ tục pháp lý phù hợp trước dữ liệu thật; không lấy thông báo synthetic hiện tại thay cho công việc đó. Không gửi số liệu/chứng từ sang AI hoặc dịch vụ analytics mặc định.

### RF11: nền vận hành và khả năng phục hồi

Hướng được người dùng chọn ngày 29/11/2026: **giữ ASP.NET Core Razor Pages, triển khai thử qua Vercel Container Runtime và dùng Neon PostgreSQL Free**. RF11 là chặng cận cuối, trước RF12. Vercel Container hiện beta trên mọi gói; cần kiểm khả năng chạy image .NET, thời gian khởi động, proxy/callback, giới hạn request và điều kiện gói tại lúc triển khai. Nếu không đạt cổng, ghi rõ bằng chứng và đề xuất phương án host khác, không tự viết lại frontend hoặc chuyển gói trả phí. [Vercel Container Runtime](https://vercel.com/docs/functions/runtimes/container)

Theo bảng giá kiểm tra ngày 29/11/2026, Neon Free có 1 GB database/project, 100 CU-hours/project/tháng và tự ngủ sau 5 phút không hoạt động. Đây là hạn mức khởi đầu, chưa chứng minh đủ cho số người dùng cụ thể. Quota dung lượng, compute và truyền dữ liệu phải kiểm độc lập; không lấy dung lượng còn trống làm bằng chứng mọi tài nguyên đều đủ. [Bảng giá Neon](https://neon.com/pricing)

#### Các phần việc của chặng cận cuối

| Phần việc | Phạm vi | Cổng kiểm chứng trước phần tiếp theo |
|---|---|---|
| RF11A.1 — Kiểm nền tảng | Dựng mẫu container .NET trên môi trường thử, xác minh gói Free/điều kiện sử dụng, region và cấu hình kết nối PostgreSQL có TLS/pooling phù hợp. Chốt production entrypoint riêng và cấu hình secrets. | Khởi động, HTTP, static assets, proxy/HTTPS và callback tài khoản hoạt động; đo cold/warm; cấu hình thiếu bị từ chối, giữ guard demo. Chưa đạt thì chưa chuyển dữ liệu. |
| RF11A.2 — PostgreSQL và quyền sở hữu | Chuyển từ SQLite riêng theo tài khoản sang PostgreSQL dùng chung với ownership tường minh và giới hạn quyền ở mọi đường đọc/ghi; giữ Identity hiện có. Thiết kế provider/migration riêng, sửa PRAGMA/trigger/schema inspection và phụ thuộc file. | Test hai tài khoản không đọc/ghi/export/restore/xóa chéo, kể cả ID đoán được, danh sách và truy vấn rỗng; schema tạo mới và nâng cấp chạy đúng; giữ byte migration SQLite cũ. |
| RF11A.3 — Khóa và trạng thái | Lưu bền khóa mã hóa nghiệp vụ/TOTP và key ring Data Protection với lifecycle riêng; rà draft, phiên, challenge/passkey, rate limit và mọi trạng thái nằm trong bộ nhớ khi có nhiều instance. | Qua restart/redeploy/instance mới vẫn đọc đúng hồ sơ, dùng tài khoản đúng chính sách; sai/thiếu khóa không reset dữ liệu hoặc tạo kho mới để che lỗi; không phụ thuộc TEMP hoặc file key trong image. |
| RF11A.4 — Chuyển dữ liệu và phục hồi | Thiết kế luồng chuyển dữ liệu có version, kiểm tra tương đương và giữ nguồn để phục hồi; thay cơ chế backup/restore SQLite. Tách restore toàn dịch vụ khỏi import/restore tài khoản, tránh ghi đè dữ liệu người khác. | Đối chiếu ID, ownership, số liệu, revision, snapshot, kết quả cũ, audit, nguồn và metadata trên bản synthetic; diễn tập lỗi giữa chừng và phục hồi DB/khóa. SyntheticDatabaseUpgrader hiện tại không dùng cho dữ liệu thật. |
| RF11B.1 — Đo sức chứa Free | Đo baseline, tăng trưởng mỗi tài khoản/hồ sơ/lần lưu/lần tính; thiết lập ngân sách dung lượng và các ngưỡng bên dưới. Kiểm compute, egress, cold start và tải đồng thời riêng. | Có báo cáo số đo, workload và số người có thể mời thử; đủ dự phòng cho thời gian pilot và xử lý quota. Không chốt số người chỉ từ một payload JSON. |
| RF11B.2 — CI và vận hành | Pipeline tích hợp, secrets môi trường, log an toàn, cảnh báo quota, backup tách nơi vận hành, restore host mới và runbook sự cố. Nếu có RF05B, lưu file riêng, DB chỉ giữ metadata/tham chiếu. | Có lần CI/restore/cảnh báo chạy thật; kiểm mất kết nối/đầy quota không báo lưu thành công hoặc mất bản đã lưu; nguồn dữ liệu vận hành không lẫn preview/test. |
| RF11B.3 — Kiểm bản tích hợp | Chạy lại luồng sản phẩm/tài khoản/quyền dữ liệu trên môi trường đích, RF09 bổ sung nếu cần và RF10B; ghi giới hạn Free/beta, người vận hành và phạm vi pilot. | Bằng chứng RF11 đầy đủ trước RF12; còn vấn đề cản trở thì giữ trạng thái chưa đạt, không lấy deploy thành công thay nghiệm thu dữ liệu/quyền. |

#### 1 GB có đủ cho người dùng thật không?

Chưa có số đo PostgreSQL nên **chỉ chọn Free cho pilot có giới hạn**, chưa cam kết đủ cho mở đăng ký rộng. Code hiện tại tạo snapshot chứa toàn bộ payload mỗi lần lưu (`ForecastStore.CreateAsync/UpdateAsync`, `ForecastSnapshot.PayloadEncrypted`); kết quả tính và audit còn chiếm thêm dung lượng. Số lần lưu và thời gian dùng có thể làm tăng dung lượng nhiều hơn số hồ sơ hiện hành. Không tự cắt lịch sử, đổi hợp đồng revision hoặc ghi đè kết quả cũ để giữ trong gói Free.

RF11B.1 phải đo sau các module thuộc phạm vi phát hành: baseline DB, tài khoản/Identity, hồ sơ năm, đối chiếu/metadata, snapshot, lịch sử tính, audit và index/overhead. Đối chiếu số đo PostgreSQL với cách Neon thực sự tính quota; tính cả nhánh test/preview và phần dự phòng có liên quan, không mặc định `pg_database_size` bằng hạn mức nhà cung cấp. File ảnh/PDF và bản backup không lưu dạng blob/base64 trong database ứng dụng.

Ví dụ lập ngân sách, **chỉ là giả định toán học, chưa phải sức chứa đã đo**: dành 600 MB trong tổng 1 GB cho dữ liệu người dùng, phần còn lại cho baseline và dự phòng. Giả sử dung lượng tăng bình quân trọn vòng sử dụng một người, gồm lịch sử/index liên quan, như sau:

| Dung lượng giả định mỗi người trong khoảng pilot đã định | Số người theo ngân sách 600 MB |
|---|---:|
| 0,5 MB | 1.200 |
| 2 MB | 300 |
| 10 MB | 60 |

Khi triển khai, thay bảng giả định bằng số đo: ghi số người, hồ sơ/năm, revision/hồ sơ, lần tính/lần đối chiếu và thời gian pilot; lấy mẫu sử dụng ít/vừa/nhiều, báo cả mức cao thay vì chỉ bình quân. Thử tải đủ quy mô dự kiến và dự báo theo tăng trưởng tháng; số người đồng thời là phép đo riêng. Mỗi nhóm mời dùng cần nằm trong ngân sách đo được.

Chính sách dự kiến để có thời gian xử lý trước khi hết quota; đây là ngưỡng vận hành của dự án, không phải ngưỡng do Neon quy định:

- 60% quota: cảnh báo sớm, kiểm tốc độ tăng theo bảng và dự báo 30 ngày; 30 ngày là cửa sổ chuẩn bị xử lý, chưa phải cam kết sức chứa.
- 75%: lập phương án tăng dung lượng/chuyển nhà cung cấp và thử phục hồi bản sao; rà lại giới hạn nhóm mời dùng. Không tự nâng gói trả phí.
- 85%, hoặc dự báo hết quota trước khi kịp xử lý: tạm dừng mở rộng đăng ký, ưu tiên giữ dịch vụ cho tài khoản hiện có, giữ xuất/sao lưu theo quyền; không âm thầm xóa snapshot/audit. Kiểm giao dịch thất bại do đầy quota không tạo trạng thái lưu dở.

Nếu báo cáo cho thấy Free không đủ ngay với nhóm pilot dự kiến, điều chỉnh quy mô pilot hoặc trình phương án nhà cung cấp/ngân sách trước RF12. PostgreSQL tiêu chuẩn giúp giữ đường chuyển dịch vụ; không tạo thêm project miễn phí cho từng người để né bài toán dung lượng. Không có cam kết miễn phí không giới hạn cho vận hành lâu dài.

#### Các điều kiện vận hành cần giữ

| Phần cần làm | Bằng chứng nghiệm thu |
|---|---|
| Host riêng cho vận hành | Production entrypoint/config riêng, giữ guard demo; HTTPS/origin/proxy/cookie được kiểm; origin sai và thiếu secret bị chặn an toàn. |
| Khóa và storage bền vững | Khóa DB, TOTP và Data Protection có phân quyền/backup/rotation riêng phù hợp; restart và deploy không tự làm mất quyền đọc dữ liệu hoặc vô hiệu hóa token ngoài chính sách. Không dùng TEMP/ephemeral làm kho vận hành. |
| Kiểm khóa và phục hồi | Thử mất/sai khóa trên bản sao synthetic; lỗi rõ và không reset dữ liệu/khóa; chạy lại trên host mới dùng đúng root/key. |
| Migration, backup và restore | Backup nhất quán, có lịch/thời gian giữ và người chịu trách nhiệm; restore bản sao trên host mới, kiểm counts/snapshot/audit/metadata và mọi module mới; lỗi restore giữ kho gốc. Không hứa rollback schema phá hủy là an toàn; có kế hoạch phục hồi đã thử. |
| CI và kiểm dependency | Build/test/EF model check trên môi trường sạch; test bị ảnh hưởng theo Bint cho tác vụ, cổng tích hợp đầy đủ trước phát hành. Nếu CI chưa có, dựng pipeline và lưu một lần chạy thật. Cảnh báo không tải được nguồn vulnerability không được tính là kiểm bảo mật đã đạt. |
| Logging, health và cảnh báo | Có lỗi có cấu trúc/correlation ID, readiness phụ thuộc tài nguyên thiết yếu, giới hạn dữ liệu log; thử cảnh báo với sự cố giả. Endpoint health không công khai bí mật/cấu trúc kho. |
| Hiệu năng và dung lượng | Bộ dữ liệu synthetic có quy mô nêu rõ: hồ sơ, revision, lịch sử và file nếu có; đo cold/warm, desktop/mobile, thao tác hàng loạt và query dashboard. Tránh N+1, truy vấn không giới hạn và cộng tổng khác revision. |
| Hỗ trợ và quản trị phát hành | Hướng dẫn khởi đầu, báo lỗi không gửi kèm lương/giấy tờ, release notes, phiên bản app, phạm vi hỗ trợ; runbook sự cố, người vận hành và rollback/recovery rõ. |
| Chi phí, mất dịch vụ và giới hạn | Ghi ngân sách hosting/storage/email/log/backup, quota và hành vi khi đầy/lỗi; chốt RPO/RTO và đo bằng diễn tập. Chưa chốt thì chưa tuyên bố bảo đảm phục hồi. Không mua dịch vụ hoặc gửi email thật từ việc duyệt plan. |

Data Protection cần cấu hình persistence và bảo vệ key ring theo môi trường; chỉ định nơi lưu key làm mất cơ chế bảo vệ at-rest mặc định, nên phải thiết kế cả hai. Đây là key ring khác với khóa mã hóa dữ liệu nghiệp vụ; không đổi key này để chữa lỗi key kia. [Hướng dẫn lưu khóa ASP.NET Core Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/implementation/key-storage-providers?view=aspnetcore-10.0)

Mục tiêu trải nghiệm hiệu năng tham chiếu: LCP ≤ 2,5 giây, INP ≤ 200 ms, CLS ≤ 0,1 tại phân vị 75, tách mobile/desktop. Chưa có traffic thì đo lab với thiết bị/mạng được ghi rõ; sau pilot mới có dữ liệu field, không thay báo cáo field bằng điểm Lighthouse. Thu đo lường chỉ sau khi chốt quyền riêng tư và không mang dữ liệu thuế. [Core Web Vitals](https://web.dev/articles/vitals)

## 8. Cổng kết thúc chặng

| Cổng | Điều kiện để đóng |
|---|---|
| G1 — Luồng quản lý có ích | RF01–04, RF05A, RF07–08 hoạt động liền mạch trong phạm vi đã chốt; chức năng B chưa làm được ghi rõ; menu chỉ có đích thật. |
| G2 — Dữ liệu đúng và giữ được | Các ca tham chiếu tính thuế đúng phạm vi/kỳ; không mất/ghi đè âm thầm; snapshot cũ bất biến; các module mới có backup/export/delete và kiểm mở lại host mới. |
| G3 — Người dùng làm được | Báo cáo RF09 gồm quan sát tác vụ, danh sách lỗi, kiểm lại, accessibility và thiết bị; không còn lỗi cản trở luồng chính chưa có cách xử lý. |
| G4 — Vận hành được | RF10B/RF11B có bằng chứng; key/storage/secret/restore/CI/monitoring và runbook được nghiệm thu cho môi trường cụ thể. |
| G5 — Phát hành có phạm vi | RF12 ghi ai dùng, dữ liệu nào, nơi vận hành, giới hạn và trách nhiệm hỗ trợ; chủ sản phẩm duyệt bước phát hành cụ thể. |

G1–G3 có thể được nghiệm thu bằng synthetic. Dữ liệu thật/qua mạng cần thêm G4–G5; trạng thái chưa đạt phải giữ công khai trong kế hoạch, không đóng bằng ảnh UI đẹp hoặc số test cũ.

Mỗi RF khi triển khai có requirement, trạng thái, phụ thuộc, phạm vi file/schema, tiêu chí chấp nhận, kiểm tra hành vi và bằng chứng. Chạy `bint test affected --run` sau sửa mã ngoài tác vụ Bint; xử lý widening/thiếu test command đúng quy ước, không báo pass khi test chưa chạy. Không chỉnh migration cũ hoặc làm yếu test để qua cổng.

Lượt lập kế hoạch này chưa chạy UAT, chưa thực hiện ASVS/WCAG audit đầy đủ, chưa đo hiệu năng/dung lượng mới, chưa tạo module hoặc thay đổi runtime. Hướng nhà cung cấp đã chọn là Vercel Container + Neon PostgreSQL Free, chờ cổng RF11 xác minh trên môi trường đích; chưa tạo tài nguyên cloud, duyệt chi phí trả phí, chốt lịch pháp lý hoặc thời điểm phát hành.
