# Báo cáo duyệt UI — <phiếu / màn>

Kết luận: <đạt / cần sửa / thiếu bằng chứng>.
Phạm vi: <route, component, hành động chính, phần giữ nguyên>.
Reviewer: <bước/agent; độc lập với implementer hay tự kiểm>.
Phương pháp: Hallmark app; Impeccable Operate, critique tuần tự cùng reviewer.

## Build và dữ liệu

- HEAD và diff chưa commit: <mốc + các tệp liên quan>.
- Build/output đang chạy và căn cứ khớp source: <...>.
- Host/route, fixture/revision, thời điểm: <...>.
- Baseline và phần ảnh cũ còn áp dụng: <...>.
- Browser/engine, zoom ban đầu, quyền và giới hạn: <...>.

## Critique trước detector

Hành động chính: <...>. Điểm tốt giữ lại: <...>.
Hướng đề xuất: <mỗi vùng giúp làm gì; ví dụ nên dùng và cần tránh, cùng lý do>.
So sánh trước và sau: <việc đã kiểm, chẳng hạn nhập số hoặc chọn lần tính; bằng chứng hoặc phần chưa kiểm>.
Trở ngại lớn nhất và người dùng bị ảnh hưởng: <...>.
Phân cấp/mật độ/copy/affordance: <quan sát cụ thể>.
Recipe text: <kết quả, thông tin quyết định, metadata, trạng thái, chi tiết, giải thích>.
Văn phong: <ví dụ trước và sau; câu chữ rõ việc, lỗi có cách sửa và giữ đúng nghĩa>.
Dòng rút/gộp/chuyển vị trí: <trước → sau; thông tin được giữ và nơi tìm lại>.
Danh sách/link/metadata: <trường giúp chọn lần tính; cách phân biệt hành động; metadata kỹ thuật và nơi tra lại>.
10 nhóm heuristic: <đã rà; nhóm không áp dụng và lý do>.
Góc nhìn người mới, bàn phím/mobile phù hợp: <thao tác và kết quả>.

## Audit và ma trận bằng chứng

Mỗi ô ghi đã kiểm + kết quả, chưa kiểm + lý do, hoặc N/A + lý do.

| Màn/trạng thái | 320 | 390 | 1440 | Zoom thực 200% | Ảnh/thao tác/kết quả |
|---|---|---|---|---|---|
| <...> | <...> | <...> | <...> | <...> | <...> |

Breakpoint bổ sung: <...>. Bàn phím/cuộn/menu/Enter: <...>.
JS tắt thật/noscript: <...>. Touch/thiết bị thật/screen reader: <đã kiểm hoặc giới hạn>.
Nguồn/độ phủ/giới hạn; thiếu khác 0; tiền và trạng thái: <...>.
Đếm màu/font/primary/status/panel/ghi chú nếu cần: <selector, định nghĩa hiển thị, kết quả>.
Contrast: <foreground, background, tỷ lệ, phần tử và trạng thái thực>.

| Chiều audit | 0–4 hoặc chưa kiểm | Căn cứ/giới hạn |
|---|---|---|
| Accessibility | <...> | <...> |
| Performance | <...> | <...> |
| Theming | <...> | <...> |
| Responsive | <...> | <...> |
| Implementation integrity | <...> | <...> |

## Công cụ và phát hiện

- Sàn b-ui: <command, bảng output thật, verdict từng candidate>.
- Hallmark sloplint: <version/command/output; Floor/Reflex/Finish; phần không scan>.
- Impeccable detector: <version/command/exit/output hoặc chưa chạy và lý do>.
- Test/verify: <lệnh, kết quả và build/mốc; phân biệt mốc cũ với lượt mới>.

| ID | P0–P3 / Spec–Standards | Màn/trạng thái và tác động | AC / path:line | Ảnh/command/repro | Hướng sửa và tái kiểm |
|---|---|---|---|---|---|
| <...> | <...> | <...> | <...> | <...> | <...> |

Finding cũ: <fixed / chưa fixed, bằng chứng; dùng checks trong bint task review>.
Ngoại lệ: <rule, căn cứ giữ, ai yêu cầu; không ghi thành pass>.

## Bàn giao

AC đạt/chưa đạt: <...>. Phần chưa kiểm và ảnh hưởng nghiệm thu: <...>.
Việc tiếp theo: <sửa / thu bằng chứng / người dùng xem mẫu theo phiếu>.
Khôi phục zoom/JS, tab/host mình tạo: <trạng thái>.
