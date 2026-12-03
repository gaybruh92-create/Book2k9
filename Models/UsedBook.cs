using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookstore2k9.Models;

/// <summary>
/// Sách luyện thi cũ được pass lại giá rẻ cho học sinh 2k9.
/// </summary>
public class UsedBook
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sách cũ")]
    [StringLength(200)]
    [Display(Name = "Tên sách")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn môn học")]
    [Display(Name = "Môn học")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tình trạng sách")]
    [StringLength(120)]
    [Display(Name = "Tình trạng sách")]
    public string Condition { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập giá bìa")]
    [Range(0, 10000000, ErrorMessage = "Giá bìa không hợp lệ")]
    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá bìa")]
    public decimal OriginalPrice { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập giá pass lại")]
    [Range(0, 10000000, ErrorMessage = "Giá pass lại không hợp lệ")]
    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá pass lại")]
    public decimal SalePrice { get; set; }

    [StringLength(500)]
    [Display(Name = "Ảnh bìa / ảnh chụp thật")]
    public string ImageUrl { get; set; } = "/images/placeholder-book.svg";

    [Required(ErrorMessage = "Vui lòng nhập mô tả tình trạng chi tiết")]
    [Display(Name = "Mô tả chi tiết")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập link Zalo hoặc Facebook liên hệ")]
    [StringLength(500)]
    [Display(Name = "Link liên hệ (Zalo/FB)")]
    public string ContactLink { get; set; } = string.Empty;

    [Display(Name = "Đã bán")]
    public bool IsSold { get; set; }

    [Display(Name = "Ngày đăng")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
