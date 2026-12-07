# Implementation Plan: Quản Lý Sách Đã Lưu (Wishlist) & Lịch Sử Đặt Giữ Sách Cũ 24h

**Branch**: `001-wishlist-and-reservations` | **Date**: 2026-12-07 | **Spec**: [spec.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/spec.md)

**Input**: Feature specification from `/specs/001-wishlist-and-reservations/spec.md`

## Summary

Hoàn thiện đồng bộ hai tính năng trọng tâm cho học viên: (1) **Wishlist hợp nhất** hỗ trợ lưu và quản lý cả **Sách luyện thi** (`Book`) lẫn **Sách cũ Pass rẻ** (`UsedBook`) từ mọi thẻ sách, trang chi tiết, nút nổi **"Sách đã lưu"** góc dưới bên trái (`_Layout.cshtml`) và trang `/Account/SavedBooks`, đồng bộ mượt giữa `localStorage` trình duyệt (khách) và CSDL gắn `StudentScheme` (`AuthSchemes.StudentCookie`); (2) **Hệ thống Đặt giữ sách cũ 24h & Lịch sử giữ chỗ** lưu bản ghi `UsedBookReservation` có khóa nguyên tử chống trùng khách trong EF Core transaction, tự động giải phóng khóa khi quá 24 giờ qua `UsedBookReservationService`, và trang `/Account/MyReservations` hiển thị đầy đủ trạng thái vòng đời (**Đang giữ 24h**, **Hết hạn**, **Đã hủy**, **Đã bán**) kèm quyền hủy giữ sớm.

## Technical Context

**Language/Version**: C# / ASP.NET Core MVC trên `.NET 10` (`net10.0`, `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`)
**Primary Dependencies**: `Microsoft.EntityFrameworkCore.SqlServer` `10.0.0`, `Microsoft.EntityFrameworkCore.Tools` `10.0.0`, Cookie Authentication (`AuthSchemes.StudentCookie`, `AuthSchemes.AdminCookie`, `AuthSchemes.ExternalCookie`), `Microsoft.AspNetCore.Authentication.Google` & `.Facebook` `10.0.0`, Bootstrap 5, Bootstrap Icons
**Storage**: SQL Server (`AppDbContext` qua `DefaultConnection`; cấu hình EF Core chuẩn tương thích SQL Server / MySQL) + Browser `localStorage` cho khách chưa đăng nhập
**Testing**: Kiểm thử build bắt buộc (`dotnet build --no-restore` đạt `0 Error(s)`) + script HTTP end-to-end xác minh trạng thái Wishlist sync, khóa đồng thời 24h, auto-expiry và vòng đời lịch sử trên CSDL LocalDB
**Target Platform**: Windows / Cross-platform ASP.NET Core Kestrel Web App (Desktop & Mobile responsive)
**Project Type**: Monolithic ASP.NET Core MVC Web Application (có Area `Admin` tách biệt)
**Performance Goals**: Cập nhật UI Wishlist tức thì trên client; thao tác `ReleaseExpiredReservationsAsync()` chỉ cập nhật bản ghi khi có đơn quá hạn; truy vấn hiển thị sử dụng `.AsNoTracking()`
**Constraints**: Tuân thủ Bookstore Constitution v1.0.0: Bootstrap 5 tối giản tông `#0068FF` - trắng - cam, cấm tuyệt đối từ khóa `"2k9"` / `"2K9"` trên giao diện hiển thị, email `hotro@bookstore.vn`, tách biệt `StudentScheme` (`AuthSchemes.StudentCookie`) và Area `Admin`
**Scale/Scope**: Toàn bộ các luồng người dùng công khai (`Books`, `UsedBooks`, `Home/Search`, `Account`, `_Layout`) và đồng bộ trạng thái Admin (`Areas/Admin/Controllers/UsedBooksController`)

## Constitution Check

*GATE: Evaluated before Phase 0 design and re-evaluated after Phase 1 artifacts.*

- **Principle I — ASP.NET Core MVC & EF Core + Migrations + `DbSeeder`**: **PASS**. Sử dụng kiến trúc MVC hiện tại (`Models/`, `Data/`, `Services/`, `Controllers/`, `Views/`). Mọi thay đổi lược đồ (`SavedUsedBooks`, `UsedBookReservations`) được sinh qua EF Core Migration (`AddUnifiedWishlistAndUsedBookReservations`) và đồng bộ backfill/idempotent trong `Data/DbSeeder.cs`.
- **Principle II — Giao Diện Tối Giản Hiện Đại & Sạch Thương Hiệu**: **PASS**. Dùng Razor Views + Bootstrap 5 theo bảng màu `#0068FF` - trắng - cam; đồng thời kế hoạch yêu cầu dọn bỏ chuỗi `'Mẹo 2k9: ...'` còn sót trong `wwwroot/js/site.js` và giữ giao diện sạch `"2k9"`/`"2K9"` ở mọi view mới/cập nhật.
- **Principle III — Xác Thực Cookie (`StudentScheme`) & Phân Quyền Tách Biệt**: **PASS**. Lưu/đồng bộ Wishlist tài khoản và xem/hủy lịch sử đặt giữ xác thực qua `AuthSchemes.StudentCookie` (`StudentAuthService`). Các thao tác đánh dấu bán/hủy giữ của quản trị viên vẫn tách biệt hoàn toàn trong `Areas/Admin` (`[Area("Admin")]`, `[Authorize]`, `AuthSchemes.AdminCookie`).
- **Principle IV — Quy Chuẩn SDD Bắt Buộc**: **PASS**. Thực hiện tuần tự từ `spec.md` -> `plan.md` (kèm `research.md`, `data-model.md`, `contracts/`, `quickstart.md`), tiếp nối bằng `/speckit.tasks` và `/speckit.implement`, kết thúc bằng `dotnet build` đạt `0 Error(s)`.

*Post-Design Re-Check*: Toàn bộ entity trong [data-model.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/data-model.md) và hợp đồng endpoint tại [wishlist-and-reservations.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/contracts/wishlist-and-reservations.md) không vi phạm nguyên tắc nào, không cần mục Complexity Tracking ngoại lệ.

## Project Structure

### Documentation (this feature)

```text
specs/001-wishlist-and-reservations/
├── plan.md                                      # Kế hoạch triển khai này
├── research.md                                  # Phase 0: Quyết định kiến trúc & phương án thay thế
├── data-model.md                                # Phase 1: Lược đồ entity, index, state transitions, DbSeeder
├── quickstart.md                                # Phase 1: Kịch bản kiểm thử xác minh end-to-end
├── contracts/
│   └── wishlist-and-reservations.md             # Phase 1: Hợp đồng API JSON, MVC routes, UI data attributes
└── checklists/
    └── requirements.md                          # Checklist chất lượng đặc tả (đã đạt)
```

### Source Code (repository root)

```text
Bookstore2k9_Full/
├── Program.cs                                   # Đăng ký UsedBookReservationService DI
├── Data/
│   ├── AppDbContext.cs                          # Thêm DbSet SavedUsedBooks, UsedBookReservations & Fluent config
│   └── DbSeeder.cs                              # Đồng bộ/backfill UsedBookReservations cho sách đang giữ
├── Migrations/
│   └── *_AddUnifiedWishlistAndUsedBookReservations.cs  # EF Core Migration tạo 2 bảng mới + index
├── Models/
│   ├── SavedBook.cs                             # Giữ nguyên liên kết Book wishlist
│   ├── SavedUsedBook.cs                         # [NEW] Lưu sách cũ quan tâm cho StudentUser
│   ├── UsedBook.cs                              # Bổ sung navigation Reservations
│   ├── UsedBookReservation.cs                   # [NEW] Lịch sử đặt giữ 24h & hằng số ReservationStatus
│   ├── StudentUser.cs                           # Bổ sung collection SavedUsedBooks & UsedBookReservations
│   └── ViewModels/
│       └── AccountViewModels.cs                 # Mở rộng DTO & request đồng bộ cả Book và UsedBook
├── Services/
│   ├── StudentAuthService.cs                    # Truy vấn & gộp wishlist Keys/Items cho Book + UsedBook
│   └── UsedBookReservationService.cs            # [NEW] Xử lý giữ chỗ nguyên tử 24h, tự mở khóa quá hạn, hủy & chốt bán
├── Controllers/
│   ├── AccountController.cs                     # Mở rộng Toggle/Sync/SavedBooks/MyReservations + CancelReservation
│   ├── UsedBooksController.cs                   # Giải phóng quá hạn khi đọc, Reserve qua service nguyên tử
│   ├── HomeController.cs                        # Gọi ReleaseExpiredReservationsAsync khi tìm kiếm sách cũ
│   └── ChatbotController.cs                     # Gọi ReleaseExpiredReservationsAsync trước khi đọc tồn kho sách cũ
├── Areas/Admin/Controllers/
│   └── UsedBooksController.cs                   # Đồng bộ UsedBookReservation khi Admin ToggleSold/CancelReserve/Edit
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml                       # Truyền savedKeys/savedItems đầy đủ cho JS & drawer Sách đã lưu
│   │   └── _UsedBookCard.cshtml                 # Bổ sung nút Lưu sách quan tâm đồng bộ UI với _BookCard
│   ├── UsedBooks/
│   │   └── Details.cshtml                       # Bổ sung nút Lưu sách cũ + hiển thị mốc hết hạn giữ 24h
│   └── Account/
│       ├── SavedBooks.cshtml                    # Hiển thị cả Sách luyện thi & Sách cũ đã lưu + nút Bỏ lưu
│       └── MyReservations.cshtml                # Hiển thị lịch sử giữ 24h đủ 4 trạng thái + nút Hủy giữ
└── wwwroot/
    └── js/
        └── site.js                              # Hỗ trợ itemKey (book/used) trong localStorage, sync, drawer & xóa 'Mẹo 2k9'
```

**Structure Decision**: Duy trì cấu trúc ASP.NET Core MVC đơn thể chuẩn theo Constitution Principle I, bổ sung lớp dịch vụ miền `Services/UsedBookReservationService.cs` để dùng chung nhất quán giữa Public `UsedBooksController`, `AccountController`, `HomeController`, `ChatbotController` và `Areas/Admin/Controllers/UsedBooksController` mà không trùng lặp nghiệp vụ khóa/hết hạn 24h.

## Complexity Tracking

Không có ngoại lệ hay vi phạm Hiến pháp cần giải trình.
