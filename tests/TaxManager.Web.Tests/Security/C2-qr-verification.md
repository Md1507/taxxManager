# Báo cáo duyệt UI — QR TOTP sau sửa CSP

Kết luận: đạt kiểm tra tải/hiển thị QR trong phạm vi sửa CSP; không phải nghiệm thu toàn bộ UI.
Phạm vi: `/tai-khoan/xac-thuc-hai-buoc?handler=Start`, sau xác nhận mật khẩu synthetic.
Reviewer: implementer tự kiểm, tuần tự; không phải review độc lập.
Phương pháp: hợp đồng Hallmark app/Impeccable Operate của dự án; không redesign.

## Build và dữ liệu

- HEAD `fa1296eeef5253b1c70f233405b2e8f5fef8ef3c` cộng diff C2 chưa commit.
- Build Debug/net10.0 hiện tại từ worktree tác vụ; host QA nạp bản sao output sau khi build các sửa Google/CSP.
- Host HTTPS loopback riêng, fixture synthetic tạo qua `LocalAccountsHttpTests`; không dùng tài khoản thật.
- Orca embedded browser, viewport 390 × 844 CSS px, scale 1; không thay zoom/JS.
- Ảnh bằng chứng nằm trong log tác vụ: `logs/c2-totp-qr-390.png`.

## Critique trước detector

Hành động chính là quét QR rồi nhập mã. Sau sửa, QR hiển thị rõ, nhãn mã 6 số,
focus và hai hành động Kiểm tra/Hủy còn nguyên. Hướng dẫn nhập thủ công nằm trong
disclosure có nhãn rõ. Không đổi bố cục, copy, token màu/font, thông tin đồng ý
hay điều hướng. Không còn trở ngại ảnh bị CSP chặn trong trạng thái đã kiểm.

## Audit và ma trận bằng chứng

| Trạng thái | 320 | 390 | 1440 | Zoom 200% | Bằng chứng |
|---|---|---|---|---|---|
| TOTP Start, QR | Chưa kiểm | Đạt tải/hiển thị | Chưa kiểm | Chưa kiểm | Ảnh QR rõ, fallback và ô mã/hành động còn hiển thị |

Browser xác nhận `complete=true`, `naturalWidth=305`, `naturalHeight=305`,
bề rộng hiển thị khoảng 240 CSS px. Chỉ đọc kích thước ảnh; không xuất seed/cookie.
CSP dùng `img-src 'self' data:`; `default-src 'self'`, object/base/frame policy giữ nguyên.

| Chiều audit | Kết quả | Giới hạn |
|---|---|---|
| Accessibility | Chưa chấm | Có nhãn ảnh và focus ô mã trong ảnh; chưa kiểm toàn bộ bàn phím/screen reader |
| Performance | N/A cho ảnh này | AC-5 có phép đo riêng; không suy hiệu năng từ screenshot |
| Theming | Không thay | Không sửa stylesheet/markup |
| Responsive | Kiểm giới hạn | Chỉ viewport 390px |
| Implementation integrity | Đạt phạm vi QR/CSP | Browser tải PNG thành công, fallback vẫn tồn tại; HostTests kiểm policy |

## Công cụ và phát hiện

- Orca: nhập mật khẩu synthetic qua stdin, click Thiết lập, kiểm kích thước ảnh và xem screenshot thật.
- Hallmark sloplint/Impeccable detector: chưa chạy; không có sửa layout/CSS/markup để nghiệm thu thiết kế mới.
- Finding QR của review C2 đã sửa và tái kiểm bằng browser, không chỉ kiểm DOM HTTP.
- Không sửa yardstick đóng băng. Không suy kết luận cho các viewport/zoom/JS-off chưa kiểm.

## Bàn giao

Viewport đã reset, tab QA riêng đã đóng, host QA đã dừng. Tab người dùng giữ nguyên.
Các fixture benchmark được khởi động mới, tách khỏi tài khoản đã thao tác TOTP để không dùng cookie bị đổi stamp.
