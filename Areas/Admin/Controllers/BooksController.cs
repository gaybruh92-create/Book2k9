using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class BooksController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg"];

    public BooksController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index(int? categoryId, string? keyword)
    {
        ViewBag.Categories = new SelectList(
            await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync(),
            "Id", "Name", categoryId);
        ViewBag.CategoryId = categoryId;
        ViewBag.Keyword = keyword;

        var query = _context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(b => b.Title.Contains(kw) || b.Author.Contains(kw) || b.Publisher.Contains(kw));
        }

        var books = await query.OrderByDescending(b => b.CreatedAt).ToListAsync();
        return View(books);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesAsync();
        return View(new Book
        {
            IsActive = true,
            ImageUrl = "/images/placeholder-book.svg",
            TargetLevel = "Mất gốc -> 8+"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book model, IFormFile? imageFile)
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
        _context.Books.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã thêm sách \"{model.Title}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        await PopulateCategoriesAsync(book.CategoryId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book model, IFormFile? imageFile)
    {
        if (id != model.Id) return BadRequest();

        var existing = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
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
        TempData["Success"] = $"Đã cập nhật sách \"{model.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        book.IsActive = !book.IsActive;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã {(book.IsActive ? "bật hiển thị" : "ẩn")} sách \"{book.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFeatured(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        book.IsFeatured = !book.IsFeatured;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã {(book.IsFeatured ? "đánh dấu nổi bật" : "bỏ nổi bật")} sách \"{book.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã xóa sách \"{book.Title}\".";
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

        var imagesDir = Path.Combine(_env.WebRootPath, "images");
        Directory.CreateDirectory(imagesDir);

        var fileName = $"book-{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(imagesDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/{fileName}";
    }
}
