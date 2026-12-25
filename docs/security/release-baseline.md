# TaxManager security release baseline

## Trạng thái và phạm vi

Đây là baseline đối chiếu mã cho C1 RF10A, không phải security approval và không phải chứng nhận ASVS. ADR 0019 giữ ứng dụng trong `Development + SyntheticDemo + loopback`, chỉ dùng dữ liệu synthetic cho tới khi cổng phát hành của môi trường cụ thể được nghiệm thu. Baseline này bao quát mã hiện có và ghi các khoảng trống còn mở vào [gap-register.md](gap-register.md).

Phạm vi đe dọa gồm request không xác thực, CSRF, truy cập chéo tài khoản, replay/revocation của session, recovery và abuse, file/backup/export/restore, key/tamper, XSS, giới hạn request, lỗi phân quyền và rò rỉ bí mật trong response/log. Các đối chiếu chính là `docs/decisions/0019-security-release-boundary.md`, `docs/decisions/0015-data-protection-audit.md`, `src/TaxManager.Web/DemoApplication.cs`, `src/TaxManager.Web/Accounts/`, `src/TaxManager.Web/Backup/`, `src/TaxManager.Data/Protection/`, `src/TaxManager.Data/Audit/` và `tests/TaxManager.Web.Tests/Security/`.

## Tài sản và dữ liệu

| Tài sản | Dữ liệu/giá trị | Lưu ở đâu và bảo vệ hiện có | Chủ thể sử dụng | Nguồn đối chiếu |
|---|---|---|---|---|
| Hồ sơ thuế và forecast | Tên hồ sơ, người phụ thuộc, thu nhập tháng, bảo hiểm, thuế khấu trừ, snapshot và kết quả | SQLite synthetic store; trường cá nhân được AES-256-GCM bảo vệ, metadata quan hệ/thời gian/kích thước còn rõ | Chủ tài khoản qua selected database | ADR 0015; `src/TaxManager.Data/Protection/`; `src/TaxManager.Data/Forecasting/` |
| Quy tắc thuế và nguồn pháp lý | Rule, bracket, provenance, citation và amount công khai | SQLite; là dữ liệu công khai của ứng dụng, không mã hóa trường | Người dùng và calculator | `src/TaxManager.Data/TaxRules/`; `docs/decisions/0012-2025-legal-sources.md` |
| Identity cục bộ | User, password hash, security stamp, login liên kết, email và claims | `accounts/identity.db`; ASP.NET Identity; gate tài khoản và kiểm security stamp sau gate | Chủ tài khoản, host | `src/TaxManager.Web/Accounts/LocalIdentityDb.cs`; `src/TaxManager.Web/DemoApplication.cs` |
| Bí mật xác thực | TOTP seed, backup codes, passkey material và session cookie | TOTP seed dùng FileKeyRing; cookie key của demo là ephemeral; passkey/backup code do Identity quản lý | Chủ tài khoản | `src/TaxManager.Web/Accounts/AccountSecretProtection.cs`, `BackupCodes.cs`, `PasskeyAccounts.cs` |
| Khóa mã hóa | Active key ID và các key 32 byte | Host demo tạo `synthetic-key.json` với key ngẫu nhiên 32 byte khi tạo kho mới; FileKeyRing đọc file tách khỏi DB/repository | Process/operational owner | `src/TaxManager.Data/Protection/FileKeyRing.cs`; ADR 0015 |
| Database protection metadata | Database ID, key ID, sentinel và envelope metadata | SQLite metadata; `ValidateProtection()` khi mở lại DB đã khởi tạo | Process | `src/TaxManager.Data/Infrastructure/TaxManagerDbContext.cs`; `src/TaxManager.Data/Protection/` |
| Audit | Actor, context, operation, before/after và event metadata | Event metadata và payload theo boundary của ADR 0015; write atomic cùng business change | Owner/reviewer | `src/TaxManager.Data/Audit/`; ADR 0015 |
| Backup/restore | Encrypted database snapshot và mật khẩu backup | Backup password, workspace tạm dưới TEMP, preview/restore flow; export tài khoản là JSON plaintext | Chủ tài khoản | `src/TaxManager.Web/Backup/BackupStore.cs`, `BackupWorkspace.cs`, `Pages/Restore*` |
| Account export | Identity summary và personal tax data | POST xác thực, CSRF và current-password/Google confirmation; JSON tải về plaintext | Chủ tài khoản | `src/TaxManager.Web/Accounts/AccountDataExport.cs`; `tests/TaxManager.Web.Tests/Security/AccountExportHttpTests.cs` |
| Log/response/telemetry | Error, route, timing và metadata có thể suy ra quan hệ | Cache-Control `no-store` cho request; test kiểm tra không lộ secret ở một số flow | Host/operator | `src/TaxManager.Web/DemoApplication.cs`; `tests/TaxManager.Web.Tests/Security/` |

## Actor và mapping quyền

| Actor | Quyền dự kiến | Ranh giới xác thực/ủy quyền | Bằng chứng |
|---|---|---|---|
| Anonymous browser | Xem trang vào tài khoản; gửi đăng ký, login, recovery, Google/passkey entry và email confirmation theo rate limit | `[AllowAnonymous]` chỉ ở các page entry; host vẫn bắt loopback; account routes tắt khi accounts disabled | `src/TaxManager.Web/Pages/Accounts/*`; `DemoApplication.cs` |
| Browser không bật tài khoản | Dùng hồ sơ, forecast và workspace synthetic chung | Không yêu cầu subject hay xác nhận data-use; cookie workspace xác định trạng thái browser, không phải ranh giới tài khoản; account route trả 404 | `DemoApplication.cs:32-46,70-74,124-145`; `Backup/BackupWorkspace.cs:130-160` |
| Authenticated account owner | Đọc/sửa/xóa hồ sơ của chính account, tính forecast, backup/restore/export, quản lý email, TOTP, backup code, passkey và Google link | Identity cookie, security stamp/expiry kiểm lại sau account gate; data-use gate cho route ngoài `/tai-khoan`; CSRF trên form | `DemoApplication.cs`; `src/TaxManager.Web/Accounts/`; security tests |
| Account owner đang pending deletion | Chỉ tiếp tục deletion hoặc logout; request khác bị redirect/409 | Claim `taxmanager.account-deletion.v1` và gate chung cho subject | `AccountDeletion.cs`; `DemoApplication.cs` |
| Local app process | Đọc DB/key theo ACL của host và thực hiện nghiệp vụ | Không phải authorization boundary; process compromise nằm ngoài phạm vi | ADR 0015, ADR 0019 |
| Operational owner | Provision/backup/rotate key và chọn policy retention/purge | FileKeyRing yêu cầu đường dẫn tuyệt đối, key hợp lệ; ứng dụng không tự quyết định pháp lý | `FileKeyRing.cs`; ADR 0015 |
| Google OAuth provider | Xác thực subject và trả callback/token theo flow; không được đọc dữ liệu thuế | External provider chỉ bật khi cấu hình; state/flow kiểm bởi Identity/Google service | `src/TaxManager.Web/Accounts/GoogleSignIn.cs`; `Pages/Accounts/Google*` |
| Email provider | Nhận email recovery/confirmation khi cấu hình | Không được nhận tax data; email token flow có expiry/confirmation | `src/TaxManager.Web/Accounts/EmailRecovery.cs` |
| Attacker | Có thể gửi request, file, token hoặc dữ liệu sai; không có quyền hợp lệ | Các control cần kiểm tra trong ASVS matrix và gaps | ADR 0019, `tests/TaxManager.Web.Tests/Security/` |

## Route và control surface

### Public/entry routes

`/tai-khoan/dang-ky`, `/tai-khoan/dang-nhap`, `/tai-khoan/quen-mat-khau`, `/tai-khoan/dat-lai-mat-khau`, `/tai-khoan/xac-minh-email`, `/tai-khoan/google/dang-nhap`, `/tai-khoan/google/ket-qua`, `/tai-khoan/dang-nhap-passkey`, `/tai-khoan/khoi-phuc-bang-ma` và `/tai-khoan/xac-thuc-dang-nhap` là các entry hoặc callback có `[AllowAnonymous]` theo page model và rate limit account-entry khi phù hợp.

`/tai-khoan/khoi-phuc-tai-khoan` là GET `[AllowAnonymous]` hiển thị các lựa chọn email, Google và mã dự phòng; email/Google chỉ xuất hiện khi được bật, người đã đăng nhập được chuyển tới trang tài khoản. `RecoveryModel` không khai báo rate-limit attribute; mỗi hành động tiếp theo có control riêng, không suy gate của chúng áp dụng cho GET này (`src/TaxManager.Web/Pages/Accounts/Recovery.cshtml:1-15`, `Recovery.cshtml.cs:7-10`). Khi accounts tắt, các route `/tai-khoan` trả 404 (`src/TaxManager.Web/DemoApplication.cs:70-74`).

`/signin-google` là callback OAuth do authentication middleware xử lý, không phải Razor page và không suy ra `[AllowAnonymous]` hay chính sách rate-limit của page entry. `GoogleSignIn.cs:36-58` cấu hình Google, PKCE và external cookie; `DemoApplication.cs:80-82` đặt authentication trước authorization và rate limiter. `GoogleSignInHttpTests.cs:39-72` kiểm redirect URI và từ chối state/correlation sai. Callback chỉ có ý nghĩa khi cấu hình Google được bật; cần kiểm rate limiting và deployment độc lập ở G-02/G-09.

### Authenticated account routes

`/tai-khoan`, `/tai-khoan/du-lieu-thu`, `/tai-khoan/email`, `/tai-khoan/google`, `/tai-khoan/xac-thuc-hai-buoc`, `/tai-khoan/ma-du-phong`, `/tai-khoan/passkey`, `/tai-khoan/xuat-du-lieu` và `/tai-khoan/xoa` đi qua Identity, account gate và security-stamp/expiry recheck đối với request đã xác thực; nhánh `/tai-khoan` được cho đi tiếp trước data-use gate (`DemoApplication.cs:124-130`). Export/deletion yêu cầu xác nhận lại bằng mật khẩu hoặc Google theo page model.

### Tax, backup and restore routes

`/`, `/Forecast`, `/ForecastDelete`, `/ForecastAnnualHistory`, `/ho-so`, `/ho-so/{id:guid}/thang/{month:int}`, `/ho-so/{id:guid}/doi-chieu`, `/ho-so/{id:guid}/bao-cao`, `/ho-so/{id:guid}/kich-ban`, `/sao-luu`, `/khoi-phuc` và `/khoi-phuc/xem-truoc` đi qua selected database và workspace gate. `/Forecast` có GET và POST Rename/Save/Calculate cùng các handler chỉnh form/Preview; `/ForecastDelete` có GET và POST xóa; `/ForecastAnnualHistory` có GET theo `id`/`record` (`Pages/Forecast.cshtml.cs:156-390`, `ForecastDelete.cshtml.cs:22-29`, `ForecastAnnualHistory.cshtml.cs:14`). Khi bật accounts, các route này chịu data-use gate và selected database; khi tắt accounts, dùng kho synthetic gốc và workspace theo browser, không có cách ly theo tài khoản. Report có CSV handler; backup/restore đi qua `BackupStore`/workspace.

### Host boundary

`DemoApplication` chỉ khởi động Development với `SyntheticDemo=true`, bind `127.0.0.1`, từ chối remote address/Host khác loopback, bắt HTTPS khi accounts bật và trả 404 cho account route khi accounts tắt. Host demo dùng `UseEphemeralDataProtectionProvider`; đây là bằng chứng cho synthetic, không phải key lifecycle cho production.

## Các lựa chọn bảo mật và lý do

Phần này phân biệt điều đang có với đề xuất cho child ticket. Lý do dưới đây là phân tích tại thời điểm lập baseline dựa trên mã, ADR 0015/0019 và phạm vi dữ liệu hiện tại; không khẳng định các phương án thay thế đã được đánh giá hay bác bỏ trong quyết định lịch sử nếu không có biên bản. Mỗi lựa chọn phải được xem xét lại khi đổi actor, dữ liệu, route hoặc môi trường.

| Chủ đề | Lựa chọn hiện có | Phương án đã cân nhắc và lý do chọn/loại | Đánh đổi, chi phí và điều kiện xem xét lại |
|---|---|---|---|
| Authentication và authorization | ASP.NET Identity cục bộ, security-stamp/expiry recheck, data-use gate khi accounts bật, cùng TOTP/passkey/backup-code flow; khi accounts tắt chỉ dùng browser workspace synthetic. | Giữ Identity cục bộ để subject và store ownership nằm trong host; passkey/TOTP bổ sung lớp xác thực mà không gửi tax data cho Google. OAuth-only hoặc một cookie tự viết bị loại vì tăng phụ thuộc provider và khó kiểm soát recovery/revocation; lựa chọn này chưa phải bằng chứng review toàn route. | Tốn chi phí vận hành recovery, rate limit và review nhiều account. RF10B-authorization-review và RF11-operations phải kiểm toàn route, concurrent deletion và monitoring; xem xét lại nếu có multi-tenant/public hosting hoặc cần SSO doanh nghiệp. |
| Key và storage | Trường nhạy cảm dùng AES-256-GCM với AAD; FileKeyRing đọc key 32 byte từ file tuyệt đối tách DB, host synthetic tạo `synthetic-key.json` khi tạo kho mới; SQLite metadata vẫn có thể lộ quan hệ/kích thước. | Chọn mã hóa trường và key tách DB vì phù hợp kho SQLite local, giữ query/metadata cần cho demo và có sentinel chống mở nhầm DB. Whole-database encryption hoặc cloud KMS/HSM có thể phù hợp production nhưng chưa có adapter, provisioning và restore drill trong phạm vi này; không tuyên bố lựa chọn hiện tại đủ cho production. | Tốn chi phí re-encrypt/rotation, ACL, escrow và giữ key cũ khi restore; plaintext metadata và host+DB+key compromise vẫn là giới hạn. RF11-key-lifecycle phải chốt provisioning, rotation, retirement và kiểm host trước khi xem xét public/real data. |
| Backup và deletion | Backup snapshot có mật khẩu, workspace/restore preview được giới hạn; ordinary delete giữ history/audit, purge là API riêng; account export là JSON plaintext. | Giữ backup/preview local để không đẩy dữ liệu synthetic sang dịch vụ bên thứ ba và cho phép kiểm tra trước khi restore. Remote managed backup hoặc tự động erasure có thể giảm gánh vận hành nhưng cần custody, retention, key escrow và bằng chứng pháp lý chưa có; không chọn ở parent ticket. | Cần policy cho download, TEMP, WAL/journal, bản sao và forensic erasure. RF11-backup-restore và RF11-data-retention phải định owner/SLA, restore drill và purge authorization; xem xét lại khi có dữ liệu thật hoặc backup ngoài host. |
| Hosting và release boundary | Development + SyntheticDemo + loopback, guard `SyntheticDemo`, bind loopback và HTTPS khi accounts bật; không mở public vì test xanh. | Chọn local synthetic để giữ dữ liệu trong host và tạo evidence có thể tái lập. Public/cloud hosting hoặc chuyển dữ liệu thật bị loại ở giai đoạn này vì chưa có hardening, key lifecycle, monitoring, incident/recovery và review độc lập; ADR 0019 là nguồn chốt. | Giới hạn availability, multi-user và production TLS; không dùng kết quả demo làm approval. RF10B-deployment-hardening và RF11-release-gate phải có cấu hình host, quyết định product và review độc lập trước khi đổi boundary. |

Các child về authentication, key/storage, backup và hosting phải ghi mục tiêu và rủi ro, các phương án khả thi, lý do chọn hoặc loại, chi phí và giới hạn, bằng chứng và điều kiện xem xét lại. Nếu chưa đủ căn cứ để so sánh, giữ gap tương ứng mở; việc mô tả phương án ở đây không phê duyệt triển khai hay hợp thức hóa cấu hình hiện tại cho production.

## Trust boundary — ranh giới tin cậy

1. **Browser ↔ loopback host:** HTTP(S), cookie, antiforgery token, form/file input và route handlers. Browser có thể bị thao túng; mọi input là untrusted.
2. **Host ↔ account registry:** `LocalIdentityDb`, Identity stores, security stamp, lockout, claims và account gate. Registry quyết định subject hiện tại, còn data-use claim quyết định phạm vi dùng dữ liệu.
3. **Host ↔ selected synthetic store:** SQLite DB, selected workspace gate, protection sentinel, encrypted fields và audit. DB metadata vẫn có thể bị phân tích.
4. **Host ↔ key file:** FileKeyRing đọc key từ filesystem tách DB/repository; host demo tạo key synthetic cho kho mới. Người có cả DB và key hoặc process/host administrator bị chiếm nằm ngoài cam kết.
5. **Host ↔ backup/export filesystem:** backup workspaces, restore preview, downloaded JSON và TEMP. Export JSON plaintext và media/WAL/backup retention cần policy riêng.
6. **Host ↔ external providers:** Google OAuth và email provider. Chỉ identity/recovery material cần thiết đi qua boundary; tax data không được gửi sang provider.

## Inventory luồng dữ liệu và giao tiếp

Đây là inventory đối chiếu tĩnh của host synthetic, không phải capture mạng hoặc inventory deployment đã kiểm. Hướng mũi tên chỉ bên khởi tạo và nơi nhận; dữ liệu có thể đi ngược lại trong response. Mọi request browser chịu guard loopback; HTTPS bắt buộc khi bật accounts, còn chế độ không tài khoản dùng HTTP loopback (`src/TaxManager.Web/DemoApplication.cs:30-36,55-74`).

| Nguồn → xử lý/kho → đích | Giao thức / điều kiện | Dữ liệu và control / giới hạn | Căn cứ |
|---|---|---|---|
| Browser → Razor handlers và calculator → browser | HTTP loopback khi accounts tắt; HTTPS loopback khi bật | Hồ sơ, thu nhập, người phụ thuộc và kết quả; form POST, antiforgery và validation; chưa chứng minh mọi route đã được audit | `src/TaxManager.Web/DemoApplication.cs:32-46`; `src/TaxManager.Web/Pages/Forecast.cshtml.cs`; `src/TaxManager.Web/MoneyInput.cs` |
| Browser → Identity/account gate → registry SQLite | HTTPS loopback, chỉ khi `SyntheticAccounts=true` | Username, mật khẩu, claims, phiên và trạng thái recovery; Identity cookie, security-stamp/expiry recheck; mã xác thực không phải dữ liệu thuế | `src/TaxManager.Web/Accounts/AccountServices.cs`; `src/TaxManager.Web/DemoApplication.cs:80-124`; `src/TaxManager.Web/Accounts/LocalIdentityDb.cs` |
| Browser → selected workspace → SQLite tax DB / audit → browser | Process và filesystem cục bộ; accounts bật chọn theo subject, tắt dùng kho synthetic gốc | Trường cá nhân được bảo vệ, audit ghi cùng nghiệp vụ; metadata quan hệ/thời gian/kích thước vẫn rõ; đọc lại kho cần key và sentinel | `src/TaxManager.Web/Backup/BackupWorkspace.cs:130-160`; `src/TaxManager.Data/Audit/AuditSaveCoordinator.cs`; ADR 0015 |
| Synthetic host → filesystem key ring → bộ bảo vệ DB/TOTP | Filesystem cục bộ; kho mới tạo key synthetic, kho mở lại dùng key cũ | Key file tách khỏi DB; thiếu/sai key là lỗi; không chứng minh ACL host hay key lifecycle production | `src/TaxManager.Web/Demo/SyntheticDatabase.cs:21-59`; `src/TaxManager.Web/Accounts/AccountSecretProtection.cs`; `src/TaxManager.Data/Protection/FileKeyRing.cs` |
| Browser → backup/restore handlers → snapshot mã hóa hoặc TEMP staging → browser | HTTPS hoặc HTTP loopback theo account mode; restore cần file và password | Backup chứa DB/key trong envelope bảo vệ bằng mật khẩu; restore kiểm kích thước, preview trước chọn workspace; policy lưu bản tải xuống, TEMP và bản sao chưa chốt | `src/TaxManager.Web/Pages/Backup.cshtml.cs`; `src/TaxManager.Web/Pages/Restore.cshtml.cs:9-39`; `src/TaxManager.Web/Backup/BackupEnvelope.cs` |
| Chủ tài khoản → export handler → kho gốc → browser/download | HTTPS loopback khi accounts bật; POST xác thực và xác nhận lại | JSON xuất plaintext chứa dữ liệu cá nhân; không bao gồm security material theo test; file tải xuống ngoài kiểm soát retention của host | `src/TaxManager.Web/Pages/Accounts/Export.cshtml.cs`; `src/TaxManager.Web/Accounts/AccountDataExport.cs`; `tests/TaxManager.Web.Tests/Security/AccountExportHttpTests.cs:24-63` |
| Browser → Google challenge → Google → `/signin-google` middleware → external cookie/result page | Chỉ khi accounts và Google được cấu hình; HTTPS; OAuth qua browser và trao đổi với provider | Code/state, PKCE, định danh `sub`; `SaveTokens=false`, state/correlation được test; phụ thuộc cấu hình và bảo mật provider, chưa audit host đích | `src/TaxManager.Web/Pages/Accounts/GoogleEntry.cshtml.cs:12-24`; `src/TaxManager.Web/Accounts/GoogleSignIn.cs:17-58`; `tests/TaxManager.Web.Tests/Security/GoogleSignInHttpTests.cs:39-72` |
| Browser → recovery handler → email adapter → Resend → mailbox → browser | Email recovery chỉ khi bật và đủ cấu hình; adapter POST HTTPS tới `api.resend.com`, không tự theo redirect | Địa chỉ, username và liên kết chứa token recovery; token có hạn 30 phút và mất hiệu lực khi host restart do Data Protection ephemeral; provider/mailbox là boundary riêng | `src/TaxManager.Web/Accounts/EmailRecovery.cs:80-119,150-175`; `src/TaxManager.Web/Accounts/AccountEmail.cs:20-42,60-75`; `src/TaxManager.Web/DemoApplication.cs:36`; `tests/TaxManager.Web.Tests/Security/EmailRecoveryHttpTests.cs` |

Chưa có inventory được kiểm cho DNS, restore/build package, certificate validation thực tế, monitoring, quản trị, proxy và các kết nối do hạ tầng đích bổ sung; chưa chứng minh mọi client/đầu vào URL hoặc egress policy. Đây là phần còn mở G-10/G-18 và đầu vào cho RF10B/RF11, không được suy là không có kết nối chỉ vì không thấy trong bảng.

## Key, storage, retention và deletion

- **Key:** FileKeyRing yêu cầu key 32 byte, active key tồn tại, đường dẫn tuyệt đối không nằm trong repository/DB và không qua filesystem link. Khi `existingRoot` không có, `SyntheticDatabase` tạo `synthetic-key.json` bằng 32 byte ngẫu nhiên; khi mở lại, nó dùng file cũ và không tự tạo lại khi lỗi. `AccountSecretProtection` dùng key của shared root để bảo vệ TOTP (`SyntheticDatabase.cs:21-59`, `AccountSecretProtection.cs:10-16`). FileKeyRing chỉ nạp key, còn provisioning production là gap G-04. Rotation cần giữ key cũ cho DB/backup; chưa có utility tự re-encrypt/retire.
- **Storage:** identity DB, tax DB, key file, backup workspace và export file là các store riêng. Trường tên và thu nhập dùng AES-256-GCM với AAD theo database/profile/entity/field; PK/FK, thời gian, key ID, envelope version và ciphertext size là metadata plaintext.
- **Retention:** mã hiện có không áp đặt legal retention timer. Audit, backup, WAL/journal, snapshot và file export cần policy của môi trường đích.
- **Ordinary delete:** xóa hồ sơ nghiệp vụ ghi audit và giữ lịch sử/audit theo ADR 0015; không phải erasure.
- **Purge:** `ProfilePurgeService` là API xóa riêng, cần context mới, target/actor/purpose rõ ràng; không đảm bảo xóa bytes trong WAL, free pages, snapshot hoặc backup.
- **Account deletion:** `AccountDeletion` ghi manifest trước khi xóa store, chỉ xóa synthetic TEMP root hợp lệ không có link, retry manifest sau lỗi và xóa user sau khi dọn đủ. Không tự tạo store/khóa thay thế khi mở lại thất bại.
- **Export/restore:** export là JSON plaintext do chủ tài khoản yêu cầu; restore có preview/workspace và cần password backup. Cần kiểm soát nơi tải xuống, retention và bản sao ngoài host.

## Threat model và controls

| Threat | Tài sản/đường đi | Control hiện có | Giới hạn hoặc gap tham chiếu |
|---|---|---|---|
| Anonymous/remote access | Host và tax data | Development + SyntheticDemo guard, loopback/Host check, HTTPS khi accounts bật | Không phải production deployment; RF10B |
| CSRF và request giả | Account/tax mutations | Razor antiforgery và POST handlers; export/deletion confirmation | Cần review độc lập ASVS và deployment headers; RF10B |
| Cross-account access | Identity/store roots | Account gate, selected store, root ownership/deletion validation | Cần kiểm host/persistence đầy đủ; RF10B |
| Session replay/revocation | Cookie, security stamp | Expiry và stamp recheck sau gate; logout/revocation tests | Ephemeral cookie keys của demo không phải lifecycle production; RF11 |
| Password/recovery abuse | Password, TOTP, backup code, email | Identity, rate limit entry, TOTP/passkey/backup code/recovery flows | Monitoring/incident response chưa có trong mã; RF11 |
| Key/tamper/DB swap | Encrypted fields and keys | GCM tag/AAD, sentinel, `ValidateProtection`, strict FileKeyRing paths | Host+DB+key compromise và forensic erasure ngoài phạm vi; RF10B/RF11 |
| Backup/export disclosure | Backup, JSON export, restore workspace | Password backup, authenticated confirmation, bounded export and workspace validation | JSON plaintext, download retention, backup policy chưa được chốt; RF11 |
| Path traversal/link deletion | TEMP stores and uploads | Absolute path/marker/reparse-point checks, bounded roots | Production filesystem policy chưa có; RF11 |
| XSS/injection | Razor output, input, CSV | Razor encoding, model validation and typed parsers/tests | Cần ASVS review toàn diện và headers/CSP; RF10B |
| Sensitive logging | Secrets, actor, payload | Tests scan một số response/log marker; no key bytes in FileKeyRing paths | Central logging/redaction/monitoring chưa có; RF11 |
| Resource exhaustion | Request, upload, ceremonies, DB | Request size limits cho passkey, export max bytes, ceremony/root limits, rate limits | Global quotas/timeouts/concurrency/DoS policy chưa chốt; RF11 |

## Bên thứ ba và phụ thuộc

| Bên/phụ thuộc | Dữ liệu hoặc quyền | Trạng thái baseline |
|---|---|---|
| ASP.NET Core Razor Pages, Identity, Data Protection, antiforgery, rate limiting | HTTP pipeline, cookie/auth, form protection | Dùng trong host; cần hardening/config review của môi trường đích |
| EF Core + Microsoft.Data.Sqlite | Truy vấn, transaction, migration, backup và persistence | SQLite local synthetic; DBA/arbitrary SQL bypass nằm ngoài application policy |
| .NET BCL AES-GCM/WebAuthn/crypto | Mã hóa field và credential ceremony | Dùng primitive chuẩn; key provisioning/rotation vẫn là operational gap |
| Google OAuth | External login subject/callback | Optional, cấu hình mới bật; không nhận tax data theo thiết kế hiện tại |
| Email/Resend adapter | Email confirmation/recovery | Optional; credentials/provider availability, logging và delivery privacy cần RF11 |
| OS filesystem/TEMP/ACL | DB, key, backup, export và deletion | Guard synthetic có; ACL, backup media và forensic policy phụ thuộc host |

## Giới hạn ngoài phạm vi đe dọa

Host/process/DB administrator đã bị chiếm; người có cả database và key; thiết bị người dùng bị nhiễm; forensic erasure trên mọi media; pháp lý/retention chưa được thẩm định; bảo mật của Google/email provider; availability của host/SQLite; và quyết định phát hành cho người dùng, dữ liệu, host, monitoring hoặc incident/recovery của môi trường đích đều nằm ngoài baseline này. Các giới hạn này được giữ nguyên trong gap register và không được coi là đã đóng chỉ vì test synthetic xanh.

## Nguồn đối chiếu

- [ADR 0019 — Ranh giới phát hành bảo mật](../decisions/0019-security-release-boundary.md)
- [ADR 0015 — Protected SQLite fields, atomic audit and synthetic upgrade](../decisions/0015-data-protection-audit.md)
- `src/TaxManager.Web/DemoApplication.cs`, `src/TaxManager.Web/Demo/SyntheticDatabase.cs`
- `src/TaxManager.Web/Accounts/`, `src/TaxManager.Web/Backup/`, `src/TaxManager.Web/Pages/Accounts/`
- `src/TaxManager.Data/Protection/`, `src/TaxManager.Data/Audit/`, `src/TaxManager.Data/Exports/`
- `tests/TaxManager.Web.Tests/Security/`, `tests/TaxManager.Web.Tests/Backup/`, `tests/TaxManager.Data.Tests/Protection/`
