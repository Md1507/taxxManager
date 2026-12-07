# Tiếp tục mẫu theme đợt 0 — kiểm tra kho và attribution

Kết luận: **thiếu bằng chứng**, chưa chốt mẫu. Lượt này tự kiểm, tiếp dụng báo cáo ngày 29/11, 30/11 và 07/12; chưa có critique hoặc audit mới trên ứng dụng thật. Không nhân rộng đợt 1–4.

## Build và dữ liệu

- HEAD `fbbb46e19d7d8774b9d366c0d903c047036e2d10`; `git status --short src/TaxManager.Web` không báo thay đổi chưa commit tại thời điểm kiểm. `dotnet build src/TaxManager.Web/TaxManager.Web.csproj --no-restore -o %TEMP%/taxx-d0-qa-20261207-2245 -p:UseAppHost=false -m:1 -v:minimal` thành công, 0 lỗi, 0 cảnh báo. Chưa chạy host từ build này.
- Kho từng dùng `taxmanager-web-demo-cdd7e881200142738de3c4b97cdc3b77` còn `data/synthetic.db`, nhưng `Test-Path` với cả `synthetic-key.json` và `synthetic-demo.marker` đều trả `False`; `Get-ChildItem -Force` chỉ thấy `accounts` và `data`. `SyntheticDatabase` yêu cầu cả marker và khóa khi mở kho cũ. Không tạo lại khóa, marker hay kho thay thế; không thể chứng minh dữ liệu cùng fixture khi thiếu chúng.
- Orca 1.4.257 ngoài sandbox báo runtime `ready`, `reachable=true`; tab nhúng trong workspace rỗng. Chrome có một cửa sổ cá nhân đang mở, không điều hướng tab đó. Không thay zoom, JavaScript, tab hay host.

## Mẫu và phần còn thiếu

Ảnh annual và lịch sử người dùng gửi cho thấy vấn đề cần giải quyết: kết quả, cảnh báo và chi tiết có cùng trọng lượng; danh sách lịch sử ưu tiên GUID, revision và phiên bản kỹ thuật, các hành động bị gạch chân và ghép năm với bản dữ liệu bằng dấu `/`. Hướng lựa chọn cần người dùng xem là giữ kết quả, Unverified, độ phủ và giới hạn dễ thấy; tách nhãn kỳ thuế và bản dữ liệu, đưa metadata kỹ thuật vào chi tiết có thể truy vết; dùng nhịp chữ và khoảng cách để phân biệt kết quả, thông tin quyết định và giải thích. Đây là đề xuất, chưa phải mẫu đã được duyệt.

`ForecastAnnualHistory.cshtml` hiện vẫn trình bày các trường và link như trên; tệp không nằm trong `scope.allow` của phiếu. Không sửa tệp ngoài phạm vi, không coi ảnh cũ là minh họa sau sửa. Cần mẫu thực trên build và fixture hợp lệ để quyết định typography, mật độ, copy và recipe hành động.

Chưa kiểm focus/cuộn/menu, no-JS thật, nguồn/độ phủ/giới hạn và contrast trên build mới; chưa có cặp ảnh zoom trình duyệt thực 200% hoặc số đếm hiện tại. Các ảnh và phép đo cũ giữ giá trị trong phạm vi build và trạng thái được báo cáo trước đó; không dùng để kết luận AC-1/AC-3 đạt trên build này. Không kiểm screen reader hay thiết bị thật. Sàn b-ui, Hallmark và kết quả verify cũ được ghi trong báo cáo trước; không gọi chúng là kết quả mới.

## Attribution

`bint task diff 01M8KGKWT5ESHVZ58D107M1S30 --stat` ngoài sandbox vẫn liệt kê ba tài liệu thiết kế/roadmap ngoài allow. `git show --stat 518fc12 -- <ba đường dẫn>` cho thấy đúng ba thay đổi 191, 24 và 4 dòng được commit `518fc126cce17402186bb39925c14a266ce827d4`, cha là base `d6a31f31e7d7f546035e969fc017e77d265f4de6`; commit này là tổ tiên HEAD. Bằng chứng xác định nguồn commit, chưa chứng minh Bint có thể loại chúng khỏi attribution. `bint task diff --help` mô tả diff theo ảnh chụp/tệp được theo dõi, không cung cấp thao tác loại attribution. Không sửa state runtime, restore hay ghi đè các tài liệu đó. Finding .5 còn mở.

## Bàn giao

AC-1 và AC-3 vẫn thiếu bằng chứng; AC-2 và AC-4 chưa được xác nhận lại trên build mới. AC-5 giữ phép đo cũ 444,47 → 458,60 ms, 30/30 HTTP 200, đủ 1.000 dòng và không lỗi mỗi phía, chỉ trong phạm vi lần đo 29/11. Cần khôi phục đúng marker và khóa của kho synthetic cũ từ nguồn hợp lệ, rồi kiểm build/fixture và thu các nhóm bằng chứng còn thiếu; cần cơ chế Bint phù hợp để xử lý attribution mà không sửa tài liệu của phiên khác. Review độc lập và lựa chọn thẩm mỹ của người dùng vẫn là bước riêng.
