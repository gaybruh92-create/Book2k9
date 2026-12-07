using System.ComponentModel.DataAnnotations;
using Bookstore2k9.Models;

namespace Bookstore2k9.Models.ViewModels;

public class StudentLoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ghi nhớ đăng nhập")]
    public bool RememberMe { get; set; } = true;

    public string? ReturnUrl { get; set; }
}

public class StudentRegisterViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [StringLength(120)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Số điện thoại / Zalo")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp")]
    [DataType(DataType.Password)]
    [Display(Name = "Nhập lại mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class StudentAuthPageViewModel
{
    public StudentLoginViewModel Login { get; set; } = new();
    public StudentRegisterViewModel Register { get; set; } = new();
    public string ActiveTab { get; set; } = "login";
    public bool GoogleConfigured { get; set; }
    public bool FacebookConfigured { get; set; }
    public string? ReturnUrl { get; set; }
}

public class SavedBookToggleRequest
{
    public int BookId { get; set; }
    public int ItemId { get; set; }
    public string ItemType { get; set; } = "book";
}

public class SyncSavedBooksRequest
{
    public List<int> BookIds { get; set; } = new();
    public List<int> UsedBookIds { get; set; } = new();
}

/// <summary>
/// Mục sách quan tâm hợp nhất cho cả Sách luyện thi và Sách cũ Pass rẻ.
/// </summary>
public class WishlistItemDto
{
    public string ItemKey { get; set; } = string.Empty;
    public string ItemType { get; set; } = "book";
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string SalePrice { get; set; } = string.Empty;
    public string? OriginalPrice { get; set; }
    public string ImageUrl { get; set; } = "/images/placeholder-book.svg";
    public string Url { get; set; } = string.Empty;
    public string AffiliateUrl { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;
    public bool IsUnavailable { get; set; }
    public DateTime SavedAt { get; set; }
}

public class StudentSavedBooksPageViewModel
{
    public StudentUser Student { get; set; } = new();
    public List<WishlistItemDto> BookItems { get; set; } = new();
    public List<WishlistItemDto> UsedBookItems { get; set; } = new();
    public int TotalCount => BookItems.Count + UsedBookItems.Count;
}
