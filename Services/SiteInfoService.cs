using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Services;

public class SiteInfoService
{
    private readonly AppDbContext _context;

    public SiteInfoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SiteSetting> GetSettingsAsync()
    {
        return await _context.SiteSettings.AsNoTracking().FirstOrDefaultAsync()
               ?? new SiteSetting
               {
                   SiteName = "Bookstore 2k9",
                   Tagline = "Tủ Sách Luyện Thi & Kho Tài Liệu THPT",
                   Hotline = "0988.209.209",
                   ZaloUrl = "https://zalo.me/0988209209",
                   FanpageUrl = "https://facebook.com/bookstore2k9",
                   Email = "hotro@bookstore2k9.vn",
                   Address = "Hà Nội, Việt Nam"
               };
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }
}
