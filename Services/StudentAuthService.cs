using System.Security.Claims;
using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Bookstore2k9.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Services;

public class StudentAuthService
{
    private readonly AppDbContext _context;

    public StudentAuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<StudentUser?> GetCurrentStudentAsync(HttpContext httpContext)
    {
        var result = await httpContext.AuthenticateAsync(AuthSchemes.StudentCookie);
        if (!result.Succeeded || result.Principal == null)
        {
            return null;
        }

        var idClaim = result.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var studentId))
        {
            return null;
        }

        return await _context.StudentUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == studentId);
    }

    public async Task<List<int>> GetSavedBookIdsAsync(int studentId)
    {
        return await _context.SavedBooks
            .AsNoTracking()
            .Where(sb => sb.StudentUserId == studentId)
            .OrderByDescending(sb => sb.SavedAt)
            .Select(sb => sb.BookId)
            .ToListAsync();
    }

    public async Task<List<string>> GetSavedItemKeysAsync(int studentId)
    {
        var bookKeys = await _context.SavedBooks
            .AsNoTracking()
            .Where(sb => sb.StudentUserId == studentId && sb.Book != null && sb.Book.IsActive)
            .Select(sb => new { Key = "book-" + sb.BookId, sb.SavedAt })
            .ToListAsync();

        var usedKeys = await _context.SavedUsedBooks
            .AsNoTracking()
            .Where(su => su.StudentUserId == studentId && su.UsedBook != null)
            .Select(su => new { Key = "used-" + su.UsedBookId, su.SavedAt })
            .ToListAsync();

        return bookKeys
            .Concat(usedKeys)
            .OrderByDescending(x => x.SavedAt)
            .Select(x => x.Key)
            .ToList();
    }

    public async Task<List<WishlistItemDto>> GetUnifiedWishlistItemsAsync(int studentId)
    {
        var books = await _context.SavedBooks
            .AsNoTracking()
            .Include(sb => sb.Book)
            .ThenInclude(b => b!.Category)
            .Where(sb => sb.StudentUserId == studentId && sb.Book != null && sb.Book.IsActive)
            .OrderByDescending(sb => sb.SavedAt)
            .Select(sb => new WishlistItemDto
            {
                ItemKey = "book-" + sb.BookId,
                ItemType = "book",
                Id = sb.BookId.ToString(),
                Title = sb.Book!.Title,
                Subtitle = sb.Book.Author,
                Category = sb.Book.Category != null ? sb.Book.Category.Name : string.Empty,
                SalePrice = sb.Book.SalePrice.ToString("N0") + "đ",
                OriginalPrice = sb.Book.OriginalPrice > sb.Book.SalePrice
                    ? sb.Book.OriginalPrice.ToString("N0") + "đ"
                    : null,
                ImageUrl = string.IsNullOrWhiteSpace(sb.Book.ImageUrl)
                    ? "/images/placeholder-book.svg"
                    : sb.Book.ImageUrl,
                Url = "/Books/Details/" + sb.BookId,
                AffiliateUrl = sb.Book.AffiliateUrl,
                StatusLabel = "Sách luyện thi",
                StatusBadgeClass = "bg-primary-subtle text-primary",
                IsUnavailable = false,
                SavedAt = sb.SavedAt
            })
            .ToListAsync();

        var usedBooks = await _context.SavedUsedBooks
            .AsNoTracking()
            .Include(su => su.UsedBook)
            .ThenInclude(u => u!.Category)
            .Where(su => su.StudentUserId == studentId && su.UsedBook != null)
            .OrderByDescending(su => su.SavedAt)
            .Select(su => new WishlistItemDto
            {
                ItemKey = "used-" + su.UsedBookId,
                ItemType = "used",
                Id = su.UsedBookId.ToString(),
                Title = su.UsedBook!.Title,
                Subtitle = su.UsedBook.Condition,
                Category = su.UsedBook.Category != null ? su.UsedBook.Category.Name : string.Empty,
                SalePrice = su.UsedBook.SalePrice.ToString("N0") + "đ",
                OriginalPrice = su.UsedBook.OriginalPrice > su.UsedBook.SalePrice
                    ? su.UsedBook.OriginalPrice.ToString("N0") + "đ"
                    : null,
                ImageUrl = string.IsNullOrWhiteSpace(su.UsedBook.ImageUrl)
                    ? "/images/placeholder-book.svg"
                    : su.UsedBook.ImageUrl,
                Url = "/UsedBooks/Details/" + su.UsedBookId,
                AffiliateUrl = "/UsedBooks/Details/" + su.UsedBookId,
                StatusLabel = su.UsedBook.IsSold
                    ? "Đã bán"
                    : (su.UsedBook.IsReserved ? "Đang giữ 24h" : "Còn hàng"),
                StatusBadgeClass = su.UsedBook.IsSold
                    ? "bg-secondary text-white"
                    : (su.UsedBook.IsReserved ? "bg-warning text-dark" : "bg-success-subtle text-success"),
                IsUnavailable = su.UsedBook.IsSold || su.UsedBook.IsReserved,
                SavedAt = su.SavedAt
            })
            .ToListAsync();

        return books
            .Concat(usedBooks)
            .OrderByDescending(x => x.SavedAt)
            .ToList();
    }
}
