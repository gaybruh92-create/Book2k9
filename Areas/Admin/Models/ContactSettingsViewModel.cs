using System.ComponentModel.DataAnnotations;
using Bookstore2k9.Models;

namespace Bookstore2k9.Areas.Admin.Models;

/// <summary>
/// ViewModel chỉnh sửa thông tin liên hệ và ảnh mã QR trong khu vực Admin.
/// </summary>
public class ContactSettingsViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tiêu đề khối liên hệ.")]
    [StringLength(150)]
    [Display(Name = "Tiêu đề khối liên hệ")]
    public string ContactTitle { get; set; } = "Liên hệ tư vấn 2k9";

    [Required(ErrorMessage = "Vui lòng nhập SĐT / Hotline liên hệ.")]
    [StringLength(30)]
    [Display(Name = "Hotline / SĐT Zalo cá nhân")]
    public string Hotline { get; set; } = "0981498710";

    [Required(ErrorMessage = "Vui lòng nhập Email liên hệ.")]
    [EmailAddress(ErrorMessage = "Email liên hệ không đúng định dạng.")]
    [StringLength(120)]
    [Display(Name = "Email liên hệ")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ cá nhân / khu vực.")]
    [StringLength(250)]
    [Display(Name = "Địa chỉ cá nhân / khu vực")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập link Zalo.")]
    [StringLength(300)]
    [Display(Name = "Link Zalo (vd: https://zalo.me/0981498710)")]
    public string ZaloUrl { get; set; } = "https://zalo.me/0981498710";

    [Required(ErrorMessage = "Vui lòng nhập link Facebook.")]
    [StringLength(300)]
    [Display(Name = "Link Facebook cá nhân / Fanpage")]
    public string FacebookUrl { get; set; } = string.Empty;

    public string? ZaloQrImageUrl { get; set; }
    public string? FacebookQrImageUrl { get; set; }

    [Display(Name = "Xóa mã QR Zalo hiện tại")]
    public bool RemoveZaloQr { get; set; }

    [Display(Name = "Xóa mã QR Facebook hiện tại")]
    public bool RemoveFacebookQr { get; set; }

    public static ContactSettingsViewModel FromEntity(SiteSetting setting)
    {
        return new ContactSettingsViewModel
        {
            ContactTitle = string.IsNullOrWhiteSpace(setting.ContactTitle) ? "Liên hệ tư vấn 2k9" : setting.ContactTitle,
            Hotline = setting.Hotline,
            Email = setting.Email,
            Address = setting.Address,
            ZaloUrl = setting.ZaloUrl,
            FacebookUrl = !string.IsNullOrWhiteSpace(setting.FacebookUrl) ? setting.FacebookUrl : setting.FanpageUrl,
            ZaloQrImageUrl = setting.ZaloQrImageUrl,
            FacebookQrImageUrl = setting.FacebookQrImageUrl
        };
    }
}
