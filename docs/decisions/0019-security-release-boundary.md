# ADR 0019 — Ranh giới phát hành bảo mật

## Trạng thái

Đã chốt trong phiên `grill-with-docs`; chưa phải security approval cho dữ liệu thật.

## Quyết định

TaxManager giữ phạm vi `Development + SyntheticDemo + loopback` và chỉ dùng dữ liệu
synthetic cho tới khi một cổng phát hành bảo mật được nghiệm thu cho môi trường cụ thể.
Không tháo guard demo, mở public hoặc chuyển sang dữ liệu thật chỉ vì các test kỹ thuật
hiện tại đang xanh.

Cổng phát hành phải có tối thiểu:

- threat model và asset/data inventory đối chiếu với mã hiện tại;
- applicability matrix theo OWASP ASVS 5.0.0 Level 2, với ID phiên bản, cách kiểm,
  bằng chứng hoặc lý do không áp dụng cho từng yêu cầu;
- kiểm độc lập bảo mật và quyền riêng tư, không gọi kết quả đó là chứng nhận pháp lý;
- bằng chứng về quyền sở hữu dữ liệu, key lifecycle, backup/restore, xóa, log an toàn,
  CI, monitoring, incident/recovery và giới hạn tài nguyên của môi trường đích;
- quyết định phát hành cụ thể của chủ sản phẩm về người dùng, dữ liệu, host và giới hạn.

Các công việc được tổ chức theo RF10A/RF10B/RF11 của kế hoạch hoàn thiện sản phẩm,
theo thứ tự phụ thuộc: threat model trước web/data/operations hardening, review độc lập
sau bản tích hợp, rồi mới kiểm host/pilot/release. Parent ticket chỉ điều phối tài liệu,
inventory và gate; thay đổi runtime, test và hạ tầng thuộc child ticket có phạm vi riêng.

## Phạm vi đe dọa

Phạm vi kiểm chứng gồm request không xác thực, CSRF, truy cập chéo tài khoản, session
replay/revocation, recovery và abuse, file/backup/export/restore, key/tamper, XSS, giới
hạn request, lỗi phân quyền và rò rỉ bí mật trong response/log.

Ngoài phạm vi cam kết của ứng dụng là host/process/DB administrator đã bị chiếm, người
có cả database và key, thiết bị người dùng bị nhiễm, forensic erasure trên mọi media,
và các nghĩa vụ pháp lý chưa được thẩm định riêng.

## Hệ quả

Các tính năng hiện có như Identity, mã hóa trường, audit, backup mật khẩu, passkey,
TOTP và recovery là bằng chứng nền cho synthetic; chúng không tự đóng cổng dữ liệu
thật. Key ring ephemeral của host demo, metadata có thể suy ra quan hệ/thời gian/kích
thước, export JSON plaintext và giới hạn purge/forensic phải tiếp tục được công khai
trong gap inventory.

`scripts/dev/verify-web-mvp.ps1` là cổng kiểm chứng nền được đề xuất cho parent; người
dùng phải xác nhận lệnh trước khi Bint chạy. Không coi `bint test affected --run` là
pass khi selection bị widen nhưng không có `eval.test_command`.

## Các phương án đã cân nhắc

1. **Mở public sau khi test hiện tại xanh** — loại vì test synthetic không bao phủ host,
   key lifecycle, vận hành, privacy và review độc lập.
2. **Đóng băng mã hóa hiện có và chỉ sửa UI/UX** — loại vì gap chính còn ở ranh giới
   phát hành, recovery, storage, logging, restore và vận hành.
3. **Giữ local synthetic, lập gate theo RF10A/RF10B/RF11** — chọn vì bảo toàn guard hiện
   có, tạo bằng chứng kiểm thử được và cho phép phát triển tiếp mà không đưa dữ liệu thật
   vào vùng chưa được review.
