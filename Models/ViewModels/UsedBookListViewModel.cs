using Bookstore2k9.Models;

namespace Bookstore2k9.Models.ViewModels;

public class UsedBookListViewModel
{
    public List<UsedBook> UsedBooks { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public int? CategoryId { get; set; }
    public string? Status { get; set; }
    public string? Keyword { get; set; }
    public string? QuickFilter { get; set; }
}
