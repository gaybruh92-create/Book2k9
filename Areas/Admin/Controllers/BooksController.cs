using System.Globalization;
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
            .Include(b => b.PreviewPages)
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
            TargetLevel = "Mất gốc -> 8+",
            RatingScore = 4.8,
            StockQuantity = 50
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Book model,
        IFormFile? coverFile,
        List<IFormFile>? previewFiles,
        List<string>? previewCaptions)
    {
        if (coverFile != null && coverFile.Length > 0)
        {
            var uploadedUrl = await SaveImageAsync(coverFile, Path.Combine("images", "books"), "book", "coverFile");
            if (uploadedUrl == null)
            {
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }
            model.ImageUrl = uploadedUrl;
            ModelState.Remove(nameof(model.ImageUrl));
        }
        else if (string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            model.ImageUrl = "/images/placeholder-book.svg";
            ModelState.Remove(nameof(model.ImageUrl));
        }

        NormalizeBookOptionalAndRating(model);

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Vui lòng kiểm tra lại các thông tin nhập chưa hợp lệ bên dưới.";
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        model.CreatedAt = DateTime.Now;
        _context.Books.Add(model);
        await _context.SaveChangesAsync();

        if (previewFiles != null && previewFiles.Count > 0)
        {
            var added = await SavePreviewPagesAsync(model.Id, previewFiles, previewCaptions, 1);
            if (!added)
            {
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }
        }

        TempData["Success"] = $"Đã thêm sách \"{model.Title}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _context.Books
            .Include(b => b.PreviewPages.OrderBy(p => p.PageOrder))
            .FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return NotFound();

        await PopulateCategoriesAsync(book.CategoryId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        Book model,
        IFormFile? coverFile,
        List<IFormFile>? previewFiles,
        List<string>? previewCaptions,
        int[]? existingPageIds,
        string[]? existingPageCaptions,
        int[]? existingPageOrders)
    {
        if (id != model.Id) return BadRequest();

        var existing = await _context.Books
            .AsNoTracking()
            .Include(b => b.PreviewPages)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (existing == null) return NotFound();

        if (coverFile != null && coverFile.Length > 0)
        {
            var uploadedUrl = await SaveImageAsync(coverFile, Path.Combine("images", "books"), "book", "coverFile");
            if (uploadedUrl == null)
            {
                model.PreviewPages = existing.PreviewPages.OrderBy(p => p.PageOrder).ToList();
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }
            model.ImageUrl = uploadedUrl;
            ModelState.Remove(nameof(model.ImageUrl));
        }
        else if (string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            model.ImageUrl = existing.ImageUrl;
            ModelState.Remove(nameof(model.ImageUrl));
        }

        NormalizeBookOptionalAndRating(model);

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Vui lòng kiểm tra lại các thông tin nhập chưa hợp lệ bên dưới.";
            model.PreviewPages = existing.PreviewPages.OrderBy(p => p.PageOrder).ToList();
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        model.CreatedAt = existing.CreatedAt;
        _context.Update(model);

        if (existingPageIds != null && existingPageIds.Length > 0)
        {
            var dbPages = await _context.BookPreviewPages
                .Where(p => p.BookId == id)
                .ToListAsync();

            for (var i = 0; i < existingPageIds.Length; i++)
            {
                var page = dbPages.FirstOrDefault(p => p.Id == existingPageIds[i]);
                if (page != null)
                {
                    if (existingPageCaptions != null && i < existingPageCaptions.Length)
                    {
                        page.Caption = existingPageCaptions[i]?.Trim() ?? string.Empty;
                    }
                    if (existingPageOrders != null && i < existingPageOrders.Length && existingPageOrders[i] > 0)
                    {
                        page.PageOrder = existingPageOrders[i];
                    }
                }
            }
        }

        await _context.SaveChangesAsync();

        if (previewFiles != null && previewFiles.Count > 0)
        {
            var nextOrder = (existing.PreviewPages.Any() ? existing.PreviewPages.Max(p => p.PageOrder) : 0) + 1;
            var added = await SavePreviewPagesAsync(model.Id, previewFiles, previewCaptions, nextOrder);
            if (!added)
            {
                model.PreviewPages = await _context.BookPreviewPages
                    .Where(p => p.BookId == id)
                    .OrderBy(p => p.PageOrder)
                    .ToListAsync();
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }
        }

        TempData["Success"] = $"Đã cập nhật sách \"{model.Title}\".";
        return RedirectToAction(nameof(Edit), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePreviewPage(int pageId, int bookId)
    {
        var page = await _context.BookPreviewPages
            .FirstOrDefaultAsync(p => p.Id == pageId && p.BookId == bookId);
        if (page != null)
        {
            _context.BookPreviewPages.Remove(page);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã xóa trang đọc thử.";
        }
        return RedirectToAction(nameof(Edit), new { id = bookId });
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

    private void NormalizeBookOptionalAndRating(Book model)
    {
        model.TargetAudience ??= string.Empty;
        model.NotSuitableFor ??= string.Empty;
        ModelState.Remove(nameof(model.TargetAudience));
        ModelState.Remove(nameof(model.NotSuitableFor));

        if (!Request.HasFormContentType || !Request.Form.TryGetValue(nameof(model.RatingScore), out var rawRating))
        {
            return;
        }

        var cleaned = rawRating.ToString().Trim().Replace(',', '.');
        ModelState.Remove(nameof(model.RatingScore));
        if (string.IsNullOrWhiteSpace(cleaned))
        {
            model.RatingScore = 4.8;
            return;
        }

        if (double.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
            && parsed >= 0.0 && parsed <= 5.0)
        {
            model.RatingScore = parsed;
        }
        else
        {
            ModelState.AddModelError(nameof(model.RatingScore), "Điểm đánh giá từ 0.0 đến 5.0");
        }
    }

    private async Task<bool> SavePreviewPagesAsync(
        int bookId,
        List<IFormFile> previewFiles,
        List<string>? captions,
        int startOrder)
    {
        var validFiles = previewFiles.Where(f => f != null && f.Length > 0).ToList();
        if (!validFiles.Any()) return true;

        var newPages = new List<BookPreviewPage>();
        for (var i = 0; i < validFiles.Count; i++)
        {
            var url = await SaveImageAsync(validFiles[i], Path.Combine("images", "books", "previews"), "preview", "previewFiles");
            if (url == null) return false;

            var caption = captions != null && i < captions.Count && !string.IsNullOrWhiteSpace(captions[i])
                ? captions[i].Trim()
                : $"Trang đọc thử {startOrder + i}";

            newPages.Add(new BookPreviewPage
            {
                BookId = bookId,
                ImageUrl = url,
                PageOrder = startOrder + i,
                Caption = caption
            });
        }

        _context.BookPreviewPages.AddRange(newPages);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<string?> SaveImageAsync(IFormFile file, string relativeFolder, string prefix, string errorKey)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
        {
            var msg = "Chỉ chấp nhận file ảnh (.jpg, .jpeg, .png, .webp, .gif, .svg).";
            ModelState.AddModelError(errorKey, msg);
            TempData["Error"] = msg;
            return null;
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            var msg = "Dung lượng ảnh tối đa là 5MB.";
            ModelState.AddModelError(errorKey, msg);
            TempData["Error"] = msg;
            return null;
        }

        try
        {
            var webRoot = string.IsNullOrWhiteSpace(_env.WebRootPath)
                ? Path.Combine(_env.ContentRootPath, "wwwroot")
                : _env.WebRootPath;
            var targetDir = Path.Combine(webRoot, relativeFolder);
            Directory.CreateDirectory(targetDir);

            var fileName = $"{prefix}-{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(targetDir, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            var webFolder = relativeFolder.Replace("\\", "/");
            return $"/{webFolder}/{fileName}";
        }
        catch (Exception ex)
        {
            var msg = $"Không thể lưu ảnh \"{file.FileName}\": {ex.Message}";
            ModelState.AddModelError(errorKey, msg);
            TempData["Error"] = msg;
            return null;
        }
    }
}
