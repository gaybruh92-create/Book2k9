using System.ComponentModel.DataAnnotations;

namespace Bookstore2k9.Models;

/// <summary>
/// Tài khoản học viên 2k9 (hỗ trợ Local, Google, Facebook).
/// </summary>
public class StudentUser
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [StringLength(120)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [StringLength(300)]
    public string? PasswordHash { get; set; }

    [StringLength(500)]
    public string? AvatarUrl { get; set; }

    [Required]
    [StringLength(30)]
    public string Provider { get; set; } = "Local";

    [StringLength(200)]
    public string? ProviderId { get; set; }

    [StringLength(30)]
    [Display(Name = "Số điện thoại / Zalo")]
    public string? PhoneNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<SavedBook> SavedBooks { get; set; } = new List<SavedBook>();
    public ICollection<SavedUsedBook> SavedUsedBooks { get; set; } = new List<SavedUsedBook>();
    public ICollection<UsedBookReservation> Reservations { get; set; } = new List<UsedBookReservation>();
}
