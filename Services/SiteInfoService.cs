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
        var setting = await _context.SiteSettings.AsNoTracking().FirstOrDefaultAsync();
        if (setting == null)
        {
            return new SiteSetting
            {
                SiteName = "Bookstore",
                Tagline = "Tủ Sách Luyện Thi & Kho Tài Liệu THPT",
                ContactTitle = "Liên hệ tư vấn THPT",
                Hotline = "0981498710",
                ZaloUrl = "https://zalo.me/0981498710",
                ZaloQrImageUrl = "/images/zalo-qr.png",
                FacebookUrl = "https://facebook.com/bookstore2k9",
                FanpageUrl = "https://facebook.com/bookstore2k9",
                Email = "hotro@bookstore.vn",
                Address = "Hà Nội, Việt Nam"
            };
        }

        if (string.IsNullOrWhiteSpace(setting.SiteName) ||
            string.Equals(setting.SiteName.Trim(), "Bookstore 2k9", StringComparison.OrdinalIgnoreCase))
        {
            setting.SiteName = "Bookstore";
        }

        if (string.IsNullOrWhiteSpace(setting.ContactTitle) ||
            setting.ContactTitle.Contains("2k9", StringComparison.OrdinalIgnoreCase))
        {
            setting.ContactTitle = "Liên hệ tư vấn THPT";
        }

        if (string.IsNullOrWhiteSpace(setting.Email) ||
            string.Equals(setting.Email.Trim(), "hotro@bookstore2k9.vn", StringComparison.OrdinalIgnoreCase))
        {
            setting.Email = "hotro@bookstore.vn";
        }

        if (string.IsNullOrWhiteSpace(setting.FacebookUrl))
        {
            setting.FacebookUrl = setting.FanpageUrl;
        }

        return setting;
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
