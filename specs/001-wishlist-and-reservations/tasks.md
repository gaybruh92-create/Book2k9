---
description: "Task list for Quản Lý Sách Đã Lưu (Wishlist) & Lịch Sử Đặt Giữ Sách Cũ 24h"
---

# Tasks: Quản Lý Sách Đã Lưu (Wishlist) & Lịch Sử Đặt Giữ Sách Cũ 24h

**Input**: Design documents from `/specs/001-wishlist-and-reservations/`
**Prerequisites**: [plan.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/plan.md), [spec.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/spec.md), [research.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/research.md), [data-model.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/data-model.md), [wishlist-and-reservations.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/contracts/wishlist-and-reservations.md), [quickstart.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/quickstart.md)

**Tests**: Không yêu cầu viết project unit test riêng trong đặc tả; bước cuối chạy `dotnet build --no-restore` (cổng bắt buộc `0 Error(s)`) kèm kịch bản kiểm thử HTTP end-to-end trong `quickstart.md`.

**Organization**: Các tác vụ được nhóm theo User Story (`US1` -> `US4`) để triển khai và kiểm chứng độc lập từng phần.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Có thể chạy song song (tệp khác nhau, không phụ thuộc tác vụ chưa xong)
- **[Story]**: Ánh xạ tới User Story tương ứng (`[US1]`, `[US2]`, `[US3]`, `[US4]`)
- Mọi tác vụ đều kèm đường dẫn tệp chính xác trong workspace

## Path Conventions

- Ứng dụng ASP.NET Core MVC đơn thể tại thư mục gốc: `Models/`, `Data/`, `Migrations/`, `Services/`, `Controllers/`, `Areas/Admin/`, `Views/`, `wwwroot/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Kiểm tra trạng thái build nền và chuẩn bị các kiểu dữ liệu/hằng số dùng chung cho toàn tính năng.

- [X] T001 Verify clean baseline compilation with `dotnet build --no-restore` at `Bookstore2k9.csproj`
- [X] T002 [P] Define `WishlistItemDto`, extend `SavedBookToggleRequest` (`ItemType`, `ItemId`, fallback `BookId`) and `SyncSavedBooksRequest` (`UsedBookIds`) in `Models/ViewModels/AccountViewModels.cs` matching `contracts/wishlist-and-reservations.md`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Hạ tầng dữ liệu cốt lõi (`SavedUsedBook`, `UsedBookReservation`, EF Core Migration, `DbSeeder` sync) bắt buộc hoàn tất trước khi cài đặt các User Story.

**⚠️ CRITICAL**: Không thể kiểm chứng US1–US4 nếu lược đồ CSDL và dịch vụ nền chưa hoàn thành.

- [X] T003 [P] Create `SavedUsedBook` entity with constrained fields `SavedUsedBook.Id`, `SavedUsedBook.StudentUserId`, `SavedUsedBook.UsedBookId`, `SavedUsedBook.SavedAt` per `data-model.md` in `Models/SavedUsedBook.cs`
- [X] T004 [P] Create `UsedBookReservation` entity and `ReservationStatus` constants (`Active`, `Expired`, `Cancelled`, `Completed`) with constrained fields `UsedBookReservation.Id`, `UsedBookReservation.UsedBookId`, `UsedBookReservation.StudentUserId`, `UsedBookReservation.CustomerName`, `UsedBookReservation.CustomerContact`, `UsedBookReservation.ReservedAt`, `UsedBookReservation.ExpiresAt`, `UsedBookReservation.Status`, `UsedBookReservation.EndedAt` per `data-model.md` in `Models/UsedBookReservation.cs`
- [X] T005 [P] Add `SavedUsedBooks` navigation collection on `StudentUser` in `Models/StudentUser.cs` and `Reservations` navigation collection alongside existing `UsedBook.IsReserved`, `UsedBook.ReservedBy`, `UsedBook.ReservedAt`, `UsedBook.IsSold` in `Models/UsedBook.cs` per `data-model.md`
- [X] T006 Configure `DbSet<SavedUsedBook>`, `DbSet<UsedBookReservation>`, unique composite index `(SavedUsedBook.StudentUserId, SavedUsedBook.UsedBookId)`, lifecycle indexes `(UsedBookReservation.UsedBookId, UsedBookReservation.Status)`, `(UsedBookReservation.Status, UsedBookReservation.ExpiresAt)`, `(UsedBookReservation.StudentUserId, UsedBookReservation.ReservedAt)`, and delete behaviors per `data-model.md` in `Data/AppDbContext.cs` (depends on T003, T004, T005)
- [X] T007 Generate and apply EF Core migration `AddUnifiedWishlistAndUsedBookReservations` to SQL Server LocalDB via `dotnet ef migrations add` and `dotnet ef database update` (depends on T006)
- [X] T008 Implement idempotent backfill/sync in `DbSeeder.Seed` creating `UsedBookReservation` records (`UsedBookReservation.Status` `Active` or `Expired` with `UsedBookReservation.EndedAt`) for any pre-existing `UsedBook.IsReserved && !UsedBook.IsSold` records per `data-model.md` in `Data/DbSeeder.cs` (depends on T007)
- [X] T009 Register `UsedBookReservationService` scoped lifetime in `Program.cs` (depends on T006)

**Checkpoint**: Cơ sở dữ liệu có đủ bảng `SavedUsedBooks` và `UsedBookReservations`, migration và `DbSeeder` chạy sạch, sẵn sàng phát triển song song các User Story.

---

## Phase 3: User Story 1 - Lưu & Xem Danh Sách Sách Luyện Thi và Sách Cũ Đã Lưu (Priority: P1) 🎯 MVP

**Goal**: Cho phép học viên bấm lưu/bỏ lưu trên mọi thẻ sách và trang chi tiết của cả Sách luyện thi lẫn Sách cũ Pass rẻ; hiển thị đầy đủ cả hai loại trong drawer từ nút nổi **"Sách đã lưu"** ở góc dưới bên trái.

**Independent Test**: Mở trang ẩn danh (chưa đăng nhập), bấm lưu 1 cuốn Sách luyện thi trên `/Books` và 1 cuốn Sách cũ trên `/UsedBooks`, mở drawer **"Sách đã lưu"** góc dưới bên trái và xác nhận cả 2 cuốn hiển thị đúng phân loại, trạng thái, giá và bỏ lưu được từng cuốn.

- [X] T010 [P] [US1] Add explicit `data-item-type="book"` and `data-item-key="book-@Model.Id"` attributes to `.js-save-book-btn` in `Views/Shared/_BookCard.cshtml` and `Views/Books/Details.cshtml` per `contracts/wishlist-and-reservations.md`
- [X] T011 [P] [US1] Add compact `.js-save-book-btn` button (`data-item-type="used"`, `data-item-key="used-@Model.Id"`, condition subtitle, status label, UsedBooks detail URL) to `Views/Shared/_UsedBookCard.cshtml` and `Views/UsedBooks/Details.cshtml` matching Bookstore theme (`#0068FF` / white / orange, zero `"2k9"`)
- [X] T012 [US1] Upgrade guest wishlist storage and UI rendering (`itemKey`/`itemType` normalization with backward compatibility for legacy numeric items, FAB badge count, `#savedBooksDrawer` badges for Sách luyện thi vs Sách cũ + status badge + detail/action links + single-item removal) in `wwwroot/js/site.js` (depends on T010, T011)

**Checkpoint**: User Story 1 hoạt động độc lập hoàn toàn cho khách trên trình duyệt với cả hai loại sách.

---

## Phase 4: User Story 2 - Lưu Tạm Trên Trình Duyệt & Đồng Bộ Tài Khoản Học Viên `StudentScheme` (Priority: P1)

**Goal**: Lưu bền vững danh sách Sách luyện thi + Sách cũ đã lưu vào tài khoản `StudentScheme` (`AuthSchemes.StudentCookie`), tự động gộp dữ liệu lưu tạm từ trình duyệt khi học viên đăng nhập mà không trùng lặp, và hiển thị đầy đủ trên `/Account/SavedBooks`.

**Independent Test**: Lưu 1 Sách luyện thi + 1 Sách cũ khi chưa đăng nhập, thực hiện đăng nhập `StudentScheme` qua `/Account/Login`, kiểm tra cả 2 cuốn được lưu vào `SavedBooks`/`SavedUsedBooks` không trùng lặp và hiển thị đúng trên drawer lẫn `/Account/SavedBooks`.

- [X] T013 [US2] Extend `StudentAuthService` with `GetSavedItemKeysAsync(int studentId)` and `GetUnifiedWishlistItemsAsync(int studentId)` querying both `SavedBook` and `SavedUsedBook` (citing `SavedUsedBook.StudentUserId`, `SavedUsedBook.UsedBookId`, `SavedUsedBook.SavedAt` in `data-model.md`) in `Services/StudentAuthService.cs` (depends on T003, T006)
- [X] T014 [US2] Update `ToggleSavedBook` (`ItemType = "book" | "used"`), `SyncLocalSavedBooks` (`BookIds` + `UsedBookIds`, idempotent against unique constraints `SavedUsedBook.StudentUserId` + `SavedUsedBook.UsedBookId` in `data-model.md`), `SavedBooks`, `RemoveSavedBook`, and add `RemoveSavedItem` in `Controllers/AccountController.cs` (depends on T002, T013)
- [X] T015 [US2] Update `window.BS2K9_STUDENT` initialization (`savedKeys`, `savedIds`) and guest/drawer labels in `Views/Shared/_Layout.cshtml` to feed unified client sync (depends on T013)
- [X] T016 [US2] Update `syncSavedWithServer` and `toggleServerSavedBook` in `wwwroot/js/site.js` to sync both `bookIds` and `usedBookIds`, switch active state to server keys cleanly, and clear `localStorage` temporary list once merged (depends on T012, T014, T015)
- [X] T017 [US2] Upgrade `Views/Account/SavedBooks.cshtml` to accept unified wishlist model displaying both **Sách luyện thi** and **Sách cũ Pass rẻ** (with availability badge, QR/detail action, and `RemoveSavedItem` form, removing `"trên Shopee"`-only wording and any `"2k9"`) in `Views/Account/SavedBooks.cshtml` (depends on T014)

**Checkpoint**: User Story 1 và User Story 2 vận hành đồng bộ đầy đủ giữa khách vãng lai và tài khoản `StudentScheme`.

---

## Phase 5: User Story 3 - Đặt Giữ Sách Cũ 24h & Khóa Chống Trùng Khách (Priority: P1)

**Goal**: Khi học viên xác nhận **"Đặt giữ sách 24h"** trên `/UsedBooks/Details`, lưu bản ghi giữ sách vào DB kèm hạn 24 giờ, khóa đồng thời chống 2 người đặt trùng, và tự động giải phóng khóa khi quá hạn 24 giờ tại mọi điểm truy cập.

**Independent Test**: Đặt giữ 1 cuốn sách cũ **Còn hàng**, xác minh DB lưu `Status = "Active"` với `ExpiresAt = ReservedAt + 24h`, thử gửi POST giữ trùng từ phiên khác bị từ chối, sau đó giả lập quá 24h và mở `/UsedBooks/Details/{id}` thấy sách tự mở về **Còn hàng** và đơn cũ thành **Expired**.

- [X] T018 [US3] Create `UsedBookReservationService` with `ReleaseExpiredReservationsAsync(int? usedBookId = null)` and transactional atomic `ReserveAsync(...)` enforcing `UsedBook.IsReserved`, `UsedBook.ReservedBy`, `UsedBook.ReservedAt`, `UsedBook.IsSold` sync and `UsedBookReservation.UsedBookId`, `UsedBookReservation.StudentUserId`, `UsedBookReservation.CustomerName`, `UsedBookReservation.CustomerContact`, `UsedBookReservation.ReservedAt`, `UsedBookReservation.ExpiresAt` (`+24h`), `UsedBookReservation.Status` (`Active`/`Expired`), `UsedBookReservation.EndedAt` per `data-model.md` in `Services/UsedBookReservationService.cs` (depends on T004, T006, T009)
- [X] T019 [US3] Refactor `UsedBooksController` (`Index`, `Details`, `Reserve`) to release expired 24h holds before reads and invoke atomic `UsedBookReservationService.ReserveAsync` linking `StudentAuthService.GetCurrentStudentAsync` when logged in (returning localized success/error messages) in `Controllers/UsedBooksController.cs` (depends on T018)
- [X] T020 [P] [US3] Call `ReleaseExpiredReservationsAsync()` before querying `UsedBooks` in `Controllers/HomeController.cs` (`Search`) and `Controllers/ChatbotController.cs` so expired holds never show stale **Đang giữ** status (depends on T018)
- [X] T021 [P] [US3] Synchronize `UsedBookReservation.Status` (`Completed` / `Cancelled`) and `UsedBookReservation.EndedAt` via `UsedBookReservationService` inside `ToggleSold`, `CancelReserve`, and `Edit` (calling `ReleaseExpiredReservationsAsync` on `Index`) in `Areas/Admin/Controllers/UsedBooksController.cs` (depends on T018)
- [X] T022 [US3] Display explicit 24h expiration deadline (`ReservedAt.AddHours(24)`) on the active reserved alert in `Views/UsedBooks/Details.cshtml` while keeping the `#zaloQrModal` purchase flow intact (depends on T019)

**Checkpoint**: User Story 3 bảo đảm khóa độc quyền 24h và tự động hết hạn chính xác ở cả giao diện công khai lẫn Area `Admin`.

---

## Phase 6: User Story 4 - Xem & Quản Lý Lịch Sử Đặt Giữ Sách Cũ Của Học Viên (Priority: P2)

**Goal**: Cho phép học viên đã đăng nhập xem lại đầy đủ lịch sử đặt giữ sách cũ của mình qua `/Account/MyReservations` (Đang giữ 24h kèm thời gian còn lại, Hết hạn, Đã hủy, Đã bán) và chủ động hủy giữ sớm khi đơn còn hiệu lực.

**Independent Test**: Đăng nhập học viên, đặt giữ 1 cuốn sách cũ, mở `/Account/MyReservations` thấy trạng thái **Đang giữ 24h** và hạn 24h; bấm **Hủy giữ chỗ** thì đơn đổi sang **Đã hủy** trong lịch sử và sách cũ quay lại **Còn hàng**.

- [X] T023 [US4] Add `GetStudentReservationsAsync(StudentUser student)` (matching `UsedBookReservation.StudentUserId` or exact unowned `UsedBookReservation.CustomerContact` against student email/phone per `data-model.md`) and `CancelReservationByStudentAsync(int reservationId, StudentUser student)` transitioning `UsedBookReservation.Status` from `Active` to `Cancelled`, setting `UsedBookReservation.EndedAt`, and clearing `UsedBook.IsReserved`, `UsedBook.ReservedBy`, `UsedBook.ReservedAt` in `Services/UsedBookReservationService.cs` (depends on T018)
- [X] T024 [US4] Update `MyReservations` (calling `ReleaseExpiredReservationsAsync` and `GetStudentReservationsAsync`) and add `[HttpPost] [ValidateAntiForgeryToken] CancelReservation(int id)` guarded by `[Authorize(AuthenticationSchemes = AuthSchemes.StudentCookie)]` in `Controllers/AccountController.cs` (depends on T023)
- [X] T025 [US4] Redesign `Views/Account/MyReservations.cshtml` to list all `UsedBookReservation` history rows sorted newest-first with lifecycle status badges (**Đang giữ 24h**, **Hết hạn**, **Đã hủy**, **Đã bán**), remaining hours / `ExpiresAt` deadline, direct link to book detail / Zalo QR, and conditional **Hủy giữ chỗ** button (depends on T024)

**Checkpoint**: Học viên theo dõi trọn vòng đời đơn đặt giữ 24h và chủ động hủy giữ sớm khi cần.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Rà soát tuân thủ Hiến pháp (`constitution.md` v1.0.0), dọn sạch chữ `"2k9"` còn sót và kiểm chứng toàn bộ luồng end-to-end.

- [X] T026 [P] Remove residual `'Mẹo 2k9: ...'` toast string and ensure brand-compliant UI copy (zero `"2k9"` / `"2K9"`) across modified JS/Razor files (`wwwroot/js/site.js`, `Views/Account/SavedBooks.cshtml`, `Views/Account/MyReservations.cshtml`, `Views/UsedBooks/Details.cshtml`, `Views/Shared/_Layout.cshtml`) per Constitution Principle II
- [X] T027 Run `dotnet build --no-restore` and confirm `0 Error(s)` across the full solution `Bookstore2k9.csproj` (depends on T026)
- [X] T028 Execute all 5 end-to-end validation scenarios in `specs/001-wishlist-and-reservations/quickstart.md` against live SQL Server LocalDB and Kestrel server (depends on T027)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: Chạy ngay lập tức (`T001` -> `T002` song song).
- **Foundational (Phase 2)**: Khởi chạy `T003`–`T005` song song -> `T006` (`AppDbContext`) -> `T007` (Migration & DB Update) -> `T008` (`DbSeeder`) & `T009` (`Program.cs`) — **BLOCK mọi User Story**.
- **User Story 1 (Phase 3 - P1 MVP)** & **User Story 3 (Phase 5 - P1)**: Có thể triển khai độc lập ngay sau Phase 2 xong.
- **User Story 2 (Phase 4 - P1)**: Phụ thuộc Phase 2 (`T003`, `T006`) và mở rộng UI từ Phase 3 (`T012`).
- **User Story 4 (Phase 6 - P2)**: Phụ thuộc lõi dịch vụ giữ chỗ ở Phase 5 (`T018`).
- **Polish (Phase 7)**: Chạy sau khi hoàn tất cả 4 User Story.

### Parallel Opportunities

- Phase 2: `T003` (`SavedUsedBook.cs`), `T004` (`UsedBookReservation.cs`), `T005` (`StudentUser.cs` / `UsedBook.cs`) thực hiện song song.
- Phase 3 (US1): `T010` (`_BookCard.cshtml` / `Books/Details.cshtml`) và `T011` (`_UsedBookCard.cshtml` / `UsedBooks/Details.cshtml`) thực hiện song song trước `T012`.
- Phase 5 (US3): `T020` (`HomeController` / `ChatbotController`) và `T021` (`Admin/UsedBooksController`) thực hiện song song sau khi xong `T018`.

---

## Parallel Example: Foundational & User Story 1

```text
# Song song tạo entity ở Phase 2:
T003 [P]: "Create SavedUsedBook entity in Models/SavedUsedBook.cs"
T004 [P]: "Create UsedBookReservation entity in Models/UsedBookReservation.cs"
T005 [P]: "Update navigation properties in Models/StudentUser.cs and Models/UsedBook.cs"

# Song song gắn nút lưu Wishlist cho Book & UsedBook ở Phase 3:
T010 [P] [US1]: "Add data-item-type='book' in Views/Shared/_BookCard.cshtml and Views/Books/Details.cshtml"
T011 [P] [US1]: "Add save button in Views/Shared/_UsedBookCard.cshtml and Views/UsedBooks/Details.cshtml"
```

---

## Implementation Strategy

### MVP First (User Story 1 + User Story 2)
1. Hoàn tất Phase 1 (Setup) + Phase 2 (Foundational Migration & `UsedBookReservationService` skeleton).
2. Triển khai Phase 3 (US1: lưu/hiển thị hỗn hợp Sách luyện thi & Sách cũ cho khách).
3. Triển khai Phase 4 (US2: đồng bộ với tài khoản `StudentScheme` và `/Account/SavedBooks`).

### Incremental Delivery (Reserved Hold & Lifecycle History)
4. Triển khai Phase 5 (US3: khóa nguyên tử 24h & tự động hết hạn).
5. Triển khai Phase 6 (US4: trang Lịch sử giữ sách `/Account/MyReservations` & hủy giữ sớm).
6. Hoàn tất Phase 7 (`dotnet build` 0 lỗi, dọn sạch `"2k9"`, kiểm thử toàn diện `quickstart.md`).
