using Bookstore2k9.Models;

namespace Bookstore2k9.Models.ViewModels;

public class DocumentListViewModel
{
    public List<Document> Documents { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<string> FileTypes { get; set; } = new();
    public int? CategoryId { get; set; }
    public string? FileType { get; set; }
    public string? Keyword { get; set; }
}
