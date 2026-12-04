using System.ComponentModel.DataAnnotations;

namespace Bookstore2k9.Models;

/// <summary>
/// Cấu hình thông tin website, liên hệ hỗ trợ học sinh 2k9.
/// </summary>
public class SiteSetting
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string SiteName { get; set; } = "Bookstore";

    [StringLength(250)]
    public string Tagline { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [StringLength(150)]
    [Display(Name = "Tiêu đề khối liên hệ")]
    public string ContactTitle { get; set; } = "Liên hệ tư vấn 2k9";

    [StringLength(30)]
    [Display(Name = "Hotline / SĐT Zalo")]
    public string Hotline { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Link Zalo")]
    public string ZaloUrl { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Ảnh mã QR Zalo")]
    public string? ZaloQrImageUrl { get; set; }

    [StringLength(300)]
    [Display(Name = "Link Facebook")]
    public string FacebookUrl { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Ảnh mã QR Facebook")]
    public string? FacebookQrImageUrl { get; set; }

    [StringLength(300)]
    public string FanpageUrl { get; set; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Email liên hệ")]
    public string Email { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Địa chỉ")]
    public string Address { get; set; } = string.Empty;

    [StringLength(200)]
    public string HeroTitle { get; set; } = string.Empty;

    [StringLength(500)]
    public string HeroSubtitle { get; set; } = string.Empty;
}
