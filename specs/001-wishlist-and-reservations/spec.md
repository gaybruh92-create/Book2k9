# Feature Specification: Quản Lý Sách Đã Lưu (Wishlist) & Lịch Sử Đặt Giữ Sách Cũ 24h

**Feature Branch**: `001-wishlist-and-reservations`

**Created**: 2026-12-07

**Status**: Draft

**Input**: User description: "Xây dựng hoàn chỉnh chức năng Quản lý danh sách Sách đã lưu (Wishlist) và Lịch sử đặt giữ sách cũ 24h cho Học viên:
- Khi học viên bấm nút "Sách đã lưu" ở góc dưới bên trái hoặc bấm lưu trên từng thẻ sách, hiển thị danh sách các sách luyện thi và sách cũ đã lưu (đồng bộ theo tài khoản StudentScheme nếu đã đăng nhập, hoặc lưu tạm trên trình duyệt nếu chưa đăng nhập).
- Khi học viên bấm nút "Đặt giữ sách 24h" trên trang Chi tiết Sách Cũ (/UsedBooks/Details), lưu thông tin giữ sách vào database kèm thời hạn 24 giờ, tự động khóa trạng thái giữ chỗ để tránh trùng khách, và cho phép học viên xem lại trạng thái đơn giữ sách của mình."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Lưu & Xem Danh Sách Sách Luyện Thi và Sách Cũ Đã Lưu (Priority: P1)

Học viên muốn đánh dấu quan tâm đối với cả **Sách luyện thi** lẫn **Sách cũ Pass rẻ** ngay trên từng thẻ sách ngoài danh sách hoặc trên trang chi tiết sách, sau đó bấm vào nút nổi **"Sách đã lưu"** ở góc dưới bên trái màn hình (hoặc trang Tủ sách đã lưu cá nhân) để xem lại, chuyển nhanh sang mua hoặc bỏ lưu bất kỳ lúc nào.

**Why this priority**: Đây là hành vi cốt lõi hằng ngày của học viên khi so sánh và chọn lọc tài liệu học tập giữa hàng chục đầu sách mới và sách cũ giá tốt trước khi quyết định đặt mua.

**Independent Test**: Có thể kiểm thử độc lập bằng cách bấm lưu 1 cuốn sách luyện thi và 1 cuốn sách cũ pass rẻ, mở bảng **"Sách đã lưu"** ở góc dưới bên trái màn hình, xác nhận cả 2 loại sách đều hiển thị đúng giá/ảnh/nhãn phân loại và cho phép bỏ lưu từng cuốn.

**Acceptance Scenarios**:

1. **Given** học viên đang xem danh sách hoặc trang chi tiết của một cuốn Sách luyện thi hoặc Sách cũ Pass rẻ chưa được lưu, **When** học viên bấm nút lưu quan tâm trên thẻ sách hoặc trang chi tiết, **Then** trạng thái nút lập tức đổi sang "Đã lưu quan tâm", bộ đếm trên nút nổi **"Sách đã lưu"** ở góc dưới bên trái tăng thêm 1 và cuốn sách xuất hiện trong danh sách đã lưu.
2. **Given** học viên đã lưu cả Sách luyện thi và Sách cũ Pass rẻ, **When** học viên bấm nút nổi **"Sách đã lưu"** ở góc dưới bên trái màn hình, **Then** hệ thống hiển thị đầy đủ cả hai nhóm/loại sách với tên sách, ảnh bìa, phân loại (Sách luyện thi / Sách cũ), giá bán, nút xem chi tiết, nút hành động mua/chốt đơn phù hợp và nút bỏ lưu từng mục.
3. **Given** một cuốn sách đã nằm trong danh sách đã lưu, **When** học viên bấm lại nút lưu trên thẻ sách hoặc bấm nút xóa bên trong danh sách **"Sách đã lưu"**, **Then** cuốn sách bị gỡ khỏi danh sách, bộ đếm giảm đi tương ứng và nút lưu trên giao diện trở về trạng thái chưa lưu.

---

### User Story 2 - Lưu Tạm Trên Trình Duyệt & Đồng Bộ Tài Khoản Học Viên (Priority: P1)

Học viên chưa đăng nhập vẫn phải lưu và quản lý được danh sách sách quan tâm tạm thời trên trình duyệt đang dùng; ngay khi học viên đăng nhập vào tài khoản học viên (`StudentScheme`), toàn bộ sách luyện thi và sách cũ đã lưu tạm trên trình duyệt được gộp tự động vào tài khoản mà không bị mất hay trùng lặp.

**Why this priority**: Học viên thường duyệt sách trước khi quyết định đăng nhập; nếu mất dữ liệu khi vừa đăng nhập hoặc không dùng được khi chưa đăng nhập sẽ gây đứt gãy trải nghiệm và mất đơn.

**Independent Test**: Kiểm thử độc lập bằng cách ở trạng thái khách bấm lưu 1 sách luyện thi và 1 sách cũ, kiểm tra dữ liệu vẫn còn sau khi tải lại trang, sau đó đăng nhập tài khoản học viên và xác nhận cả 2 cuốn tự động xuất hiện trong tủ sách đã lưu trên tài khoản.

**Acceptance Scenarios**:

1. **Given** học viên chưa đăng nhập đã bấm lưu một số sách luyện thi và sách cũ, **When** học viên chuyển trang hoặc tải lại trình duyệt, **Then** danh sách sách đã lưu và số lượng trên nút nổi **"Sách đã lưu"** vẫn được giữ nguyên từ bộ nhớ tạm trình duyệt.
2. **Given** học viên đang có sẵn sách lưu tạm trên trình duyệt và tài khoản học viên đã có một số sách lưu từ trước, **When** học viên đăng nhập thành công vào tài khoản học viên, **Then** hệ thống tự động đồng bộ các sách mới từ trình duyệt vào tài khoản (không tạo bản ghi trùng lặp cho cùng một cuốn sách) và ưu tiên hiển thị dữ liệu đồng bộ từ tài khoản.
3. **Given** học viên đã đăng nhập vào tài khoản học viên và thực hiện lưu hoặc bỏ lưu một cuốn sách, **When** học viên đăng nhập lại từ trình duyệt hoặc thiết bị khác, **Then** danh sách sách đã lưu (cả sách luyện thi và sách cũ) hiển thị thống nhất theo đúng tài khoản đó.

---

### User Story 3 - Đặt Giữ Sách Cũ 24h & Khóa Chống Trùng Khách (Priority: P1)

Khi học viên tìm thấy một cuốn sách cũ đang ở trạng thái **Còn hàng** trên trang Chi tiết Sách Cũ, học viên có thể bấm nút **"Đặt giữ sách 24h"**, điền thông tin liên hệ (tự động điền sẵn nếu đã đăng nhập) để giữ quyền ưu tiên mua cuốn sách đó trong vòng 24 giờ; hệ thống phải khóa ngay trạng thái cuốn sách để người khác không thể đặt giữ trùng.

**Why this priority**: Mỗi đầu sách cũ thường chỉ có số lượng 1 cuốn duy nhất; nếu không khóa trạng thái tức thì kèm thời hạn rõ ràng 24 giờ sẽ dẫn tới tranh chấp đơn hàng giữa nhiều học viên.

**Independent Test**: Kiểm thử độc lập bằng cách mở chi tiết 1 cuốn sách cũ **Còn hàng**, thực hiện đặt giữ 24h, kiểm tra cuốn sách chuyển sang trạng thái **Đang giữ 24h** với mốc hết hạn +24 giờ, và xác nhận một khách khác mở lại trang này không thể đặt giữ lại trong thời gian còn hiệu lực.

**Acceptance Scenarios**:

1. **Given** cuốn sách cũ đang ở trạng thái **Còn hàng**, **When** học viên mở hộp thoại **"Đặt giữ sách 24h"**, nhập đầy đủ họ tên và SĐT/Zalo hợp lệ (hoặc dùng thông tin điền sẵn từ tài khoản đang đăng nhập) rồi xác nhận, **Then** hệ thống lưu giao dịch giữ sách kèm thời điểm bắt đầu và thời hạn kết thúc đúng 24 giờ sau, đồng thời chuyển trạng thái sách sang **Đang giữ 24h**.
2. **Given** một cuốn sách cũ đang có hiệu lực giữ chỗ 24h chưa hết hạn hoặc đã bán, **When** học viên khác truy cập trang Chi tiết Sách Cũ hoặc cố gắng gửi yêu cầu giữ sách cho cuốn sách đó, **Then** nút **"Đặt giữ sách 24h"** bị khóa/ẩn, thông báo rõ trạng thái sách đang được giữ tạm thời (kèm mốc hết hạn dự kiến) hoặc đã bán, và mọi yêu cầu đặt giữ trùng đều bị từ chối an toàn.
3. **Given** một đơn giữ sách 24h đã vượt quá thời điểm hết hạn mà sách vẫn chưa được xác nhận bán, **When** có người dùng truy cập danh sách sách cũ, chi tiết cuốn sách hoặc lịch sử đặt giữ, **Then** hệ thống tự động giải phóng khóa giữ chỗ để sách trở về trạng thái **Còn hàng** và đánh dấu bản ghi lịch sử giữ chỗ đó thành **Hết hạn**.

---

### User Story 4 - Xem & Quản Lý Lịch Sử Đặt Giữ Sách Cũ Của Học Viên (Priority: P2)

Học viên đã đăng nhập có thể truy cập trang quản lý **Lịch sử đặt giữ sách cũ** để theo dõi tất cả các đơn giữ sách 24h của mình qua các giai đoạn (đang giữ và thời gian còn lại, đã hết hạn, đã hủy, hoặc đã chốt bán thành công), mở nhanh thông tin liên hệ Zalo để chốt đơn hoặc chủ động hủy giữ nếu không còn nhu cầu.

**Why this priority**: Giúp học viên an tâm theo dõi hạn 24h còn lại để kịp chốt đơn, đồng thời cho phép tự trả lại sách sớm giúp kho sách cũ lưu thông nhanh hơn mà không cần chờ quản trị viên thao tác thủ công.

**Independent Test**: Kiểm thử độc lập bằng cách đăng nhập học viên, đặt giữ 1 cuốn sách cũ, mở trang Lịch sử đặt giữ sách cũ và xác nhận hiển thị đúng trạng thái **Đang giữ 24h**, hạn giữ chỗ, nút liên hệ chốt đơn và thao tác hủy giữ trả sách về **Còn hàng**.

**Acceptance Scenarios**:

1. **Given** học viên đã đăng nhập và từng thực hiện một hoặc nhiều lần đặt giữ sách cũ, **When** học viên mở mục **Sách cũ đang đặt giữ / Lịch sử đặt giữ**, **Then** danh sách hiển thị đầy đủ các bản ghi đặt giữ của học viên theo thứ tự mới nhất trước, bao gồm ảnh bìa, tên sách, giá pass, thời điểm đặt giữ, thời hạn kết thúc 24h (hoặc thời gian còn lại) và huy hiệu trạng thái rõ ràng (**Đang giữ 24h**, **Hết hạn**, **Đã hủy**, **Đã bán**).
2. **Given** học viên đang có một đơn giữ sách ở trạng thái **Đang giữ 24h** còn hiệu lực, **When** học viên bấm nút hủy giữ trên trang lịch sử đặt giữ của mình, **Then** trạng thái đơn chuyển sang **Đã hủy** và cuốn sách cũ tương ứng được mở lại ngay lập tức sang trạng thái **Còn hàng** cho người khác đặt mua.
3. **Given** học viên có đơn giữ sách đã hết hạn 24h hoặc đã được quản trị viên xác nhận **Đã bán**, **When** học viên mở trang lịch sử đặt giữ, **Then** các đơn đó vẫn được lưu lại trong lịch sử với trạng thái **Hết hạn** hoặc **Đã bán** để học viên tra cứu đối chiếu (không biến mất đột ngột).

---

### Edge Cases

- Điều gì xảy ra nếu học viên cố lưu cùng một cuốn sách (cùng loại sách mới hoặc sách cũ) hai lần liên tiếp khi vừa bấm nhanh hoặc khi đồng bộ từ trình duyệt vào tài khoản? Hệ thống MUST chống trùng lặp (idempotent), chỉ lưu duy nhất 1 bản ghi cho mỗi cặp tài khoản – sản phẩm.
- Điều gì xảy ra nếu hai học viên cùng mở trang Chi tiết của một cuốn sách cũ **Còn hàng** tại cùng thời điểm và bấm xác nhận **"Đặt giữ sách 24h"** gần như đồng thời? Chỉ yêu cầu xử lý trước được ghi nhận thành công; yêu cầu đến sau MUST bị từ chối với thông báo thân thiện rằng sách vừa có bạn khác đặt giữ trước.
- Điều gì xảy ra nếu một cuốn sách đã lưu bị quản trị viên ngừng hiển thị (xóa/ẩn) hoặc một cuốn sách cũ đã được bán cho người khác trong khi đang nằm trong Wishlist?
  - Với sách đã ẩn/xóa khỏi hệ thống: tự động lọc bỏ khỏi hiển thị để tránh liên kết lỗi.
  - Với sách cũ đang trong Wishlist đã chuyển sang **Đang giữ** hoặc **Đã bán**: vẫn hiển thị trong Wishlist kèm huy hiệu trạng thái thực tế (**Đang giữ** / **Đã bán**) để học viên nắm rõ tình trạng và quyết định bỏ lưu.
- Điều gì xảy ra nếu học viên đặt giữ sách 24h khi chưa đăng nhập, sau đó đăng nhập bằng tài khoản học viên có cùng SĐT hoặc Email đã nhập lúc giữ sách? Các bản ghi giữ sách trước đó nếu không thuộc tài khoản khác có thể đối chiếu hiển thị hoặc liên kết dựa trên thông tin liên hệ hợp lệ mà không làm lộ đơn của người dùng khác.
- Điều gì xảy ra nếu học viên nhập họ tên hoặc SĐT/Zalo chỉ gồm khoảng trắng hoặc bỏ trống khi đặt giữ sách 24h? Hệ thống MUST từ chối lưu và hiển thị thông báo yêu cầu nhập thông tin liên hệ hợp lệ.
- Điều gì xảy ra khi sách cũ hết hạn 24h trong trường hợp chưa có tác vụ nền chạy định kỳ? Mọi điểm truy cập công khai hoặc lịch sử liên quan đến sách cũ MUST đánh giá mốc thời hạn hết hạn theo thời gian thực để tự động mở khóa trạng thái ngay tại thời điểm truy cập.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Hệ thống MUST cung cấp nút thao tác lưu/bỏ lưu sách quan tâm trên cả nhóm **Sách luyện thi** (thẻ sách và trang chi tiết) lẫn nhóm **Sách cũ Pass rẻ** (thẻ sách và trang chi tiết).
- **FR-002**: Hệ thống MUST hiển thị nút nổi **"Sách đã lưu"** ở góc dưới bên trái toàn bộ website người dùng kèm bộ đếm tổng số đầu sách (bao gồm cả sách luyện thi và sách cũ) hiện có trong danh sách đã lưu.
- **FR-003**: Khi học viên bấm nút **"Sách đã lưu"**, hệ thống MUST mở danh sách tóm tắt các đầu sách đã lưu thuộc cả hai nhóm **Sách luyện thi** và **Sách cũ Pass rẻ**, phân biệt rõ loại sách, trạng thái (như Còn hàng / Đang giữ / Đã bán với sách cũ), giá bán, liên kết xem chi tiết, nút hành động chốt đơn phù hợp và cho phép xóa từng cuốn hoặc xóa toàn bộ khi chưa đăng nhập.
- **FR-004**: Với người dùng chưa đăng nhập, hệ thống MUST lưu danh sách Sách đã lưu tạm thời trên trình duyệt để duy trì dữ liệu qua các lần chuyển trang và làm mới trang.
- **FR-005**: Với học viên đã đăng nhập (`StudentScheme`), hệ thống MUST lưu trữ bền vững danh sách Sách đã lưu (cả sách luyện thi và sách cũ) gắn với tài khoản học viên và tự động gộp danh sách lưu tạm từ trình duyệt vào tài khoản ngay sau khi đăng nhập mà không tạo bản ghi trùng lặp.
- **FR-006**: Học viên đã đăng nhập MUST truy cập được trang **Tủ sách đã lưu** để xem toàn bộ sách luyện thi và sách cũ đã lưu trong tài khoản cùng thao tác gỡ bỏ từng mục.
- **FR-007**: Trên trang Chi tiết Sách Cũ, khi sách đang ở trạng thái **Còn hàng**, học viên MUST thấy và thao tác được chức năng **"Đặt giữ sách 24h"** kèm biểu mẫu xác nhận họ tên và SĐT/Zalo (tự động điền sẵn từ hồ sơ nếu học viên đã đăng nhập).
- **FR-008**: Khi yêu cầu **"Đặt giữ sách 24h"** hợp lệ được xác nhận, hệ thống MUST tạo bản ghi lịch sử giữ sách gắn thời điểm bắt đầu và thời hạn kết thúc đúng 24 giờ sau, gắn với tài khoản học viên (nếu đã đăng nhập), đồng thời khóa ngay trạng thái cuốn sách cũ sang **Đang giữ 24h** nhằm ngăn chặn đặt trùng.
- **FR-009**: Trong suốt khoảng thời gian giữ chỗ 24h còn hiệu lực hoặc khi sách ở trạng thái **Đã bán**, hệ thống MUST ngăn không cho bất kỳ ai khác đặt giữ lại cuốn sách đó và hiển thị trạng thái khóa giữ chỗ kèm mốc thời gian rõ ràng trên giao diện.
- **FR-010**: Sau khi vượt quá mốc 24 giờ kể từ lúc đặt giữ mà giao dịch chưa hoàn tất bán, hệ thống MUST tự động giải phóng khóa giữ chỗ để sách cũ quay lại trạng thái **Còn hàng** và cập nhật trạng thái đơn giữ tương ứng thành **Hết hạn**.
- **FR-011**: Học viên đã đăng nhập MUST xem được trang **Lịch sử đặt giữ sách cũ** hiển thị đầy đủ các lần đặt giữ của bản thân (bao gồm **Đang giữ 24h** kèm thời gian còn lại/mốc hết hạn, **Hết hạn**, **Đã hủy**, **Đã bán**) theo thứ tự thời gian mới nhất trước.
- **FR-012**: Học viên đang sở hữu đơn giữ sách ở trạng thái **Đang giữ 24h** còn hiệu lực MUST có quyền chủ động hủy giữ ngay trên trang lịch sử đặt giữ của mình; hành động này chuyển đơn sang trạng thái **Đã hủy** và mở bán lại cuốn sách ngay lập tức.
- **FR-013**: Mọi nhãn nút bấm, tiêu đề, trạng thái, thông báo và nội dung giao diện thuộc hai chức năng này MUST tuân thủ quy chuẩn thương hiệu của Bookstore (phong cách tối giản hiện đại tông xanh dương `#0068FF` - trắng - cam và tuyệt đối không chứa từ khóa `"2k9"` hay `"2K9"`).

### Key Entities

- **SavedItem (Sách đã lưu / Wishlist)**: Đại diện cho mối quan tâm của một học viên (hoặc phiên trình duyệt tạm) đối với một đầu sản phẩm thuộc loại Sách luyện thi hoặc Sách cũ Pass rẻ; gồm định danh học viên (khi đã đăng nhập), loại sản phẩm, mã sách tương ứng và thời điểm lưu.
- **UsedBookReservation (Đơn / Lịch sử đặt giữ sách cũ 24h)**: Đại diện cho một lần đặt giữ quyền ưu tiên mua một cuốn sách cũ cụ thể; gồm thông tin cuốn sách cũ, tài khoản học viên (nếu có), họ tên người giữ, SĐT/Zalo liên hệ, thời điểm tạo đơn giữ, mốc hết hạn sau 24 giờ (`ExpiresAt`), thời điểm kết thúc/hủy (nếu có) và trạng thái vòng đời (`Active/Đang giữ`, `Expired/Hết hạn`, `Cancelled/Đã hủy`, `Completed/Đã bán`).
- **UsedBook (Sách cũ Pass rẻ)**: Đầu sách cũ duy nhất gắn trạng thái hiện hành (`Còn hàng`, `Đang giữ 24h`, `Đã bán`) và liên kết tới đơn giữ chỗ 24h đang có hiệu lực (nếu có).
- **StudentAccount (Tài khoản học viên)**: Hồ sơ học viên xác thực qua `StudentScheme` sở hữu danh sách Sách đã lưu và lịch sử đặt giữ sách cũ cá nhân.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% thao tác bấm lưu hoặc bỏ lưu trên thẻ sách và trang chi tiết của cả Sách luyện thi lẫn Sách cũ phản hồi cập nhật trạng thái nút bấm và bộ đếm **"Sách đã lưu"** tức thì trên giao diện mà không cần tải lại toàn bộ trang.
- **SC-002**: Học viên chưa đăng nhập lưu tối đa 10 cuốn sách hỗn hợp (gồm cả Sách luyện thi và Sách cũ) và đăng nhập thành công sẽ giữ lại trọn vẹn 100% các mục đã lưu trong tài khoản mà không phát sinh mục trùng lặp.
- **SC-003**: Khi một cuốn sách cũ được đặt giữ 24h thành công, 100% yêu cầu đặt giữ thứ hai từ bất kỳ phiên nào khác trong vòng 24 giờ đều bị từ chối nhất quán; không xảy ra tình trạng 2 học viên giữ cùng một cuốn sách tại một thời điểm.
- **SC-004**: 100% sách cũ có đơn giữ quá 24 giờ (mà chưa được đánh dấu Đã bán) tự động hiển thị trở lại trạng thái **Còn hàng** và cho phép đặt giữ/mua mới ngay ở lần truy cập đầu tiên sau mốc hết hạn mà không cần thao tác thủ công từ quản trị viên.
- **SC-005**: Học viên đã đăng nhập xem lại được đầy đủ 100% lịch sử đặt giữ sách cũ của mình (đang giữ, hết hạn, đã hủy, đã bán) cùng thời hạn 24h tương ứng trong dưới 2 lần bấm từ thanh điều hướng tài khoản.

## Assumptions

- Mỗi đầu Sách cũ Pass rẻ đại diện cho một bản sách duy nhất (số lượng 1), do đó chỉ tồn tại tối đa một đơn giữ chỗ 24h đang hoạt động tại một thời điểm trên mỗi cuốn sách cũ.
- Khách chưa đăng nhập vẫn có thể đặt giữ sách 24h bằng cách nhập họ tên và SĐT/Zalo liên hệ; tuy nhiên trang quản lý tập trung **Lịch sử đặt giữ sách cũ** và **Tủ sách đã lưu trên tài khoản** áp dụng cho học viên đã đăng nhập qua `StudentScheme`. Nếu khách chưa đăng nhập muốn theo dõi hoặc hủy giữ trực tuyến, họ được gợi ý đăng nhập tài khoản học viên.
- Nếu học viên đặt giữ sách khi chưa đăng nhập rồi đăng nhập bằng tài khoản có cùng Email hoặc SĐT với thông tin liên hệ trên đơn giữ đang còn hiệu lực, các đơn giữ cũ khớp chính xác thông tin liên hệ vẫn có thể được hiển thị trong lịch sử của học viên đó (hoặc khuyến khích đăng nhập trước khi đặt giữ để liên kết trực tiếp ngay lúc tạo đơn).
- Việc hủy đơn giữ tự động sau 24 giờ được đảm bảo kiểm tra tức thì mỗi khi người dùng hoặc quản trị viên đọc/tương tác với danh sách sách cũ, chi tiết sách cũ hoặc trang lịch sử đặt giữ, không phụ thuộc bắt buộc vào một dịch vụ nền chạy ngoài.
- Quản trị viên trong Area `Admin` tiếp tục có quyền đánh dấu cuốn sách cũ **Đã bán** (chuyển đơn giữ đang hoạt động sang hoàn tất **Đã bán**) hoặc **Hủy giữ** (chuyển đơn giữ sang **Đã hủy**).
