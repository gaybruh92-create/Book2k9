using System.ComponentModel.DataAnnotations;

namespace Bookstore2k9.Models;

/// <summary>
/// Môn học ôn thi THPT cho học sinh 2k9.
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên môn học")]
    [StringLength(100)]
    [Display(Name = "Tên môn học")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập đường dẫn (slug)")]
    [StringLength(120)]
    [Display(Name = "Slug")]
    public string Slug { get; set; } = string.Empty;

    [StringLength(80)]
    [Display(Name = "Icon Bootstrap")]
    public string IconClass { get; set; } = "bi-book";

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
    public ICollection<UsedBook> UsedBooks { get; set; } = new List<UsedBook>();
}
