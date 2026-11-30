using Bookstore2k9.Models;

namespace Bookstore2k9.Models.ViewModels;

public class HomeViewModel
{
    public SiteSetting SiteSetting { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Book> FeaturedBooks { get; set; } = new();
    public List<Document> LatestDocuments { get; set; } = new();
    public int TotalBooks { get; set; }
    public int TotalDocuments { get; set; }
    public int TotalDownloads { get; set; }
}
