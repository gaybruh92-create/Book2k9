<!--
Sync Impact Report:
- Version change: Template (unversioned scaffold) -> 1.0.0
  - Modified principles:
  - Template Principle 1 -> I. Kiến Trúc Nền Tảng ASP.NET Core MVC & EF Core
  - Template Principle 2 -> II. Giao Diện Tối Giản Hiện Đại & Chuẩn Thương Hiệu
  - Template Principle 3 -> III. Xác Thực Cookie (`StudentScheme`) & Phân Quyền Tách Biệt
  - Template Principle 4 -> IV. Quy Chuẩn Spec-Driven Development (SDD) Bắt Buộc (NON-NEGOTIABLE)
- Added sections:
  - Ràng Buộc Kỹ Thuật & Tiêu Chuẩn Giao Diện
  - Quy Trình Phát Triển & Cổng Chất Lượng
- Removed sections:
  - Unused Template Principle 5 slot (consolidated cleanly into 4 core principles)
- Follow-up TODOs: None
-->

# Bookstore Constitution

## Core Principles

### I. Kiến Trúc Nền Tảng ASP.NET Core MVC & EF Core
Ứng dụng MUST được xây dựng và vận hành trên nền tảng ASP.NET Core MVC (.NET), ngôn ngữ C#, sử dụng Entity Framework Core làm tầng truy cập dữ liệu với hệ quản trị cơ sở dữ liệu quan hệ SQL Server hoặc MySQL. Mọi thay đổi lược đồ dữ liệu MUST được quản lý thông qua EF Core Migrations và đồng bộ với tầng khởi tạo dữ liệu (`DbSeeder`), không chỉnh sửa cấu trúc bảng trực tiếp ngoài luồng mã nguồn nhằm bảo đảm tính nhất quán giữa các môi trường triển khai.

### II. Giao Diện Tối Giản Hiện Đại & Chuẩn Thương Hiệu
Toàn bộ giao diện người dùng MUST sử dụng Razor Views kết hợp Bootstrap 5 theo phong cách tối giản, hiện đại, giữ sự cân đối khoảng trắng và dễ đọc trên cả Desktop lẫn Mobile. Bảng màu nhận diện thương hiệu MUST ưu tiên tông xanh dương chủ đạo `#0068FF`, nền trắng sạch và điểm nhấn cam ở các nút kêu gọi hành động (CTA) quan trọng. Tuyệt đối KHÔNG (`MUST NOT`) sử dụng từ khóa `"2k9"` hoặc `"2K9"` ở bất kỳ thành phần giao diện hiển thị nào (logo, badge, nút bấm, placeholder, thẻ `<title>`, tiêu đề trang, văn bản hướng dẫn) hay trong địa chỉ email liên hệ (sử dụng email chuẩn `hotro@bookstore.vn`).

### III. Xác Thực Cookie (`StudentScheme`) & Phân Quyền Tách Biệt
Luồng xác thực học viên MUST sử dụng Cookie Authentication (`StudentScheme` — ánh xạ với cookie học viên `AuthSchemes.StudentCookie` và cookie trung gian `AuthSchemes.ExternalCookie`) và MUST hỗ trợ đăng nhập OAuth thật với cả Google và Facebook, tự động tạo/cập nhật bản ghi trong bảng `StudentUsers` và cấp phiên đăng nhập cho học viên. Khu vực quản trị hệ thống MUST tách biệt hoàn toàn thông qua Area `Admin` (`[Area("Admin")]`, `[Authorize]`, sử dụng cookie quản trị riêng `AuthSchemes.AdminCookie`), tuyệt đối không dùng chung quyền hoặc phiên đăng nhập với tài khoản học viên ngoài trang công khai.

### IV. Quy Chuẩn Spec-Driven Development (SDD) Bắt Buộc (NON-NEGOTIABLE)
Mọi tính năng mới hoặc nâng cấp nghiệp vụ MUST tuân thủ nghiêm ngặt quy trình Spec-Driven Development theo đúng thứ tự các bước: `specify` (`/speckit.specify`) -> `plan` (`/speckit.plan`) -> `tasks` (`/speckit.tasks`) -> `implement` (`/speckit.implement`) trước khi chỉnh sửa hoặc bổ sung mã nguồn ứng dụng. Sau khi hoàn tất triển khai ở bước `implement`, lập trình viên/agent MUST chạy `dotnet build` và đạt kết quả `0 Error(s)` mới được coi là hoàn thành nhiệm vụ.

## Ràng Buộc Kỹ Thuật & Tiêu Chuẩn Giao Diện

- **Backend & Dữ liệu**: Tách bạch trách nhiệm theo mô hình MVC (`Controllers/`, `Models/`, `Services/`, `Data/`, `Views/`). Các truy vấn EF Core đọc dữ liệu hiển thị SHOULD sử dụng `.AsNoTracking()`, xử lý đầu vào an toàn và bảo vệ các form thay đổi trạng thái bằng `[ValidateAntiForgeryToken]`.
- **Frontend & Tái sử dụng thành phần**: Các khối thẻ hiển thị lặp lại (như `_BookCard.cshtml`, `_UsedBookCard.cshtml`, `_DocumentCard.cshtml`) MUST dùng Razor Partial Views để đồng bộ giao diện giữa Trang chủ, Danh mục và Tìm kiếm; CSS tùy biến tập trung tại `wwwroot/css/site.css` xoay quanh biến màu chủ đạo `#0068FF`, trắng `#FFFFFF` và cam nhấn.
- **Kiểm soát nội dung sạch `2k9`**: Mọi PR, view Razor mới hoặc văn bản cấu hình mặc định trong `SiteSettings` / `DbSeeder` MUST được rà soát để đảm bảo không tái xuất hiện `"2k9"` / `"2K9"` trên giao diện hay email.

## Quy Trình Phát Triển & Cổng Chất Lượng

1. **Bước 1 — Đặc tả (`specify`)**: Ghi rõ User Stories ưu tiên (P1, P2, ...), kịch bản kiểm thử độc lập, yêu cầu chức năng và tiêu chí đo lường tại `specs/<feature>/spec.md`.
2. **Bước 2 — Lập kế hoạch (`plan`)**: Thiết kế kiến trúc, mô hình dữ liệu, hợp đồng route/action và thực hiện **Constitution Check** đối chiếu 4 nguyên tắc cốt lõi tại `specs/<feature>/plan.md`.
3. **Bước 3 — Phân rã công việc (`tasks`)**: Chia nhỏ thành danh sách tác vụ có thể kiểm chứng độc lập theo từng User Story tại `specs/<feature>/tasks.md`.
4. **Bước 4 — Triển khai & Kiểm chứng (`implement`)**: Thực thi mã nguồn theo đúng danh sách task đã duyệt, giữ code gọn không trùng lặp và MUST chạy `dotnet build` đạt `0 Error(s)` kèm kiểm tra hoạt động thực tế các luồng liên quan (bao gồm OAuth, Admin Area và giao diện responsive nếu có thay đổi).

## Governance

Hiến pháp (Constitution) này là bộ quy tắc cao nhất, có hiệu lực ưu tiên hơn mọi quy ước cá nhân hoặc thực hành tạm thời khác trong dự án Bookstore. Mọi kế hoạch thiết kế trong `/speckit.plan` và kiểm tra tính nhất quán trong `/speckit.analyze` MUST vượt qua cổng kiểm tra tuân thủ hiến pháp (Constitution Check); bất kỳ ngoại lệ kiến trúc nào bắt buộc phải giải trình rõ ràng lý do và phương án thay thế đơn giản hơn trong mục Complexity Tracking.

Việc sửa đổi Hiến pháp MUST thực hiện qua `/speckit.constitution`, kèm cập nhật Sync Impact Report và tuân thủ Semantic Versioning (`MAJOR`: bỏ/đổi nguyên tắc không tương thích ngược; `MINOR`: bổ sung nguyên tắc/mục mới hoặc mở rộng quy chuẩn đáng kể; `PATCH`: làm rõ câu chữ, sửa lỗi chính tả không đổi ngữ nghĩa).

**Version**: 1.0.0 | **Ratified**: 2026-12-07 | **Last Amended**: 2026-12-07
