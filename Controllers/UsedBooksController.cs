using Bookstore2k9.Data;
using Bookstore2k9.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Controllers;

public class UsedBooksController : Controller
{
    private readonly AppDbContext _context;

    public UsedBooksController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? categoryId, string? status, string? keyword)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

        var query = _context.UsedBooks
            .AsNoTracking()
            .Include(u => u.Category)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(u => u.CategoryId == categoryId.Value);
        }

        if (status == "available")
        {
            query = query.Where(u => !u.IsSold);
        }
        else if (status == "sold")
        {
            query = query.Where(u => u.IsSold);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(u =>
                u.Title.Contains(kw) ||
                u.Condition.Contains(kw) ||
                u.Description.Contains(kw));
        }

        var vm = new UsedBookListViewModel
        {
            UsedBooks = await query
                .OrderBy(u => u.IsSold)
                .ThenByDescending(u => u.CreatedAt)
                .ToListAsync(),
            Categories = categories,
            CategoryId = categoryId,
            Status = status,
            Keyword = keyword
        };

        return View(vm);
    }
}
