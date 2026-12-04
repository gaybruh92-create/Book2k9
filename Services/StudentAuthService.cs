using System.Security.Claims;
using Bookstore2k9.Data;
using Bookstore2k9.Models;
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
}
