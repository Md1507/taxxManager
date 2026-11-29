# Đ6i: passkey, mã dự phòng và đăng nhập gọn

29/11/2026. Triển khai trong Development + SyntheticDemo + loopback/HTTPS. Review trong phiên triển khai, chưa phải review bảo mật độc lập. Không gửi Google/email thật hay đăng ký Windows Hello của người dùng.

## Kết quả

Passkey qua Identity/WebAuthn thật, UV/resident key bắt buộc, origin HTTPS localhost cố định. Server nonce bổ sung ghim user/stamp/purpose/challenge, hết hạn 2 phút và tiêu thụ một lần. Hỗ trợ thêm/gỡ, đăng nhập discoverable, cùng kho sau host restart. Registry Identity nâng schema cộng thêm, fail closed khi dữ liệu/schema không hợp lệ; không sửa migration thuế.

10 mã dự phòng ngẫu nhiên 128 bit, chỉ hiện ở response tạo; chỉ lưu SHA-256 theo user. Reset/tiêu thụ cùng transaction và gate, thu hồi phiên, giữ kho. Tạo lại/gỡ cần credential và xác nhận thay bộ cũ. Export chỉ metadata passkey/số mã còn; xóa tài khoản cascade gỡ credentials/tokens.

Google tự tiếp tục qua bridge cùng origin rồi POST có CSRF để hoàn tất liên kết, không còn hai lần bấm tiếp tục/lưu. Không tự submit form lỗi hoặc gỡ. Cookie ứng dụng vẫn Strict; không ghi liên kết bằng GET. Google mới vẫn cần đồng ý phạm vi dữ liệu thử. Luồng/cấu hình ở `docs/design/account-sign-in-options.md`.

Sau phản hồi người dùng, đăng nhập đưa form mật khẩu lên trước, Google/passkey phía dưới; bỏ subtitle/note/footer lặp ở màn này. Chỉ hiện lỗi hoặc kết quả thao tác thực tế. Giữ xanh/Inter, một primary, không divider. Quy tắc được bổ sung vào phần trình bày của AGENTS.md. Tên passkey không bắt buộc; bước nhập mã Authenticator là yêu cầu tiếp theo, không thuộc kiểm chứng Đ6i này.

## Kiểm chứng

Cổng đầy đủ `scripts/dev/verify-web-mvp.ps1` qua:

```text
Core 209, Data 332, Web 292
833 passed, 0 failed, 0 skipped
EF: No changes have been made to the model since the last migration.
```

Log `%TEMP%/taxmanager-passkey-final-complete.log`. Build không lỗi, còn hai cảnh báo xUnit2031 cũ trong ForecastPersistenceBlackBoxTests. Sau chỉnh thứ tự/bỏ note login, build và 4 test login/Google/recovery liên quan qua (`%TEMP%/taxmanager-passkey-layout-test.log`).

`bint test affected --run` trước khi thêm báo cáo chạy Web 292/292 qua. Sau ảnh/audit, `selection.widening` mở scope full vì unknown_file, command rỗng do eval.test_command chưa cấu hình; không báo lượt này là test pass. Cổng đầy đủ ở trên thay thế theo [k:01M8F671GP7FD4E6G4CVEW6E7R].

Giữ nguyên app người dùng đang chạy; build riêng dưới `.dotnet/<tên-kiểm-chứng>` (đã ignore), restore trước. Lần đầu dùng TEMP làm các test tìm source root kiểm hash migration không tìm được TaxManager.sln; chuyển artifacts vào dưới repo thì qua. Không sửa test/hash/migration để che lỗi. Một lượt giữa chừng dùng DLL test được build trước thay nhãn Google đã fail 1 assertion text; nguồn đã sửa đúng nhãn mới, cổng cuối 833/833 qua.

HTTP tests dùng authenticator ES256 synthetic tạo attestation/assertion thật qua framework; kiểm sai origin/challenge/UV/signature/user, crossOrigin, CSRF, hết hạn, cookie replay, đổi chủ, khóa/xóa, gỡ/revoke sessions, restart, registry legacy, export/delete, Google-only proofs, code concurrency/one-use. Không mock handler WebAuthn.

## Browser

Orca render HTML từ host HTTPS thật qua HTTP mirror do chứng chỉ test không được webview tin cậy; form mirror không gửi dữ liệu. 14 trạng thái × 320/1280 = 28 ca axe WCAG A/AA/2.1/2.2: không violation, không tràn, mỗi trạng thái một primary. Login được kiểm lại sau đổi thứ tự/bỏ note; DOM xác nhận input trước Google/passkey và không note thường trực. Ảnh `2026-11-29-passkey-login-320.png`, `2026-11-29-passkey-login-1280.png`; số liệu `2026-11-29-passkey-ui-audit.json`.

Probe browser giả lập cancellation cho thấy chỉ Options được gọi, không Complete; trả lỗi có focus, gỡ busy và bật lại nút. Unsupported không request. Enter thật trong Name chọn Add, không Remove. Script Google chỉ tự POST form ready; không form lỗi/gỡ. Chi tiết `2026-11-29-passkey-interaction-audit.json`. Probe là kiểm JS/fallback, không chứng minh native Windows Hello hoặc cookie SameSite trong luồng Google thật.

## Giới hạn và nguồn

Passkey chỉ gắn tài khoản đã có; chưa hỗ trợ passkey-only creation/reauth nhạy cảm. Google-only muốn gỡ Google vẫn cần đặt mật khẩu riêng. Data Protection cookie/email vẫn ephemeral theo giới hạn development. Mã/credentials lưu bền trong registry và cùng synthetic key; không mở ứng dụng qua mạng.

UX tham khảo [Google passkey journeys](https://developers.google.com/identity/passkeys/ux/user-journeys), [Google sign-in](https://developers.google.com/identity/siwg/best-practices), [GitHub login](https://github.com/login). Logo Google từ [brand assets](https://developers.google.com/identity/branding-guidelines), biểu tượng passkey từ [Material Symbols](https://fonts.gstatic.com/s/i/short-term/release/materialsymbolsoutlined/passkey/default/24px.svg). Contract và cách bật passkey nằm trong tài liệu thiết kế.

Tri thức mới chỉ ở candidate, chưa publish: 01M8JSJWK7P12WJPJDGSB0C0YK (artifacts/source root), 01M8JSKR9MG90QS4E5M26JBY62 (bridge Strict).
