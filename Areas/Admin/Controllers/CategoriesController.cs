using System.Text;
using System.Text.RegularExpressions;
using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CategoriesController : Controller
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Include(c => c.Books)
            .Include(c => c.Documents)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Category { DisplayOrder = 1, IconClass = "bi-book" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model)
    {
        if (string.IsNullOrWhiteSpace(model.Slug) && !string.IsNullOrWhiteSpace(model.Name))
        {
            model.Slug = GenerateSlug(model.Name);
            ModelState.Remove(nameof(model.Slug));
        }

        if (string.IsNullOrWhiteSpace(model.IconClass))
        {
            model.IconClass = "bi-book";
            ModelState.Remove(nameof(model.IconClass));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.Slug = GenerateSlug(model.Slug);

        if (await _context.Categories.AnyAsync(c => c.Slug == model.Slug))
        {
            ModelState.AddModelError(nameof(model.Slug), "Slug này đã tồn tại. Vui lòng chọn slug khác.");
            return View(model);
        }

        _context.Categories.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã thêm môn học \"{model.Name}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category model)
    {
        if (id != model.Id) return BadRequest();

        if (string.IsNullOrWhiteSpace(model.Slug) && !string.IsNullOrWhiteSpace(model.Name))
        {
            model.Slug = GenerateSlug(model.Name);
            ModelState.Remove(nameof(model.Slug));
        }

        if (string.IsNullOrWhiteSpace(model.IconClass))
        {
            model.IconClass = "bi-book";
            ModelState.Remove(nameof(model.IconClass));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.Slug = GenerateSlug(model.Slug);

        if (await _context.Categories.AnyAsync(c => c.Slug == model.Slug && c.Id != id))
        {
            ModelState.AddModelError(nameof(model.Slug), "Slug này đã được dùng bởi môn học khác.");
            return View(model);
        }

        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật môn học \"{model.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();

        var bookCount = await _context.Books.CountAsync(b => b.CategoryId == id);
        var docCount = await _context.Documents.CountAsync(d => d.CategoryId == id);
        var usedBookCount = await _context.UsedBooks.CountAsync(u => u.CategoryId == id);

        if (bookCount > 0 || docCount > 0 || usedBookCount > 0)
        {
            TempData["Error"] = $"Không thể xóa môn học \"{category.Name}\" vì đang có {bookCount} sách, {docCount} tài liệu và {usedBookCount} sách cũ liên kết. Vui lòng chuyển hoặc xóa chúng trước.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã xóa môn học \"{category.Name}\".";
        return RedirectToAction(nameof(Index));
    }

    private static string GenerateSlug(string input)
    {
        var normalized = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in normalized)
        {
            var category = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category != System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch == 'đ' ? 'd' : ch);
            }
        }
        var clean = sb.ToString().Normalize(NormalizationForm.FormC);
        clean = Regex.Replace(clean, @"[^a-z0-9\s-]", "");
        clean = Regex.Replace(clean, @"\s+", "-").Trim('-');
        return string.IsNullOrWhiteSpace(clean) ? Guid.NewGuid().ToString("n")[..8] : clean;
    }
}
