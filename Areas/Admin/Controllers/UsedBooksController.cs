using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Bookstore2k9.Services;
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
    private readonly UsedBookReservationService _reservationService;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg"];

    public UsedBooksController(
        AppDbContext context,
        IWebHostEnvironment env,
        UsedBookReservationService reservationService)
    {
        _context = context;
        _env = env;
        _reservationService = reservationService;
    }

    public async Task<IActionResult> Index(int? categoryId, string? status, string? keyword)
    {
        await _reservationService.ReleaseExpiredReservationsAsync();

        ViewBag.Categories = new SelectList(
            await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync(),
            "Id", "Name", categoryId);
        ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;
        ViewBag.Keyword = keyword;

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

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(u =>
                u.Title.Contains(kw) ||
                u.Condition.Contains(kw) ||
                u.Description.Contains(kw) ||
                (u.ReservedBy != null && u.ReservedBy.Contains(kw)));
        }

        var usedBooks = await query
            .OrderBy(u => u.IsSold)
            .ThenByDescending(u => u.IsReserved)
            .ThenByDescending(u => u.CreatedAt)
            .ToListAsync();

        return View(usedBooks);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new UsedBook
        {
            IsSold = false,
            Condition = "Mới 95%",
            CoverCondition = "Bìa đẹp, gáy sách chắc chắn",
            WritingLevel = "Sạch sẽ, ít ghi chú",
            PublishYear = 2026,
            ImageUrl = "/images/placeholder-book.svg",
            ContactLink = "https://zalo.me/0981498710"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsedBook model, IFormFile? coverFile, List<IFormFile>? extraImageFiles)
    {
        // Ưu tiên xử lý upload ảnh bìa chính trước
        if (coverFile != null && coverFile.Length > 0)
        {
            var uploadedUrl = await SaveImageAsync(coverFile, "coverFile");
            if (uploadedUrl == null)
            {
                await PopulateDropdownsAsync(model.CategoryId, model.RelatedBookId);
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

        // Xử lý upload nhiều ảnh chụp bên trong sách
        if (extraImageFiles != null && extraImageFiles.Any(f => f != null && f.Length > 0))
        {
            var uploadedExtras = await SaveExtraImagesAsync(extraImageFiles);
            if (uploadedExtras == null)
            {
                await PopulateDropdownsAsync(model.CategoryId, model.RelatedBookId);
                return View(model);
            }
            model.ExtraImages = MergeImagePaths(model.ExtraImages, uploadedExtras);
            ModelState.Remove(nameof(model.ExtraImages));
        }

        model.CoverCondition ??= string.Empty;
        model.WritingLevel ??= string.Empty;
        ModelState.Remove(nameof(model.CoverCondition));
        ModelState.Remove(nameof(model.WritingLevel));

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Vui lòng kiểm tra lại các thông tin nhập chưa hợp lệ bên dưới.";
            await PopulateDropdownsAsync(model.CategoryId, model.RelatedBookId);
            return View(model);
        }

        model.CreatedAt = DateTime.Now;
        if (model.IsReserved && model.ReservedAt == null)
        {
            model.ReservedAt = DateTime.Now;
        }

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

        await PopulateDropdownsAsync(usedBook.CategoryId, usedBook.RelatedBookId);
        return View(usedBook);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UsedBook model,
        IFormFile? coverFile,
        List<IFormFile>? extraImageFiles,
        bool replaceExtraImages = false)
    {
        if (id != model.Id) return BadRequest();

        var existing = await _context.UsedBooks.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (existing == null) return NotFound();

        // Ưu tiên xử lý upload ảnh bìa chính mới (ghi đè URL cũ)
        if (coverFile != null && coverFile.Length > 0)
        {
            var uploadedUrl = await SaveImageAsync(coverFile, "coverFile");
            if (uploadedUrl == null)
            {
                await PopulateDropdownsAsync(model.CategoryId, model.RelatedBookId);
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

        // Xử lý upload nhiều ảnh chụp bên trong sách
        if (extraImageFiles != null && extraImageFiles.Any(f => f != null && f.Length > 0))
        {
            var uploadedExtras = await SaveExtraImagesAsync(extraImageFiles);
            if (uploadedExtras == null)
            {
                await PopulateDropdownsAsync(model.CategoryId, model.RelatedBookId);
                return View(model);
            }
            model.ExtraImages = replaceExtraImages
                ? string.Join(";", uploadedExtras)
                : MergeImagePaths(model.ExtraImages, uploadedExtras);
            ModelState.Remove(nameof(model.ExtraImages));
        }

        model.CoverCondition ??= string.Empty;
        model.WritingLevel ??= string.Empty;
        ModelState.Remove(nameof(model.CoverCondition));
        ModelState.Remove(nameof(model.WritingLevel));

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Vui lòng kiểm tra lại các thông tin nhập chưa hợp lệ bên dưới.";
            await PopulateDropdownsAsync(model.CategoryId, model.RelatedBookId);
            return View(model);
        }

        model.CreatedAt = existing.CreatedAt;
        if (model.IsSold)
        {
            model.IsReserved = false;
        }
        else if (model.IsReserved)
        {
            model.ReservedAt = existing.ReservedAt ?? DateTime.Now;
        }
        else
        {
            model.ReservedBy = null;
            model.ReservedAt = null;
        }

        _context.Update(model);
        await _context.SaveChangesAsync();

        if (model.IsSold)
        {
            await _reservationService.CompleteActiveReservationAsync(model.Id);
        }
        else if (!model.IsReserved)
        {
            await _reservationService.CancelActiveReservationsByAdminAsync(model.Id);
        }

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
        if (usedBook.IsSold)
        {
            usedBook.IsReserved = false;
        }

        await _context.SaveChangesAsync();
        if (usedBook.IsSold)
        {
            await _reservationService.CompleteActiveReservationAsync(usedBook.Id);
        }

        TempData["Success"] = $"Đã chuyển sách \"{usedBook.Title}\" sang trạng thái {(usedBook.IsSold ? "Đã bán" : "Còn hàng")}.";
        return RedirectToAction(nameof(Index), new { categoryId, status, keyword });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelReserve(int id, int? categoryId, string? status, string? keyword)
    {
        var usedBook = await _context.UsedBooks.FindAsync(id);
        if (usedBook == null) return NotFound();

        usedBook.IsReserved = false;
        usedBook.ReservedBy = null;
        usedBook.ReservedAt = null;
        await _context.SaveChangesAsync();
        await _reservationService.CancelActiveReservationsByAdminAsync(usedBook.Id);

        TempData["Success"] = $"Đã hủy giữ sách \"{usedBook.Title}\" và mở bán lại.";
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

    private async Task PopulateDropdownsAsync(int? categoryId = null, int? relatedBookId = null)
    {
        var categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();
        var books = await _context.Books.AsNoTracking().OrderBy(b => b.Title).ToListAsync();

        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
        ViewBag.Books = new SelectList(books, "Id", "Title", relatedBookId);
    }

    private async Task<List<string>?> SaveExtraImagesAsync(List<IFormFile> files)
    {
        var savedPaths = new List<string>();
        foreach (var file in files.Where(f => f != null && f.Length > 0))
        {
            var path = await SaveImageAsync(file, "extraImageFiles");
            if (path == null) return null;
            savedPaths.Add(path);
        }
        return savedPaths;
    }

    private static string MergeImagePaths(string? existingRaw, List<string> newPaths)
    {
        var list = (existingRaw ?? string.Empty)
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        list.AddRange(newPaths);
        return string.Join(";", list.Distinct());
    }

    private async Task<string?> SaveImageAsync(IFormFile file, string errorKey)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
        {
            var msg = $"File \"{file.FileName}\" không đúng định dạng ảnh hợp lệ (.jpg, .jpeg, .png, .webp, .gif, .svg).";
            ModelState.AddModelError(errorKey, msg);
            TempData["Error"] = msg;
            return null;
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            var msg = $"File \"{file.FileName}\" vượt quá dung lượng tối đa 5MB.";
            ModelState.AddModelError(errorKey, msg);
            TempData["Error"] = msg;
            return null;
        }

        try
        {
            var webRoot = string.IsNullOrWhiteSpace(_env.WebRootPath)
                ? Path.Combine(_env.ContentRootPath, "wwwroot")
                : _env.WebRootPath;
            var uploadFolder = Path.Combine(webRoot, "images", "usedbooks");
            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadFolder, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return "/images/usedbooks/" + fileName;
        }
        catch (Exception ex)
        {
            var msg = $"Không thể lưu file \"{file.FileName}\": {ex.Message}";
            ModelState.AddModelError(errorKey, msg);
            TempData["Error"] = msg;
            return null;
        }
    }
}
