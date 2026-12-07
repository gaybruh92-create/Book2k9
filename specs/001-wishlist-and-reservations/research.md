# Phase 0 Research: Quản Lý Sách Đã Lưu (Wishlist) & Lịch Sử Đặt Giữ Sách Cũ 24h

**Feature**: `001-wishlist-and-reservations` | **Date**: 2026-12-07

## Research Decisions

### 1. Mô hình lưu trữ Wishlist cho cả Sách luyện thi (`Book`) và Sách cũ (`UsedBook`)
- **Decision**: Giữ nguyên bảng `SavedBooks` (liên kết `StudentUser` <-> `Book`) và bổ sung bảng `SavedUsedBooks` (liên kết `StudentUser` <-> `UsedBook`) với chỉ mục duy nhất kép `(StudentUserId, UsedBookId)` và `DeleteBehavior.Cascade`.
- **Rationale**:
  - Tránh sửa khóa ngoại `BookId` hiện có thành nullable trong `SavedBooks`, bảo toàn 100% dữ liệu đang tồn tại và tránh vấn đề multiple cascade paths hoặc filtered unique index khác nhau giữa SQL Server và MySQL.
  - Hai bảng rõ nghĩa (`SavedBooks` và `SavedUsedBooks`) dễ hợp nhất ở tầng dịch vụ (`StudentAuthService`) thành một DTO chung `WishlistItemDto` (`ItemType = "book" | "used"`).
- **Alternatives considered**:
  - *Single polymorphic table `SavedItems(ItemType, ItemId)`*: Khó khai báo khóa ngoại tham chiếu chuẩn EF Core, mất toàn vẹn tham chiếu (cascade delete khi xóa sách).
  - *Một bảng `SavedBooks` chứa cả `BookId?` và `UsedBookId?`*: Cần check constraint + 2 filtered unique index phụ thuộc cú pháp riêng của SQL Server vs MySQL, không thân thiện cross-provider theo Constitution I.

### 2. Đồng bộ Wishlist tạm thời trên trình duyệt và tài khoản học viên (`StudentScheme`)
- **Decision**: Nâng cấp khóa `localStorage` (`bs2k9_saved_books`) và state `window.BS2K9_STUDENT` để phân biệt loại mục qua khóa tổng hợp `itemKey` (`"book-{id}"` hoặc `"used-{id}"`), kèm tương thích ngược cho item cũ chưa có `itemType` (mặc định coi là `"book"`). Khi người dùng đăng nhập (`AuthSchemes.StudentCookie`), client gọi `POST /Account/SyncLocalSavedBooks` gửi đồng thời `BookIds` và `UsedBookIds`, server thêm các mục hợp lệ chưa tồn tại (idempotent), trả về danh sách hợp nhất mới nhất (đã kèm trạng thái `Còn hàng` / `Đang giữ` / `Đã bán` cho Sách cũ) và client xóa bộ nhớ tạm sau khi đồng bộ thành công.
- **Rationale**: Hỗ trợ khách vãng lai lưu không cần đăng nhập, tự động chuyển giao sang tài khoản ngay khi đăng nhập Google / Facebook / Email, và vẫn hoạt động ổn định nếu khách chỉ bấm lưu rồi đăng nhập ở phiên sau.
- **Alternatives considered**:
  - *Server-side Anonymous Cookie Wishlist*: Tăng kích thước HTTP cookie header ở mọi request và khó quản lý trạng thái UI tức thì; `localStorage` phản hồi 0ms và đã có sẵn hạ tầng trong `wwwroot/js/site.js`.

### 3. Lưu trữ lịch sử giữ chỗ 24h & giải phóng tự động khi quá hạn
- **Decision**: Tạo bảng thực thể `UsedBookReservations` lưu lịch sử mọi lượt đặt giữ (`UsedBookId`, `StudentUserId?`, `CustomerName`, `CustomerContact`, `ReservedAt`, `ExpiresAt`, `Status`, `EndedAt`), đồng thời giữ các cột tổng hợp trên `UsedBook` (`IsReserved`, `ReservedBy`, `ReservedAt`, cộng thêm `ReservedUntil` nếu cần hoặc đồng bộ trực tiếp) để giữ tương thích cho danh sách, bộ lọc và Chatbot. Tập trung logic hết hạn vào một dịch vụ miền dùng chung `UsedBookReservationService.ReleaseExpiredReservationsAsync()`.
- **Rationale**:
  - Chỉ giữ `UsedBook.IsReserved` như trước sẽ làm mất toàn bộ lịch sử đơn khi hết hạn 24h, khi Admin hủy hoặc khi sách đã bán. Bảng `UsedBookReservations` lưu đầy đủ vòng đời (`Active`, `Expired`, `Cancelled`, `Completed`).
  - Việc gọi `ReleaseExpiredReservationsAsync()` tại các điểm đọc/ghi chính (`UsedBooksController`, `AccountController.MyReservations`, `HomeController.Search`, `Areas/Admin/Controllers/UsedBooksController`, `ChatbotController`) bảo đảm hết hạn tự động theo thời gian thực ngay khi truy cập, không phụ thuộc tiến trình nền bên ngoài (đúng Assumptions trong `spec.md`).
- **Alternatives considered**:
  - *Chỉ dùng `IHostedService` BackgroundService*: Nếu app vừa khởi động hoặc sleep giữa chừng, người dùng có thể nhìn thấy sách quá hạn vài chục giây chưa kịp mở khóa; đánh giá lazy theo thời gian thực (`ExpiresAt <= now`) bảo đảm chính xác 100% ở mọi lần đọc/đặt giữ.

### 4. Chống đặt giữ trùng đồng thời (Concurrency Lock) trên Sách cũ
- **Decision**: Trong `UsedBookReservationService.ReserveAsync(...)`, thực hiện theo trình tự: (1) giải phóng các đơn quá hạn trước (`ReleaseExpiredReservationsAsync(usedBookId)`), (2) dùng giao dịch EF Core với câu lệnh cập nhật nguyên tử có điều kiện (`ExecuteUpdateAsync` kiểm tra `Id == usedBookId && !IsSold && !IsReserved`) để khóa `UsedBook` từ `IsReserved = false` sang `IsReserved = true` kèm `ReservedAt = now`, (3) nếu số dòng bị ảnh hưởng `== 0` thì từ chối ngay không tạo bản ghi `UsedBookReservation`; nếu `== 1` mới thêm `UsedBookReservation(Status = "Active", ReservedAt = now, ExpiresAt = now.AddHours(24))` và commit transaction.
- **Rationale**: `UPDATE ... WHERE Id = @id AND IsSold = 0 AND IsReserved = 0` trong SQL transaction bảo đảm ở mức cơ sở dữ liệu rằng chỉ đúng 1 request thắng cuộc nếu hai học viên bấm **Đặt giữ sách 24h** cùng mili-giây, hoạt động chuẩn trên cả SQL Server lẫn MySQL.
- **Alternatives considered**:
  - *Check-then-act bằng `FirstOrDefaultAsync` thông thường*: Có cửa sổ race condition giữa lúc đọc `IsReserved == false` và lúc gọi `SaveChangesAsync()`.

### 5. Liên kết & hiển thị lịch sử đặt giữ cho Học viên (`StudentScheme`)
- **Decision**: Khi học viên đã đăng nhập (`StudentAuthService.GetCurrentStudentAsync`) đặt giữ 24h, lưu `StudentUserId = student.Id` trực tiếp trên `UsedBookReservation`. Ở trang `/Account/MyReservations`, truy vấn các đơn có `StudentUserId == student.Id` **hoặc** (`StudentUserId == null` và `CustomerContact` khớp chính xác `student.Email` hoặc `student.PhoneNumber` đã chuẩn hóa) để học viên vẫn thấy đơn mình đặt trước khi đăng nhập mà không làm lộ đơn của người khác. Học viên chỉ được hủy các đơn có `Status == "Active"` thuộc sở hữu của mình (ưu tiên kiểm tra `StudentUserId == student.Id`, hoặc khớp chính xác email/SĐT khi `StudentUserId == null`).
- **Rationale**: Vừa bảo mật quyền riêng tư (bỏ cách lọc `.Contains(FullName)` lỏng lẻo trước đây), vừa kế thừa đơn giữ sách cũ mà khách đặt ngay trước khi đăng nhập.
- **Alternatives considered**:
  - *Bắt buộc đăng nhập mới được đặt giữ 24h*: Trái với giả định thân thiện cho phép khách nhập tên + SĐT/Zalo đặt giữ nhanh trong `spec.md`.

### 6. Rà soát tuân thủ Bookstore Constitution v1.0.0
- **Decision**:
  - Loại bỏ thông báo `'Mẹo 2k9: ...'` trong `wwwroot/js/site.js`, thay bằng `'Mẹo nhỏ: ...'`, cũng như bỏ cụm `trên Shopee` cứng nhắc trong `Views/Account/SavedBooks.cshtml` để thống nhất hiển thị cả Sách luyện thi lẫn Sách cũ (có nút `Quét QR / Chốt đơn` dẫn sang `/UsedBooks/Details/{id}` và `#zaloQrModal`).
  - Bảo toàn nút nổi **"Sách đã lưu"** ở góc dưới bên trái (`.saved-books-fab`) theo tông `#0068FF` - trắng - cam.
- **Rationale**: Bảo đảm 100% tuân thủ Principle II (không còn `"2k9"` / `"2K9"` trên giao diện) và đồng nhất trải nghiệm giữa Sách luyện thi và Sách cũ.
