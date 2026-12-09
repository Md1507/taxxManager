# Sửa cột khoảng thu nhập che thuế suất

Kết luận: đã sửa và kiểm trực tiếp lỗi ghim ngang ở 320, 390, 800 và 1440 CSS px. Zoom trình duyệt thực 200% còn thiếu bằng chứng; cổng test đầy đủ chưa hoàn tất vì DLL bị tiến trình khác khóa. Đây là tự kiểm của implementer cho lỗi cụ thể, không thay review độc lập hoặc nghiệm thu theme Đ0.

## Build và dữ liệu

Baseline HEAD `50f1bd363099c2b5313220230eb3f0fb7a9f55ee`. Bảng tháng và CSS sticky có từ commit `3870d45` ngày 28/11; markup tiêu đề bảng được sửa tiếp trong `a7b3e26`. Chúng không được tạo trong lượt review của phiên này.

Chỉ sửa `ForecastMonth.cshtml` và recipe đang sở hữu sticky trong `site.css`: thêm class `tax-brackets` cho bảng tháng, loại bảng này khỏi ghim ngang của cột đầu. Tiêu đề vẫn ghim dọc theo vùng bảng. Giữ nguyên vòng lặp, nhãn, tiền, thuế suất, tổng thuế, nguồn và mọi route/handler. Bảng xem trước 12 tháng và các bảng khác vẫn dùng quy tắc ghim cũ.

Host QA riêng tại `http://127.0.0.1:5199`, kho synthetic cũ `TEMP/taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c`, hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, revision 1, tháng 1. Không tạo lại marker/khóa hoặc lưu thay đổi dữ liệu. Trước sửa dùng host DLL đã đối chiếu ở báo cáo 09/12; sau sửa build cùng host project vào `TEMP/taxx-month-sticky-20261210/build`, build thành công, 0 lỗi/0 cảnh báo. Web DLL sau sửa SHA-256 `A1D12D7934E4F4783EF0E2F924AE7C54905F7B1BBF136BF178A16B8421BF7184`; CSS `30D37BC4FC3BD150839EC1F8C2A4BDF0E7F2F0A8E85D522D357DD88A7D9B2024`. Assets phục vụ trực tiếp từ cây tại thời điểm kiểm.

## Nhận định trước công cụ quét

Người đọc cần đối chiếu khoảng thu nhập, thuế suất và tiền thuế. Ảnh trước sửa ở 800 px tái hiện đúng phản hồi: cột khoảng thu nhập đứng yên khi cuộn ngang 79 px, che 79 px của cột thuế suất. Giữ cột có nhãn dài như vậy không giúp đọc số trên phần màn hình còn lại.

Sau sửa, cả tiêu đề lẫn dữ liệu cuộn cùng nhau. Nhãn bị khuất một phần ở mép vùng cuộn là kết quả cuộn ngang có chủ đích; có thể cuộn về để đọc toàn bộ. Không cắt dữ liệu, dùng ellipsis hoặc overflow-x:clip. Số vẫn căn phải, dùng Inter và token hiện có. Không đổi câu chữ hoặc tổ chức lại các phần khác.

[Ảnh trước 800](month-tax-brackets-sticky/before-800.png) và [ảnh sau 800](month-tax-brackets-sticky/after-800.png) dùng cùng fixture, viewport và vị trí cuộn. [Ảnh 390 khi cuộn bằng bàn phím](month-tax-brackets-sticky/after-390-keyboard.png) cho thấy thuế suất và viền focus. Có thêm ảnh sau 320 và 1440 trong cùng thư mục.

## Audit và bằng chứng

Đo qua Orca trên ứng dụng thật: đặt scrollLeft từ 0 đến tối đa 100 px rồi so độ dịch chuyển của ô đầu, header đầu và mép cột thuế suất. Trước sửa ô đầu dịch 0 px, chồng cột 79 px: phép kiểm không đạt. Sau sửa:

| Viewport | Cuộn ngang | Ô đầu và header dịch | Phần chồng cột | Tràn toàn trang |
|---|---:|---:|---:|---:|
| 320 | 100 px | −100 px | 0 px | 0 px |
| 390 | 100 px | −100 px | 0 px | 0 px |
| 800 | 79 px | −79 px | 0 px | 0 px |
| 1440 | Không cần cuộn | 0 px | 0 px | 0 px |

Cả năm hàng giữ đúng dữ liệu trước/sau, gồm thuế suất 5/10/20/30/35%, tiền thuế 500.000,00 đ và 450.000,00 đ ở hai bậc đầu; ba bậc sau bằng 0. Cuộn tiếp tới cuối vùng bảng vẫn tiếp cận được cột tiền thuế.

Ở 390 px, click thật vào vùng bảng có tabindex rồi nhấn ArrowRight: scrollLeft tăng từ 330 lên 370, `document.hasFocus()`, `:focus` và `:focus-visible` đều true, outline xanh 2 px. Đây là kiểm cuộn bàn phím, không phải kiểm toàn luồng Tab. Bảng 12 tháng kiểm đối chiếu: 390 px giữ grid và cột đầu static; 1440 px giữ table-row và cột đầu sticky.

Chrome QA profile riêng được mở để thử zoom thực. `orca computer hotkey ... --key Ctrl+0` trả `window_not_focused`; thử lại một lần với `--restore-window` vẫn trả “restoreWindow was requested but the target window is still not focused”. Chưa tăng zoom hoặc đổi JavaScript, không gọi resize/CSS zoom là zoom trình duyệt. No-JS, thiết bị touch và screen reader chưa kiểm lại; sửa đổi không thêm hành vi JavaScript hoặc thay semantic table. Không chấm điểm toàn trang từ phạm vi sửa nhỏ này.

Theo rubric Hallmark app/Impeccable của dự án, đã kiểm thứ tự đọc, nhãn–giá trị, nhận biết cột, quyền cuộn lại, nhất quán, bàn phím và phân cấp trong bảng. Không phát sinh thao tác nhập/lưu/xóa hoặc trạng thái lỗi mới. Accessibility và responsive có bằng chứng trong phạm vi trên, chưa đủ tuyên bố WCAG; theming giữ token; performance không thêm JS hoặc vòng lặp; implementation integrity được đối chiếu số liệu và test liên quan.

## Công cụ và kiểm thử

- `bint test affected --run`: không chạy test, báo “bgraph đòi chạy cả bộ test nhưng chưa có eval.test_command”. Không chỉnh cấu hình để che lỗi.
- Chạy `scripts/dev/verify-web-mvp.ps1`: dừng ở build vì MSB3027/MSB3021, DLL trong output Web.Tests đang được tiến trình khác sử dụng. Không dừng tiến trình của phiên khác; không gọi cổng này đã qua.
- Chạy `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore --disable-build-servers -m:1 -p:OutDir=C:/Users/LENOVO/AppData/Local/Temp/taxx-month-sticky-20261210/test-bin/ --filter 'FullyQualifiedName~ForecastMonthHttpTests|FullyQualifiedName~ThemeSampleBlackBoxTests'`: **22/22 đạt**, output riêng để tránh khóa DLL. Hai cảnh báo xUnit2031 thuộc test khác có sẵn. Không sửa test đóng băng.
- `floor.sh site.css`: F1=1 là repeat(3,...) chứ không phải số liệu bịa; R0=3 là Google/QR ngoài phần sửa; R5=3 là comment stamp; các luật quét còn lại 0. Quét thêm bản sao nguyên byte ForecastMonth.cshtml đuôi html ở TEMP: mọi luật quét 0. Đây là source scan, không thay render.
- Hallmark sloplint trên CSS: 7 FAIL, 2 WARN, 1 NOTE có sẵn về Google/QR, sticky dọc, container, justified và spacing. Không phát hiện candidate mới do thay đổi này; không gọi toàn stylesheet pass. Impeccable detector không chạy, dùng rubric của quy trình dự án.
- `git diff --check` không báo lỗi whitespace. Một lệnh đọc guide Orca chạy từ repo đã thêm một dòng crashpad vào `debug.log`; giữ nguyên log, chuyển mọi thao tác Orca tiếp theo sang TEMP. Không restore hoặc xóa log để che phát sinh.

Áp dụng [k:01M9AD99HZ2RJW22DEHNZY03ED], [k:01M98MC8HDMHYC9MC3QNJE7QPG] và [k:01M8F671GP7FD4E6G4CVEW6E7R]. CLI cite không dùng được ngoài Bint run vì thiếu BINT_RUN_ID; ghi trích dẫn tại đây. Đã ghi một mục tri thức candidate về việc dùng chung recipe sticky, không tự duyệt.

## Bàn giao

Lỗi cột khoảng thu nhập che thuế suất đã hết ở các viewport đã kiểm. Cổng đầy đủ và zoom thực giữ giới hạn nêu trên. Chỉ đóng tab và host/cửa sổ QA riêng do lượt này tạo; giữ dữ liệu và tài nguyên của người dùng. Không thay đổi kết luận của review Đ0 hoặc chốt theme thay người dùng.
