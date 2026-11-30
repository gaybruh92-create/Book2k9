using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookstore2k9.Models;

/// <summary>
/// Sách luyện thi THPT dành cho học sinh 2k9.
/// </summary>
public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sách")]
    [StringLength(200)]
    [Display(Name = "Tên sách")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tác giả / thầy cô biên soạn")]
    [StringLength(120)]
    [Display(Name = "Tác giả / Thầy cô")]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập nhà xuất bản")]
    [StringLength(120)]
    [Display(Name = "Nhà xuất bản")]
    public string Publisher { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mô tả chi tiết sách")]
    [Display(Name = "Mô tả chi tiết")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mức điểm mục tiêu")]
    [StringLength(80)]
    [Display(Name = "Mục tiêu điểm")]
    public string TargetLevel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập giá bìa")]
    [Range(0, 10000000, ErrorMessage = "Giá bìa không hợp lệ")]
    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá bìa")]
    public decimal OriginalPrice { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập giá ưu đãi")]
    [Range(0, 10000000, ErrorMessage = "Giá ưu đãi không hợp lệ")]
    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá ưu đãi")]
    public decimal SalePrice { get; set; }

    [StringLength(500)]
    [Display(Name = "Ảnh bìa")]
    public string ImageUrl { get; set; } = "/images/placeholder-book.svg";

    [Required(ErrorMessage = "Vui lòng nhập link đặt mua (Shopee / TikTok Shop)")]
    [StringLength(500)]
    [Display(Name = "Link đặt mua")]
    public string AffiliateUrl { get; set; } = string.Empty;

    [Display(Name = "Sách nổi bật")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Đang hiển thị")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Vui lòng chọn môn học")]
    [Display(Name = "Môn học")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<Document> RecommendedDocuments { get; set; } = new List<Document>();
}
