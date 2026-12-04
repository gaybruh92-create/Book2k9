using Bookstore2k9.Models;

namespace Bookstore2k9.Models.ViewModels;

public class BookDetailViewModel
{
    public Book Book { get; set; } = new();
    public List<Book> RelatedBooks { get; set; } = new();
    public List<Document> LinkedDocuments { get; set; } = new();
    public List<Document> RelatedDocuments { get; set; } = new();
    public UsedBook? MatchingUsedBook { get; set; }
}
