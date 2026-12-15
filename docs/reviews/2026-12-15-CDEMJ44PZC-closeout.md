# Tổng kết bằng chứng UI Đ0 — phiếu CDEMJ44PZC

**Kết luận:** Gói bằng chứng lịch sử được bàn giao theo quyết định thu gọn ngày 11/12; vẫn có các phép kiểm chưa thực hiện được hoặc chưa đủ phạm vi. Báo cáo này thay phần kết luận lỗi thời của [QA 30/11](2026-11-30-ui-theme-d0-qa.md), đặc biệt nhận định ở mục 7/12 rằng Bint cấm mở trình duyệt. Nhận định đó sai: chỉ dẫn cụ thể cho phép QA Orca/Chrome; chính báo cáo đã ghi thao tác ứng dụng thực và Orca reachable. Không suy lỗi quyền từng lệnh thành máy không có browser [k:01M8P13MR9MPRNXSRWGVYMH4Z7].

Phiếu gốc `01M8KGKWT5ESHVZ58D107M1S30` đã `done`. Requirement hiện hành AC-3 ghi người dùng chấp nhận bộ ảnh, số đếm và kiểm focus/lỗi/thiếu hiện có; cặp zoom 200%, baseline toàn redesign, contrast/count/trạng thái chưa đủ được giữ là **giới hạn đã chấp nhận**, không phải đã kiểm. Review vòng 12 ghi risk medium `.29` về các khoảng trống đó; quyết định hoàn tất của người dùng chấp nhận risk này. Không sửa hoặc mở lại phiếu gốc. Đây là tổng kết tài liệu của implementer, không thay review độc lập hay tự chốt thẩm mỹ.

## Build, dữ liệu và phạm vi

Phạm vi lịch sử là danh sách hồ sơ, editor Forecast, chi tiết tháng và kết quả năm; không rollout đợt 1–4. [Báo cáo vòng 12](2026-12-11-ui-theme-d0-vong-12.md) ghi HEAD `3d73872359f7f80da93ccf8ddc3461d47dbfb518`, Web DLL `6B92C994…`, host synthetic cổng 5199, cùng hồ sơ revision 1 và hai snapshot trước/sau chỉ khác breakpoint CSS. Ảnh dùng Orca 1.4.257; thông tin kho, hash và route có trong báo cáo đó. Các cặp normal là trước/sau **sửa breakpoint**, không phải baseline đồng bộ toàn redesign.

Lượt đối chiếu 15/12 có HEAD `80ec79eec2978b396f645573a8ac17c1bd3733de`; `Forecast.cshtml` và thư mục báo cáo `01M8P0ZSNQBM8DSGX1NAFPE5AZ/` đang có thay đổi phiên khác. Không build, mở host, chụp ảnh hay thao tác browser trong lượt tổng kết này; ảnh, phép đo và test cũ không chứng minh trạng thái HEAD/cây shared hôm nay. Không tạo lại kho hoặc khóa.

## Critique và audit theo bằng chứng đã có

Review vòng 12 dùng Hallmark phạm vi app, frontend-design, ui-ux-pro-max và rubric Impeccable Operate; critique tuần tự cùng reviewer. Reviewer ghi thứ tự đọc kết quả năm, cảnh báo Unverified/giới hạn và độ phủ trước chi tiết; focus bao quanh Status, lỗi `abc` ở cạnh ô trên ảnh đã xem. Phần tháng 320 có khoảng trắng giữa chữ rộng cần người dùng cân nhắc; không suy gu thẩm mỹ thành lỗi chặn. Đây là nhận xét của review trên ảnh lịch sử, không phải lượt quan sát mới. Không đủ căn cứ chấm toàn diện 10 heuristic hoặc năm chiều accessibility, performance, theming, responsive và implementation integrity cho HEAD hiện tại.

| Nội dung | Bằng chứng và giới hạn |
|---|---|
| Normal 320/390/1440 | Vòng 12 có 24 ảnh trước/sau cho bốn màn cùng fixture; ảnh chỉ chứng minh phần trong khung và thay đổi breakpoint. |
| Focus, lỗi, thiếu, menu | Vòng 12 có editor 390: Tab/Shift+Tab với trang nhận focus, sự kiện trusted và outline 2 px; lỗi `abc`, dữ liệu thiếu, menu giao thanh hành động được ghi cùng ảnh. Chưa bao phủ mọi vị trí cuộn hoặc viewport. |
| Enter | [Vòng 9](2026-12-10-ui-theme-d0-vong-9.md) kiểm Enter thực ở gross giai đoạn hai, viewport 390×900: Preview giữ hai giai đoạn và 12 hàng, không lưu. Chưa phải mọi ô hoặc độ rộng; review vòng 12 giữ bằng chứng này theo phạm vi đã thử. |
| JavaScript tắt thật | [Vòng 11](2026-12-10-ui-theme-d0-vong-11.md) chặn JavaScript trong Chrome profile riêng, xác nhận `noscript`, nhập gross và Preview có 12 ô; đã bật lại JS và đóng cửa sổ QA. Kiểm trước sửa breakpoint; chưa kiểm toàn bộ menu/lỗi no-JS. Review vòng 12 giữ hiệu lực đường Preview đã thử. CSP ở QA 30/11 chỉ chặn script, không chứng minh chế độ JavaScript disabled. |
| Zoom thực 200% | QA 30/11 ghi chỉ báo Chrome 200% trên đầu editor và trả 100%; chưa có cặp ảnh 200% bốn màn. Vòng 12 ghi `window_not_focused`, ảnh vòng 11 bị hộp dịch che; resize/CSS zoom không thay phép kiểm. |
| Nguồn, độ phủ, giới hạn | Ảnh annual vòng 12 và review cho thấy Unverified, giới hạn, thiếu khấu trừ 12 và độ phủ ở vùng đã xem; QA 30/11 có nguồn editor 320. Chưa kiểm đầy đủ mọi vị trí cuộn, fixture và màn. |
| Màu, font, status, contrast | Vòng 12 đo computed trong viewport 390 theo selector và định nghĩa hiển thị ghi tại báo cáo; một font Inter, số màu/primary/status theo từng màn. Preview có 48 ô trạng thái trong DOM, không phải 48 nhãn đồng thời nhìn thấy. Chưa đủ panel/ghi chú, trạng thái và contrast mới; cặp chữ phụ cũ đo 6,09:1 không đại diện mọi trường hợp. |

Chưa có kết luận về screen reader, thiết bị touch thật, tất cả trạng thái hover/pressed hoặc WCAG toàn app. Không đặt câu hỏi chọn trình duyệt lại: Chrome đã được người dùng chọn. Nếu sau này cần xóa các giới hạn đã chấp nhận, cần xác định build/fixture đang xét rồi kiểm cặp zoom Chrome thật bốn màn, focus và thông tin quyết định khi cuộn, computed contrast/count và trạng thái còn thiếu; không xem đó là điều kiện mới để đóng phiếu gốc.

## Công cụ và bàn giao

Không chạy detector hay sàn b-ui trong lượt chỉ đối chiếu tài liệu. Vòng 11 ghi kết quả sàn và Hallmark cùng candidate/giới hạn; Hallmark scan CSS có 7 FAIL, 2 WARN, 1 NOTE, không được gọi là pass toàn app. Impeccable detector chưa chạy. Review vòng 12 và review phiếu phụ đã phân biệt nhận xét thị giác với audit; không dùng kết quả lint để thay quyết định của người dùng.

Không chạy lại benchmark hoặc test. Review vòng 12 ghi `verify-13.log` và `goal-14.log` exit 0: Core 209, Data 340, Web 354, tổng 903 và EF không có pending model changes. Benchmark lịch sử 444,47 → 458,60 ms, 30 lượt mỗi phía đủ 1.000 hàng, 0 lỗi. Đây là kết quả trên build lịch sử, không xác nhận cây shared hiện tại.

Finding `01M8KMQQ2YH6P8G3CDEMJ44PZC.1` được xử lý về nội dung bằng đính chính ở đầu báo cáo này; reviewer của Bint quyết định kiểm lại và đóng finding. Tiêu chí duy nhất phiếu phụ được tự đánh giá dựa trên việc đối chiếu, liên kết bằng chứng thực sẵn có và công khai giới hạn được chấp nhận, không giả nhận đã thu thêm ảnh. Không có trạng thái tab, host, zoom hoặc JavaScript mới cần khôi phục trong lượt này.
