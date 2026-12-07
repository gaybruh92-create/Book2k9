# Phase 1 Data Model: Quản Lý Sách Đã Lưu & Lịch Sử Đặt Giữ Sách Cũ 24h

**Feature**: `001-wishlist-and-reservations` | **Date**: 2026-12-07

## Entity Overview

```text
StudentUser (1) ────< (N) SavedBook >──── (1) Book
StudentUser (1) ────< (N) SavedUsedBook >── (1) UsedBook
StudentUser (0..1) ─< (N) UsedBookReservation >── (1) UsedBook
```

---

## 1. `SavedBook` (Existing — Preserved)
- **Purpose**: Lưu đầu sách luyện thi mới (`Book`) yêu thích vào tài khoản học viên (`StudentUser`).
- **Key Fields**: `Id`, `StudentUserId` (FK -> `StudentUsers`), `BookId` (FK -> `Books`), `SavedAt` (`DateTime`).
- **Constraints**: Unique index `(StudentUserId, BookId)`, cascade delete khi xóa `StudentUser` hoặc `Book`.

---

## 2. `SavedUsedBook` (New Entity — `Models/SavedUsedBook.cs`)
- **Purpose**: Lưu cuốn Sách cũ Pass rẻ (`UsedBook`) quan tâm vào tài khoản học viên (`StudentUser`).
- **Fields**:
  - `Id` (`int`, PK, Identity)
  - `StudentUserId` (`int`, Required, FK -> `StudentUsers.Id`)
  - `UsedBookId` (`int`, Required, FK -> `UsedBooks.Id`)
  - `SavedAt` (`DateTime`, Default `DateTime.Now`)
- **Navigation Properties**:
  - `StudentUser? StudentUser`
  - `UsedBook? UsedBook`
  - Bổ sung `ICollection<SavedUsedBook> SavedUsedBooks` trên `StudentUser` (optional navigation hoặc qua `StudentUser`).
- **Indexes & Constraints**:
  - Unique composite index: `HasIndex(su => new { su.StudentUserId, su.UsedBookId }).IsUnique()`
  - FK `StudentUserId`: `DeleteBehavior.Cascade`
  - FK `UsedBookId`: `DeleteBehavior.Cascade`

---

## 3. `UsedBookReservation` (New Entity — `Models/UsedBookReservation.cs`)
- **Purpose**: Lưu trọn vẹn lịch sử các lượt đặt giữ 24h đối với từng cuốn sách cũ, hỗ trợ khóa độc quyền, tự động hết hạn và tra cứu trạng thái theo vòng đời.
- **Fields**:
  - `Id` (`int`, PK, Identity)
  - `UsedBookId` (`int`, Required, FK -> `UsedBooks.Id`)
  - `StudentUserId` (`int?`, Nullable FK -> `StudentUsers.Id`, `DeleteBehavior.SetNull`)
  - `CustomerName` (`string`, Required, MaxLength `70`)
  - `CustomerContact` (`string`, Required, MaxLength `60`)
  - `ReservedAt` (`DateTime`, Required)
  - `ExpiresAt` (`DateTime`, Required — mặc định `ReservedAt.AddHours(24)`)
  - `Status` (`string`, Required, MaxLength `20` — hằng số trong `ReservationStatus`: `"Active"`, `"Expired"`, `"Cancelled"`, `"Completed"`)
  - `EndedAt` (`DateTime?`, Nullable — thời điểm kết thúc do hủy, hết hạn hoặc admin xác nhận bán)
- **Constant Helper (`ReservationStatus`)**:
  - `Active = "Active"` (*Đang giữ 24h*)
  - `Expired = "Expired"` (*Hết hạn*)
  - `Cancelled = "Cancelled"` (*Đã hủy*)
  - `Completed = "Completed"` (*Đã bán*)
- **Indexes & Constraints**:
  - Index `(UsedBookId, Status)` để tra cứu nhanh đơn đang giữ hiện tại của một cuốn sách cũ.
  - Index `(Status, ExpiresAt)` để truy vấn nhanh các đơn `Active` đã quá hạn (`ExpiresAt <= now`).
  - Index `(StudentUserId, ReservedAt)` để tải nhanh trang lịch sử đặt giữ của học viên.
  - FK `UsedBookId`: `DeleteBehavior.Cascade`
  - FK `StudentUserId`: `DeleteBehavior.SetNull`

### State Transitions (`UsedBookReservation.Status`)

```text
   [Customer submits Reserve]
              │
              ▼
         ┌─────────┐
         │ Active  │ ◄── expires after 24h (ExpiresAt <= now) ──┐
         └────┬────┘                                            │
              ├─── Student/Admin cancels ──► [Cancelled]        │
              ├─── Admin marks UsedBook Sold ► [Completed]      ▼
              └───────────────────────────── (auto) ──────► [Expired]
```

- **Active -> Expired**: Tự động kích hoạt khi `DateTime.Now >= ExpiresAt` mà `UsedBook.IsSold == false`; đồng thời đặt `UsedBook.IsReserved = false`, `ReservedBy = null`, `ReservedAt = null`, `UsedBookReservation.EndedAt = ExpiresAt`.
- **Active -> Cancelled**: Kích hoạt khi học viên sở hữu đơn bấm hủy tại `/Account/CancelReservation/{id}` hoặc Admin bấm `CancelReserve` tại `/Admin/UsedBooks/CancelReserve/{id}`; đặt `EndedAt = DateTime.Now`, trả `UsedBook` về `IsReserved = false`.
- **Active -> Completed**: Kích hoạt khi Admin đánh dấu `IsSold = true` (qua `Edit` hoặc `ToggleSold` trong Area `Admin`); đặt `EndedAt = DateTime.Now`, `UsedBook.IsSold = true`, `UsedBook.IsReserved = false`.

---

## 4. `UsedBook` (Existing — Extensions / Sync Rules)
- Giữ nguyên các cột hiện có: `IsReserved`, `ReservedBy`, `ReservedAt`, `IsSold`.
- Bổ sung `ICollection<UsedBookReservation> Reservations` để điều hướng khi cần hiển thị thời hạn `ReservedAt.AddHours(24)` hoặc đối chiếu đơn đang hoạt động.
- Mọi thao tác thay đổi trạng thái giữ chỗ trên `UsedBook` MUST đi qua `UsedBookReservationService` để đồng bộ song song `UsedBook` và `UsedBookReservations`.

---

## 5. EF Core Migration & `DbSeeder` Plan
- **Migration Name**: `AddUnifiedWishlistAndUsedBookReservations` (tạo bằng `dotnet ef migrations add AddUnifiedWishlistAndUsedBookReservations`).
- **Database Context (`Data/AppDbContext.cs`)**:
  - Thêm `DbSet<SavedUsedBook> SavedUsedBooks => Set<SavedUsedBook>();`
  - Thêm `DbSet<UsedBookReservation> UsedBookReservations => Set<UsedBookReservation>();`
  - Cấu hình toàn bộ index và delete behavior tương thích cả SQL Server & MySQL trong `OnModelCreating`.
- **DbSeeder (`Data/DbSeeder.cs`)**:
  - Sau khi seed `UsedBooks`, kiểm tra các cuốn sách cũ đang ở trạng thái `IsReserved == true && !IsSold` mà chưa có bản ghi `UsedBookReservations`:
    - Tạo bản ghi `UsedBookReservation` tương ứng (`ReservedAt = ub.ReservedAt ?? DateTime.Now`, `ExpiresAt = reservedAt.AddHours(24)`).
    - Nếu `ExpiresAt <= DateTime.Now`: ghi `Status = "Expired"`, `EndedAt = ExpiresAt` và tự động mở khóa `ub.IsReserved = false`, `ub.ReservedBy = null`, `ub.ReservedAt = null`.
    - Nếu còn hạn: ghi `Status = "Active"`.
  - Đảm bảo chạy idempotent (`!context.UsedBookReservations.Any(...)`).
