# Authenticator 6 số — 29/11/2026

Người dùng chọn TOTP Authenticator theo luồng GitHub. Đ6j bổ sung thiết lập 2FA opt-in vào tài khoản local synthetic; giữ mật khẩu trước, Google/passkey sau và palette xanh/Inter. Không có phí gửi mã hoặc dịch vụ QR bên ngoài.

## Kết quả

- Thiết lập: mật khẩu → QR/khóa thủ công → kiểm mã → lưu 10 mã dự phòng → xác nhận bật. Cần đồng ý thay bộ mã cũ khi còn mã. GET không cấp lại QR/seed hoặc bật 2FA; setup hết hạn 10 phút.
- Đăng nhập bằng mật khẩu chỉ cấp pre-auth; nhập đúng mã mới mở dữ liệu. Một ô nhập cho phép dán mã, autocomplete one-time-code, một primary; dùng mã dự phòng/hủy là hành động phụ. Không note thường trực.
- TOTP qua provider Identity thật (SHA-1/6 số/30 giây), counter bền vững chặn dùng lại cả sau restart. Nonce server ghim user/security stamp/đích/hạn 5 phút, một lần; kiểm fresh sau account gate. Code sai áp lockout/rate limit; trạng thái xóa/khóa/hết hạn bị từ chối.
- Seed mã hóa AES-GCM bằng key ring synthetic bền vững với AAD theo user/mục đích; ciphertext tráo chủ không giải được. Không fallback plaintext. QRCoder tạo ảnh cục bộ. Không đổi migration thuế hoặc schema Identity.
- Tắt cần mật khẩu + mã mới, xóa seed/counter và thu hồi phiên khác. Mã dự phòng sau password đăng nhập một lần, giữ TOTP. Khôi phục mật khẩu bằng mã dự phòng xóa seed/tắt TOTP; email reset vẫn giữ TOTP. Google/passkey UV giữ cách đăng nhập độc lập.
- Export chỉ thêm trạng thái TwoFactorEnabled, không seed/counter/setup proof/QR. Thông báo dữ liệu thử v7 giữ claim cũ và yêu cầu xác nhận bản mới trước khi mở hồ sơ.

## Kiểm chứng

Kiểm hẹp HTTP trước cổng đầy đủ: 15/15 qua, gồm enrollment, password/pre-auth, code replay/concurrency, nonce replay, stamp/expiry/lockout/deletion, backup code, disable, encrypted seed/restart, Google/passkey và email reset. Sau đó bổ sung kiểm setup hết hạn, xác nhận thay mã cũ, counter qua restart.

Cổng cuối `scripts/dev/verify-web-mvp.ps1` mã thoát 0: Core 209/209, Data 332/332, Web 310/310, tổng 851/851; EF báo không có model changes. `git diff --check` sạch. Không đổi/làm yếu test hay hash migration.

Log: `%TEMP%/taxmanager-totp-targeted-final.log`, `%TEMP%/taxmanager-totp-full.log`. Build riêng trong `.dotnet/totp-verification` để giữ app người dùng đang chạy; restore solution trước script. Hai cảnh báo xUnit2031 có sẵn ở ForecastPersistenceBlackBoxTests.

`bint test affected --run` không chạy được test: bgraph mở scope full vì ảnh/tệp audit chưa có ánh xạ và eval.test_command rỗng. Đã đọc JSON selection; dùng trực tiếp `scripts/dev/verify-web-mvp.ps1` cho Core/Data/Web và EF theo [k:01M8F671GP7FD4E6G4CVEW6E7R]. Test restart dùng host mới cùng root/key theo [k:01M8CBFTQHZAEP0A2M9H7GWSHN].

## Browser

Orca render 8 trạng thái từ HTML SSR của host HTTPS thật qua mirror local: ban đầu, QR, mã dự phòng, đã bật, tài khoản, nhập mã, mã dự phòng đăng nhập và mã sai. Mirror chặn submit, chỉ dùng tài khoản synthetic; không phải kiểm chứng cookie HTTPS bằng browser. HTTP tests dùng handler/cookie thật.

16 ca ở 320/1280 px: axe WCAG A/AA/2.1/2.2 không violation hoặc incomplete, không overflow, mỗi màn đúng một primary, các ô mật khẩu trả về rỗng. Đã xem ảnh mobile/desktop; không có khung đậm hoặc divider. Số liệu `2026-11-29-authenticator-ui-audit.json`; ảnh màn nhập mã `2026-11-29-authenticator-login-320.png`, `2026-11-29-authenticator-login-1280.png`. Không đưa QR/seed/mã dự phòng vào ảnh báo cáo.

## Giới hạn và nguồn

Chỉ bản development local synthetic. Chưa nghiệm thu quét QR bằng điện thoại thực, Google thật hoặc Windows Hello/Touch ID. Cookie và email link vẫn theo key ephemeral hiện có; seed TOTP/counter và mã dự phòng giữ khi mở lại cùng kho/key. App đang mở chưa bị dừng hoặc khởi động lại.

Luồng theo [GitHub Authenticator](https://docs.github.com/en/authentication/securing-your-account-with-two-factor-authentication-2fa/configuring-two-factor-authentication). [ASP.NET Core TOTP](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-enable-qrcodes?view=aspnetcore-10.0) nêu giới hạn dùng lại mã của provider mặc định và khuyến nghị để external provider xử lý xác thực riêng. Ứng dụng bổ sung counter và nonce server, không thay validator gốc bằng mock.

Tri thức mới `01M8JTZ0KVYJBX24BRH7633BSK` ở candidate/origin agent, chưa publish. CLI ngoài phiên Bint mặc định nhận origin human; bản ghi nhầm vừa tạo đã được gỡ và tạo lại đúng origin agent, không giữ phê duyệt thay người dùng.
