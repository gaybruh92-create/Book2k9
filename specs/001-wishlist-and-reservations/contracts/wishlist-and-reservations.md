# Phase 1 Interface Contracts: Wishlist & 24h UsedBook Reservations

**Feature**: `001-wishlist-and-reservations` | **Date**: 2026-12-07

## 1. JSON API Contracts (Wishlist Sync & Toggle — `Controllers/AccountController.cs`)

### A. Unified Wishlist Item DTO (`WishlistItemDto`)
Sử dụng chung cho phản hồi JSON của `ToggleSavedBook`, `SyncLocalSavedBooks`, drawer `#savedBooksDrawer`, và nguồn dữ liệu của trang `/Account/SavedBooks`.

```json
{
  "itemKey": "book-1",
  "itemType": "book",
  "id": "1",
  "title": "Tổng Ôn Toán Học THPT – Tập 1",
  "subtitle": "Thầy Đỗ Văn Đức",
  "category": "Toán",
  "salePrice": "149.000đ",
  "originalPrice": "220.000đ",
  "imageUrl": "/images/book-toan-tong-on.svg",
  "url": "/Books/Details/1",
  "affiliateUrl": "https://shopee.vn/...",
  "statusLabel": "Đang bán",
  "statusBadgeClass": "bg-primary-subtle text-primary",
  "isUnavailable": false
}
```

- Khi `itemType == "used"`:
  - `itemKey`: `"used-{usedBookId}"`
  - `subtitle`: `Condition` (ví dụ: `"Mới 95% • Chưa viết vẽ"`)
  - `url`: `"/UsedBooks/Details/{id}"`
  - `affiliateUrl`: `"/UsedBooks/Details/{id}#zalo-action"` (hoặc empty nếu chỉ dùng nút Xem chi tiết & QR Zalo)
  - `statusLabel`: `"Còn hàng"` | `"Đang giữ 24h"` | `"Đã bán"`
  - `isUnavailable`: `true` nếu `IsSold || IsReserved`, ngược lại `false`

### B. `POST /Account/ToggleSavedBook`
- **Auth**: Optional check via `StudentAuthService` — nếu chưa đăng nhập trả về `{ "authenticated": false }`.
- **Request Body (`SavedBookToggleRequest`)**:
  - Hỗ trợ tương thích ngược: `{ "bookId": 1, "itemType": "book" | "used" }` (hoặc `{ "itemType": "used", "itemId": 2, "bookId": 0 }`). Quy ước chuẩn: chấp nhận `ItemType` (`"book"` mặc định nếu rỗng) và `ItemId` (fallback về `BookId` nếu `ItemId <= 0`).
- **Response (`200 OK`)**:
  ```json
  {
    "authenticated": true,
    "isSaved": true,
    "itemType": "used",
    "itemKey": "used-2",
    "count": 3,
    "items": [ /* danh sách WishlistItemDto sắp theo SavedAt DESC */ ]
  }
  ```
- **Error (`404 NotFound`)**: Khi không tìm thấy sách luyện thi active (`Book.IsActive`) hoặc sách cũ (`UsedBook`) tương ứng.

### C. `POST /Account/SyncLocalSavedBooks`
- **Auth**: Nếu chưa đăng nhập trả `{ "authenticated": false }`.
- **Request Body (`SyncSavedBooksRequest`)**:
  ```json
  {
    "bookIds": [1, 3],
    "usedBookIds": [2, 5]
  }
  ```
- **Behavior**:
  1. Bỏ qua ID không tồn tại (hoặc `Book.IsActive == false`), giữ nguyên các mục đã lưu trước đó.
  2. Chèn các mục chưa có trong `SavedBooks` và `SavedUsedBooks` (chống trùng lặp hoàn toàn).
  3. Trả về danh sách hợp nhất `items` cùng `count`, `savedBookIds`, `savedUsedBookIds`, `savedKeys`.

---

## 2. MVC Endpoints & Form Contracts

### A. `GET /Account/SavedBooks` (`[Authorize(AuthenticationSchemes = AuthSchemes.StudentCookie)]`)
- Hiển thị trang **Tủ sách đã lưu** hợp nhất cả `SavedBooks` (Sách luyện thi) và `SavedUsedBooks` (Sách cũ Pass rẻ), kèm bộ lọc tab/nhãn phân loại rõ ràng, trạng thái hiện tại của Sách cũ và nút **Bỏ lưu** (`POST /Account/RemoveSavedItem` hỗ trợ cả `itemType` = `"book"` | `"used"` + `itemId`, giữ lại action `RemoveSavedBook` nếu cần tương thích).

### B. `POST /UsedBooks/Reserve/{id}` (Public / Student-aware, `[ValidateAntiForgeryToken]`)
- **Inputs**: `id` (UsedBookId), `customerName` (required, trimmed <= 70), `customerContact` (required, trimmed <= 60).
- **Behavior**:
  1. Giải phóng tự động mọi giữ chỗ đã quá hạn 24h trước khi kiểm tra.
  2. Kiểm tra điều kiện hợp lệ input (từ chối nếu khoảng trắng/rỗng).
  3. Khóa nguyên tử bản ghi `UsedBooks` (`!IsSold && !IsReserved`) trong transaction; tạo bản ghi `UsedBookReservations` với `StudentUserId = currentStudent?.Id`, `ReservedAt = now`, `ExpiresAt = now.AddHours(24)`, `Status = "Active"`.
  4. Chuyển hướng về `/UsedBooks/Details/{id}` kèm `TempData["Success"]` (nêu rõ hạn giữ 24h) hoặc `TempData["Error"]` nếu sách vừa được giữ/bán trước đó.

### C. `GET /Account/MyReservations` (`[Authorize(AuthenticationSchemes = AuthSchemes.StudentCookie)]`)
- Giải phóng các đơn quá hạn trước khi đọc (`ReleaseExpiredReservationsAsync()`).
- Truy vấn `UsedBookReservations` (Include `UsedBook.Category`) thuộc tài khoản hiện tại (`StudentUserId == student.Id` hoặc bản ghi chưa gắn user nhưng khớp chính xác email/SĐT), sắp xếp `ReservedAt DESC`.
- Trả về danh sách hiển thị đầy đủ 4 trạng thái vòng đời (`Active`, `Expired`, `Cancelled`, `Completed`), đếm ngược / thời hạn `ExpiresAt`, nút xem chi tiết sách cũ và nút **Hủy giữ chỗ** cho các đơn `Active`.

### D. `POST /Account/CancelReservation/{id}` (`[Authorize(AuthenticationSchemes = AuthSchemes.StudentCookie)]`, `[ValidateAntiForgeryToken]`)
- Xác minh bản ghi `UsedBookReservation` thuộc học viên hiện tại và đang ở trạng thái `Active`.
- Đổi `Status = "Cancelled"`, `EndedAt = DateTime.Now`, mở khóa `UsedBook.IsReserved = false`, `ReservedBy = null`, `ReservedAt = null`.
- Chuyển hướng về `/Account/MyReservations` kèm thông báo thành công.

### E. Area `Admin` Synchronization (`Areas/Admin/Controllers/UsedBooksController.cs`)
- `ToggleSold(id)`: khi đánh dấu `IsSold = true`, đóng đơn `Active` (nếu có) thành `Completed` (`EndedAt = DateTime.Now`).
- `CancelReserve(id)`: hủy đơn `Active` (nếu có) thành `Cancelled` (`EndedAt = DateTime.Now`) và mở khóa `UsedBook`.
- `Edit(id)`: đồng bộ trạng thái `UsedBookReservation` tương ứng nếu Admin bật/tắt `IsSold` hoặc `IsReserved`.

---

## 3. UI & Browser Storage Contracts

### A. Card & Detail Save Buttons
- Trên `_BookCard.cshtml` & `Books/Details.cshtml`: giữ `class="... js-save-book-btn"` với `data-item-type="book"`, `data-book-id="@Model.Id"`.
- Trên `_UsedBookCard.cshtml` & `UsedBooks/Details.cshtml`: bổ sung nút lưu `class="... js-save-book-btn"` với:
  - `data-item-type="used"`
  - `data-book-id="@Model.Id"` (hoặc `data-item-id="@Model.Id"`, hỗ trợ cả hai trong JS)
  - `data-item-key="used-@Model.Id"`
  - `data-book-title`, `data-book-author="@Model.Condition"`, `data-book-price`, `data-book-image`, `data-book-url="@Url.Action("Details", "UsedBooks", new { id = Model.Id })"`, `data-status-label="..."`

### B. Floating Button `#savedBooksDrawer` & `wwwroot/js/site.js`
- Nút nổi `.saved-books-fab` ở góc dưới bên trái hiển thị tổng số mục đã lưu (`savedKeys.size`), bao gồm cả Sách luyện thi và Sách cũ.
- `window.BS2K9_STUDENT` cung cấp: `{ isAuthenticated, savedKeys: ["book-1", "used-2"], savedItems: [...] }` (giữ `savedIds` tương thích nếu cần).
- Bảng `#savedBooksDrawer` hiển thị rõ badge phân loại (**Sách luyện thi** / **Sách cũ**), trạng thái còn hàng của sách cũ, nút xem chi tiết/mua/chốt đơn phù hợp và nút bỏ lưu; hoàn toàn không chứa chữ `"2k9"` / `"2K9"`.
