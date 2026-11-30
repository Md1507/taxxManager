# Tinh chỉnh thẻ tháng mobile

Triển khai theo phương án người dùng đã duyệt. Chỉ sửa CSS/token và lưu feedback.

## Thay đổi

- Bốn nhãn dùng 13 px/400/#647268. Trước đây pseudo-element kế thừa độ đậm của ô dữ liệu, khiến Lương có số phát sinh đậm 500 trong khi nhãn ô bằng 0 đậm 400. Không có token màu riêng cho Lương.
- Tên tháng mobile và desktop đồng nhất 16 px/500/#1A1F1B.
- Nền Xem chi tiết #F0FAF2, nền Sửa #E9EFEA. Hai nút dùng lớp nền inset 4 px theo chiều dọc: nền cao 36 px, phần tử tương tác vẫn cao 44 px và toàn bộ phần trong suốt vẫn bấm được.
- Giữ dữ liệu, nhãn, bố cục hai cột, chữ nút 16 px/500, radius 4 px, khoảng cách ngang 16 px, aria-label và trạng thái nhấn/focus. Không thêm viền, bóng, gradient, icon hay animation.

## Kiểm tra trình duyệt

Orca, synthetic demo trên localhost:5088, hồ sơ Công ty A – 2026, tháng 5.

- 390 px: hai nút rộng 159 px tại x=28/203, cao 44 px, nền cao 36 px. Nhãn và giá trị có computed style đúng như phương án.
- 320 px: hai nút rộng 124 px tại x=28/168, cao 44 px, nền cao 36 px. document.scrollWidth=320. Hit test tại mép trên trong suốt trả về chính nút, không mất vùng bấm.
- Tab từ Xem chi tiết sang Sửa tháng 5, focus-visible=true, outline xanh 2 px. Đã xem ảnh 320 px và kiểm focus không bị cắt.
- 1440 px: tên tháng 500/#1A1F1B, nhãn hành động ẩn và SVG desktop vẫn hiện.

Ảnh: monthly-table-compact/mobile-390-polish-focus.png và monthly-table-compact/mobile-320-polish-focus.png.

## Tương phản chữ

Tính theo công thức độ chói tương đối sRGB của WCAG, trên các màu nền thực từ computed style.

| Chữ / nền | Tỷ lệ |
| --- | --- |
| Nhãn #647268 / #FFFFFF | 5,06:1 |
| Giá trị và tên tháng #1A1F1B / #FFFFFF | 16,72:1 |
| Số 0 #526057 / #FFFFFF | 6,63:1 |
| Xem chi tiết #395B40 / #F0FAF2 | 7,16:1 |
| Sửa #526057 / #E9EFEA | 5,68:1 |
| Xem chi tiết khi nhấn #395B40 / #D8EFDE | 6,31:1 |
| Sửa khi nhấn #526057 / #E2EAE3 | 5,40:1 |

Tất cả vượt ngưỡng AA 4,5:1 cho chữ thường. Phần trong suốt của vùng bấm nằm trên nền trắng.

## Kiểm chứng và giới hạn

`bint test affected --run` không chọn/chạy được test vì bgraph yêu cầu full nhưng chưa cấu hình eval.test_command. Không coi cổng này đã qua. Lượt kiểm chứng đầy đủ trước tinh chỉnh CSS này có 884 test qua và EF không có thay đổi model chưa migrate. Không chạy lại toàn bộ cho thay đổi chỉ CSS này. Lượt này kiểm browser tại 320/390/1440 px và bàn phím, không kiểm lại zoom 200% hay toàn bộ luồng tài khoản.
