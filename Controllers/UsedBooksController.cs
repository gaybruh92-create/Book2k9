using Bookstore2k9.Data;
using Bookstore2k9.Models.ViewModels;
using Bookstore2k9.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Controllers;

public class UsedBooksController : Controller
{
    private readonly AppDbContext _context;
    private readonly StudentAuthService _studentAuth;
    private readonly UsedBookReservationService _reservationService;

    public UsedBooksController(
        AppDbContext context,
        StudentAuthService studentAuth,
        UsedBookReservationService reservationService)
    {
        _context = context;
        _studentAuth = studentAuth;
        _reservationService = reservationService;
    }

    public async Task<IActionResult> Index(int? categoryId, string? status, string? keyword, string? quickFilter = null)
    {
        await _reservationService.ReleaseExpiredReservationsAsync();

        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

        var query = _context.UsedBooks
            .AsNoTracking()
            .Include(u => u.Category)
            .Include(u => u.RelatedBook)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(u => u.CategoryId == categoryId.Value);
        }

        query = status switch
        {
            "available" => query.Where(u => !u.IsSold && !u.IsReserved),
            "reserved" => query.Where(u => !u.IsSold && u.IsReserved),
            "sold" => query.Where(u => u.IsSold),
            _ => query
        };

        if (!string.IsNullOrWhiteSpace(quickFilter))
        {
            query = quickFilter switch
            {
                "available" => query.Where(u => !u.IsSold && !u.IsReserved),
                "clean" => query.Where(u =>
                    u.WritingLevel.Contains("Chưa viết") ||
                    u.WritingLevel.Contains("Sạch 98") ||
                    u.WritingLevel.Contains("Sạch 100") ||
                    u.Condition.Contains("Không viết") ||
                    u.Condition.Contains("Sạch như mới")),
                "hasnote" => query.Where(u =>
                    !string.IsNullOrEmpty(u.BonusNote) ||
                    u.WritingLevel.Contains("highlight") ||
                    u.WritingLevel.Contains("bút chì") ||
                    u.Condition.Contains("ghi chú")),
                "under80k" => query.Where(u => u.SalePrice < 80000),
                _ => query
            };
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(u =>
                u.Title.Contains(kw) ||
                u.Condition.Contains(kw) ||
                u.CoverCondition.Contains(kw) ||
                u.WritingLevel.Contains(kw) ||
                u.Description.Contains(kw));
        }

        var vm = new UsedBookListViewModel
        {
            UsedBooks = await query
                .OrderBy(u => u.IsSold)
                .ThenBy(u => u.IsReserved)
                .ThenByDescending(u => u.CreatedAt)
                .ToListAsync(),
            Categories = categories,
            CategoryId = categoryId,
            Status = status,
            Keyword = keyword,
            QuickFilter = quickFilter
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        await _reservationService.ReleaseExpiredReservationsAsync(id);

        var usedBook = await _context.UsedBooks
            .AsNoTracking()
            .Include(u => u.Category)
            .Include(u => u.RelatedBook)
            .ThenInclude(b => b!.Category)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usedBook == null)
        {
            return NotFound();
        }

        return View(usedBook);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserve(int id, string customerName, string customerContact)
    {
        var currentStudent = await _studentAuth.GetCurrentStudentAsync(HttpContext);
        var result = await _reservationService.ReserveAsync(id, customerName, customerContact, currentStudent);

        if (result.IsNotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Message;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }
}
