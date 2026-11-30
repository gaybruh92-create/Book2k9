using Bookstore2k9.Data;
using Bookstore2k9.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Controllers;

public class BooksController : Controller
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? categoryId, string? targetLevel, string? keyword, string? sort = "newest")
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

        var targetLevels = await _context.Books
            .AsNoTracking()
            .Where(b => b.IsActive && !string.IsNullOrEmpty(b.TargetLevel))
            .Select(b => b.TargetLevel)
            .Distinct()
            .OrderBy(t => t)
            .ToListAsync();

        var query = _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Where(b => b.IsActive);

        if (categoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(targetLevel))
        {
            query = query.Where(b => b.TargetLevel == targetLevel);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(b =>
                b.Title.Contains(kw) ||
                b.Author.Contains(kw) ||
                b.Publisher.Contains(kw) ||
                b.Description.Contains(kw));
        }

        query = sort switch
        {
            "featured" => query.OrderByDescending(b => b.IsFeatured).ThenByDescending(b => b.CreatedAt),
            "price_asc" => query.OrderBy(b => b.SalePrice),
            "price_desc" => query.OrderByDescending(b => b.SalePrice),
            _ => query.OrderByDescending(b => b.CreatedAt)
        };

        var vm = new BookListViewModel
        {
            Books = await query.ToListAsync(),
            Categories = categories,
            TargetLevels = targetLevels,
            CategoryId = categoryId,
            TargetLevel = targetLevel,
            Keyword = keyword,
            Sort = sort
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id && b.IsActive);

        if (book == null)
        {
            return NotFound();
        }

        var relatedBooks = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Where(b => b.IsActive && b.CategoryId == book.CategoryId && b.Id != book.Id)
            .OrderByDescending(b => b.IsFeatured)
            .ThenByDescending(b => b.CreatedAt)
            .Take(4)
            .ToListAsync();

        var relatedDocuments = await _context.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Where(d => d.IsActive && (d.RecommendedBookId == book.Id || d.CategoryId == book.CategoryId))
            .OrderByDescending(d => d.RecommendedBookId == book.Id)
            .ThenByDescending(d => d.DownloadCount)
            .Take(4)
            .ToListAsync();

        var vm = new BookDetailViewModel
        {
            Book = book,
            RelatedBooks = relatedBooks,
            RelatedDocuments = relatedDocuments
        };

        return View(vm);
    }
}
