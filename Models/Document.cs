using System.ComponentModel.DataAnnotations;

namespace Bookstore2k9.Models;

/// <summary>
/// Tài liệu PDF ôn thi THPT miễn phí.
/// </summary>
public class Document
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề tài liệu")]
    [StringLength(200)]
    [Display(Name = "Tên tài liệu")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mô tả tài liệu")]
    [Display(Name = "Mô tả")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn loại tài liệu")]
    [StringLength(60)]
    [Display(Name = "Loại tài liệu")]
    public string FileType { get; set; } = "PDF";

    [Required(ErrorMessage = "Vui lòng nhập link Google Drive")]
    [StringLength(500)]
    [Display(Name = "Link Google Drive")]
    public string DriveUrl { get; set; } = string.Empty;

    [Display(Name = "Lượt tải")]
    public int DownloadCount { get; set; }

    [Display(Name = "Đang hiển thị")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Vui lòng chọn môn học")]
    [Display(Name = "Môn học")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [Display(Name = "Sách gợi ý đi kèm")]
    public int? RecommendedBookId { get; set; }

    public Book? RecommendedBook { get; set; }
}
