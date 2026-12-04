using System.ComponentModel.DataAnnotations;

namespace Bookstore2k9.Models;

/// <summary>
/// Ảnh trang đọc thử nội dung sách luyện thi.
/// </summary>
public class BookPreviewPage
{
    public int Id { get; set; }

    [Required]
    public int BookId { get; set; }

    public Book? Book { get; set; }

    [Required]
    [StringLength(500)]
    [Display(Name = "Đường dẫn ảnh trang đọc thử")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Thứ tự trang")]
    public int PageOrder { get; set; }

    [StringLength(200)]
    [Display(Name = "Chú thích trang")]
    public string Caption { get; set; } = string.Empty;
}
