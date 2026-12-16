# QA bổ sung — nhãn Thực tế

Kết luận: finding .3 đã sửa trong phạm vi tái kiểm. Điều phối kiểm browser sau implementer, không thay review độc lập Bint. Phương pháp Hallmark app/Impeccable Operate theo quy trình dự án; kế thừa QA còn hiệu lực, chỉ kiểm lại trạng thái và bố cục chịu ảnh hưởng.

## Build và dữ liệu

HEAD db84439c8f7f0356341b3ebd770ca58fae9e5fc8. Partial _ForecastMonths.cshtml SHA256 C557432573818A1A57EA2097F2B9CBBE36958F4B16EA8B1F95732F7473D96211. Đã dừng riêng host QA cũ, build lại helper Host.csproj tham chiếu đúng worktree bằng SDK local, --no-restore: thành công, 0 lỗi. Có cảnh báo NU1902 cho Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.15; không đổi package trong lượt này. Khởi động lại host tại 58143 với đúng SyntheticStore/key cũ taxmanager-web-demo-e6af0533df9442cfb02de412e3a4a96e.

Fixture profile ea05b789-859f-4da8-a076-8eac6b601611, revision 3, gross 31.000.000,50. Dùng control thật trong Orca: gross Actual; tháng 1 bảo hiểm/người phụ thuộc/khấu trừ Actual; tháng 2 người phụ thuộc Assumed cùng lý do synthetic; phần còn lại Planned. Không Save. Lần đầu thiếu lý do Assumed bị xác thực từ chối đúng hợp đồng, sau khi bổ sung lý do Preview thành công.

## Critique và audit hẹp

Ảnh trước qa-actual-hidden-20261216.png không có nhãn gross Actual. Ảnh mới qa-actual-mixed-1440-20261216.png và qa-actual-mixed-320-20261216.png đã được mở xem: số giữ vai trò chính; nhãn Thực tế xanh, Dự kiến trung tính, Giả định nâu nhẹ nằm bên dưới giá trị. Bốn nhãn tháng 1 hiện rõ, số 0 vẫn khác Chưa nhập. Không thêm panel/ghi chú/đường kẻ hoặc thay hành động.

| Viewport CSS px | Nhãn có hộp layout nhìn thấy | Nhãn ẩn/clip | Nhãn vượt ô | Tràn trang |
|---|---:|---:|---:|---|
| 1440×960 | 47 | 0 | 0 | Không, scrollWidth 1425 |
| 1025×960 | 47 | 0 | 0 | Không, scrollWidth 1010 |
| 390×960 | 47 | 0 | 0 | Không, scrollWidth 375 |
| 320×960 | 47 | 0 | 0 | Không, scrollWidth 305 |

qa-actual-mixed-metrics-20261216.json chứa số đo từng badge: 15 Thực tế + 31 Dự kiến + 1 Giả định; 12 hàng, một khấu trừ tháng 12 thiếu, khấu trừ tháng 1 bằng 0. “Nhìn thấy” ở đây là hộp layout không bị clip/visibility hidden/display none, không phải mọi hàng cùng nằm trong viewport. Đo rect từng badge so với td; ảnh cả bốn viewport lưu cạnh báo cáo.

Sau đó nhập thêm khấu trừ tháng 12 chỉ trên bản nháp: Preview có đủ 48 nhãn (15 Actual/32 Planned/1 Assumed), 0 nhãn ẩn, 12 hàng, revision vẫn 3; qa-actual-full48-20261216.json. Viewport ghi nhận lúc đó 923 CSS px, không lấy số đo này thay phép kiểm bốn viewport ở trên.

Sàn b-ui chạy script nguyên bản từ cây chính qua Git Bash trên bản sao HTML nguyên byte của Razor trong TEMP, không sửa script: floor-actual-final-20261216.txt, tất cả candidate tự động bằng 0. Đọc thủ công diff chỉ bốn nhánh Actual trở thành _ForecastStatus; không thêm điều khiển, token hay motion. Scanner nguồn không render Razor, không coi 0 candidate là chứng minh UX. Hallmark/CSS và no-JS/zoom/bàn phím giữ bằng chứng trước vì không đổi recipe CSS/form/JS trong sửa này; không chạy lại ma trận đầy đủ.

## Bàn giao

AC-1 có scan bổ sung, AC-2 có tái kiểm finding .3 và ảnh/số đo mới; kết luận cuối thuộc review Bint. Các phần accessibility/performance/theming khác không đổi, không chấm lại điểm toàn app. Giữ giới hạn P2 focus Lưu ở cửa sổ thấp trong qa-after-skip-fix-20261216.md.

Đã điều hướng GET lại hồ sơ, khôi phục viewport 923×751/scale 2/scroll 45: gross 31.000.000,50, Status Planned, người phụ thuộc tháng 2 Planned, khấu trừ tháng 12 trống, revision 3 (qa-actual-restored-20261216.json). Không Save, không đổi zoom/JS Chrome, giữ tab và host synthetic cho review. Chưa land hoặc rollout theme toàn app.
