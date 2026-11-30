using Bookstore2k9.Areas.Admin.Models;
using Bookstore2k9.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            TotalCategories = await _context.Categories.CountAsync(),
            ActiveBooksCount = await _context.Books.CountAsync(b => b.IsActive),
            TotalBooksCount = await _context.Books.CountAsync(),
            TotalDocumentsCount = await _context.Documents.CountAsync(),
            TotalDownloads = await _context.Documents.SumAsync(d => (int?)d.DownloadCount) ?? 0,
            RecentBooks = await _context.Books
                .AsNoTracking()
                .Include(b => b.Category)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToListAsync(),
            RecentDocuments = await _context.Documents
                .AsNoTracking()
                .Include(d => d.Category)
                .Include(d => d.RecommendedBook)
                .OrderByDescending(d => d.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(vm);
    }
}
