using System.ComponentModel.DataAnnotations;
using Bookstore2k9.Models;

namespace Bookstore2k9.Areas.Admin.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
    [Display(Name = "Tên đăng nhập")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class DashboardViewModel
{
    public int TotalCategories { get; set; }
    public int ActiveBooksCount { get; set; }
    public int TotalBooksCount { get; set; }
    public int TotalDocumentsCount { get; set; }
    public int TotalDownloads { get; set; }
    public List<Book> RecentBooks { get; set; } = new();
    public List<Document> RecentDocuments { get; set; } = new();
}
