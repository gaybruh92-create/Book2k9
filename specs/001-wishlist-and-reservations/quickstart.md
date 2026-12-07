# Quickstart Validation Guide: Wishlist & 24h UsedBook Reservations

**Feature**: `001-wishlist-and-reservations` | **Date**: 2026-12-07

Mục tiêu: Kiểm chứng end-to-end các kịch bản trong [spec.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/spec.md), mô hình dữ liệu trong [data-model.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/data-model.md) và hợp đồng giao diện/endpoint tại [wishlist-and-reservations.md](file:///d:/nhap_mon_oop/Bookstore2k9_Full/specs/001-wishlist-and-reservations/contracts/wishlist-and-reservations.md).

## Prerequisites

1. Đã tạo EF Core Migration mới và cập nhật CSDL:
   ```powershell
   dotnet ef migrations add AddUnifiedWishlistAndUsedBookReservations
   dotnet ef database update
   ```
2. Đảm bảo build thành công `0` lỗi trước khi chạy kiểm thử:
   ```powershell
   dotnet build --no-restore
   ```
3. Khởi chạy ứng dụng trên localhost (SQL Server LocalDB sẵn sàng).

---

## End-to-End Validation Scenarios

### Scenario 1: Khách vãng lai lưu hỗn hợp Sách luyện thi & Sách cũ + Đồng bộ khi đăng nhập
1. Mở trình duyệt ẩn danh (chưa đăng nhập) truy cập `/Books` và bấm nút lưu trên 1 cuốn **Sách luyện thi**.
2. Truy cập `/UsedBooks` (hoặc `/UsedBooks/Details/1`) và bấm nút lưu trên 1 cuốn **Sách cũ Pass rẻ**.
3. **Expected**:
   - Badge ở nút nổi **"Sách đã lưu"** góc dưới bên trái hiển thị `2`.
   - Mở drawer **"Sách đã lưu"** thấy đủ cả Sách luyện thi và Sách cũ kèm nhãn phân loại, giá bán và nút thao tác riêng; tải lại trang dữ liệu vẫn còn.
4. Đăng nhập tài khoản học viên qua `/Account/Login` (`StudentScheme`) và mở `/Account/SavedBooks` cùng drawer **"Sách đã lưu"**.
5. **Expected**:
   - Cả 2 đầu sách tự động đồng bộ vào tài khoản (`SavedBooks` và `SavedUsedBooks`), không bị trùng khi đăng nhập lại hoặc tải lại trang.

### Scenario 2: Đặt giữ sách cũ 24h & Khóa chống đặt trùng
1. Mở `/UsedBooks/Details/{id}` của một cuốn **Còn hàng**.
2. Mở modal **"Đặt giữ sách 24h"**, xác nhận thông tin họ tên + SĐT/Zalo và gửi form.
3. **Expected**:
   - Giao dịch giữ sách được ghi vào bảng `UsedBookReservations` với `Status = "Active"` và `ExpiresAt = ReservedAt + 24h`.
   - Trang `/UsedBooks/Details/{id}` chuyển ngay sang cảnh báo **Đang giữ tạm thời 24h**, ẩn/khóa nút **"Đặt giữ sách 24h"**.
4. Mở một phiên trình duyệt ẩn danh khác, gửi POST giả lập trùng tới `/UsedBooks/Reserve/{id}`.
5. **Expected**:
   - Hệ thống từ chối đặt trùng và trả thông báo lỗi thân thiện; trong DB chỉ tồn tại 1 bản ghi `Active`.

### Scenario 3: Tự động mở khóa khi hết hạn 24h
1. Đối với một bản ghi `UsedBookReservations` đang `Active` (trên môi trường kiểm thử, chỉnh `ReservedAt` và `ExpiresAt` lùi về quá khứ > 24 giờ trong DB).
2. Truy cập `/UsedBooks` hoặc `/UsedBooks/Details/{id}`.
3. **Expected**:
   - Cuốn sách tự động trở về trạng thái **Còn hàng** và cho phép đặt giữ lại.
   - Bản ghi cũ trong `UsedBookReservations` tự động chuyển sang `Status = "Expired"`.

### Scenario 4: Lịch sử đặt giữ sách cũ & Hủy giữ sớm của học viên
1. Đăng nhập tài khoản học viên (`StudentScheme`), thực hiện đặt giữ 1 cuốn sách cũ **Còn hàng**.
2. Truy cập `/Account/MyReservations` từ menu tài khoản trên thanh điều hướng.
3. **Expected**:
   - Hiển thị đơn vừa tạo với trạng thái **Đang giữ 24h**, thời điểm đặt, hạn giữ 24h, link **Nhắn Zalo chốt đơn** và nút **Hủy giữ chỗ**.
   - Bấm **Hủy giữ chỗ**: đơn chuyển sang trạng thái **Đã hủy** (vẫn lưu lại trong lịch sử để đối chiếu) và cuốn sách cũ quay lại **Còn hàng** trên `/UsedBooks`.

### Scenario 5: Ràng buộc thương hiệu Bookstore Constitution
- Kiểm tra toàn bộ giao diện mới trên `_UsedBookCard`, drawer **"Sách đã lưu"**, `/Account/SavedBooks`, `/Account/MyReservations`, `/UsedBooks/Details` và `wwwroot/js/site.js`: không còn chữ `"2k9"` / `"2K9"` hiển thị cho người dùng, giữ đúng tông màu `#0068FF` - trắng - cam.
