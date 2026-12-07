# Đăng nhập bổ sung và khôi phục tài khoản local

01/12/2026. Google, passkey, mã dự phòng và Authenticator TOTP đã có trong bản local synthetic; chưa có SMS. Google thực và quét QR trên thiết bị thực chưa được nghiệm thu. Các đợt độc lập, không mở quyền phục vụ qua mạng.

## Đợt hiện tại: liên kết và đăng nhập Google

- Google là cách đăng nhập độc lập. Google đã biết mở lại đúng tài khoản; Google mới được tạo tài khoản không mật khẩu sau khi chủ động xác nhận phạm vi dữ liệu thử. Username là alias server sinh, không lấy email/tên từ Google; chủ có kho synthetic mới riêng. Tạo user, liên kết và ghi nhận đồng ý trong cùng transaction registry; không tự nhận kho của tài khoản khác.
- Tài khoản local đang có vẫn sở hữu kho cũ. Liên kết Google từ phiên đang đăng nhập: chọn Google, trở về và lưu liên kết, không nhập lại mật khẩu local. Không ghép theo tên/email. Intent ghim ID tài khoản đang mở, callback của A không được dùng cho B. CSRF và gate tài khoản vẫn bắt buộc.
- Dùng ASP.NET Core Google handler và Identity external cookie/UserLogins, không tự xử lý OAuth token hay xác thực trình duyệt. Chỉ xin scope `openid` lấy định danh ổn định `sub`, không thu email/profile ở đợt này; không lưu access/refresh token. Consent dùng dữ liệu thử không bị coi là đồng ý gửi email khôi phục.
- Khởi tạo Google bằng POST+CSRF; callback do framework kiểm state/correlation/PKCE. Provider không lấy từ form. Callback thất bại có thông báo chung, không echo query/token/lỗi upstream.
- Cookie ứng dụng vẫn Secure/HttpOnly/Strict. Khi liên kết/xác nhận hành động trở về từ Google, trang kết quả có bridge tự tiếp tục cùng origin (nút tay khi không có JavaScript); form đích lấy CSRF theo phiên hiện tại, không phụ thuộc cookie Strict có được gửi trong chuỗi chuyển hướng ngoài hay không. Liên kết/gỡ đều POST; hủy không ghi liên kết. Gỡ Google của tài khoản có mật khẩu vẫn kiểm mật khẩu và lockout; tài khoản chỉ có Google không được gỡ credential duy nhất.
- External cookie ngắn hạn, Secure/HttpOnly/Lax để hoạt động qua chuyển hướng Google; không sliding. Việc hoàn tất đọc chứng cứ từ external cookie của framework, ghim user ID cho liên kết, không lấy subject từ hidden input. Không cho liên kết Google đã thuộc tài khoản khác; một Google trên mỗi tài khoản trong UI này.
- Đăng nhập lấy đúng kho cũ; kiểm user/lockout/pending deletion khi đã lấy gate tài khoản. Tài khoản đang xóa chỉ có thể tiếp tục xóa/đăng xuất theo guard hiện có. Tài khoản có mật khẩu vẫn xác nhận xuất/xóa bằng mật khẩu. Tài khoản chỉ có Google xác nhận lại bằng Google, proof ghim đúng user/provider/sub và mục đích export hoặc delete, hạn 5 phút; tiêu thụ trước thao tác, không tái sử dụng cho lần khác hoặc mục đích khác. Xóa vẫn cần checkbox tường minh sau khi Google trả về; challenge không tự xóa hoặc tải tệp. Google đang tắt thì không có nút giả; phải bật lại để xác nhận tài khoản Google-only.
- Google chỉ bật khi `Authentication:Google:Enabled=true` và có ClientId/ClientSecret. Thiếu cấu hình thì không dựng nút giả; bật nhưng thiếu khóa thì không khởi động. Không ghi secret vào repo/log. Callback `/signin-google` phải đăng ký đúng origin/port ở Google Cloud.

Bố cục: login giữ nút Đăng nhập chính, một nút Google phụ ở vùng phương thức khác, không divider. Tài khoản có hàng Google trong nhóm đăng nhập. Màn liên kết không có ô mật khẩu; màn gỡ của tài khoản local dùng trường mật khẩu hiện có. Google mới chỉ xác nhận thông báo dữ liệu thử; không thêm form đăng ký mật khẩu. Xuất/xóa chỉ có một primary ở mỗi trạng thái: xác nhận Google, rồi hành động thực sự. Giữ xanh/Inter/icon mắt và focus, không panel lồng.

Thông báo dữ liệu thử chuyển v4, giữ claim cũ và yêu cầu xác nhận mới trước route dữ liệu. Export thêm `account.linkedLogins` với provider/subject, không token. Thao tác xóa tài khoản dùng cascade Identity sẵn có để gỡ UserLogins; không sửa schema thuế hoặc registry.

### Cấu hình chạy thử Google thực tế

1. Trong Google Cloud Console, chọn hoặc tạo project của bạn, cấu hình OAuth consent screen (đối tượng, thông tin ứng dụng và test users nếu ứng dụng còn ở chế độ Testing). Tại Clients/Credentials tạo OAuth client loại **Web application**, thêm Authorized redirect URI chính xác `https://localhost:5088/signin-google`, rồi lấy Client ID và Client secret. Google có thể thay đổi tên các mục; dùng tài khoản được phép thử. Không tạo project hay bật dịch vụ có phí thay người dùng.
2. Dùng **PowerShell 7** (`pwsh`) trên máy của bạn; Windows PowerShell 5.1 không chạy launcher này. Xác định đường dẫn tuyệt đối tới DLL Web đã build hoặc bản sao đầy đủ output, và root synthetic cũ đã được app in khi tạo (thư mục `taxmanager-web-demo-…` ngay dưới TEMP). Giữ nguyên cả root, `synthetic-key.json`, thư mục accounts và các kho con. Nếu không biết root cũ, tìm lại từ phiên đã chạy; đừng tạo kho thay thế. Cần .NET runtime tương ứng, chứng chỉ HTTPS development được trình duyệt tin cậy và cổng 5088 trống.
3. Chạy launcher bằng đường dẫn tuyệt đối của nó từ bất kỳ thư mục nào; thay ba đường dẫn ví dụ bằng đường dẫn **không chứa khóa** của máy bạn:

   ```powershell
   & 'C:\duong-dan\taxxManager\scripts\dev\configure-google-signin.ps1' `
     -SyntheticStore 'C:\Users\ban\AppData\Local\Temp\taxmanager-web-demo-...' `
     -WebDll 'C:\duong-dan\output\TaxManager.Web.dll' `
     -Dotnet 'D:\Project\taxxManager\.dotnet\dotnet.exe'
   ```

   Nhập ClientId và ClientSecret tại hai prompt ẩn, không dán chúng vào lệnh, chat, repository hay log. Launcher chỉ đặt chúng trong môi trường tiến trình host, không lưu cấu hình; phải nhập lại mỗi lần chạy. Các tiến trình con có thể đọc môi trường đó, nên chỉ dùng máy và phiên tin cậy. Host chạy với thư mục làm việc của launcher để không coi TEMP chứa khóa là thư mục repository; vị trí của phiên gọi được khôi phục khi kết thúc. Launcher không tự mở trình duyệt và ẩn output host để tránh lộ lỗi có chứa cấu hình; khi lỗi, kiểm tra đường dẫn, runtime, chứng chỉ và cổng, giữ nguyên kho/khóa. Dừng bằng Ctrl+C. Đây là cấu hình qua biến môi trường, không cần `user-secrets init` hay sửa project; DLL trong output copy nhận cùng môi trường.
4. Mở `https://localhost:5088` bằng trình duyệt ngoài được Google hỗ trợ, không dùng webview nhúng. Nếu dùng host khác, URI callback phải đăng ký chính xác host đó và không đổi host giữa chừng. Khi Google tắt không có nút; bật nhưng thiếu khóa thì startup từ chối. Có đủ chuỗi cấu hình không chứng minh Google đã chấp nhận OAuth client.
5. Chọn Google ngay tại trang đăng nhập. Lần đầu chỉ xác nhận phạm vi dùng dữ liệu thử, không tạo mật khẩu riêng; lần sau đăng nhập thẳng vào kho cũ. Muốn gắn Google vào tài khoản local sẵn có: đăng nhập local, vào Tài khoản → Quản lý Google → Liên kết Google → chọn Google → tự hoàn tất, không hỏi lại mật khẩu. Gỡ Google khỏi tài khoản có mật khẩu cần xác nhận mật khẩu và thu hồi phiên cũ. Tài khoản Google-only xác nhận xuất/xóa bằng chính Google, không bị buộc nhập mật khẩu chưa từng tạo.

Redirect URI phải khớp scheme/host/port/path theo [quy tắc Google](https://developers.google.com/identity/protocols/oauth2/web-server#uri-validation); cấu hình local không thay điều kiện vận hành qua mạng.

## Đ6h: email đã xác minh và đặt lại mật khẩu

Đã triển khai ngày 29/11/2026 trong phạm vi local synthetic. Có bốn màn: quản lý email, xác minh email, quên mật khẩu và đặt mật khẩu mới. Giữ xanh/Inter, panel trắng, một primary mỗi trạng thái, hướng dẫn ngắn cạnh ô nhập và icon mắt. Không dùng email Google làm email khôi phục tự động.

- Thêm/đổi/gỡ email cần mật khẩu hiện tại; tài khoản không mật khẩu xác nhận bằng đúng Google đã liên kết, proof `email` có hạn 5 phút và dùng một lần. Proof xuất/xóa không thay cho proof email. Hủy email đang chờ là POST+CSRF.
- Thêm/đổi chỉ lưu email đang chờ. Email cũ vẫn dùng được cho tới khi xác minh mới thành công. GET từ thư chỉ hiển thị bước xác nhận; POST+CSRF mới thay đổi. Không cho hai tài khoản xác minh cùng một địa chỉ chuẩn hóa, kể cả yêu cầu đồng thời. Registry legacy có nhiều chủ đã xác minh cùng email thì từ chối chọn một chủ tùy ý.
- Identity tạo và kiểm token theo user/mục đích/security stamp, hạn 30 phút. Registry chỉ lưu metadata email/nonce/thời gian, không lưu token thư. Mỗi yêu cầu mới thay nonce, tiêu thụ nonce khi hoàn tất; gate tài khoản và transaction bảo đảm một yêu cầu chỉ thành công một lần. Không cho khôi phục tài khoản đang xóa.
- Yêu cầu reset cho email lạ/chưa xác minh/trùng hoặc gửi thư lỗi có cùng phản hồi chung. Có rate limit hiện có và cooldown một phút mỗi tài khoản. Không hiển thị liên kết khôi phục trong UI/log hay dùng Host header để dựng URL.
- Mật khẩu mới 8–128 ký tự, không chỉ khoảng trắng, có nhập lại/live validation. Reset thành công thu hồi phiên cũ, gỡ lockout và yêu cầu đăng nhập lại; giữ nguyên kho và liên kết Google. Với Google-only, email đã xác minh có thể tạo mật khẩu riêng đầu tiên. Xác minh/gỡ email cũng đổi security stamp và thu hồi phiên cũ.
- Không thêm schema hoặc migration. Export chỉ thêm email, trạng thái xác minh và email đang chờ; không xuất token/nonce/thời gian yêu cầu. Thông báo dùng dữ liệu thử v5 nêu email tùy chọn và chuyển địa chỉ tới dịch vụ gửi thư, giữ các claim đồng ý cũ.

### Bật gửi email thật cho bản local

Email mặc định tắt. Bật cần đủ bốn khóa ngoài repository:

```text
EmailRecovery:Enabled=true
EmailRecovery:PublicOrigin=https://localhost:5088
EmailRecovery:Resend:ApiKey=<đặt bằng Secret Manager hoặc biến môi trường>
EmailRecovery:Resend:From=<địa chỉ người gửi đã xác minh với nhà cung cấp>
```

Không đặt khóa thật vào ví dụ, appsettings, câu lệnh ghi log hoặc hội thoại. Biến môi trường dùng `__` thay `:`. PublicOrigin phải đúng HTTPS loopback/port đang mở, chỉ origin, không path/query/userinfo. Links luôn dùng origin cố định này. Bộ gửi `IAccountEmailSender` hiện có adapter Resend HTTP tới endpoint cố định, không redirect, hạn 15 giây; gửi text, không đọc/echo lỗi upstream. Có thể thay adapter mà không đổi flow Identity. Cần tự chuẩn bị sender/domain theo điều kiện nhà cung cấp; không mặc định có quyền gửi miễn phí vô hạn.

Vào Tài khoản → Quản lý email → xác nhận chủ tài khoản → gửi thư → mở thư và xác minh. Khi quên mật khẩu, chọn Quên mật khẩu tại màn đăng nhập và nhập email đã xác minh. Google vẫn đăng nhập độc lập khi đã liên kết, không cần reset mật khẩu local trước.

Giới hạn bản development: Data Protection của host hiện vẫn ephemeral. Liên kết có hạn tối đa 30 phút và mất hiệu lực ngay khi app khởi động lại; chờ cooldown một phút nếu cần rồi yêu cầu thư mới. Email/metadata/tài khoản/kho vẫn được giữ. Persist key ring cần thiết kế vận hành riêng trước khi triển khai qua mạng; đợt này không đổi ranh giới đó. Kiểm chứng dùng sender giả, không gửi thư hay Google thật; xem `docs/reviews/2026-11-29-email-recovery.md`.

## Đ6i: passkey, mã dự phòng và luồng đăng nhập gọn

Đã triển khai ngày 29/11/2026, chỉ Development + synthetic + loopback/HTTPS. Passkey bật riêng; mã dự phòng không cần dịch vụ gửi tin.

### Luồng người dùng

- Đăng nhập: Form mật khẩu đứng trước; Google và passkey ở phía dưới trong cùng panel. Không note thường trực hoặc divider; chỉ hiện lỗi khi phát sinh. Nút passkey mở trực tiếp hộp thoại thiết bị, không chuyển sang trang để bấm lần hai. Không yêu cầu nhập tên đăng nhập/mật khẩu khi dùng passkey. Trang passkey riêng chỉ giữ làm fallback không JavaScript hoặc đường dẫn trực tiếp.
- Google đã liên kết: chọn Google → chọn tài khoản Google → vào cùng kho. Google mới: chọn Google → đồng ý phạm vi dữ liệu thử một lần → vào kho mới, không tạo mật khẩu riêng. Trang đăng ký cũng có Google; không ghép hai tài khoản theo email.
- Liên kết: đang đăng nhập → Tài khoản → Google → Liên kết Google → chọn Google → tự hoàn tất và hiện kết quả. Không hỏi mật khẩu local khi liên kết. Bridge cùng origin vẫn cần để cookie Strict có mặt; JavaScript tự điều hướng, rồi form đích tự POST với CSRF hiện tại. Tắt JavaScript vẫn có nút tiếp tục/hoàn tất. GET bridge/GET trang đích không ghi liên kết. Lỗi hoàn tất không tự submit lặp. Gỡ vẫn cần mật khẩu, không tự gỡ khi quay lại từ Google.
- Tạo passkey: đang đăng nhập → Tài khoản → Passkey → xác nhận mật khẩu hoặc đúng Google đã liên kết → Thêm passkey → xác nhận trên thiết bị. Tên gợi nhớ tùy chọn. Danh sách hiển thị tên/ngày tạo; gỡ cần xác nhận và thu hồi phiên khác. Tối đa 8 passkey.
- Quên mật khẩu: một cửa vào màn Lấy lại tài khoản, hiển thị email khi đã cấu hình, Google khi bật và mã dự phòng. Không trộn mã khôi phục với lựa chọn đăng nhập thường ngày. Mã dự phòng yêu cầu tên đăng nhập và một mã đã lưu; trang cấp mã nhắc rõ tên đi kèm, kể cả tên tự cấp cho Google-only.

Thứ tự mật khẩu trước/passkey sau cũng tham khảo [GitHub login](https://github.com/login), rồi theo lựa chọn bố cục người dùng ngày 29/11. Đây là lựa chọn cho TaxManager, không phải quy định chung cho mọi sản phẩm. Các lựa chọn UX khác dựa trên [Google passkey journeys](https://developers.google.com/identity/passkeys/ux/user-journeys), [nội dung hướng dẫn passkey](https://developers.google.com/identity/passkeys/ux/communicating-passkeys), [Google sign-in best practices](https://developers.google.com/identity/siwg/best-practices). Nút Google dùng chữ G gradient từ [bộ tài nguyên thương hiệu](https://developers.google.com/identity/branding-guidelines); chỉ tách phần logo khỏi hình nút, không đổi màu/đường vẽ. Biểu tượng passkey lấy từ Google Material Symbols. Giữ xanh/Inter cho ứng dụng; nút Google dùng nền/chữ trung tính riêng, không sơn logo xanh của sản phẩm. Chưa thêm conditional autofill hoặc One Tap.

### Contract kỹ thuật

Passkey dùng API Identity/WebAuthn .NET 10 thực tế: challenge, rpId, origin, UV, chữ ký và sign counter do framework kiểm. App yêu cầu resident key và user verification; không đọc sinh trắc học. Nonce server bổ sung hết hạn 2 phút, ghim purpose/user/security stamp/challenge và tiêu thụ nguyên tử để chặn phát lại bằng cookie đã lưu hoặc đổi chủ giữa hai bước. Cookie ceremony Secure/HttpOnly/Strict; POST có CSRF, giới hạn kích thước/rate limit. Passkey đã lưu dùng lại sau restart; ceremony đang dở mất hiệu lực.

Registry Identity riêng có nâng schema cộng thêm: DB cũ user_version=0 phải có đủ bảng Identity/StoreRoot, tạo AspNetUserPasskeys và index trong transaction rồi đánh user_version=1; DB mới dùng schema Identity v3. DB tương lai, dở dang, sai schema/tham chiếu hoặc file cũ rỗng bị từ chối, không tái tạo thay thế. Không sửa schema/migration/byte dữ liệu thuế.

Mã dự phòng: 10 mã ngẫu nhiên 128 bit, chỉ hiện ở response tạo thành công, không lưu TempData/plaintext. Registry giữ SHA-256 ghim user; không dùng mã TOTP hay SMS. Tạo lại/vô hiệu hóa cần credential hiện tại và checkbox khi còn mã. Reset mật khẩu + tiêu thụ đúng một hash cùng transaction/account gate; code sai áp lockout, code đúng không vượt lockout hoặc trạng thái xóa. Reset thu hồi phiên cũ, xóa request reset email đang chờ và giữ kho/Google/passkey. Hai request cùng code chỉ một request thành công. Mã cũ còn lại vẫn dùng được, tạo bộ mới hủy bộ cũ.

Export chỉ có metadata passkey (tên/ngày/backup state) và số mã còn; không credential ID, public key, attestation, code hoặc hash. Xóa tài khoản cascade gỡ passkey và token mã. Thông báo dữ liệu thử v6 giữ claim đồng ý cũ, yêu cầu xác nhận phiên bản mới trước truy cập dữ liệu.

### Bật passkey local

```text
Authentication:Passkey:Enabled=true
Authentication:Passkey:Origin=https://localhost:5088
```

Origin phải cố định đúng HTTPS localhost/port, không path/query/userinfo. RP ID là localhost; hiện cố ý từ chối cấu hình IP 127.0.0.1 để tránh hai nhóm credential. Mở đúng địa chỉ localhost đã cấu hình và dùng chứng chỉ development được trình duyệt tin cậy. Đổi host cần kế hoạch credential/origin riêng. Mặc định passkey tắt, thiếu cấu hình hợp lệ thì startup từ chối; không tự bật trên phiên app người dùng đang mở.

Không cần nhà cung cấp tính phí mỗi lần cho WebAuthn hoặc mã dự phòng. Vẫn phải chuẩn bị thiết bị/trình quản lý passkey tương thích. Passkey chỉ đăng ký vào tài khoản đã có; hiện chưa tạo tài khoản passkey-only hoặc xác nhận hành động nhạy cảm bằng passkey. Google-only muốn gỡ Google phải đặt mật khẩu trước qua email/mã dự phòng. Mất toàn bộ credential và mã đã cấp thì không có cách khôi phục giả.

Chưa nghiệm thu Windows Hello/Touch ID hay Google thật. Kiểm chứng chữ ký bằng authenticator ES256 synthetic qua handler framework thật; phần browser dùng dữ liệu thử và giả lập hủy/không hỗ trợ. Giới hạn key ring ephemeral của bản development vẫn áp dụng cho cookie và liên kết email. Xem `docs/reviews/2026-11-29-passkey-recovery-codes.md`.

## Đ6j: Authenticator 6 số theo luồng GitHub

Theo lựa chọn người dùng ngày 29/11/2026, đã bổ sung TOTP cho đăng nhập bằng mật khẩu trong bản tài khoản local synthetic. Không có dịch vụ gửi mã hoặc phí gửi tin; không bật thay người dùng.

### Luồng người dùng

- Tài khoản → Thiết lập 2FA → xác nhận mật khẩu → quét QR bằng Authenticator → nhập mã 6 số → lưu 10 mã dự phòng → xác nhận bật. Có khóa nhập thủ công khi không quét được QR. Chỉ kiểm tra mã thành công chưa bật 2FA. Bộ mã cũ chỉ bị thay sau bước kiểm tra mã, với xác nhận trước khi bắt đầu.
- Đăng nhập bằng mật khẩu đúng → màn riêng có một ô mã hỗ trợ dán và autocomplete → Xác nhận → trở về trang đích. Có nút dùng mã dự phòng và hủy; không note thường trực, không chia mã thành sáu ô. Giữ xanh/Inter, một primary, thứ tự Google/passkey sau form mật khẩu.
- Google dùng cơ chế xác thực của Google; passkey yêu cầu user verification và vẫn đăng nhập một bước. Không yêu cầu thêm mã ứng dụng sau các cách này. Tài khoản chưa có mật khẩu riêng không hiện lời mời thiết lập TOTP; Google-only quản lý 2FA ở Google.
- Tắt 2FA cần mật khẩu hiện tại cùng mã Authenticator mới, thu hồi các phiên khác. Mã dự phòng ở bước đăng nhập dùng sau mật khẩu và không tắt TOTP. Khôi phục bằng mã dự phòng khi quên mật khẩu đặt mật khẩu mới, tắt TOTP và xóa khóa cũ để có thể thiết lập lại. Đặt lại mật khẩu bằng email vẫn giữ TOTP và bước mã 6 số.

### Contract kỹ thuật

Identity AuthenticatorTokenProvider kiểm mã SHA-1, 6 số, chu kỳ 30 giây, tolerance ±2 bước. Provider bổ sung counter bền vững: mã ở bước thời gian đã chấp nhận hoặc cũ hơn bị từ chối. Account gate và transaction tại đăng nhập/tắt 2FA bảo đảm không dùng lại mã qua hai yêu cầu; counter giữ qua restart. Mã sai áp lockout 5 lần/5 phút và rate limit hiện có.

Pre-auth cookie không cấp phiên application. Nonce server bổ sung ghim user/security stamp/đích nội bộ/hạn 5 phút và tiêu thụ một lần; cookie Secure/HttpOnly/Strict. Kiểm lại user/stamp/lockout/xóa sau khi lấy gate. Cookie đã lưu trước đăng nhập thành công không dùng để hoàn tất lần hai. Hủy/hết hạn/restart yêu cầu nhập mật khẩu lại. Không có remember-device bypass.

Setup proof ghim security stamp, hạn 10 phút; tạo chỉ sau xác nhận mật khẩu, bật chỉ sau kiểm mã và xác nhận lưu mã dự phòng. GET không cấp QR/khóa hoặc thay đổi trạng thái. QRCoder tạo PNG ngay trong host, không gửi secret tới dịch vụ QR. Seed trong UserTokens được AES-GCM mã hóa bằng key ring synthetic bền vững, AAD ghim user và mục đích; không dùng Data Protection ephemeral của host cho dữ liệu bền. Ciphertext sai hoặc tráo chủ bị từ chối, không fallback plaintext. Giữ cùng registry và synthetic-key khi mở lại.

Không thêm migration/schema. Export chỉ thêm TwoFactorEnabled, không seed/QR/counter/setup proof; xóa tài khoản xóa token theo registry hiện có. Thông báo dữ liệu thử v7 nêu seed mã hóa, giữ claim cũ nhưng yêu cầu xác nhận phiên bản mới trước khi dùng hồ sơ.

Thiết kế theo [GitHub thiết lập Authenticator](https://docs.github.com/en/authentication/securing-your-account-with-two-factor-authentication-2fa/configuring-two-factor-authentication) và [hướng dẫn TOTP của ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-enable-qrcodes?view=aspnetcore-10.0). Microsoft lưu ý provider mặc định cho dùng lại mã còn hạn; counter là bảo vệ bổ sung của ứng dụng. Không có SMS/email OTP. Giới hạn synthetic/local và cookie/email key ephemeral vẫn giữ; chưa nghiệm thu quét QR trên điện thoại thực. Bằng chứng tại `docs/reviews/2026-11-29-authenticator.md`.

## Các đợt tiếp theo

Kiểm chứng Google OAuth, passkey và quét QR Authenticator thực tế trên trình duyệt/thiết bị của chủ dự án; sau đó mới thiết kế key ring/origin/tài khoản cho vận hành qua mạng. Không tự thêm SMS hoặc dịch vụ có phí. Conditional autofill và reauthentication bằng passkey là các cải tiến riêng cần kiểm chứng browser.
