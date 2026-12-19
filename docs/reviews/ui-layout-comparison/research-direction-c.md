# Hướng C cho TaxManager — điều hướng theo hồ sơ

Ngày: 19/12/2026. Phạm vi: nghiên cứu và định hướng yêu cầu, chưa triển khai hoặc
nghiệm thu UI. Nguồn yêu cầu là hội thoại hiện tại và các quyết định Đ1/8BMV78.

## Quyết định của người dùng

Người dùng ưu tiên quản lý và lưu các hồ sơ riêng biệt, thích phương án C vì
sidebar hiện có quá nhiều thông tin, và yêu cầu đọc nguồn UI/UX trên web cùng
các skill để chọn cách bố trí người dùng nhìn vào hiểu được ngay. Đây là lựa
chọn hướng điều hướng trên, thay cho đề xuất giữ sidebar trước đó. Không coi
sơ đồ C cũ là thiết kế hoàn thiện đã được nghiệm thu.

Người dùng tiếp tục giao agent tự chọn phương án phù hợp, yêu cầu lọc chất lượng
nguồn mạng và chỉ tham khảo thay vì áp dụng rập khuôn. Quyết định của orchestrator
là chọn C với cấu trúc dưới đây; không tiếp tục hỏi lại A/B/C hoặc các lựa chọn
thẩm mỹ thường lệ. Các cổng duyệt thật của Bint và điều kiện nghiệm thu vẫn giữ.

## Nguồn đã đọc

Các URL dưới đây đã trả HTTP 200 khi đọc ngày 19/12/2026; Carbon chuyển hướng
sang URL canonical trong bảng. Văn bản nguồn và thời điểm đọc nằm ở
`web-sources.json`, cách thu ở `research-web.py`. Đây là hướng dẫn thiết kế,
không phải nghiên cứu người dùng TaxManager hoặc bằng chứng phương án đã tối ưu.

| Nguồn | Nội dung có liên quan | Áp dụng cho TaxManager |
|---|---|---|
| [USWDS — Header](https://designsystem.digital.gov/components/header/) | Basic header phù hợp khi số mục chính ít và cấu trúc nông; header giúp nhận ra vị trí và đến các phần chính. | Điều hướng trên cho vài điểm đến toàn ứng dụng; không đưa danh sách hồ sơ hoặc mọi mục form lên header. |
| [Carbon — UI shell header](https://www.carbondesignsystem.com/building-blocks/core/components/ui-shell-header/guidelines) | Header là vị trí ổn định cho điều hướng sản phẩm và tiện ích; navigation links có thể dùng cho cấu trúc đơn giản; skip link cho bàn phím. | Giữ thanh chung ổn định, tách việc toàn app với ngữ cảnh hồ sơ; giữ tài khoản, skip link và fallback mobile. |
| [GOV.UK — Service navigation](https://design-system.service.gov.uk/components/service-navigation/) | Service name và navigation links giúp người dùng nhận biết dịch vụ và tới các phần/công cụ. | Nhãn ngắn theo tác vụ, vị trí hiện tại rõ bằng hình thức và thuộc tính truy cập. |
| [Carbon — Data table](https://www.carbondesignsystem.com/building-blocks/core/components/data-table/guidelines) | Dùng cho tài nguyên cần tìm/mở theo từng bản ghi; hành động theo hàng có đích riêng; ít hành động thì có thể hiện trực tiếp. | Danh sách hồ sơ theo hàng/cột gọn, tên là điểm mở; đổi tên là thao tác riêng. Không tạo menu ba chấm chỉ để giấu một thao tác. |
| [GOV.UK — Tabs](https://design-system.service.gov.uk/components/tabs/) | Tabs che nội dung; tránh khi phải đọc theo thứ tự hoặc so thông tin giữa các phần. Không dùng component tabs để thay navigation giữa các trang. | Thanh ngang Lịch sử/Báo cáo/Đối chiếu là link tới route của hồ sơ; không dùng tab panel để giấu input, lỗi hay bảng tháng. |

### Cách lọc và giới hạn áp dụng

Ưu tiên nguồn gốc rõ, mô tả lúc nên/không nên dùng và hành vi thực của component.
Nguồn chính thức cũng không tự chứng minh phù hợp TaxManager. Đối chiếu từng
khuyến nghị với tác vụ, dữ liệu và số điểm đến đang có; không dùng số sao, mức
phổ biến hay ảnh render đẹp làm bằng chứng hiệu quả. Không gắn nhãn chắc chắn
AI/human cho bài viết khi không có căn cứ; lọc chất lượng luận điểm và mẫu.

Đã bỏ các gợi ý không phù hợp: search/filter/batch actions/pagination nếu chưa
có nhu cầu hoặc logic, dashboard tổng tiền bịa thêm, icon-only thay nhãn rõ cho
người mới, tab panel chia nhỏ form cần rà xuyên phần, thêm skeleton cho GET SSR,
phủ xanh nhiều vùng, lưới thẻ đồng dạng và hiệu ứng xuất hiện khi tải trang.
Không sao chép CSS, branding, menu lớn hoặc toàn bộ component kit của nguồn.

## Đối chiếu skill và dự án

- `b-ui`: hệ thiết kế hiện có đứng trước sở thích mặc định; phân cấp, nhãn,
  focus và trạng thái phải có nghĩa. Đây là in-system redesign, không đổi font
  hoặc tạo theme cạnh tranh.
- `ui-ux-pro-max`: đã tra navigation hierarchy và table handling. Kết quả về
  feedback, back, current state, bàn phím và mobile có liên quan. Gợi ý bulk
  actions không áp dụng: app chưa có nhu cầu hay hành vi chọn nhiều hồ sơ.
- `frontend-design`: tổ chức thông tin theo việc người dùng làm, giảm chi tiết
  không có vai trò; thay tên sản phẩm mà layout vẫn vô nghĩa là dấu hiệu phải
  xét lại. Không áp hero/ảnh marketing lên app.
- Nhánh App screens của Hallmark: shell mới có thể dùng top bar, sidebar cần
  được chứng minh bằng số điểm đến; mật độ và bảng phục vụ tác vụ, motion giải
  thích trạng thái. Dùng như rubric theo hợp đồng `docs/process/ui-review.md`,
  không tuyên bố đã chạy trọn workflow hoặc detector.
- Web Interface Guidelines bản bundled: anchor cho navigation, button cho hành
  động; current/focus/skip link, cảnh báo nháp, responsive và reduced-motion.
  Giữ quy tắc vi-VN của dự án thay các gợi ý Intl/Number chung.

## Cấu trúc được đề xuất

### Cấp ứng dụng

Thanh trên: TaxManager, Hồ sơ thuế, Công cụ tính tháng, Sao lưu và khôi phục;
tài khoản ở phía tiện ích khi account mode có bật. Giữ nhãn route hiện hành khi
việc rút nhãn không còn rõ nghĩa. Desktop không có sidebar. Mobile gom điều
hướng chung vào menu có nhãn và trạng thái; không để nhiều hàng sticky che ô.

Không đưa từng tên hồ sơ lên thanh chung. Không thêm dashboard, thông báo,
tìm kiếm, filter, bộ chọn năm hoặc nút chức năng chưa có chỉ để lấp khoảng trống.
Giữ container có giới hạn chiều rộng; bỏ sidebar không có nghĩa kéo form ra
hết màn 1920px.

### Danh sách hồ sơ

Tiêu đề Hồ sơ thuế và một hành động Tạo hồ sơ. Dùng các hàng có trục rõ: tên hồ
sơ dẫn đầu, năm, tình trạng dữ liệu và thời điểm cập nhật giúp chọn bản; đổi tên
là thao tác phụ tại đúng hàng. Thông tin số lần lưu vẫn truy được nhưng không
tranh ưu tiên với tên và tình trạng. Tên là điểm mở hồ sơ; không biến toàn hàng
thành link khi trong hàng còn thao tác đổi tên.

Mobile xếp lại trong cùng hàng hồ sơ: tên đọc được, metadata ở dưới, tình trạng
và thao tác tiếp cận được; không ép thành bảng rộng hoặc các thẻ lớn giống nhau.
Empty state hướng đến tạo hồ sơ, tên dài và hồ sơ trùng năm vẫn phân biệt được.
Giữ đầy đủ ý nghĩa Đủ dữ liệu: không biến thành xác nhận pháp lý hoặc quyết toán.

Danh sách có phiếu backlog riêng `01MA6ZRRCN2KXNN14RZJE3D5XB`; không nhập phần
redesign danh sách vào Đ2. Phiếu đó áp dụng cùng hướng C sau shell chung.

### Một hồ sơ đang mở

Người dùng thấy tên hồ sơ và năm ở phần đầu công việc, phân biệt rõ đã lưu và
có thay đổi chưa lưu. Có đường về Danh sách hồ sơ. Điều hướng nội bộ đến Dữ liệu
và kết quả, Lịch sử tính, Báo cáo, Đối chiếu nguồn dùng đúng ID đang mở. Các mục
chỉ tồn tại cho bản lưu tiếp tục tuân theo điều kiện hiện tại; hồ sơ đã xóa vẫn
giữ lịch sử và thông báo hiện có.

Các link đến Lương/tháng, Người phụ thuộc, Tổng quan là điều hướng section trong
cùng tài liệu; không dựng thêm một bộ tab ẩn hiện form. Giữ pathname/query và
draft sau POST Preview; bảng Xem trước vẫn sau toàn bộ nhập liệu và Preview/Lưu,
trước kết quả năm theo 8BMV78. Không mở lại lựa chọn thứ tự đã được nghiệm thu.

Tên hiện đã có tại Forecast (`SavedProfileLabel`), nhưng không phải mọi màn liên
quan đều expose tên. Planner phải xác minh đường cấp ngữ cảnh đang có trước khi
cam kết hiển thị tên trên mọi route; không đọc DB tùy tiện từ layout hoặc tự mở
scope PageModel/service. Thiếu metadata cần bổ sung phải được nêu cụ thể.

## Điều kiện chứng minh dùng được

- Mở hồ sơ A từ danh sách, sửa/lưu rồi mở B: dữ liệu và route của B không đổi;
  chuyển lại A nhận đúng bản đã lưu. Mở tab mới và Back hoạt động theo route.
- Lịch sử/báo cáo/đối chiếu thuộc đúng hồ sơ, không mang ID hoặc dữ liệu từ hồ sơ
  trước; không dùng selection toàn cục để suy hồ sơ mặc định khi route đã có ID.
- Rời hồ sơ có nháp không âm thầm mất dữ liệu. Preview và Enter giữ hành vi tại
  chỗ; thêm/bỏ khoản, chọn/xóa tháng và Save có phản hồi/focus đã được chốt.
- Kiểm tên dài, nhiều hồ sơ cùng năm, rỗng, thiếu và 0; desktop/phone; bàn phím,
  menu, no-JS và zoom theo phần chịu ảnh hưởng. Không suy HTTP xanh là browser đạt.
- Giữ nguyên test mục tiêu đóng băng. Test Đ1 hiện tìm section links bên trong
  `nav[aria-label='Điều hướng chính']`; planner phải đối chiếu cấu trúc điều
  hướng mới với hợp đồng đó, không sửa assertion chỉ để hợp thức hóa bố cục.
- Thiết kế vẫn là đề xuất có nguồn. Hiệu quả phải được kiểm bằng tác vụ trên đúng
  build và phản hồi người dùng, không gọi là tối ưu chỉ vì các nguồn cùng khuyên
  dùng một component.

## Trải nghiệm khi vừa vào ứng dụng

Làm rõ từ người dùng: ví dụ “file save” chỉ diễn đạt việc hồ sơ được lưu riêng.
Không lấy đó làm yêu cầu mô phỏng trình quản lý tệp. Trọng tâm là ấn tượng đầu
tiên: người dùng nhận ra ứng dụng phục vụ việc gì, mình đang ở đâu và nên làm
gì tiếp theo. Danh sách là một phần của trải nghiệm đó, không phải đích thiết kế
tự thân. Đây là phân tích từ mã và yêu cầu; chưa kiểm luồng bằng browser hoặc
thử với người dùng mới.

### Luồng hiện tại đã đọc từ mã

- `/` là Công cụ tính tháng (`Pages/Index.cshtml`), không phải danh sách hồ sơ.
- Đăng nhập mật khẩu thành công dùng ReturnUrl nội bộ hợp lệ; không có thì về
  `/ho-so` (`Pages/Accounts/Login.cshtml.cs`). Vì vậy không phải mọi cách vào web
  đều kết thúc ở danh sách. Liên kết trực tiếp cần giữ đúng trang đích.
- Khi bật tài khoản, bước xác nhận dùng dữ liệu thử có thể xuất hiện trước trang
  đích nếu chưa xác nhận (`DemoApplication.cs`, `Accounts/LocalDataUse.cs`).
- `/ho-so` hiện có tên trang, Tạo hồ sơ, trạng thái chưa có hồ sơ hoặc các hàng
  tên/năm/cập nhật/số lần lưu/tình trạng và Đổi tên. Dữ liệu danh sách hiện được
  store sắp theo ID, chưa phải theo lần sửa gần nhất.

### Hướng đề xuất cho màn đầu

Với mục tiêu quản lý hồ sơ cá nhân đã nêu, đề xuất Hồ sơ thuế là nơi bắt đầu mặc
định khi vào ứng dụng chung. Đi link cụ thể vẫn quay về đúng đích sau đăng nhập
và bước xác nhận bắt buộc. Việc thống nhất `/` và đích mặc định cần được planner
đánh giá riêng: scope Đ2 và phiếu danh sách hiện không cho sửa auth/PageModel/
route, nên ghi đề xuất chứ chưa tự thay luồng.

Trong vùng nhìn đầu tiên: điều hướng chung gọn theo hướng C, tiêu đề Hồ sơ thuế,
một câu ngắn giải thích có thể nhập dữ liệu thu nhập và lưu để tiếp tục tính thuế,
và hành động Tạo hồ sơ. Không cần trang chào trung gian hoặc tour bắt buộc trước
khi người dùng bắt đầu. Nội dung giải thích phải khớp khả năng hiện có và tránh
lặp lại nhãn.

| Trạng thái | Người dùng cần nhận ra | Cách bố trí đề xuất |
|---|---|---|
| Chưa có hồ sơ | Bắt đầu ở đâu, tạo xong dùng để làm gì | Một vùng trống gọn giải thích ngắn; một điểm nhấn Tạo hồ sơ, không lặp cùng CTA ở nhiều panel. |
| Có một hồ sơ | Đây là hồ sơ của mình và có thể mở để tiếp tục | Tên là điểm mở rõ, năm/cập nhật/tình trạng là thông tin phụ; Tạo hồ sơ vẫn có chỗ rõ. Không tự bỏ qua màn chọn. |
| Có nhiều hồ sơ | Phân biệt và mở đúng hồ sơ | Các hàng căn trục, ưu tiên tên và metadata phục vụ lựa chọn; cân nhắc cập nhật gần nhất trước thay cho thứ tự ID, chưa coi đã triển khai. |
| Đang ở trong hồ sơ | Đang sửa hồ sơ nào và dữ liệu đã lưu chưa | Tên/năm/ngữ cảnh tại vùng công việc, phản hồi lưu thật và đường về danh sách. |

Không thêm một khối “Tiếp tục gần đây” lặp lại cùng hồ sơ ở ngay dưới nếu danh
sách đã giải quyết được việc đó. Công cụ tính tháng là điểm đến phụ dễ tìm;
Lịch sử/Báo cáo/Đối chiếu xuất hiện trong ngữ cảnh hồ sơ theo điều kiện hiện có,
không cạnh tranh với Tạo hồ sơ ở lần đầu. Sidebar không buộc danh sách phải xấu;
phân cấp nội dung, mật độ và độ rõ hành động cũng phải được thiết kế lại.

### Kiểm tra bằng tác vụ

Mẫu phải cho người chưa được giải thích trước thực hiện: nhận ra công dụng màn,
tìm cách tạo hồ sơ đầu tiên, mở đúng hồ sơ khi có nhiều tên/năm gần nhau, và tìm
đường tiếp tục sau khi quay lại. Quan sát điểm ngập ngừng/chọn nhầm; không tự gán
điểm hiệu quả hoặc tuyên bố tối ưu chỉ từ ảnh đẹp. QA kỹ thuật kiểm riêng entry
chung, deep link, xác nhận dữ liệu thử, danh sách rỗng/một/nhiều hồ sơ và mobile
trên đúng build khi phạm vi triển khai đã được lập. Không tuyên bố đã thử người
dùng chỉ vì agent tự thao tác.

## Trạng thái bàn giao

Đ1 đã done; giữ kết quả hành vi và test đã đạt. Đ2 tiếp tục editor, tương tác và
định hướng shell C sau khi Bint lập kế hoạch; cần mở đúng scope layout chung nếu
triển khai. Phiếu danh sách tiếp tục là backlog riêng. Không tự duyệt lệnh verify,
test frozen, mẫu UI hay bất kỳ cổng quyền nào.
