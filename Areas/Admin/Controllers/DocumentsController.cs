using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class DocumentsController : Controller
{
    private readonly AppDbContext _context;

    public DocumentsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? categoryId, string? keyword)
    {
        ViewBag.Categories = new SelectList(
            await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync(),
            "Id", "Name", categoryId);
        ViewBag.CategoryId = categoryId;
        ViewBag.Keyword = keyword;

        var query = _context.Documents
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.RecommendedBook)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(d => d.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(d => d.Title.Contains(kw) || d.FileType.Contains(kw));
        }

        var docs = await query.OrderByDescending(d => d.CreatedAt).ToListAsync();
        return View(docs);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new Document { IsActive = true, FileType = "PDF" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Document model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model.CategoryId, model.RecommendedBookId);
            return View(model);
        }

        model.CreatedAt = DateTime.Now;
        _context.Documents.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã thêm tài liệu \"{model.Title}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var doc = await _context.Documents.FindAsync(id);
        if (doc == null) return NotFound();

        await PopulateDropdownsAsync(doc.CategoryId, doc.RecommendedBookId);
        return View(doc);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Document model)
    {
        if (id != model.Id) return BadRequest();

        var existing = await _context.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        if (existing == null) return NotFound();

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model.CategoryId, model.RecommendedBookId);
            return View(model);
        }

        model.CreatedAt = existing.CreatedAt;
        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật tài liệu \"{model.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var doc = await _context.Documents.FindAsync(id);
        if (doc == null) return NotFound();

        doc.IsActive = !doc.IsActive;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã {(doc.IsActive ? "bật hiển thị" : "ẩn")} tài liệu \"{doc.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var doc = await _context.Documents.FindAsync(id);
        if (doc == null) return NotFound();

        _context.Documents.Remove(doc);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã xóa tài liệu \"{doc.Title}\".";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(int? categoryId = null, int? bookId = null)
    {
        var categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();
        var books = await _context.Books.AsNoTracking().OrderBy(b => b.Title).ToListAsync();

        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
        ViewBag.Books = new SelectList(books, "Id", "Title", bookId);
    }
}
