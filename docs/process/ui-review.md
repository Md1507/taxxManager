# Quy trình duyệt UI TaxManager

Áp dụng khi tạo, sửa, audit hoặc nghiệm thu giao diện. Mục tiêu là người dùng làm
được việc, đọc đúng mức chắc chắn của số liệu và có bằng chứng kiểm lại được.
Thực hiện trong luồng Bint hiện có: chuẩn bị → dựng và kiểm → sửa → review độc lập.
Một yêu cầu chỉ audit dừng ở báo cáo, không tự chuyển thành redesign.

Lượt triển khai UI dùng `$b-do` như hiện tại; overlay gắn quy trình này vào bước
giao việc, implement và review. Với một phiếu đã có thay đổi cần duyệt, dùng
`$b-review <id>`; ngoài Bint có thể yêu cầu “duyệt UI <route/component/diff> theo
quy trình dự án”. Đây là hướng dẫn áp dụng, không phải flow Bint mới.

## Nguồn và phạm vi áp dụng

- Hallmark 2.0.0: `SKILL.md`, `references/redesign.md`, nhánh “App screens” trong
  `references/flow.md` và các tầng Floor/Reflex/Finish trong `references/gates.md`.
  Đọc từ vị trí skill trong catalog của phiên khi cần chạy công cụ hoặc tra gate.
- [Impeccable](https://github.com/pbakaus/impeccable/tree/900b47e87d306230cf36efdabb8324bc9a5eb68a),
  commit `900b47e87d306230cf36efdabb8324bc9a5eb68a`, skill 4.13.1, đối chiếu ngày
  07/12/2026. Nguồn: `.agents/skills/impeccable/reference/audit.md`, `critique.md`,
  `critique-rubric.md`, `craft-floor.md`, `operate.md` và README.

Đây là quy trình dự án tổng hợp từ hai nguồn, không phải cài đặt hoặc tuyên bố đã
chạy đầy đủ lệnh Impeccable. Các điểm bên dưới là hợp đồng áp dụng tại TaxManager;
hướng dẫn upstream khác được ghi thành đề xuất, không tự mở rộng công việc.

TaxManager thuộc Hallmark **app scope**, Impeccable **Operate**: ưu tiên quét số,
nhập liệu, phản hồi và tính nhất quán. Giữ palette/token hiện có, Inter, tiếng
Việt, cách ghi số và hệ thống component. Dùng quy tắc trình bày trong AGENTS.md
và GLOSSARY.md; bảng dữ liệu có thể dày hơn văn bản đọc. Không áp hero, hạn mức
từ, ảnh marketing hoặc đổi font vì detector gọi Inter là phổ biến. Sửa recipe
đang sở hữu component, gom rule trùng trong phạm vi; không nối override để che lỗi.

Quy tắc riêng của dự án ưu tiên hơn lựa chọn thẩm mỹ upstream: không dùng
`overflow-x: clip` để che bố cục lỗi. Số liệu thuế, nguồn, giới hạn, cảnh báo và
đồng ý là nội dung nghiệp vụ; giữ đầy đủ khi giảm ghi chú hoặc panel.

## 1. Chốt đối tượng và bằng chứng cần giao

Orchestrator đọc phiếu và quy ước theo đường dẫn (`bint context --paths ...`).
Ghi màn/component, hành động chính, trạng thái chịu ảnh hưởng và phần phải giữ.
Yêu cầu nhỏ giữ phạm vi component; thay theme chung kiểm thêm màn dùng chung
recipe. Không thêm đợt rollout hoặc thay logic thuế/tài khoản vào một việc polish.

Trước khi giao agent, đưa vào phiếu:

- Tiêu chí “Giao diện qua sàn b-ui” và các ô ma trận ở bước 3 phù hợp thay đổi.
  Yêu cầu ảnh hoặc chỉ số bổ sung đã có trong phiếu vẫn được giữ nguyên.
- Scope của mã cần sửa và thư mục báo cáo/ảnh riêng theo phiếu dưới `docs/reviews/`.
  Tài liệu thiết kế đầu vào chỉ đọc. Xác định thay đổi của phiên khác trước khi sửa.
- Build cần nghiệm thu, cách mở host synthetic và công cụ browser đã được phép.
  Quyền dùng Chrome/Orca đã có trong hội thoại được giữ; không hỏi chọn lại browser.
  Quyền dùng công cụ không bỏ sandbox, auto-review hay cổng duyệt Bint.

Cho phần QA đã được người dùng yêu cầu, ghi rõ trong constraint của phiếu rằng
agent được kiểm ứng dụng thật bằng browser có sẵn qua Orca, được mở host synthetic
riêng nếu cần; giữ tab/app của người dùng, chỉ dừng host mình tạo và trả zoom/JS về
ban đầu. Chỉ ghi quyền này khi nằm trong phạm vi người dùng giao. Nếu một chỉ dẫn
runner cấm thao tác thực sự, báo mâu thuẫn cụ thể về orchestrator để giải quyết;
không tự lách quyền, không gọi đó là “máy không có browser”.

## 2. Ghi baseline và nhận định thị giác

Implementer ghi HEAD cùng diff chưa commit, build/output đang chạy, URL/route,
fixture/revision và viewport. Timestamp DLL riêng lẻ không chứng minh khớp source.
Chụp trước thay đổi khi cần so sánh; bản trước/sau dùng cùng fixture và trạng thái.
Ảnh cũ chỉ dùng nếu chứng minh phần được kiểm chưa đổi; ghi phần không còn áp dụng.
Giữ cùng kho synthetic và khóa, không tạo lại khi mở kho cũ thất bại.

Xem ảnh trước khi đọc detector. Ghi ngắn: người dùng đến làm gì, điểm đang tốt cần
giữ, thứ gây nhiễu nhất và trở ngại với hành động chính. Đây là phần **critique**;
không suy UX tốt chỉ từ số lỗi lint bằng 0.

Với thay đổi bố cục đáng kể, hãy mô tả mỗi vùng giúp người dùng làm gì, kèm một
ví dụ nên dùng và một ví dụ gây nhiễu. So sánh trước và sau qua những việc trong
phạm vi thay đổi, như nhập số, nhận ra dữ liệu thiếu hoặc chọn lần tính. Nếu bố
cục có thể dùng nguyên cho mọi ứng dụng, hãy xem lại thông tin cần thiết cho việc
tính thuế đã được ưu tiên chưa. Một điều khiển quen thuộc không trở thành lỗi chỉ
vì phổ biến; khác biệt thị giác hay kết quả công cụ cũng không tự chứng minh mẫu đạt.

Kiểm hierarchy, mật độ, căn hàng/cột, độ dài nhãn tiếng Việt, độ nổi của hành động
chính, affordance, số panel/nền nhấn và ghi chú trùng. Khi đếm, ghi selector và
định nghĩa “hiển thị”: DOM, hộp layout hay phần trong viewport. Không dùng số
phần tử DOM làm số vùng người dùng nhìn thấy, không đặt mục tiêu giảm số đếm tùy ý.

### Recipe trình bày text cần chốt cùng theme

Typography bao gồm tổ chức thông tin và biên tập nội dung, không chỉ font/cỡ chữ.
Dùng Inter và thang token hiện có; phân vai bằng cỡ, đậm, màu và khoảng cách,
không tăng số tiêu đề, nền hoặc panel để tạo phân cấp giả.

Viết tiếng Việt tự nhiên, rõ người làm và việc cần làm. Nhãn và nút ngắn, đúng
chức năng; phần giải thích nối các ý mạch lạc, dùng từ quen thuộc. Khi có lỗi, nói
rõ điều gì chưa đúng và cách sửa, không trách người dùng. Tránh dịch sát tiếng Anh,
câu quảng cáo và lời thân mật gượng ép; giữ nguyên thuật ngữ thuế, mức độ chắc
chắn và các cảnh báo cần thiết.

| Vai trò | Cách trình bày trên mẫu |
|---|---|
| Kết quả chính | Một nhãn rõ và một giá trị dẫn đầu; đơn vị, số tiền và ý nghĩa nhất quán. Số lặp chỉ giữ khi có vai trò riêng. |
| Thông tin quyết định | Nguồn chưa xác minh, phần thiếu và giới hạn đặt gần kết quả/hành động liên quan; câu gọn, dễ đọc, không bị chìm trong metadata. |
| Metadata | Thời điểm, revision, nguồn nhập tổ chức thành nhãn–giá trị; không ghép thành một câu dài hoặc chuỗi dấu phân cách trang trí. |
| Độ phủ/trạng thái | Tổng quan ngắn, phân biệt nghĩa vụ và khấu trừ. Trạng thái là thông tin, hình thức không giả nút; nhóm có số 0 không cần thành một dãy badge cạnh tranh. Giữ giá trị và khả năng tra chi tiết. |
| Số liệu chi tiết | Nhãn bên trái, giá trị căn phải, nhịp dòng đồng đều; nhãn dài đọc được trên mobile. Chỉ tạo nhóm khi có ý nghĩa nghiệp vụ. |
| Giải thích bổ sung | Một hướng dẫn chung cho quy ước; lỗi/hướng dẫn riêng tại ô khi cần. Gộp câu lặp, giới hạn độ dài dòng đọc; disclosure dành cho chi tiết thật, không chứa thêm một lớp ghi chú. |

Ví dụ cần tránh từ phản hồi 07/12: kết quả năm có nhiều đoạn cùng trọng lượng,
heading “độ phủ” lặp dày, dãy trạng thái đóng khung kể cả số 0 và phần giải thích
dài chen giữa kết quả với số liệu. Mẫu thay thế phải cho thấy thứ tự đọc **kết quả
→ thông tin quyết định → chi tiết → giải thích**, giữ đủ nghĩa vụ, khấu trừ và
cảnh báo. Báo cáo ghi rõ dòng nào đã rút/gộp, thông tin chuyển tới đâu, ảnh trước/
sau và recipe dùng lại; không lấy việc ít chữ hơn làm bằng chứng tự đủ về UX.

Với danh sách lịch sử, đọc mục “Lịch sử và kết quả năm” trong
`docs/design/ui-feedback.md`: kiểm recipe hyperlink theo vai trò, cách dùng dấu
phân cách và ích lợi của từng trường. Báo cáo phải nêu thông tin nào giúp chọn/
so sánh lần tính, metadata kỹ thuật được chuyển tới đâu và cách tra lại; giữ
nguồn, cảnh báo và giới hạn tại điểm quyết định. Không coi việc bỏ mọi underline
hoặc xóa mọi dấu `/` là đạt yêu cầu.

## 3. Kiểm kỹ thuật và thao tác thật

Implementer thực hiện; reviewer đối chiếu và kiểm lại phần có rủi ro hoặc thiếu.
Đây là phần **audit**, tách khỏi nhận định thị giác.

Checklist Hallmark app: màu/font qua token; nhãn rõ, không viết hoa giãn chữ
hoặc eyebrow trang trí; hierarchy có điểm chính; tránh card lồng card, gradient/
glow và emoji làm icon; số liệu có nguồn. Control có focus-visible tức thì và
trạng thái phù hợp; nội dung vẫn đọc được khi JS tắt; motion có reduced-motion,
không dùng `transition: all` hoặc animate width/height/top/left. Kết luận theo
gate thực tế và ngoại lệ dự án đã nêu, không đổi nhận xét phong cách thành bug.

| Nhóm | Bằng chứng cần có trên phần chịu ảnh hưởng |
|---|---|
| Responsive | 320, 390, 1440 CSS px; thêm breakpoint của thay đổi và 1920 khi đổi container chung. Cuộn, menu và nội dung dài không bị cắt. Bảng cuộn chủ đích phải tiếp cận được. |
| Zoom | Zoom trình duyệt thực 200%, ghi browser/chỉ báo zoom và kích thước hiệu dụng; kiểm nội dung, control và focus. Resize hoặc CSS zoom không thay phép kiểm này. |
| Bàn phím | Tab/Shift+Tab qua luồng chính, focus-visible không bị che khi cuộn/mở menu/disclosure; Enter/Space/Escape theo control. Forecast: Enter=Preview, giữ các giai đoạn. |
| Trạng thái | Normal, focus, error, empty/missing và đầy đủ; hover/active/disabled/loading/success khi feature có logic đó. Ghi N/A có lý do cho trạng thái không tồn tại. |
| Không JavaScript | Với form/menu/progressive enhancement thay đổi: tắt JS thật, tải lại, kiểm noscript, nhập và Preview/lỗi; bật lại khi xong. CSP chặn script chỉ là phép kiểm bổ sung. |
| Accessibility | Label, semantic HTML, tên/state truy cập, thứ tự đọc, lỗi gắn đúng ô; text thông thường ≥4,5:1, text lớn ≥3:1, control/focus theo WCAG áp dụng. Reduced-motion giữ thông tin trạng thái. |
| Touch | Đo vùng bấm; 44×44 là mục tiêu dễ dùng, WCAG 2.5.8 mức AA là 24×24 CSS px hoặc ngoại lệ hợp lệ. Emulated viewport không chứng minh thao tác touch; nêu phương pháp đã dùng. |
| Dữ liệu thuế | Giữ vi-VN kể cả tháng ẩn, thiếu khác 0, nguồn/ngày nhập/draft/snapshot; Unverified, độ phủ và giới hạn hiện ở điểm ra quyết định. Preview đủ dữ liệu giữ đủ 48 thông tin trạng thái. |
| Toàn vẹn | Route, handler, field name/ID, JS hooks, liên kết, form và test frozen được giữ. Số và nội dung thực tế không bị thay để làm ảnh đẹp. |
| Hiệu năng | Rà thay đổi gây layout thrash, animation/layout, tải font/asset hoặc payload. Chỉ đo benchmark khi thay đổi có liên quan hoặc phiếu yêu cầu; giữ fixture, số lượt, số hàng/lỗi và môi trường so sánh. |

N/A chỉ dành cho điều không áp dụng, không thay cho chưa kiểm. Ghi **chưa kiểm**
kèm nguyên nhân và ảnh hưởng nghiệm thu nếu thiếu công cụ/quyền/fixture. Viewport
ảnh không chứng minh phần ngoài ảnh; markup không chứng minh contrast hoặc focus.
Kiểm screen reader, thiết bị thật hay throttling chỉ được ghi đã làm khi thực sự chạy.

Trong Orca, dùng skill `orca-cli`; chỉ dùng `orca-computer-use` khi cần cửa sổ
Chrome hiển thị, chẳng hạn zoom hoặc chế độ JS. Trước khi kết luận công cụ không
dùng được, chạy lệnh kiểm khả năng theo guide. Ghi nguyên lệnh/lỗi; escalation chỉ
theo cơ chế harness cho phép. Nếu auto-review từ chối, ghi đúng hành động và lý do.

Chạy sàn b-ui trên tệp UI trong diff:

```sh
sh .agents/skills/b-ui/scripts/floor.sh <các-tệp-UI>
```

Ghi bảng kết quả thật, xác nhận từng candidate. Hallmark có sẵn: tìm đúng skill
root và chạy `node <hallmark-root>/scripts/sloplint.mjs <tệp-UI> --scope app --genre modern-minimal`;
dùng `--url <route>` cho Razor render khi công cụ/quyền phù hợp. Đọc gate trước khi
kết luận, nêu phần Razor/CSS hoặc runtime scanner không hiểu. Không sửa stylesheet
để thêm stamp chỉ trong một lượt audit chỉ đọc.

Impeccable detector đã cài: dùng launcher có sẵn, `detect --json` cho source và
URL cần kiểm. Theo phiên bản đã tham chiếu, exit 2 là có findings, exit 1 là scan
không thực hiện được. Ghi phiên bản, command, output và false positive. Chưa cài
thì dùng rubric kỹ thuật ở trên, ghi detector **chưa chạy**; không tự cài package,
hook hay engine trong bước Bint và không gọi rubric thủ công là detector pass.
Nếu phiếu yêu cầu đích danh một tool thì thiếu tool giữ tiêu chí đó chưa đạt.

## 4. Sửa theo phát hiện và bàn giao

Sửa theo tác động đến người dùng: lỗi mất dữ liệu/tác vụ, accessibility/hiểu sai,
rồi nhất quán và polish. Chỉ implementer sửa trong scope; audit/reviewer đưa
finding và repro. Một đợt sửa rồi kiểm lại cùng trạng thái; chỉ mở rộng kiểm nếu
có thay đổi, lỗi hoặc rủi ro mới. Theo trần vòng sửa của Bint, không lặp để ép mọi
nhận xét thẩm mỹ về 0. Giữ finding chưa xử lý và lý do.

Hallmark Floor đã xác nhận phải sửa; Reflex sửa hoặc ghi lý do giữ theo component;
Finish trả lời, không tự thành lỗi chặn. Ngoại lệ theo yêu cầu người dùng phải trích
đúng yêu cầu, giữ hiển thị ngoại lệ trong kết quả, không đổi tên thành pass.

Test hành vi liên quan chạy theo thay đổi. Trong Bint, runner chạy verify theo
phiếu; ngoài Bint dùng `bint test affected --run` theo AGENTS.md. Báo cáo/ảnh riêng
không phải lý do chạy lại benchmark/full suite đã đạt; nếu cây đã đổi, ghi rõ mốc
xanh cũ không nghiệm thu cây mới. Không đổi verify command để né test đỏ.

## 5. Review và quyết định nghiệm thu

Reviewer là bước Bint riêng với implementer, đọc requirement/AC và diff, không
dùng plan làm chuẩn thay mục tiêu. Đọc ảnh đúng build và ghi critique trước kết
quả detector; sau đó đối chiếu audit. Trong bước Bint làm tuần tự, không spawn
subagent. Ghi rõ **critique tuần tự, cùng một reviewer**: đây là cách tích hợp của
dự án, không tự nhận đã chạy critique upstream với hai assessment cách ly.

Rà critique theo 10 nhóm: trạng thái hệ thống; ngôn ngữ quen thuộc; quyền kiểm
soát/thoát; nhất quán; ngăn lỗi; nhận ra thay vì phải nhớ; hiệu quả thao tác;
phân cấp/tiết chế; phục hồi lỗi; hướng dẫn đúng lúc. Đi qua hành động chính ở
góc nhìn người mới và người dùng bàn phím/mobile liên quan, ghi trở ngại cụ thể.

Audit ghi riêng 5 chiều của Impeccable: accessibility, performance, theming,
responsive, implementation integrity. Có thể chấm từng chiều 0–4 khi đủ bằng chứng
(0: không dùng được, 1: lỗi lớn, 2: thiếu sót đáng kể, 3: tốt còn lỗi nhỏ, 4: đầy đủ
trong phạm vi đã kiểm); chiều chưa kiểm ghi “chưa kiểm”, không gán 0 hoặc 4 và
không cộng tổng. Điểm là thông tin hỗ trợ, không bù lỗi hoặc AC chưa đạt.

| Mức ưu tiên | Dùng khi | Ghi vào Bint |
|---|---|---|
| P0 | Không hoàn thành tác vụ hoặc có lỗi dữ liệu nghiêm trọng đã chứng minh | critical trên trục Spec với repro |
| P1 | Trở ngại lớn, vi phạm accessibility đã xác nhận hoặc AC bắt buộc chưa đạt | high khi đáp ứng contract bằng chứng/repro; nêu bug/risk đúng thực chất |
| P2 | Bất tiện có cách tránh, tác động hữu hạn | medium theo bằng chứng |
| P3 | Craft hoặc lựa chọn thẩm mỹ | suggestion/low trên trục Standards |

Ghi một finding cho một vấn đề: màn + trạng thái + tác động + path:line + AC nếu
có + ảnh/command/repro + cách kiểm lại. Xác nhận/sửa/giữ từng candidate, tái kiểm
finding cũ bằng `checks` theo contract b-review. Thiếu bằng chứng bắt buộc là thiếu
nghiệm thu; thiếu một phép kiểm ngoài scope không chứng minh sản phẩm có bug.

Kết luận:

- **Đạt:** AC và bằng chứng bắt buộc đủ trên build đang duyệt, không còn lỗi chặn;
  các ngoại lệ và phần không áp dụng có lý do. Việc người dùng duyệt mẫu khi phiếu
  yêu cầu vẫn là bước riêng, không được agent tự suy ra.
- **Cần sửa:** có lỗi đã chứng minh; bàn giao finding và phép tái kiểm cho implementer.
- **Thiếu bằng chứng:** chưa kiểm được một phần bắt buộc; nêu đúng phần thiếu,
  nguyên nhân, bước tiếp theo. Không dùng “0 findings” hoặc test HTTP xanh để gọi đạt.

Dùng [mẫu báo cáo](ui-review-template.md). Reviewer chỉ đọc trả báo cáo qua
`bint task review`/phản hồi; implementer ghi báo cáo/ảnh trong scope. Cổng protected
paths, xác nhận verify, conflict hoặc giới hạn của Bint giữ nguyên; chỉ người dùng
chạy các lệnh duyệt dành cho người dùng. Quy trình này không phê duyệt phiếu cũ.
