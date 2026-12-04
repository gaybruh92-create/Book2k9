using System.Diagnostics;
using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Bookstore2k9.Models.ViewModels;
using Bookstore2k9.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly SiteInfoService _siteInfo;

    public HomeController(AppDbContext context, SiteInfoService siteInfo)
    {
        _context = context;
        _siteInfo = siteInfo;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _siteInfo.GetCategoriesAsync();
        var setting = await _siteInfo.GetSettingsAsync();

        var featuredBooks = await _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.PreviewPages)
            .Where(b => b.IsActive && b.IsFeatured)
            .OrderByDescending(b => b.CreatedAt)
            .Take(8)
            .ToListAsync();

        if (!featuredBooks.Any())
        {
            featuredBooks = await _context.Books
                .AsNoTracking()
                .Include(b => b.Category)
                .Include(b => b.PreviewPages)
                .Where(b => b.IsActive)
                .OrderByDescending(b => b.CreatedAt)
                .Take(8)
                .ToListAsync();
        }

        var latestDocuments = await _context.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.RecommendedBook)
            .Where(d => d.IsActive)
            .OrderByDescending(d => d.CreatedAt)
            .Take(8)
            .ToListAsync();

        var vm = new HomeViewModel
        {
            SiteSetting = setting,
            Categories = categories,
            FeaturedBooks = featuredBooks,
            LatestDocuments = latestDocuments,
            TotalBooks = await _context.Books.CountAsync(b => b.IsActive),
            TotalDocuments = await _context.Documents.CountAsync(d => d.IsActive),
            TotalDownloads = await _context.Documents.Where(d => d.IsActive).SumAsync(d => (int?)d.DownloadCount) ?? 0
        };

        return View(vm);
    }

    public async Task<IActionResult> About()
    {
        var setting = await _siteInfo.GetSettingsAsync();
        var categories = await _siteInfo.GetCategoriesAsync();
        ViewBag.Categories = categories;
        return View(setting);
    }

    public async Task<IActionResult> Search(string? q)
    {
        var keyword = q?.Trim() ?? string.Empty;
        ViewBag.Keyword = keyword;

        var booksQuery = _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.PreviewPages)
            .Where(b => b.IsActive);

        var docsQuery = _context.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.RecommendedBook)
            .Where(d => d.IsActive);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            booksQuery = booksQuery.Where(b =>
                b.Title.Contains(keyword) ||
                b.Author.Contains(keyword) ||
                b.Publisher.Contains(keyword) ||
                b.TargetLevel.Contains(keyword) ||
                (b.Category != null && b.Category.Name.Contains(keyword)));

            docsQuery = docsQuery.Where(d =>
                d.Title.Contains(keyword) ||
                d.Description.Contains(keyword) ||
                d.FileType.Contains(keyword) ||
                (d.Category != null && d.Category.Name.Contains(keyword)));
        }

        ViewBag.Books = await booksQuery.OrderByDescending(b => b.IsFeatured).ThenByDescending(b => b.CreatedAt).ToListAsync();
        ViewBag.Documents = await docsQuery.OrderByDescending(d => d.DownloadCount).ToListAsync();

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
