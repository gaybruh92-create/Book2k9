using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Services;

/// <summary>
/// Quản lý nghiệp vụ đặt giữ sách cũ 24h, chống đặt trùng và tự động mở khóa quá hạn.
/// </summary>
public class UsedBookReservationService
{
    private readonly AppDbContext _context;

    public UsedBookReservationService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Tự động giải phóng các đơn đặt giữ đã quá thời hạn 24 giờ và trả sách cũ về trạng thái Còn hàng.
    /// </summary>
    public async Task<int> ReleaseExpiredReservationsAsync(int? usedBookId = null)
    {
        var now = DateTime.Now;
        var legacyCutoff = now.AddHours(-24);

        var expiredReservations = await _context.UsedBookReservations
            .Where(r => r.Status == ReservationStatus.Active &&
                        r.ExpiresAt <= now &&
                        (!usedBookId.HasValue || r.UsedBookId == usedBookId.Value))
            .ToListAsync();

        var legacyExpiredBooks = await _context.UsedBooks
            .Where(u => u.IsReserved &&
                        !u.IsSold &&
                        u.ReservedAt != null &&
                        u.ReservedAt <= legacyCutoff &&
                        (!usedBookId.HasValue || u.Id == usedBookId.Value))
            .ToListAsync();

        if (!expiredReservations.Any() && !legacyExpiredBooks.Any())
        {
            return 0;
        }

        foreach (var res in expiredReservations)
        {
            res.Status = ReservationStatus.Expired;
            res.EndedAt = res.ExpiresAt;
        }

        var candidateBookIds = expiredReservations
            .Select(r => r.UsedBookId)
            .Concat(legacyExpiredBooks.Select(u => u.Id))
            .Distinct()
            .ToList();

        var activeBookIds = await _context.UsedBookReservations
            .Where(r => candidateBookIds.Contains(r.UsedBookId) &&
                        r.Status == ReservationStatus.Active &&
                        r.ExpiresAt > now)
            .Select(r => r.UsedBookId)
            .Distinct()
            .ToListAsync();

        var booksToUnlock = await _context.UsedBooks
            .Where(u => candidateBookIds.Contains(u.Id) && !u.IsSold && u.IsReserved && !activeBookIds.Contains(u.Id))
            .ToListAsync();

        foreach (var ub in booksToUnlock)
        {
            ub.IsReserved = false;
            ub.ReservedBy = null;
            ub.ReservedAt = null;
        }

        await _context.SaveChangesAsync();
        return expiredReservations.Count + booksToUnlock.Count;
    }

    /// <summary>
    /// Đặt giữ sách cũ 24h theo cơ chế khóa nguyên tử trong transaction để tránh hai khách giữ trùng cùng lúc.
    /// </summary>
    public async Task<ReservationResult> ReserveAsync(
        int usedBookId,
        string customerName,
        string customerContact,
        StudentUser? currentStudent)
    {
        var cleanName = (customerName ?? string.Empty).Trim();
        var cleanContact = (customerContact ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(cleanName) || string.IsNullOrWhiteSpace(cleanContact))
        {
            return ReservationResult.Fail("Vui lòng nhập đầy đủ Họ tên và Số điện thoại / Zalo để đặt giữ sách.");
        }

        if (cleanName.Length > 70) cleanName = cleanName[..70];
        if (cleanContact.Length > 60) cleanContact = cleanContact[..60];

        await ReleaseExpiredReservationsAsync(usedBookId);

        var now = DateTime.Now;
        var expiresAt = now.AddHours(24);
        var reservedBySummary = $"{cleanName} - {cleanContact}";
        if (reservedBySummary.Length > 150)
        {
            reservedBySummary = reservedBySummary[..150];
        }

        await using var tx = await _context.Database.BeginTransactionAsync();

        var lockedRows = await _context.UsedBooks
            .Where(u => u.Id == usedBookId && !u.IsSold && !u.IsReserved)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.IsReserved, true)
                .SetProperty(u => u.ReservedBy, reservedBySummary)
                .SetProperty(u => u.ReservedAt, now));

        if (lockedRows == 0)
        {
            await tx.RollbackAsync();
            var currentBook = await _context.UsedBooks.AsNoTracking().FirstOrDefaultAsync(u => u.Id == usedBookId);
            if (currentBook == null)
            {
                return ReservationResult.Missing();
            }

            if (currentBook.IsSold)
            {
                return ReservationResult.Fail("Rất tiếc, cuốn sách cũ này vừa được bán rồi.");
            }

            return ReservationResult.Fail("Sách này hiện đang có bạn khác đặt giữ tạm thời trong 24h.");
        }

        var reservation = new UsedBookReservation
        {
            UsedBookId = usedBookId,
            StudentUserId = currentStudent?.Id,
            CustomerName = cleanName,
            CustomerContact = cleanContact,
            ReservedAt = now,
            ExpiresAt = expiresAt,
            Status = ReservationStatus.Active
        };

        _context.UsedBookReservations.Add(reservation);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        var bookTitle = await _context.UsedBooks
            .AsNoTracking()
            .Where(u => u.Id == usedBookId)
            .Select(u => u.Title)
            .FirstOrDefaultAsync() ?? "Sách cũ";

        return ReservationResult.Ok(
            $"Đã đặt giữ cuốn \"{bookTitle}\" trong 24h (đến {expiresAt:dd/MM/yyyy HH:mm})! Bookstore sẽ liên hệ qua {cleanContact} để xác nhận.",
            reservation);
    }

    /// <summary>
    /// Đóng đơn giữ đang hoạt động khi quản trị viên xác nhận sách đã bán.
    /// </summary>
    public async Task CompleteActiveReservationAsync(int usedBookId)
    {
        var now = DateTime.Now;
        var active = await _context.UsedBookReservations
            .Where(r => r.UsedBookId == usedBookId && r.Status == ReservationStatus.Active)
            .ToListAsync();

        if (!active.Any()) return;

        foreach (var res in active)
        {
            res.Status = ReservationStatus.Completed;
            res.EndedAt = now;
        }

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Hủy đơn giữ đang hoạt động từ phía quản trị viên và trả sách về Còn hàng.
    /// </summary>
    public async Task CancelActiveReservationsByAdminAsync(int usedBookId)
    {
        var now = DateTime.Now;
        var active = await _context.UsedBookReservations
            .Where(r => r.UsedBookId == usedBookId && r.Status == ReservationStatus.Active)
            .ToListAsync();

        foreach (var res in active)
        {
            res.Status = ReservationStatus.Cancelled;
            res.EndedAt = now;
        }

        var book = await _context.UsedBooks.FindAsync(usedBookId);
        if (book != null)
        {
            book.IsReserved = false;
            book.ReservedBy = null;
            book.ReservedAt = null;
        }

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Truy vấn toàn bộ lịch sử đặt giữ sách cũ của học viên hiện tại theo thứ tự mới nhất.
    /// </summary>
    public async Task<List<UsedBookReservation>> GetStudentReservationsAsync(StudentUser student)
    {
        await ReleaseExpiredReservationsAsync();

        var emailLower = (student.Email ?? string.Empty).Trim().ToLowerInvariant();
        var phoneDigits = NormalizePhoneDigits(student.PhoneNumber);

        var candidates = await _context.UsedBookReservations
            .AsNoTracking()
            .Include(r => r.UsedBook)
            .ThenInclude(u => u!.Category)
            .Where(r => r.StudentUserId == student.Id || r.StudentUserId == null)
            .OrderByDescending(r => r.ReservedAt)
            .ToListAsync();

        return candidates
            .Where(r => IsOwnedByStudent(r, student.Id, emailLower, phoneDigits))
            .ToList();
    }

    /// <summary>
    /// Cho phép học viên tự hủy đơn giữ chỗ đang hoạt động (Active) của chính mình và mở bán lại sách.
    /// </summary>
    public async Task<ReservationResult> CancelReservationByStudentAsync(int reservationId, StudentUser student)
    {
        await ReleaseExpiredReservationsAsync();

        var reservation = await _context.UsedBookReservations
            .Include(r => r.UsedBook)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation == null)
        {
            return ReservationResult.Fail("Không tìm thấy đơn đặt giữ này.");
        }

        var emailLower = (student.Email ?? string.Empty).Trim().ToLowerInvariant();
        var phoneDigits = NormalizePhoneDigits(student.PhoneNumber);
        if (!IsOwnedByStudent(reservation, student.Id, emailLower, phoneDigits))
        {
            return ReservationResult.Fail("Bạn không có quyền hủy đơn đặt giữ này.");
        }

        if (reservation.Status != ReservationStatus.Active)
        {
            return ReservationResult.Fail("Đơn đặt giữ này đã kết thúc hoặc hết hạn, không thể hủy lại.");
        }

        reservation.Status = ReservationStatus.Cancelled;
        reservation.EndedAt = DateTime.Now;

        if (reservation.UsedBook != null && !reservation.UsedBook.IsSold)
        {
            reservation.UsedBook.IsReserved = false;
            reservation.UsedBook.ReservedBy = null;
            reservation.UsedBook.ReservedAt = null;
        }

        await _context.SaveChangesAsync();
        return ReservationResult.Ok(
            $"Đã hủy giữ cuốn \"{reservation.UsedBook?.Title ?? "Sách cũ"}\" và mở lại trạng thái Còn hàng.",
            reservation);
    }

    private static bool IsOwnedByStudent(
        UsedBookReservation reservation,
        int studentId,
        string emailLower,
        string phoneDigits)
    {
        if (reservation.StudentUserId.HasValue)
        {
            return reservation.StudentUserId.Value == studentId;
        }

        var contactTrimmed = (reservation.CustomerContact ?? string.Empty).Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(emailLower) && contactTrimmed == emailLower)
        {
            return true;
        }

        if (phoneDigits.Length >= 8)
        {
            var contactDigits = NormalizePhoneDigits(reservation.CustomerContact);
            if (!string.IsNullOrEmpty(contactDigits) && contactDigits == phoneDigits)
            {
                return true;
            }
        }

        return false;
    }

    private static string NormalizePhoneDigits(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        return new string(input.Where(char.IsDigit).ToArray());
    }
}

public sealed record ReservationResult(
    bool Succeeded,
    bool IsNotFound,
    string Message,
    UsedBookReservation? Reservation)
{
    public static ReservationResult Ok(string message, UsedBookReservation reservation) =>
        new(true, false, message, reservation);

    public static ReservationResult Fail(string message) =>
        new(false, false, message, null);

    public static ReservationResult Missing() =>
        new(false, true, string.Empty, null);
}
