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
    public string SiteName { get; set; } = "Bookstore 2k9";

    [StringLength(250)]
    public string Tagline { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [StringLength(30)]
    public string Hotline { get; set; } = string.Empty;

    [StringLength(300)]
    public string ZaloUrl { get; set; } = string.Empty;

    [StringLength(300)]
    public string FanpageUrl { get; set; } = string.Empty;

    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [StringLength(200)]
    public string HeroTitle { get; set; } = string.Empty;

    [StringLength(500)]
    public string HeroSubtitle { get; set; } = string.Empty;
}
