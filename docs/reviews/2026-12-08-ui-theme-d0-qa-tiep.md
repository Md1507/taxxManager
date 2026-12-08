# Tiếp tục mẫu theme đợt 0 — 08/12, build a6e6617

**Kết luận: thiếu bằng chứng để chốt.** Tự kiểm implementer theo hợp đồng Hallmark app và rubric Impeccable; không thay review độc lập. Tiếp dụng báo cáo `2026-12-08-ui-theme-d0-sua-mau.md`, giữ đợt 1–4 ngoài phạm vi. Người dùng chưa duyệt lựa chọn thẩm mỹ.

## Build và dữ liệu

HEAD `a6e6617721cafff8621c893defa76931c497c00e`, cây sạch trước lượt. `dotnet build src/TaxManager.Web/TaxManager.Web.csproj --no-restore -o TEMP/taxx-d0-qa-1208-current -p:UseAppHost=false -p:UseSharedCompilation=false -m:1 -v:minimal`: thành công, 0 lỗi, 0 cảnh báo. SHA-256 Web DLL `17AA6BC92DD47E0158C1DE2EE0EF5D11CBA6E9F216C3E6FEF17144AA329C9930`. Host Development/SyntheticDemo riêng cổng 5088, cùng kho `taxmanager-web-demo-03a97206c1704c39a6af6cc31a8ee52c`, marker và khóa hiện diện; hồ sơ `2bea6b3b-aafb-4a9f-b246-8faf3d0434a7`, bản tính `0d1f2160-ecb7-42d9-aed4-51fad8a5b827`. Static assets từ cây hiện tại. Không ghi lại fixture. Ảnh cũ không tự thành cặp trước/sau của build này.

## Critique trước detector

Ở editor 390, nhãn và giá trị các ô đầu thấy rõ, nhưng giải thích gross/net dài chiếm nhiều chiều cao; đây là quan sát trên phần đầu ảnh, chưa kết luận toàn form. Giữ phân cấp kết quả, cảnh báo và metadata dưới bản ghi như báo cáo trước; lựa chọn mật độ và câu chữ vẫn chờ người dùng xem. Ảnh mới: [hồ sơ 390](ui-theme-d0/2026-12-08-current-profiles-390.png), [editor 390](ui-theme-d0/2026-12-08-current-editor-390.png), [menu 390](ui-theme-d0/2026-12-08-current-editor-menu-390.png), [lịch sử 390](ui-theme-d0/2026-12-08-current-history-390.png). Orca viewport 390×844 CSS px, desktop emulation, không phải touch hoặc zoom Chrome. Chưa rà đủ 10 nhóm heuristic để chấm toàn màn.

## Audit và ma trận

| Màn/trạng thái | 320 | 390 | 1440 | Zoom thực 200% |
|---|---|---|---|---|
| Hồ sơ, editor normal | Chưa kiểm lượt này | Ảnh đầu trang | Chưa kiểm lượt này | Chưa kiểm |
| Editor menu | Chưa kiểm | Click mở, Escape đóng, `expanded` true → false | Chưa kiểm | Chưa kiểm |
| Lịch sử/năm | Chưa kiểm lượt này | Ảnh đầu trang; dữ liệu 11.400.000 đ, độ phủ nghĩa vụ 4/12, khấu trừ 10/12 trong accessibility tree | Chưa kiểm lượt này | Chưa kiểm |
| Chi tiết tháng, focus/error/thiếu | Chưa kiểm | Chưa kiểm | Chưa kiểm | Chưa kiểm |

History tại 390: `innerWidth=390`, `documentElement.scrollWidth=375`, body computed `Inter, system-ui, sans-serif`; phép đo không chứng minh mọi vùng bảng/focus không bị che. Orca 1.4.257 runtime reachable ngoài sandbox; trong sandbox `orca snapshot --json` trả `runtime_access_denied`/EPERM [k:01M8P13MR9MPRNXSRWGVYMH4Z7]. Sau điều hướng phải đặt lại viewport; ảnh editor được chụp sau khi đặt lại.

Chrome QA profile riêng chạy từ TEMP đúng `/ho-so`, PID 13460, window 198952. `orca computer hotkey --app pid:13460 --window-id 198952 --key Ctrl+0 --restore-window --json` trả `window_not_focused: keyboard input requires the target window to be focused; restoreWindow was requested but the target window is still not focused`; lần Ctrl+Plus cũng bị từ chối. Không đổi được zoom, không suy ảnh resize là 200%; chưa tắt JS. Chưa kiểm Tab/Shift+Tab, focus khi cuộn, Enter nhiều giai đoạn, no-JS, contrast, counts, 48 trạng thái preview đủ, touch hay screen reader. Các chiều accessibility, theming, responsive, integrity chưa đủ để chấm. Performance giữ số đo cũ trong báo cáo sửa mẫu; không chạy lại benchmark.

## Công cụ và phát hiện

Sàn b-ui, Hallmark và kết quả test cũ xem báo cáo sửa mẫu; không gọi là chạy mới. Impeccable detector chưa chạy lượt này. Bản build mới thành công không thay nghiệm thu thị giác. Finding .11 còn mở vì thiếu ảnh trước/sau và ma trận kể trên. `bint task diff 01M8KGKWT5ESHVZ58D107M1S30 --stat` ngoài sandbox vẫn liệt kê ba tài liệu ngoài allow; `git merge-base --is-ancestor 518fc126cce17402186bb39925c14a266ce827d4 HEAD` exit 0, `git show --stat` xác nhận chúng thuộc commit tổ tiên. `bint task diff --help` không có tùy chọn loại attribution. Finding .12 còn mở; không sửa tài liệu, state hoặc scope để che.

AC 1–4 chưa đủ bằng chứng; AC 5 có benchmark lịch sử như phiếu. Chưa chốt theme; cần hoàn tất ma trận trên app thật, giữ đúng build/fixture và review độc lập. Không có custom `.bint/skills/verify-*`. Không đổi JS hoặc zoom Chrome; các tab/app khác được giữ.
