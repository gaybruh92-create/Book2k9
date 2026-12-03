using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class UsedBooksController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg"];

    public UsedBooksController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index(int? categoryId, string? status, string? keyword)
    {
        ViewBag.Categories = new SelectList(
            await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync(),
            "Id", "Name", categoryId);
        ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;
        ViewBag.Keyword = keyword;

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
            query = query.Where(u => u.Title.Contains(kw) || u.Condition.Contains(kw) || u.Description.Contains(kw));
        }

        var usedBooks = await query
            .OrderBy(u => u.IsSold)
            .ThenByDescending(u => u.CreatedAt)
            .ToListAsync();

        return View(usedBooks);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesAsync();
        return View(new UsedBook
        {
            IsSold = false,
            Condition = "Mới 95%",
            ImageUrl = "/images/placeholder-book.svg",
            ContactLink = "https://zalo.me/0988209209"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsedBook model, IFormFile? imageFile)
    {
        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadedUrl = await SaveImageAsync(imageFile);
            if (uploadedUrl == null)
            {
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }
            model.ImageUrl = uploadedUrl;
        }
        else if (string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            model.ImageUrl = "/images/placeholder-book.svg";
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        model.CreatedAt = DateTime.Now;
        _context.UsedBooks.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã đăng bán sách cũ \"{model.Title}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var usedBook = await _context.UsedBooks.FindAsync(id);
        if (usedBook == null) return NotFound();

        await PopulateCategoriesAsync(usedBook.CategoryId);
        return View(usedBook);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UsedBook model, IFormFile? imageFile)
    {
        if (id != model.Id) return BadRequest();

        var existing = await _context.UsedBooks.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (existing == null) return NotFound();

        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadedUrl = await SaveImageAsync(imageFile);
            if (uploadedUrl == null)
            {
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }
            model.ImageUrl = uploadedUrl;
        }
        else if (string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            model.ImageUrl = existing.ImageUrl;
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        model.CreatedAt = existing.CreatedAt;
        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật sách cũ \"{model.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSold(int id, int? categoryId, string? status, string? keyword)
    {
        var usedBook = await _context.UsedBooks.FindAsync(id);
        if (usedBook == null) return NotFound();

        usedBook.IsSold = !usedBook.IsSold;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã chuyển sách \"{usedBook.Title}\" sang trạng thái {(usedBook.IsSold ? "Đã bán" : "Còn hàng")}.";
        return RedirectToAction(nameof(Index), new { categoryId, status, keyword });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var usedBook = await _context.UsedBooks.FindAsync(id);
        if (usedBook == null) return NotFound();

        _context.UsedBooks.Remove(usedBook);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã xóa sách cũ \"{usedBook.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesAsync(int? selectedId = null)
    {
        var categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
    }

    private async Task<string?> SaveImageAsync(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
        {
            ModelState.AddModelError("imageFile", "Chỉ chấp nhận file ảnh (.jpg, .jpeg, .png, .webp, .gif, .svg).");
            return null;
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError("imageFile", "Dung lượng ảnh tối đa là 5MB.");
            return null;
        }

        var usedBooksDir = Path.Combine(_env.WebRootPath, "images", "usedbooks");
        Directory.CreateDirectory(usedBooksDir);

        var fileName = $"used-{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(usedBooksDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/usedbooks/{fileName}";
    }
}
