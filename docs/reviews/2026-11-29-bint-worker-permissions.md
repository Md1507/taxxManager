# Quyền worker Bint trên Windows — 29/11/2026

## Hiện tượng

Phiếu `01M8KGKWT5ESHVZ58D107M1S30` không ghi được `.ticket.lock`
và Orca trả `runtime_access_denied`/`EPERM` trong worker Codex.
Phiên điều phối thực hiện được cả hai thao tác; năm phiếu con đã được
người dùng xác nhận lệnh kiểm chứng. Đây là hai lỗi quyền thực thi riêng,
không phải thiếu `bint task approve`.

## Đối chứng

Codex CLI 0.167.2; cấu hình người dùng đặt `windows.sandbox="unelevated"`.
Bint đã truyền `--sandbox workspace-write` và `--add-dir` cho state root.
Probe mở khóa bằng FileMode.Open/ReadWrite, không sửa nội dung hoặc trạng thái
phiếu. Probe tạo/xóa tệp tạm riêng cho thấy state root ghi được nhưng thư mục
phiếu đang tồn tại bị từ chối.

| Cấu hình probe | Khóa phiếu | Orca status |
| --- | --- | --- |
| Phiên điều phối | Qua | Qua |
| Unelevated + state root | Bị từ chối | Bị từ chối |
| Elevated + state root | Bị từ chối | Không thấy runtime |
| Elevated + state root + thư mục runtime/tasks tường minh | Qua cả 5 phiếu | Không thấy runtime |
| Unelevated + state root + thư mục runtime/tasks tường minh | Qua | Bị từ chối |

Không dùng riêng trường `ok` của `orca status` làm tín hiệu thành công: phải
kiểm tra `result.runtime.reachable=true` và runtimeId trùng phiên chính.
Backend elevated dùng tài khoản CodexSandboxOffline, không đọc được metadata
`orca-runtime.json` vốn chỉ cấp quyền cho chủ tài khoản, System và Administrators.
Thông báo not_running ở trường hợp này không có nghĩa Orca đã dừng.
Không thay ACL metadata hoặc pipe của Orca để vượt giới hạn này.

Log sandbox xác nhận setup cấp write ACE tại `runtime/tasks`, không có lỗi
setup. Không kết luận đây là lỗi tổng quát của Codex hoặc ACL Windows:
đối chứng chỉ xác lập cấu hình cần thiết trên máy/dự án này.

## Cấu hình sửa

Lưu riêng trong `.bint/local.yml`, giữ nguyên cấu hình người dùng:

```yaml
harnesses:
  codex:
    extra_args:
      - -c
      - approval_policy="on-request"
      - -c
      - approvals_reviewer="auto_review"
      - --add-dir
      - C:/Users/LENOVO/AppData/Local/bint/state/taxxManager-59e6ed325af2/runtime/tasks
```

Vẫn dùng workspace-write với backend người dùng đang cấu hình. Lệnh cần thoát
sandbox (Orca IPC) phải được reviewer duyệt riêng theo cơ chế auto-review.
Probe `codex exec` riêng với cùng sandbox/cấu hình đã được chạy: lệnh đầu bị
runtime_access_denied; yêu cầu `require_escalated` cho đúng lệnh `orca status`
được duyệt và trả `reachable=true`, runtimeId
`d5b715e4-659e-4e7b-861f-e0540bc1235d`, đúng với phiên điều phối.
Worker Bint mới có đủ đối số trong command line và ghi task error/criteria được.
Không thêm cờ bypass, không duyệt hoặc bỏ cổng Bint.
`bint doctor` xác nhận cấu hình local hợp lệ. Cảnh báo doctor về sandbox của
phiên tương tác chỉ kiểm tra cấu hình người dùng; nó không kiểm chứng probe
worker với các đối số extra_args trên.

Tiến trình Bint đã khởi chạy trước khi sửa có thể giữ cấu hình cũ trong bộ nhớ;
lượt resume kế tiếp phải xác nhận command line worker có hai đối số mới.
Không chạy hai workflow đồng thời trên cùng phiếu.

## Lỗi restore tách biệt

QRCoder 1.9.0 đã có trong project nhưng assets của đường build mặc định cũ.
Restore solution với `UseArtifactsOutput=false` đã sửa lỗi CS0246.
Script `scripts/dev/verify-web-mvp.ps1` chạy tới hết: Core 209, Data 332,
Web 310 (tổng 851), và EF không có pending model changes.
Kết quả này không thay thế kiểm chứng sau những thay đổi UI tiếp theo.

## Các cổng môi trường phát hiện tiếp

`bint task check` chạy trong sandbox gặp Git sh CreateFileMapping Win32 error 5;
chạy lại khi cây không đổi có thể chỉ trả lỗi cache. Cần kiểm chứng bằng lệnh
được duyệt quyền thực thi và thực sự chạy, không sửa dữ liệu cache bằng tay.
Kiểm nền B′ tạo checkout tạm không chứa SDK local và assets bị gitignore.
Đã giao worker sửa hai script chuẩn bị môi trường trong scope mở thêm, giữ
pin SDK/package, lệnh kiểm chứng và các test. Chưa coi kiểm nền đạt cho đến khi
log mới chứng minh toàn bộ cổng chạy tới hết.

Runner ngoài sandbox đã hoàn tất `verify-1.log` sau thay đổi UI và sau khi gộp
test mục tiêu: Core 209, Data 332, Web 323, tổng 864 test qua; EF không có
pending model changes. Các lỗi kiểm nền/check trong sandbox vẫn được giữ
nguyên trong lịch sử, không bị đổi thành đạt bằng tay.
