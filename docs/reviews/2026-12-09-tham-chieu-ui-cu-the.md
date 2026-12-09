# Tham chiếu UI cụ thể cho TaxManager

Ngày 09/12/2026. Phạm vi: tự xem trang công khai bằng Orca; đây là đối chiếu thiết kế, không phải nghiệm thu hay bằng chứng đã sửa ứng dụng. Các ví dụ thư viện là demo component, không đại diện toàn bộ sản phẩm. Không sao chép thương hiệu, mã hoặc nội dung thuế từ các nguồn.

## Những thứ đã xem

| Nguồn | Đã quan sát trực tiếp | Học cho TaxManager | Không lấy |
|---|---|---|---|
| [shadcn/ui Blocks](https://ui.shadcn.com/blocks) | Mẫu dashboard có sidebar, dãy bốn ô số và khối nội dung ở dưới; rõ bố cục và nhịp chữ. | Thanh điều hướng nhất quán, nhóm hành động theo ngữ cảnh, khoảng cách nhãn/số rõ. | Không bê dãy bốn card hoặc biểu đồ tổng quát: user đã phản đối dashboard đại trà. |
| [Mantine Table](https://mantine.dev/core/table/) | Demo bảng sáng, tiêu đề rõ, hàng đồng đều, đường kẻ ngang nhẹ, không đóng khung từng ô. | Bảng 12 tháng trên desktop: thẳng hàng, cột tiền căn phải, trạng thái bằng chữ, hàng có thể quét nhanh. | Không bắt chước dữ liệu bảng khoa học hoặc dùng bảng thay màn nhập. |
| [shadcn Input](https://ui.shadcn.com/docs/components/input) | Demo nhãn nằm trên ô; dòng giải thích ngay dưới, chiều rộng ô nhất quán. | Form tiền: nhãn rõ, đơn vị và lỗi gần ô, độ rộng phù hợp dữ liệu; dùng token xanh đã chọn cho focus. | Không coi placeholder là nhãn; không thêm lời giải thích chung lặp lại ở từng ô. |
| [Ant Design Table](https://ant.design/components/table) | Đã mở tài liệu và xem trang đầu; có nhiều ví dụ bảng, lọc và mở rộng. Chưa trực tiếp thử mọi demo. | Dùng để tham khảo các trạng thái bảng và hành động hàng khi thực sự cần. | Không mặc định thêm sort, pagination hoặc chọn nhiều cho đúng 12 tháng. |
| [Truzand công cụ thuế](https://truzand.com/personal-income-tax/) | Đã xem trang tính thuế thực tế: chuyển tháng/năm, chọn kỳ, ô gross và giải thích. | Đặt kỳ, đầu vào và kết quả đúng mối liên hệ; giải thích điều kiện cạnh ô. | Không bê chữ serif đậm, nhiều khung lồng, hoặc khẳng định luật của trang đã đúng; không sao chép con số. |
| [Wave Accounting](https://www.waveapps.com/accounting) | Đã mở trang giới thiệu công khai. Ảnh chụp chỉ thể hiện trang marketing; phần ảnh báo cáo chưa được xem rõ, chưa đăng nhập app. | Chỉ là nguồn để tiếp tục tìm giao diện báo cáo, chưa dùng làm bằng chứng UX ứng dụng. | Không chép hero, màu hay lời marketing vào công cụ thuế. |

## Bản đồ áp dụng vào các màn thật

1. **Hồ sơ:** danh sách tên, năm, ngày và hành động rõ; hàng dễ quét theo shadcn/Mantine. Không biến mỗi hồ sơ thành card số liệu chung chung. Trạng thái chưa tính hoặc thiếu phải có nghĩa cụ thể.
2. **Forecast và 12 tháng:** ưu tiên ô nhập và hành động Preview; bảng có các hàng so sánh trên desktop như Mantine, mobile vẫn giữ đủ các chỉ tiêu theo layout tháng dự án. Khi xem nguồn/tháng, giữ đúng handler, fragment, thông tin trạng thái và focus; xem tháng và sửa tháng phải có tên phân biệt.
3. **Kết quả năm:** vùng kết quả chính, thông tin quyết định về độ phủ/Unverified/giới hạn, rồi số chi tiết và căn cứ. Số khấu trừ do người dùng nhập tách thực tế/dự kiến. Tỷ lệ chỉ là đề xuất; không dựng hoặc đổi phép tính khi thiếu điều kiện.
4. **Kịch bản thưởng:** dùng form và bảng so sánh hiện có để trình bày cùng hàng, giữ phân biệt giả định và dữ liệu gốc. Route này ngoài scope phiếu Đ0 hiện tại: chỉ thực hiện trong tác vụ có phạm vi hợp lệ.
5. **Điều hướng/typography:** chọn một hệ thống nhất quán thay vì trộn hình thức thư viện; xanh rừng #2E5133–#223D26 theo người dùng. Không mặc định grid card, bo lớn, glow hoặc icon trang trí. Font và bố cục cần được kiểm trên tiếng Việt, số dài và mobile.

## Điều kiện thực hiện

Bint Đ0 đang chạy vòng sửa và phiếu giảm trừ có worktree riêng thay đổi cùng các partial/CSS. Không sửa đồng thời hoặc đè các phiên khác; đối chiếu diff, lấy khóa qua Bint và bảo toàn câu chữ, dữ liệu và frozen test. Thu baseline/sau đúng build, cùng fixture theo `docs/process/ui-review.md`. Lượt UI đang chạy có thể tập trung QA theo phiếu cũ, chưa chứng minh đã áp dụng các tham chiếu này. Cần review độc lập, ảnh, thao tác thật; không đánh giá đẹp/đạt chỉ từ danh sách link hay detector.
