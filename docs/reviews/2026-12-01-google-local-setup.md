# Cấu hình Google local — 01/12/2026

## Bật Google cùng passkey

Trong PowerShell 7, dùng lại kho synthetic và DLL đã có; thay các đường dẫn ví dụ bằng đường dẫn trên máy:

```powershell
& 'C:\duong-dan\taxxManager\scripts\dev\configure-google-signin.ps1' `
  -SyntheticStore 'C:\Users\ban\AppData\Local\Temp\taxmanager-web-demo-...' `
  -WebDll 'C:\duong-dan\output\TaxManager.Web.dll' `
  -Dotnet 'D:\Project\taxxManager\.dotnet\dotnet.exe' -EnablePasskeys
```

Nhập ClientId và ClientSecret tại prompt ẩn. Mở `https://localhost:5088`; passkey dùng origin cố định này. Muốn dùng cổng fixture khác, cấu hình host HTTPS cho đúng cổng trước và truyền `-PasskeyOrigin 'https://localhost:<port>'`; tham số này không đổi cổng lắng nghe. Không có switch thì launcher giữ cấu hình passkey sẵn có. Đăng nhập tài khoản, vào Tài khoản → Passkey để đăng ký thiết bị trước khi dùng nút đăng nhập passkey. Không gửi credential vào lệnh, chat hay log.

Kiểm lại ngày 07/12 trên launcher có switch: harness `passkey-run.ps1` trong TEMP chạy host HTTPS thật từ cwd TEMP, lần lượt Debug (cổng 55992), output copy đầy đủ (63924), và Debug với passkey tắt (52965), dùng cùng bản sao kho synthetic và chứng chỉ fixture. Hai trang login/register trả 200, có Google và CSRF; nút passkey trên login có khi bật, không có khi tắt. CSS 43.238 byte, workspace.js 20.914 byte, passkeys.js 4.573 byte và font 352.240 byte đều trả 200, đúng MIME và khớp byte nguồn ở cả ba lượt. Khóa synthetic giữ nguyên; cwd và biến passkey/credential fixture được khôi phục sau mỗi lượt. `failure.ps1` kiểm origin IP bị từ chối trước khi gọi host, lỗi host và khôi phục cwd cùng hai biến passkey trong cả hai trường hợp. Không thử OAuth hay thiết bị passkey thật. Trong sandbox host không sẵn sàng; chạy lại fixture với quyền được duyệt thành công.

Sau khi land, kiểm thủ công trong trình duyệt ngoài: mở login/register, xem CSS/font và nút Google; mở login kiểm nút passkey, đăng nhập tài khoản thử và đăng ký rồi sử dụng passkey trên thiết bị tương thích. Không chia sẻ credential hay thông tin thiết bị. Chưa nghiệm thu trình duyệt hoặc thiết bị thật.


## Nghiệm thu HTTPS fixture ngày 07/12

Build Debug của worktree bằng SDK `10.0.404` và cache `D:/Project/taxxManager/.dotnet/nuget-packages`: restore project Web từ cache và `dotnet build src/TaxManager.Web/TaxManager.Web.csproj --no-restore -c Debug -m:1` thành công, 0 cảnh báo/lỗi. Từ cwd TEMP, harness gọi launcher thật với prompt SecureString fixture và host DLL thật; Kestrel dùng PFX fixture, cổng loopback riêng và client curl chỉ tin chứng chỉ fixture. Host Debug cổng 50529 và output copy đầy đủ cổng 50561 đều trả 200 cho `/tai-khoan/dang-nhap` và `/tai-khoan/dang-ky`, có nút Google và token CSRF. Cả hai trả `/site.css` 200 `text/css`, 43.238 byte; `/workspace.js` 200 `text/javascript`, 20.914 byte; `/fonts/InterVariable.woff2` 200 `font/woff2`, 352.240 byte. Từng nội dung được so byte với tệp nguồn worktree. Output copy chứa DLL và `wwwroot` đầy đủ.

Hai host liên tiếp mở cùng bản sao kho synthetic fixture trong TEMP; hash `synthetic-key.json` được đối chiếu không đổi sau mỗi lần. Harness kiểm cwd TEMP và các biến credential fixture sau launcher; nhánh lỗi và kiểm khôi phục môi trường đầy đủ đã được kiểm bằng host giả ở lượt trước như ghi bên dưới. Không gửi challenge OAuth hoặc kiểm Google thật. Không đọc credential thật, không thay kho người dùng hoặc host 5088. Mỗi host fixture được dừng bằng process handle do harness tạo; không dùng PID có sẵn. Không kiểm trình duyệt: sau land, mở trang đăng nhập và đăng ký trên host người dùng, kiểm bố cục, CSS, font, nút Google và thực hiện OAuth thật bằng prompt bảo mật.

Trong sandbox, nạp PFX fixture trả `Access denied`; chạy lại cùng harness với quyền được duyệt đã thành công. Lần build mặc định trả mã 1 không có chẩn đoán, build `-m:1` đã qua. Không chạy full gate theo yêu cầu tác vụ. Không có skill verify ứng dụng tại `.bint/skills`.
## Sửa chọn nội dung tĩnh ngày 06/12

Launcher chọn thư mục dự án chứa DLL khi DLL nằm theo cấu trúc `bin/Debug/<framework>` và dự án có `TaxManager.Web.csproj` cùng `wwwroot`. Với output copy đầy đủ, launcher vẫn dùng thư mục script làm cwd an toàn và ứng dụng chọn `wwwroot` cạnh DLL. Không dùng cwd của người gọi làm thư mục được `FileKeyRing` bảo vệ. Launcher không thay kho hay khóa và vẫn khôi phục cwd, môi trường trong `finally`.

Trước nghiệm thu HTTPS ngày 07/12, kiểm hẹp bằng harness PowerShell trong TEMP với prompt và host giả: nhánh DLL Debug chọn thư mục dự án; nhánh output copy chọn thư mục script; sau thành công và lỗi, cwd và biến môi trường fixture được khôi phục, output lỗi fixture bị bỏ. Windows PowerShell 5.1 báo cần PowerShell 7 và thoát mã 1. Đây chỉ là kiểm launcher với host giả: chưa chứng minh host HTTPS thực, MIME hoặc byte CSS/JS/font, nút Google, hay mở lại cùng kho và khóa. Không dùng credential thật hoặc đụng host 5088. Chưa chạy cổng đầy đủ theo yêu cầu tác vụ; Bint điều phối kiểm chứng tiếp.

Trong trình duyệt ngoài, mở login và đăng ký, kiểm bố cục và nút Google; OAuth thật chỉ kiểm bằng prompt bảo mật do chủ dự án thực hiện sau khi land.

Launcher `scripts/dev/configure-google-signin.ps1` nhận đường dẫn kho và DLL, hỏi hai khóa bằng prompt ẩn rồi truyền chúng qua môi trường tiến trình. Launcher yêu cầu root có sẵn, không tạo lại kho hoặc khóa; app vẫn tự kiểm tra root và khóa. Output host bị bỏ để tránh in lỗi có thể chứa cấu hình. Cấu hình chỉ sống trong phiên chạy; không dùng Secret Manager hay thay project/authentication. Việc có hai chuỗi không chứng minh OAuth client hợp lệ ở Google.

Đã kiểm bằng harness PowerShell trong TEMP với khóa fixture: gọi từ cwd TEMP, DLL/kho fixture tuyệt đối, hai prompt SecureString, kiểm môi trường host giả và đường dẫn DLL, output host giả bị bỏ, môi trường cha được khôi phục. Một host giả ném lỗi chứa secret fixture cũng chỉ xuất thông báo chung, trả mã lỗi và khôi phục môi trường. Đây là kiểm helper, không phải đăng nhập Google. Không dùng khóa thật.

Review vòng 1 phát hiện host kế thừa cwd TEMP nên `FileKeyRing` từ chối khóa trong TEMP; harness host giả cũ không phát hiện. Launcher nay tạm chuyển sang thư mục script và khôi phục vị trí khi kết thúc. Probe dùng `SyntheticDatabase` thật từ output copy, qua launcher với prompt fixture, đã mở lại cùng root synthetic từ cwd TEMP và `C:\`; hash `synthetic-key.json` không đổi. Probe dùng host thay thế để kiểm mở kho, chưa chứng minh host HTTPS hay OAuth. Lần kiểm đầu sau sửa đỏ vì biến trong harness có scope sai, đã sửa harness và chạy lại. Windows PowerShell 5.1 nay báo cần PowerShell 7 trước prompt; kiểm bằng `powershell -NoProfile -ExecutionPolicy Bypass` cho đúng thông báo và exit 1. Tài liệu yêu cầu `pwsh`.

Kiểm host HTTPS thật do phiên ROOT thực hiện lúc 22:52–22:54: dùng output copy `TaxManager.Web.dll` đã build sẵn, root synthetic fixture `412be5860adf4d1aa0425e64514a9874` và cổng riêng `https://localhost:5101`. Khi Google tắt, GET trang login trả 200 và không có nút. Sau đó chạy launcher thật từ cwd TEMP, dùng đường dẫn DLL và dotnet tuyệt đối, nhập hai chuỗi fixture qua prompt ẩn: GET login trả 200, có nút Google và CSRF. Dừng host rồi chạy lại launcher với cùng root và output copy: cả hai lần bật đều trả 200 và có nút; SHA-256 `synthetic-key.json` trước và sau là `7D74652E1AA98DD0359FCDF4B91E14FA416B8252E9422FC51647AAAA583D060C`. Host fixture đã dừng, không đụng host người dùng tại 5088. Launcher được kiểm có SHA-256 `A30DF36F28E6B072AE05DB47C966754901418355E674B1ADE3905CED5261AE16`; lượt báo cáo này đã đối chiếu lại hash đó. Fixture không phải credential Google, không có challenge hoặc request tới Google; DLL đã build sẵn không chứng minh build mới.

Đối chiếu khi tiếp tục tác vụ ngày 05/12: `Get-FileHash scripts/dev/configure-google-signin.ps1 -Algorithm SHA256` trả đúng hash launcher trên. Kết quả HTTPS, restart và hash khóa là bằng chứng do phiên ROOT cung cấp, không phải phép chạy lại trong lượt đối chiếu này.

Đã thử hai `GoogleSignInHttpTests` (`Disabled_provider_has_no_button_and_enabled_provider_requires_configuration` và `Challenge_requires_post_and_csrf_and_requests_only_openid_with_pkce`) bằng `dotnet vstest` với DLL test đã build sẵn; cả hai dừng khi `DemoHost` nạp PFX với `CryptographicException: Access denied` trong sandbox. Phiên ROOT báo cổng chuẩn trên output family riêng đã qua Core 211, Data 334, Web 406 và EF không có pending model changes; cổng đó bao gồm auth hiện có nhưng không kiểm launcher của worktree. Không chạy lại cổng đang bị tiến trình khác giữ; Bint điều phối kiểm chứng tiếp. Không có skill verify app trong `.bint/skills`. Đã đọc hướng dẫn UI và skill `aspnet-core` cùng tham chiếu security-and-identity tại `D:/Project/taxxManager/.agents/skills/aspnet-core/`.

Google OAuth thật chưa kiểm: chủ dự án chưa cung cấp client và tình trạng cấu hình chưa biết. Cần người dùng tạo client Web, nhập khóa tại máy theo tài liệu, mở trình duyệt ngoài tại `https://localhost:5088`, kiểm nút, đăng nhập/liên kết, callback và mở lại cùng kho sau restart. Không gửi credential hay ảnh chứa credential.

Authenticator TOTP đã triển khai tại Tài khoản → Thiết lập 2FA và có kiểm thử HTTP trước đó; chưa kiểm quét QR, tạo mã và đăng nhập bằng thiết bị thật trong lượt này. Trên thiết bị, đăng nhập tài khoản thử, thiết lập, quét QR, nhập mã, lưu mã dự phòng và kiểm đăng nhập lại. Không ghi hoặc chia sẻ QR, seed hay mã dự phòng. Không có kiểm thử trình duyệt trong sandbox lần này.
