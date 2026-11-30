using Bookstore2k9.Data;
using Bookstore2k9.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Controllers;

public class DocumentsController : Controller
{
    private readonly AppDbContext _context;

    public DocumentsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? categoryId, string? fileType, string? keyword)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

        var fileTypes = await _context.Documents
            .AsNoTracking()
            .Where(d => d.IsActive && !string.IsNullOrEmpty(d.FileType))
            .Select(d => d.FileType)
            .Distinct()
            .OrderBy(t => t)
            .ToListAsync();

        var query = _context.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.RecommendedBook)
            .Where(d => d.IsActive);

        if (categoryId.HasValue)
        {
            query = query.Where(d => d.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(fileType))
        {
            query = query.Where(d => d.FileType == fileType);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(d => d.Title.Contains(kw) || d.Description.Contains(kw));
        }

        var vm = new DocumentListViewModel
        {
            Documents = await query.OrderByDescending(d => d.CreatedAt).ToListAsync(),
            Categories = categories,
            FileTypes = fileTypes,
            CategoryId = categoryId,
            FileType = fileType,
            Keyword = keyword
        };

        return View(vm);
    }

    public async Task<IActionResult> Download(int id)
    {
        var doc = await _context.Documents.FirstOrDefaultAsync(d => d.Id == id && d.IsActive);
        if (doc == null || string.IsNullOrWhiteSpace(doc.DriveUrl))
        {
            return NotFound();
        }

        doc.DownloadCount += 1;
        await _context.SaveChangesAsync();

        return Redirect(doc.DriveUrl);
    }
}
