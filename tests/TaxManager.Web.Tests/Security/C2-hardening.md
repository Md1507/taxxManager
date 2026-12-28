# C2 hardening: quyết định và bằng chứng synthetic/local

Tài liệu này ghi các quyết định của C2 cho môi trường `Development + SyntheticDemo +
loopback`. Nó không phải security approval, chứng nhận ASVS hoặc quyết định mở public.
Các lựa chọn bên dưới phân biệt rõ control đang có với đề xuất chưa triển khai.

## Cách đọc và nguồn

Mục tiêu đối chiếu là ASVS 5.0.0 Level 2 trong [ma trận nội bộ](../../../docs/security/asvs-l2-matrix.md),
baseline phát hành và gap register ([release-baseline.md](../../../docs/security/release-baseline.md),
[gap-register.md](../../../docs/security/gap-register.md)). Nguồn chuẩn ASVS là
[OWASP ASVS 5.0.0](https://github.com/OWASP/ASVS/releases/tag/v5.0.0). Các test HTTP được
liệt kê là bằng chứng trong host synthetic; chúng không đóng các gap cần kiểm trên host đích.

Khi route, actor, loại dữ liệu, provider hoặc môi trường thay đổi, phải xem lại quyết định
tương ứng. Nếu chưa có test hoặc bằng chứng vận hành, trạng thái vẫn là “chưa chứng minh”.

## Ma trận control C2

| Chủ đề / mục tiêu | Rủi ro | Control hiện có và bằng chứng | Trạng thái | Giới hạn cần xem lại |
|---|---|---|---|---|
| **Transport và host boundary**: credentials và dữ liệu synthetic chỉ đi qua host local được cho phép. | Host ngoài loopback, Host header giả hoặc HTTP credentials có thể đưa request ra ngoài ranh giới dự kiến. | `DemoApplication` yêu cầu `Development`, `SyntheticDemo=true`, bind loopback; accounts bật HTTPS và từ chối Host/remote address khác. `HostTests` và `LocalAccountsHttpTests` kiểm request HTTP/Host giả và guard. Đối chiếu ASVS V14.2.1, V14.4.1 và baseline mục Host boundary. | **Đang có, kiểm synthetic** | Chưa phải TLS/certificate lifecycle cho production; xem lại trước khi đổi binding, proxy hoặc public hosting. |
| **Headers và cookie**: giảm context confusion và CSRF. | Browser render response sai context, cache secret, hoặc gửi session cookie qua kênh/cross-site không phù hợp. | Pipeline đặt `Content-Security-Policy`, `X-Content-Type-Options: nosniff`, `Cache-Control: no-store`; Identity cookie dùng `__Host-`, `Secure`, `HttpOnly`, `SameSite=Strict`; external cookie được giới hạn theo flow. `HostTests`, `LocalAccountsHttpTests` và các test Google kiểm header/cookie. Đối chiếu ASVS V3.2.1, V3.3.1, V3.3.2, V3.3.3. | **Đang có, kiểm synthetic** | CSP và cookie chưa được kiểm trên mọi browser/deployment combination; xem lại khi thêm asset ngoài origin hoặc OAuth provider khác. |
| **Authentication và lockout**: ngăn credential stuffing và không echo secret. | Password thử sai, enumeration hoặc response lỗi có thể làm lộ secret hoặc cho phép brute force. | ASP.NET Identity hash password; account-entry có fixed-window rate limit; lockout bật khi password sai. `LocalAccountsHttpTests.Invalid_credentials_do_not_echo_passwords_and_failed_logins_lock_out` kiểm response không echo và trạng thái lockout. Đối chiếu ASVS V2.1.1, V2.4.1, V6.2.1, V6.4.1. | **Đang có, kiểm synthetic** | Chưa có quota/resource policy toàn hệ thống; gap G-09 vẫn mở. Xem lại khi có upload, API hoặc nhiều worker. |
| **Session và revocation**: session cũ không tiếp tục đọc/ghi sau expiry, security-stamp đổi hoặc account deletion. | Cookie bị replay sau logout, đổi credential, xóa account hoặc trong lúc account gate chờ có thể truy cập dữ liệu. | Account gate đọc lại user và kiểm security stamp/expiry sau gate; Identity cookie ngắn hạn; deletion/reset/MFA/passkey thay đổi stamp và thu hồi session. `AccountSessionHttpTests`, `EmailRecoveryHttpTests`, `TwoFactorHttpTests`, `PasskeyHttpTests` kiểm expiry, revocation và replay. Đối chiếu ASVS V7.2.1, V7.3.1, V7.4.2, V7.4.3, V9.2.1. | **Đang có, kiểm synthetic** | Key ring của demo là ephemeral; session/recovery không được xem là durable qua restart. Persisted key lifecycle thuộc RF11 và phải xem lại trước production. |
| **CSRF và authorization**: request hợp lệ của account A không tác động account B. | CSRF, IDOR/BOLA hoặc đổi subject trong form có thể đọc/ghi profile, history, restore hoặc account khác. | Razor antiforgery trên POST; store được chọn từ subject server-side; account gate kiểm lại ownership. `LocalAccountsHttpTests` kiểm thiếu token, stale form, cross-account profile/history/report/restore/preview. Đối chiếu ASVS V4.2.1, V8.2.2, V8.3.1, V8.4.1. | **Đang có, kiểm các route đã nêu** | Chưa phải review độc lập cho mọi route hoặc field; gap G-11 vẫn mở. Xem lại khi thêm route hoặc quyền quản trị. |
| **Recovery và MFA**: proof của một mục đích chỉ dùng một lần cho đúng subject. | Recovery token, backup code, TOTP, passkey ceremony hoặc Google state bị replay/đổi subject. | TOTP challenge ghim subject/stamp/purpose/expiry và counter; backup code hash và consume một lần; email recovery kiểm pending request, purpose và expiry; passkey kiểm ceremony/purpose; Google chỉ lấy `sub`, PKCE/state và `SaveTokens=false`. `TwoFactorHttpTests`, `BackupCodesHttpTests`, `EmailRecoveryHttpTests`, `PasskeyHttpTests`, `GoogleSignInHttpTests` kiểm replay, sai subject, expiry và restart. Đối chiếu ASVS V6.4.2, V7.2.1, V9.2.2, V10.1.1, V10.1.2. | **Đang có, kiểm synthetic** | Demo dùng Data Protection ephemeral nên email token hết hiệu lực khi host restart; đó là giới hạn đã chọn cho synthetic, không phải token persistence. Xem lại khi cần email production hoặc đổi key ring. |
| **Error và logging boundary**: lỗi perimeter/identity không trả password, token, OTP, key, tiền hoặc stack trace. | Thông báo lỗi hoặc log có thể trở thành kênh rò rỉ. | Handler dùng thông báo chung cho lỗi external; response tests trong nhóm Security kiểm không echo password/token/OTP và không trả stack trace. Audit payload được bảo vệ ở Data layer. Đối chiếu ASVS V16.2.5, V16.5.1, V16.5.3. | **Có một phần; kiểm synthetic** | Inventory logging, retention, alerting và sink của môi trường đích chưa hoàn tất; gap G-08 vẫn mở. Không coi việc host demo tắt provider là monitoring production. |

## Các lựa chọn và lý do

| Lựa chọn | Phương án khả thi đã cân nhắc | Lý do chọn hoặc loại | Đánh đổi, chi phí, giới hạn và điều kiện xem lại |
|---|---|---|---|
| **Identity cục bộ + account gate + security-stamp recheck** (đang có) | OAuth-only; một cookie tự viết; hoặc chỉ kiểm `User.Identity` một lần. | Chọn Identity để subject, lockout và ownership nằm trong host; recheck sau gate xử lý thay đổi đồng thời. Loại cookie tự viết vì bỏ qua cơ chế stamp/lockout; OAuth-only không phù hợp recovery local hiện tại. | Tăng chi phí kiểm nhiều flow và không cung cấp SSO. Không chứng minh production identity. Xem lại nếu có multi-tenant/public host hoặc yêu cầu SSO. |
| **Cookie `__Host-`, Secure, HttpOnly, Strict và no-store/CSP** (đang có) | Cookie domain rộng; SameSite=Lax/None; chỉ dựa vào CSRF token; cache response mặc định. | Chọn cấu hình chặt cho local first-party form, kèm antiforgery server-side và headers ở đầu pipeline để cả response bị từ chối có header. Loại domain cookie rộng và cache mặc định vì tăng phạm vi replay/rò rỉ. | Strict yêu cầu bridge cùng-origin cho một số OAuth redirect; có chi phí tương thích browser và cần kiểm asset ngoài origin. Xem lại khi thêm cross-site integration hoặc CDN. |
| **TOTP challenge nonce + counter và backup code consume một lần** (đang có) | Chỉ dựa vào Identity pre-auth cookie; AuthenticatorTokenProvider mặc định không có counter bền vững; cho phép dùng lại mã trong window. | Chọn challenge ghim subject/stamp/purpose/expiry và consume/counter để cookie nhận diện không bị coi là proof; loại reuse vì replay. | Cần state durable và đồng bộ counter; clock drift và recovery support làm tăng chi phí. Xem lại khi đổi MFA provider, device model hoặc có distributed host. |
| **Google chỉ lấy `sub`, PKCE/state, không lưu token** (đang có khi provider bật) | Lấy email/profile để tự ghép account; lưu access/refresh token; OAuth không PKCE. | Chọn định danh bất biến theo provider và linking có opt-in; loại ghép theo email và lưu token vì tăng cross-account/provider blast radius. PKCE/state bind flow với browser transaction. | Không tự khôi phục account theo email và cần người dùng xác nhận linking. Xem lại khi có policy account linking, provider thứ hai hoặc yêu cầu offline API. |
| **Vé đăng nhập Google dùng một lần ở server** (đã bổ sung sau review) | Chỉ xóa external cookie; giảm TTL; lưu vé trong registry bền vững. | Cookie đã sao chép vẫn hợp lệ dù browser nhận lệnh xóa. `GoogleLoginTickets` ghim Google subject, user và security stamp tại callback; kiểm và tiêu thụ sau account gate trước khi phát session. Tạo account cũng tiêu thụ vé trước khi ghi. Chọn state trong process vì demo đã dùng cookie keys ephemeral; không thêm schema hay state bền vững không cần thiết. `GoogleSignInHttpTests` kiểm vé đã dùng sau logout, vé chưa dùng sau đổi stamp và vé tạo account. Đối chiếu ASVS V7.2.1/V7.4.1 và review C2. | TTL 5 phút, tối đa 2048 vé trong process; restart hủy vé. Lỗi sau tiêu thụ yêu cầu đăng nhập Google lại. Không thay thế PKCE/state/correlation, không đổi flow liên kết hay bridge Strict. Xem lại khi triển khai nhiều process, key ring bền vững hoặc cần recovery giữa các host. |
| **CSP cho phép ảnh `data:` bằng `img-src` riêng** (đã sửa sau review) | Mở `default-src data:`; bỏ CSP; hoặc thêm endpoint QR có xác thực. | `TwoFactorModel` tạo PNG trong bộ nhớ dưới dạng data URL. Chỉ `img-src 'self' data:` cho phép ảnh đó; không mở nguồn script/object/base. Endpoint QR là phương án khả thi nhưng cần quản lý lifetime/truy cập và một request chứa seed bổ sung; chưa cần cho flow setup hiện tại. Đối chiếu ASVS V3.4.3/V3.4.6 và `HostTests`; đã kiểm ảnh tải thực trong Orca. | `data:` được phép cho ảnh trên các trang dùng policy chung, không chỉ QR; xem lại khi thêm upload/render ảnh từ người dùng hoặc khi cần CSP riêng từng trang. Không dùng inline script hay `unsafe-inline`. |
| **Ephemeral Data Protection trong SyntheticDemo** (đang có, cố ý giới hạn) | Persist key ring local; KMS/HSM; key ring dùng chung production. | Giữ ephemeral để kho synthetic local không được coi là production durable; recovery link hết hạn khi host restart được kiểm riêng. Persist/KMS/HSM chưa triển khai và không được tuyên bố đã chọn cho production. | Restart làm token email và một số cookie hết hiệu lực; vận hành key lifecycle chưa có. Chỉ xem xét lại ở ticket vận hành riêng sau khi có ACL, rotation, escrow và restore drill. |
| **Fixed-window rate limit account-entry** (đang có) | Không giới hạn; token bucket toàn hệ thống; distributed rate limiter; CAPTCHA. | Chọn fixed-window per account-entry vì đơn giản, tái lập được trong single-host synthetic và đủ chứng minh 429/lockout. Chưa chọn distributed limiter/CAPTCHA vì chưa có deployment nhiều node và usability decision. | Không bảo vệ đầy đủ DoS toàn hệ thống; boundary window có thể burst. Xem lại khi có public/multi-worker host, account enumeration risk hoặc quota/cost mới. |
| **Bằng chứng HTTP black-box + benchmark cùng fixture** (đang có/đề xuất đo) | Chỉ unit test; benchmark startup/login; benchmark bằng browser hoặc tải phân tán. | Chọn HTTP black-box vì đo đúng boundary và response thực; loại startup/login khỏi benchmark để tách chi phí auth khỏi GET `/ho-so`. Script `Measure-C2Perimeter.ps1` giữ seed/route, warm-up và 5 lượt cho baseline/candidate. | Không thay thế browser QA, load test phân tán hoặc review host đích. Benchmark cần chạy trên cùng máy/cấu hình và có cookie của từng host; chưa có số liệu trong sandbox này. Xem lại nếu route/fixture thay đổi hoặc khi cần production SLO. |
| **Logout đổi security stamp của tài khoản** (đang có) | Chỉ xóa cookie trình duyệt; hoặc lưu và thu hồi từng phiên trên server. | Xóa cookie không vô hiệu bản sao. Đổi stamp tận dụng kiểm tra sau account gate và thu hồi được vé đã sao chép; kho phiên riêng có thể thu hồi từng phiên nhưng chưa được triển khai. `C2PerimeterInputBlackBoxTests.Cookie_session_copied_ticket_cannot_be_replayed_after_owner_logout` kiểm replay qua HTTP. Mục tiêu ASVS V7.4.3; xem nguồn ASVS và baseline ở trên. | Logout một phiên kết thúc tất cả phiên của tài khoản và challenge ghim stamp; chi phí cập nhật Identity. Xem lại nếu cần quản lý hoặc thu hồi từng thiết bị. |
| **Tắt log request của Hosting.Diagnostics** (đang có) | Giữ log URL đầy đủ; thay bằng log có cấu trúc và loại query nhạy cảm. | Request start/finish mặc định chứa query token email; lọc category loại kênh lộ đã kiểm bằng `C2PerimeterInputBlackBoxTests.Sensitive_logs_email_link_and_invalid_credential_never_expose_tokens_or_passwords`. Log có cấu trúc đã loại dữ liệu nhạy cảm là phương án vận hành chưa triển khai; đối chiếu ASVS V16.5.1 và gap G-08. | Mất log request của framework, ảnh hưởng điều tra sự cố; các provider/category khác vẫn cần kiểm độc lập. Xem lại khi thiết kế sink, redaction và monitoring cho môi trường đích. |
| **Lỗi bảo vệ kho khi xem lịch sử năm trả 503** (đang có) | Coi thiếu sentinel là kho trống; tự khởi tạo metadata; hoặc hiển thị exception. | Giữ lỗi thiếu/sai khóa và không tạo metadata thay thế; trả 503 không lộ stack trace. Ca cross-account trên kho mới được kiểm trong `C2PerimeterInputBlackBoxTests.Anonymous_authenticated_and_cross_account_profile_reads_are_isolated`; ASVS V16.2.5 áp dụng cho response lỗi. | Người dùng không phân biệt được nguyên nhân qua response và cần khắc phục kho ngoài luồng này. Xem lại khi có quy trình chẩn đoán an toàn và phân biệt kho mới với kho bị hỏng. |

## Yardstick và trạng thái bằng chứng

Không sửa hoặc nới yardstick đóng băng. AC-1 đến AC-3 được kiểm bởi thước đo HTTP
đóng băng và các test Security; AC-4 được đối chiếu bởi
tài liệu này và các nguồn/test nêu trong ma trận. AC-5 chỉ đạt sau khi chạy script với
`Requests=10000`, `Repetitions=5`, warm-up, cùng máy/cấu hình và hai cookie đã đăng nhập;
script sẽ dừng nếu bất kỳ response nào không thành công hoặc median candidate vượt
`MaxSlowdown`.

Ví dụ chạy sau khi đã khởi động hai bản trên cùng fixture synthetic, lấy cookie đăng nhập
riêng của mỗi bản và giữ cả hai host ở loopback:

```powershell
pwsh -File tests/TaxManager.Web.Tests/Security/Measure-C2Perimeter.ps1 `
  -BaselineRef fa1296eeef -BaselineUrl https://127.0.0.1:5101 `
  -CandidateUrl https://127.0.0.1:5102 -BaselineCookie '<cookie-baseline>' `
  -CandidateCookie '<cookie-candidate>' -FixtureMarker 'Hồ sơ synthetic C2' `
  -Requests 10000 -Repetitions 5 -WarmupRequests 100 -MaxSlowdown 1.5
```

Kết quả benchmark phải được ghi kèm máy, OS, PowerShell/.NET, URL loopback, fixture marker,
5 thời gian từng bản, median và ratio. Không có kết quả benchmark thì không được gọi AC-5
là đạt.

Lượt đo ngày 27/12/2026 được lưu tại `C2-performance.json`: mỗi bản có 5 lượt
10.000 GET sau 100 request warm-up, trung vị baseline 202123,4664 ms và candidate
135942,4455 ms, tỷ lệ 0,6726 so với giới hạn 1,5. Artifact ghi fixture, cấu hình,
máy và hash assembly của cả hai bản; hash candidate đã được đối chiếu với DLL Web
được build khi review. Kết quả chỉ áp dụng cho workload và cấu hình synthetic này.
