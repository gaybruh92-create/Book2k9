using System.ComponentModel.DataAnnotations;

namespace Bookstore2k9.Models;

/// <summary>
/// Các trạng thái vòng đời chuẩn của đơn đặt giữ sách cũ 24h.
/// </summary>
public static class ReservationStatus
{
    public const string Active = "Active";
    public const string Expired = "Expired";
    public const string Cancelled = "Cancelled";
    public const string Completed = "Completed";
}

/// <summary>
/// Lịch sử đặt giữ quyền ưu tiên mua sách cũ trong thời hạn 24 giờ.
/// </summary>
public class UsedBookReservation
{
    public int Id { get; set; }

    public int UsedBookId { get; set; }
    public UsedBook? UsedBook { get; set; }

    public int? StudentUserId { get; set; }
    public StudentUser? StudentUser { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [StringLength(70)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập SĐT hoặc Zalo liên hệ")]
    [StringLength(60)]
    public string CustomerContact { get; set; } = string.Empty;

    public DateTime ReservedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = ReservationStatus.Active;

    public DateTime? EndedAt { get; set; }
}
