# Đồng bộ hướng UI với chức năng hiện tại và các phiếu Bint

Ngày 09/12/2026. Bản đối chiếu để triển khai tuần tự, không sửa task.yml/state, không nới scope và không thay review. Căn cứ: README, `docs/product-roadmap.md`, các trang/partial Razor hiện tại và `bint task show` hai phiếu. Trạng thái mô tả phạm vi mã và tài liệu đã đọc, không khẳng định toàn bộ chức năng đã nghiệm thu UX hay sẵn sàng dữ liệu thật.

## Chức năng và cách đưa vào UI

| Nhu cầu | Phần đang có | Giới hạn / phần còn làm | Cách kết hợp |
|---|---|---|---|
| Lương 12 tháng, trạng thái và nguồn | `_ForecastMonths.cshtml` hiển thị gross, bảo hiểm, phụ thuộc, khấu trừ, hành động xem/sửa; nguồn, ghi chú và thời điểm trong disclosure. | Cần kiểm UI thật cho mọi viewport và focus. Mẫu Carbon lọc/chọn hàng không phải hành vi đã có trên app. | Thiết kế lại recipe bảng và cấu trúc trình bày tại partial/CSS; bảo toàn handler `PreviewMonth`, `SelectMonth`, name/value, fragment, 48 thông tin trạng thái, thiếu khác 0, nguồn/ghi chú. Không thêm lọc giả. |
| Tổng năm và truy nguồn | `_AnnualResult.cshtml` có nghĩa vụ năm, khấu trừ thực tế/dự kiến, độ phủ và dữ liệu tháng/nguồn. | Tỷ lệ phần trăm và tương tác truy ngược mới chỉ là đề xuất, không tự xác nhận tiền đã nộp. Bản snapshot có giới hạn và nguồn Unverified. | Đưa số đã có vào thứ bậc rõ; chọn hành vi truy nguồn khả thi với dữ liệu hiện tại. Tỷ lệ chỉ triển khai sau khi đặc tả và kiểm mẫu số 0, thiếu, >100%, trạng thái và độ phủ. Không thay logic `Difference`. |
| Thử thưởng | `ForecastScenarios.cshtml` có form tháng/số tiền, kết quả hai kịch bản và bảng các bước tính; dùng cùng revision/bộ luật, không lưu kịch bản. | Mẫu HTML chỉ có ví dụ cố định; không thay công cụ tính thật. Không suy khoản khấu trừ mới hay tiền hoàn từ kịch bản. | Cải thiện khả năng tìm và đọc màn đã có, giữ form, handler, số và cảnh báo. Tệp này ngoài allow của phiếu Đ0 hiện tại: chỉ bàn giao cho lát tiếp theo có scope hợp lệ, không tự thêm allow. |
| Đối chiếu nguồn | `ForecastReconciliation.cshtml` so gross, bảo hiểm, khấu trừ cùng kỳ với một nguồn nhập tay, không lưu phép so. | Không đồng bộ eTax, không lưu nhiều nguồn, không kết luận nguồn sai. | Tạo đường đi rõ từ hồ sơ; cải thiện nhãn, bảng và lỗi trong tác vụ có phạm vi phù hợp, không mô tả là chức năng mới. |
| Quyền và dữ liệu | Tài khoản local synthetic, kho/khóa riêng và các luồng xuất/xóa/backup đã được ghi nhận trong roadmap. | Chưa có bằng chứng đủ cho dữ liệu thật hoặc vận hành công khai; quyền chia sẻ và admin chưa chốt. | Giữ kiểm quyền server và hợp đồng hiện tại; tài khoản/chia sẻ/bảo mật cần tác vụ và review riêng, không dùng mẫu UI làm bằng chứng an toàn. |

## Xung đột và phương án cùng tồn tại

- Phiếu `01M8P0ZSNQBM8DSGX1NAFPE5AZ` đang `in_review`, sửa mô tả và trạng thái lưu ở đầu `Forecast.cshtml`, giữ hook `data-save-state`, logic preview/lưu và cảnh báo tại thanh hành động. Review ghi đã kiểm HTTP 6/6 nhưng chưa kiểm trình duyệt; tiêu chí chưa đối chiếu. Không coi phiếu đã hoàn tất.
- Phiếu Đ0 `01M8KGKWT5ESHVZ58D107M1S30` đang `in_progress`, Bint cảnh báo chồng đúng `Forecast.cshtml`; lượt mới đang kiểm UI và chạy check. Không sửa đồng thời tệp này hoặc vùng báo cáo/ảnh mà lượt đó đang ghi.
- Cách làm: để Bint hoàn tất lượt hiện tại; review trạng thái và diff thực tế của hai phiếu. Thiết kế bảng và thông tin năm ở `_ForecastMonths.cshtml`, `_AnnualResult.cshtml` cùng recipe CSS khi khóa hợp lệ; giữ mô tả/status của phiếu câu chữ và các hooks. Nếu buộc chạm cùng tệp, làm tuần tự sau khóa, đọc diff và hợp nhất từng vùng có căn cứ; không restore/ghi đè hoặc đổi attribution thủ công. Tác vụ in_review cần đi qua review/tiêu chí của chính nó; không tự mark done để xóa cảnh báo.
- Bint diff từng quy ba tài liệu đầu vào ngoài allow cho Đ0; provenance lịch sử đã được điều tra nhưng attribution chưa giải quyết. Không restore tài liệu, sửa runtime state hay nới scope để che finding. Các mẫu và plan bổ sung là tài liệu riêng, không chứng minh finding đã đóng.

## Cách áp dụng tham chiếu UI

Lấy nhịp bảng, nhãn và trạng thái từ shadcn/ui/Ant Design/Carbon theo các liên kết trong `2026-12-08-plan-bo-sung-huong-san-pham.md`, giữ màu xanh rừng đã chọn. Form/lỗi tham khảo GOV.UK; không đổi stack Razor hay cài React chỉ để sao chép component. Sự thay đổi phải thấy được qua thứ tự thông tin, đường đi, bảng và text, không dừng ở màu/viền. Dựng trên app thật với synthetic, ghim build/source và fixture; baseline/sau cùng dữ liệu, kiểm desktop/mobile, zoom, bàn phím, no-JS, trạng thái và nguồn theo phiếu. Mẫu độc lập không thay bằng chứng đó.

## Xác minh và bàn giao

Bint đang chạy `check-16.log`: tại thời điểm đối chiếu, Core 209/209 và Data 340/340; Web đã bắt đầu, chưa có kết quả cuối. Không báo cổng hoàn tất. Khi lượt kết thúc, đọc output/review và đối chiếu lại thay đổi thực tế; nếu có cổng chặn hoặc khóa, báo đúng lệnh và lý do. Không chạy trùng benchmark hoặc full test khi không cần. Giữ phát hiện .18, .19, .20 mở cho đến khi review và bằng chứng thực sự xử lý từng mục.
