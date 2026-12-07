# Lịch sử tính thuế năm — lượt triển khai 30/11/2026

Chưa hoàn thành. Ảnh nền `annual-history-redesign/before-{320,390,1440}.png` chụp bằng Orca từ host synthetic 5088, hồ sơ `0125d755-e3c7-4135-943e-799c28ce4014`, bản tính `b9f299b5-1f3a-4f17-a4d8-f5b4a880537a`; disclosure đang đóng. Host này là build cũ, không phải bằng chứng cho phần sửa.

Đã bắt đầu tổ chức kết quả, tách coverage khấu trừ theo trạng thái và đưa chênh lệch lên gần nghĩa vụ. `dotnet test` lọc `Withholding_coverage|Actual_month_count` qua 6 ca sau restore từ cache cục bộ. Chưa kiểm chứng giao diện mới, dữ liệu tháng, căn cứ, căn lề, ảnh sau, Chrome 200%, các record khác, hồ sơ đã xóa hoặc export.

`bint task check` chọn scope full. Lần đầu PowerShell chặn script; khi đặt execution policy trong tiến trình, Core 209 và Data 332 qua nhưng Web lỗi `CryptographicException: Access denied` tại `DemoHost.cs:30` khi nạp chứng chỉ HTTPS trong sandbox (log `check-3.log` của tác vụ). Gọi lại ngoài sandbox chỉ nhận kết quả cache, không chạy lại. Chưa xác nhận hai tiêu chí; không sửa các test hoặc cấu hình máy để che lỗi.

Lần chạy lại ngoài sandbox sau đó vẫn chọn scope full: Core 209 và Data 332 qua, Web chạy kéo dài nên đã dừng để tuân thủ giới hạn không chạy cả repo trong b-feat. Không coi lần này là cổng xanh.

## Lượt tiếp tục 07/12/2026

Đã chuyển dữ liệu tháng và thưởng sang hàng chỉ tiêu, giá trị, trạng thái và metadata; cảnh báo đăng ký phụ thuộc chỉ hiện một lần. Căn cứ dùng tên, trạng thái và các trường có giá trị; giữ mã, phiên bản và nội dung snapshot. Danh sách lịch sử xếp dọc trên màn hẹp. Kết quả và căn cứ dùng cùng chiều rộng nội dung của trang.

Build Web `dotnet build ... --no-restore -m:1 -p:UseSharedCompilation=false` thành công. Test HTTP lọc `AnnualSavedProfileBlackBoxTests|ForecastReportHttpTests` chạy ngoài sandbox với đầu ra riêng: 31 đạt, 0 lỗi. Lần thử đầu tại thư mục đầu ra chung bị khóa DLL; compiler server trong sandbox cũng gặp lỗi quyền named pipe. Không sửa test. Một `bint task check` được gọi theo yêu cầu nhưng đang chờ lần kiểm khác của tác vụ; chưa có kết quả cổng này.

Orca runtime reachable. Host riêng 5198 dùng kho synthetic `taxmanager-web-demo-cdd7e881200142738de3c4b97cdc3b77`, hồ sơ `0125d755-e3c7-4135-943e-799c28ce4014`, bản tính `b9f299b5-1f3a-4f17-a4d8-f5b4a880537a`, revision 1, nghĩa vụ 11.400.000 đ. Ảnh `after-{320,390,1440}.png` chụp với hai disclosure mở; ảnh trước có disclosure đóng nên không phải so sánh cùng trạng thái. Ảnh dùng build trước thay đổi cuối chỉ chuyển URL nguồn vào link cùng metadata; cần build lại và chụp xác nhận bản cuối.

Đo DOM: viewport 320 có scrollWidth 305, heading và căn cứ x=16; 390 có scrollWidth 375, heading/danh sách/căn cứ x=16; 1440 có scrollWidth 1425, ba vùng x=306,5. Các số là CSS pixel trong Orca, scrollbar chiếm 15 px. Fixture chỉ có trạng thái thực tế và khấu trừ đầy đủ; chưa xác nhận trực quan ca thiếu/giả định, URL dài, hồ sơ đã xóa, Forecast cùng snapshot hay Chrome 200%. Không coi kết quả này là nghiệm thu hoàn chỉnh; cần kiểm các ca còn lại trên build cuối và đối chiếu ảnh.

Build host cô lập sau đó với `BaseOutputPath=%TEMP%/annual-host-final-output`, `UseSharedCompilation=false`: thành công, 0 cảnh báo. Host DLL riêng trên cùng kho trả DOM 12 tháng, 12 căn cứ và không còn `.legal-sources` cũ; xác nhận thay đổi cuối đã có trong host. Bộ ảnh vẫn được chụp từ build trước thay đổi link nguồn; chưa chụp lại bộ ảnh trên DLL cô lập. Lệnh chờ `bint task check` đã được gọi nhưng chỉ báo đang đợi một lần kiểm khác, chưa có kết quả.

## Bàn giao triển khai — build tiếp theo 07/12

**Kết luận: thiếu bằng chứng; chưa nghiệm thu hai AC.** Tự kiểm implementer theo Hallmark app và rubric Impeccable Operate, chưa phải review độc lập. HEAD `d742095`, cây có các thay đổi chưa commit của nhiều phiên; chỉ xét history, partial kết quả và CSS annual. Hành động chính là mở đúng lần tính và đọc nghĩa vụ, cảnh báo, dữ kiện và căn cứ. Số nghĩa vụ được ưu tiên; coverage tách nghĩa vụ/khấu trừ; tháng dùng nhãn–giá trị–trạng thái và metadata, căn cứ thành danh sách nguồn có metadata. Cảnh báo phụ thuộc được gom, nguồn trống có chữ, ghi chú rỗng bỏ; nội dung pháp lý vẫn lấy từ snapshot.

Lần kiểm mục tiêu trước báo 2 lỗi: metadata nguồn chưa ở mục danh sách và văn bản số 0 dính nhãn. Đã dùng `ul/li` cho nguồn, thêm khoảng trắng giữa nhãn và số; không sửa test đóng băng. `dotnet test tests/TaxManager.Web.Tests/TaxManager.Web.Tests.csproj --no-restore -m:1 -p:UseSharedCompilation=false --filter FullyQualifiedName~AnnualHistoryPresentationBlackBoxTests` ngoài sandbox: **11/11 đạt**, gồm thiếu/0, coverage, metadata, thưởng, revision và hồ sơ đã xóa trên HTTP. Lần trước lọc AnnualSavedProfileBlackBoxTests và ForecastReportHttpTests đạt 31 ca trên build trước thay đổi cuối. Cổng `bint task check` đang chờ lượt kiểm khác; không coi là đã qua.

Build web do test trên biên dịch; host riêng `TEMP/annual-history-host-current-01M8P1` dùng bản sao DLL web cùng hash với output vừa build, port 5198, cùng fixture và route ở trên. DOM xác nhận 12 `li` nguồn. Ảnh toàn trang `annual-history-redesign/current-{320,390,1440}.png` chụp Orca ở 320×844, 390×844, 1440×900, disclosure dữ liệu/căn cứ mở. Ảnh before ghi ở đầu báo cáo có disclosure đóng, nên không so sánh trực tiếp trạng thái mở. Ở 1440, DOM đo `innerWidth=1440`, `scrollWidth=1425`, mép trái heading, danh sách, căn cứ đều `306.5px`. Số đo 320/390 ở lượt trước là build trước, chưa xác nhận lại trên build này; ảnh toàn trang cần xem ở kích thước thực để đánh giá từng phần.

| Phép kiểm | Trạng thái |
|---|---|
| Responsive 320/390/1440 | Có ảnh build mới với fixture đủ khấu trừ; chưa hoàn tất duyệt chi tiết ảnh, nội dung dài và đo mobile trên build mới. |
| Zoom Chrome thực 200%, bàn phím/focus và cuộn | Chưa kiểm. |
| Forecast và history cùng dữ liệu | Test HTTP mục tiêu kiểm cả hai; chưa đối chiếu thị giác Forecast trên build mới. |
| Thiếu/0, Actual/Planned/Assumed, thưởng, nguồn/ngày nhập, record và xóa | Test HTTP mục tiêu đạt; chưa kiểm trực quan mọi trạng thái. |
| JS tắt, touch, screen reader, contrast | Chưa kiểm; không suy từ markup. |
| Accessibility, performance, theming, responsive, implementation integrity | Chưa chấm: thiếu các phép kiểm thực tương ứng. Không có benchmark trong phạm vi phiếu. |

Sàn `sh .agents/skills/b-ui/scripts/floor.sh ...` quét CSS (không hiểu Razor): F1=1 là công thức CSS `repeat(3,...)`, R0=3 tại Google/QR có sẵn ngoài recipe annual, R5=3 là comment stamp; các nhóm máy quét khác bằng 0. Các candidate này không phải nội dung người dùng của phần sửa. Hallmark `sloplint ... --scope app --genre modern-minimal` exit 1: 7 FAIL, 1 WARN, 1 NOTE trên CSS, gồm màu/font Google, nền QR, hai sticky sidebar/thead, justify và gap Google; là rule toàn stylesheet ngoài thay đổi annual, chưa kiểm runtime để khẳng định tương tác sticky. Razor không được scanner phân tích. Impeccable detector chưa chạy; rubric thủ công không thay detector. Chưa đánh giá đầy đủ 10 heuristic, focus, contrast hay các gate runtime. Không gọi các candidate ngoài scope là pass.

Tab synthetic mới đã đóng, host mới đã dừng; không đổi zoom/JS hoặc dừng host người dùng. Reviewer cần xem ảnh build mới, đo 320/390 với chuỗi dài, kiểm Forecast/history, missing, focus và zoom thật; chỉ ghi AC met sau khi đủ bằng chứng.

## Bổ sung kiểm tra 07/12 — tiếp tục bằng Orca

**Kết luận: thiếu bằng chứng; hai AC chưa được tự xác nhận.** Đây là tự kiểm của implementer, không phải review độc lập. Chế độ b-ui là redo trong hệ thống hiện có: giữ Inter và token xanh TaxManager, nhấn nghĩa vụ và đặt dữ kiện/căn cứ theo nhãn–giá trị. Critique tuần tự cùng một người theo Hallmark app và rubric Impeccable; không tuyên bố đã thực hiện hai assessment độc lập.

Host synthetic riêng PID 30064, cổng 5198, dùng cùng kho và record nêu trên; DLL `TaxManager.Web.dll` trong host có SHA-256 `68653816FE1A54894B18455C243B87FCE31FC69DD0BFA62BE391DDC785979FB2`, trùng DLL output Web hiện tại. HTTP trang lịch sử trả 200. Orca 1.4.257 báo runtime reachable sau khi `orca status --json` trong sandbox trả `runtime_access_denied`/EPERM và chạy lại ngoài sandbox. Đọc DOM tab đã tải từ build này; không dùng host 5088 làm bằng chứng build mới. Host riêng đã dừng, tab được trả về disclosure đóng và chiều rộng 923; không thay zoom Chrome hay dừng host người dùng.

| Màn/trạng thái | 320 | 390 | 1440 | Zoom Chrome 200% | Bằng chứng và giới hạn |
|---|---|---|---|---|---|
| History, record revision 1, đủ khấu trừ; dữ liệu và căn cứ mở | `innerWidth=320`, `scrollWidth=305`, mép heading và căn cứ 16 px | `innerWidth=390`, `scrollWidth=375`, hai mép 16 px | Lượt trước: mép heading/danh sách/căn cứ 306,5 px, scrollWidth 1425 | Chưa kiểm | Orca viewport giả lập; Enter mở hai disclosure, DOM hiển thị nguồn Unverified và metadata; không chứng minh touch thật. Ảnh current đã ghi phía trên; ảnh toàn trang 320 khi mở bằng công cụ xem hiển thị các đoạn lặp, không dùng nó làm bằng chứng thị giác đầy đủ. |
| Forecast cùng snapshot | Chưa kiểm trực quan | Chưa kiểm trực quan | Chưa kiểm trực quan | Chưa kiểm | Test HTTP mục tiêu từng đạt; không thay cho ảnh hay thao tác thật. |
| Thiếu/0, Planned/Assumed, URL dài, hồ sơ đã xóa | Chưa kiểm trực quan | Chưa kiểm trực quan | Chưa kiểm trực quan | Chưa kiểm | Test mục tiêu từng đạt các trường hợp được nêu ở phần trước; fixture màn này chỉ xác nhận giá trị 0 và Actual. |

Ở 320, Enter mở dữ liệu tháng và Tab rồi Enter mở căn cứ; có thể cuộn đến cuối dữ liệu. Focus chuyển đến summary nhưng `:focus-visible` trả false và outline tính toán `none` trong lượt điều khiển này: chưa chứng minh được viền focus bằng bàn phím thực, không kết luận pass hay lỗi chỉ dựa vào phép đo đó. Chưa kiểm JS tắt, thiết bị thật, screen reader, contrast hoặc Chrome foreground. Không có benchmark trong phạm vi phiếu.

Critique quan sát giới hạn: số nghĩa vụ và hai độ phủ có thứ bậc; metadata tháng nằm cạnh giá trị, căn cứ thẳng mép tiêu đề tại hai viewport hẹp. Nguồn không xác minh có chữ Unverified. Cần xem lại đủ nội dung ảnh theo từng viewport và trạng thái để kết luận mật độ, nhận biết trạng thái, phục hồi, tính nhất quán và trải nghiệm người mới; chưa hoàn thành đầy đủ 10 heuristic. Accessibility, performance, theming, responsive và implementation integrity chưa chấm vì ma trận còn thiếu.

Sàn b-ui chạy lại `sh .agents/skills/b-ui/scripts/floor.sh src/TaxManager.Web/Pages/ForecastAnnualHistory.cshtml src/TaxManager.Web/Pages/Shared/_AnnualResult.cshtml src/TaxManager.Web/wwwroot/site.css` ngoài sandbox; trong sandbox Git sh lỗi `CreateFileMapping ... Win32 error 5`. Công cụ quét một CSS, không hiểu hai Razor. Kết quả: F1=1 (`repeat(3,...)` là cú pháp lưới, không phải số liệu hiển thị); R0=3 (Google/QR hiện có ngoài recipe annual); R5=3 (comment stamp, không phải nội dung hiển thị); F2/F3/F4/F4b/F5/F6/F11/R1/R2/R3/R6/R9/R10/R14/R15/R17/R18 đều 0. Các luật chỉ đọc và Razor cần kiểm thủ công; các candidate ngoài phạm vi không được gọi là pass. Kết quả Hallmark và giới hạn Impeccable detector ở phần trước vẫn áp dụng cho cùng source UI.

Lệnh `bint task check 01M8P1C6NMFSDK5MA62E3VXX78` đã gọi trong lượt này nhưng còn chờ, chưa có kết quả; không chạy lệnh check thứ hai. Verify đầy đủ 209 Core/340 Data/354 Web và EF là mốc trước của Bint, không thay thế kiểm trực quan còn thiếu. Bàn giao reviewer: hoàn tất ảnh có thể đọc theo từng đoạn cho build cuối, Forecast/history cùng dữ liệu, fixture thiếu/0 và Planned/Assumed, URL dài, focus thật và Chrome 200% nếu còn foreground; sau đó mới đánh giá hai AC.

Kết quả `bint task check` cuối: **không qua** (`check-9.log`), scope bị nới full; Web lỗi `CryptographicException: Access denied` khi `DemoHost.cs:30` nạp PKCS12 trong sandbox. Kiểm nền `bg-2.log` chạy trong checkout TEMP sạch thiếu SDK `.dotnet` 10.0.404, dừng ở `activate-dotnet.ps1`; đây là lỗi chuẩn bị checkout nền. Không thay cấu hình hoặc test để che lỗi. Cổng kiểm hẹp hiện chưa xanh; Bint cần chạy lại trong môi trường phù hợp. Hai AC vẫn để chưa ghi vì thiếu kiểm trực quan nêu trên.
