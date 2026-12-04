using System.Text.RegularExpressions;
using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Bookstore2k9.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Controllers;

public class BooksController : Controller
{
    private readonly AppDbContext _context;

    private static readonly Dictionary<string, (string Label, string[] Slugs, string[] ExactNames)> ExamCombos =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["A00"] = ("Khối A00 (Toán-Lý-Hóa)", ["toan", "vat-li", "vat-ly", "hoa-hoc"], ["toán", "vật lí", "vật lý", "hóa học"]),
            ["A01"] = ("Khối A01 (Toán-Lý-Anh)", ["toan", "vat-li", "vat-ly", "tieng-anh"], ["toán", "vật lí", "vật lý", "tiếng anh"]),
            ["B00"] = ("Khối B00 (Toán-Hóa-Sinh)", ["toan", "hoa-hoc", "sinh-hoc"], ["toán", "hóa học", "sinh học"]),
            ["D01"] = ("Khối D01 (Toán-Văn-Anh)", ["toan", "ngu-van", "van", "tieng-anh"], ["toán", "ngữ văn", "văn", "tiếng anh"]),
            ["C00"] = ("Khối C00 (Văn-Sử-Địa)", ["ngu-van", "van", "lich-su", "dia-li", "dia-ly"], ["ngữ văn", "văn", "lịch sử", "địa lí", "địa lý"])
        };

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        int? categoryId,
        string? targetLevel,
        string? keyword,
        string? sort = "newest",
        string? quickFilter = null,
        string? khoi = null,
        decimal? maxBudget = null)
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
            .Include(b => b.PreviewPages)
            .Where(b => b.IsActive);

        List<int>? comboCategoryIds = null;
        string? comboLabel = null;
        string? normalizedKhoi = null;

        if (!string.IsNullOrWhiteSpace(khoi) && ExamCombos.TryGetValue(khoi.Trim(), out var comboInfo))
        {
            normalizedKhoi = khoi.Trim().ToUpperInvariant();
            comboLabel = comboInfo.Label;
            comboCategoryIds = categories
                .Where(c =>
                    comboInfo.Slugs.Contains(c.Slug.ToLowerInvariant()) ||
                    comboInfo.ExactNames.Contains(c.Name.Trim().ToLowerInvariant()))
                .Select(c => c.Id)
                .ToList();

            query = query.Where(b => comboCategoryIds.Contains(b.CategoryId));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(targetLevel))
        {
            query = query.Where(b => b.TargetLevel == targetLevel);
        }

        if (!string.IsNullOrWhiteSpace(quickFilter))
        {
            query = quickFilter switch
            {
                "featured" => query.Where(b => b.IsFeatured),
                "foundation" => query.Where(b => b.TargetLevel.Contains("gốc") || b.TargetLevel.Contains("Mất gốc")),
                "advanced" => query.Where(b => b.TargetLevel.Contains("9+") || b.TargetLevel.Contains("Vận dụng cao")),
                "under150k" => query.Where(b => b.SalePrice < 150000),
                _ => query
            };
        }

        if (maxBudget.HasValue && maxBudget.Value > 0)
        {
            query = query.Where(b => b.SalePrice <= maxBudget.Value);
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

        var books = await query.ToListAsync();

        var budgetBundle = new List<Book>();
        var cheaperUsedBooks = new List<UsedBook>();

        if (maxBudget.HasValue && maxBudget.Value > 0)
        {
            budgetBundle = BuildBudgetBundle(books, maxBudget.Value);

            var usedQuery = _context.UsedBooks
                .AsNoTracking()
                .Include(u => u.Category)
                .Where(u => !u.IsSold && !u.IsReserved && u.SalePrice <= maxBudget.Value);

            if (categoryId.HasValue)
            {
                usedQuery = usedQuery.Where(u => u.CategoryId == categoryId.Value);
            }
            else if (comboCategoryIds != null)
            {
                usedQuery = usedQuery.Where(u => comboCategoryIds.Contains(u.CategoryId));
            }

            cheaperUsedBooks = await usedQuery
                .OrderBy(u => u.SalePrice)
                .Take(4)
                .ToListAsync();
        }

        var vm = new BookListViewModel
        {
            Books = books,
            Categories = categories,
            TargetLevels = targetLevels,
            CategoryId = categoryId,
            TargetLevel = targetLevel,
            Keyword = keyword,
            Sort = sort,
            QuickFilter = quickFilter,
            Khoi = normalizedKhoi,
            ComboLabel = comboLabel,
            MaxBudget = maxBudget,
            TotalComboPrice = books.Sum(b => b.SalePrice),
            BudgetBundle = budgetBundle,
            CheaperUsedBooks = cheaperUsedBooks
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.PreviewPages.OrderBy(p => p.PageOrder))
            .FirstOrDefaultAsync(b => b.Id == id && b.IsActive);

        if (book == null)
        {
            return NotFound();
        }

        var relatedBooks = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.PreviewPages)
            .Where(b => b.IsActive && b.CategoryId == book.CategoryId && b.Id != book.Id)
            .OrderByDescending(b => b.IsFeatured)
            .ThenByDescending(b => b.CreatedAt)
            .Take(4)
            .ToListAsync();

        var linkedDocuments = await _context.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Where(d => d.IsActive && d.RecommendedBookId == book.Id)
            .OrderByDescending(d => d.DownloadCount)
            .ToListAsync();

        var relatedDocuments = await _context.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Where(d => d.IsActive && d.CategoryId == book.CategoryId && d.RecommendedBookId != book.Id)
            .OrderByDescending(d => d.DownloadCount)
            .Take(4)
            .ToListAsync();

        var usedCandidates = await _context.UsedBooks
            .AsNoTracking()
            .Where(u => !u.IsSold && !u.IsReserved && u.CategoryId == book.CategoryId)
            .OrderBy(u => u.SalePrice)
            .ToListAsync();

        var matchingUsedBook = FindBestMatchingUsedBook(book, usedCandidates);

        var vm = new BookDetailViewModel
        {
            Book = book,
            RelatedBooks = relatedBooks,
            LinkedDocuments = linkedDocuments,
            RelatedDocuments = relatedDocuments,
            MatchingUsedBook = matchingUsedBook
        };

        return View(vm);
    }

    private static List<Book> BuildBudgetBundle(List<Book> books, decimal maxBudget)
    {
        var bundle = new List<Book>();
        var usedCategoryIds = new HashSet<int>();
        decimal remaining = maxBudget;

        // Ưu tiên chọn đa dạng môn học trước trong tầm ngân sách
        foreach (var book in books.OrderBy(b => b.SalePrice))
        {
            if (!usedCategoryIds.Contains(book.CategoryId) && book.SalePrice <= remaining)
            {
                bundle.Add(book);
                usedCategoryIds.Add(book.CategoryId);
                remaining -= book.SalePrice;
            }
        }

        foreach (var book in books.OrderBy(b => b.SalePrice))
        {
            if (!bundle.Contains(book) && book.SalePrice <= remaining)
            {
                bundle.Add(book);
                remaining -= book.SalePrice;
            }
        }

        return bundle;
    }

    private static UsedBook? FindBestMatchingUsedBook(Book book, List<UsedBook> candidates)
    {
        if (!candidates.Any()) return null;

        var bookTokens = TokenizeTitle(book.Title);
        if (bookTokens.Count == 0) return null;

        UsedBook? bestMatch = null;
        var bestScore = 0;

        foreach (var candidate in candidates)
        {
            var candidateTokens = TokenizeTitle(candidate.Title);
            var overlap = bookTokens.Intersect(candidateTokens).Count();
            if (overlap >= 3 && overlap > bestScore)
            {
                bestScore = overlap;
                bestMatch = candidate;
            }
        }

        return bestMatch;
    }

    private static HashSet<string> TokenizeTitle(string title)
    {
        var lower = title.ToLowerInvariant();
        var cleaned = Regex.Replace(lower, @"[^\p{L}\p{N}\s]+", " ");
        var stopWords = new HashSet<string> { "thpt", "sách", "cũ", "tập", "mới", "cho", "của", "và", "theo", "2k9", "bản", "đẹp", "pass", "giá" };

        return cleaned
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length >= 2 && !stopWords.Contains(w))
            .ToHashSet();
    }
}
