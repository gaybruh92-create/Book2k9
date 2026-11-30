using Bookstore2k9.Models;

namespace Bookstore2k9.Models.ViewModels;

public class BookListViewModel
{
    public List<Book> Books { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<string> TargetLevels { get; set; } = new();
    public int? CategoryId { get; set; }
    public string? TargetLevel { get; set; }
    public string? Keyword { get; set; }
    public string? Sort { get; set; }
}
