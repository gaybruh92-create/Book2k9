using Bookstore2k9.Areas.Admin.Models;
using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Bookstore2k9.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class SettingsController : Controller
{
    private const string ContactQrWebPrefix = "/images/contact/";
    private const string FixedZaloQrWebPath = "/images/zalo-qr.png";
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg"];

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly SiteInfoService _siteInfo;

    public SettingsController(AppDbContext context, IWebHostEnvironment env, SiteInfoService siteInfo)
    {
        _context = context;
        _env = env;
        _siteInfo = siteInfo;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var setting = await _siteInfo.GetSettingsAsync();
        return View(ContactSettingsViewModel.FromEntity(setting));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        ContactSettingsViewModel model,
        IFormFile? zaloQrFile,
        IFormFile? fbQrFile)
    {
        var setting = await _context.SiteSettings.FirstOrDefaultAsync();
        model.ZaloQrImageUrl = setting?.ZaloQrImageUrl;
        model.FacebookQrImageUrl = setting?.FacebookQrImageUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (zaloOk, nextZaloQr) = await ResolveQrImageAsync(
            setting?.ZaloQrImageUrl, zaloQrFile, model.RemoveZaloQr, "zalo-qr", "zaloQrFile", fixedWebPath: FixedZaloQrWebPath);
        var (fbOk, nextFbQr) = await ResolveQrImageAsync(
            setting?.FacebookQrImageUrl, fbQrFile, model.RemoveFacebookQr, "facebook-qr", "fbQrFile");

        if (!zaloOk || !fbOk)
        {
            return View(model);
        }

        if (setting == null)
        {
            setting = new SiteSetting
            {
                SiteName = "Bookstore",
                Tagline = "Tủ Sách Luyện Thi & Kho Tài Liệu THPT Chuẩn GDPT 2018",
                Description = "Nền tảng đồng hành cùng học sinh 2k9 chinh phục kỳ thi THPT & Đánh giá năng lực."
            };
            _context.SiteSettings.Add(setting);
        }

        setting.ContactTitle = model.ContactTitle.Trim();
        setting.Hotline = model.Hotline.Trim();
        setting.Email = model.Email.Trim();
        setting.Address = model.Address.Trim();
        setting.ZaloUrl = model.ZaloUrl.Trim();
        setting.FacebookUrl = model.FacebookUrl.Trim();
        setting.FanpageUrl = model.FacebookUrl.Trim();
        setting.ZaloQrImageUrl = nextZaloQr;
        setting.FacebookQrImageUrl = nextFbQr;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Đã cập nhật cấu hình thông tin liên hệ và mã QR thành công!";
        return RedirectToAction(nameof(Index));
    }

    private async Task<(bool Ok, string? FinalUrl)> ResolveQrImageAsync(
        string? existingUrl,
        IFormFile? uploadFile,
        bool removeRequested,
        string filePrefix,
        string errorKey,
        string? fixedWebPath = null)
    {
        if (uploadFile != null && uploadFile.Length > 0)
        {
            var savedUrl = await SaveContactQrAsync(uploadFile, filePrefix, errorKey, fixedWebPath);
            if (savedUrl == null)
            {
                return (false, existingUrl);
            }

            if (!string.Equals(existingUrl, savedUrl, StringComparison.OrdinalIgnoreCase))
            {
                TryDeleteLocalQrFile(existingUrl);
            }
            return (true, savedUrl);
        }

        if (removeRequested)
        {
            TryDeleteLocalQrFile(existingUrl);
            return (true, null);
        }

        return (true, existingUrl);
    }

    private async Task<string?> SaveContactQrAsync(IFormFile file, string filePrefix, string errorKey, string? fixedWebPath = null)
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
            if (!string.IsNullOrWhiteSpace(fixedWebPath))
            {
                var relativePath = fixedWebPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                var fixedFullPath = Path.Combine(GetWebRootPath(), relativePath);
                Directory.CreateDirectory(Path.GetDirectoryName(fixedFullPath)!);

                await using var stream = new FileStream(fixedFullPath, FileMode.Create);
                await file.CopyToAsync(stream);

                return fixedWebPath;
            }

            var uploadFolder = Path.Combine(GetWebRootPath(), "images", "contact");
            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{filePrefix}-{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(uploadFolder, fileName);

            await using var contactStream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(contactStream);

            return ContactQrWebPrefix + fileName;
        }
        catch (Exception ex)
        {
            var msg = $"Không thể lưu ảnh mã QR \"{file.FileName}\": {ex.Message}";
            ModelState.AddModelError(errorKey, msg);
            TempData["Error"] = msg;
            return null;
        }
    }

    private void TryDeleteLocalQrFile(string? webPath)
    {
        if (string.IsNullOrWhiteSpace(webPath))
        {
            return;
        }

        string? fullPath = null;
        if (string.Equals(webPath, FixedZaloQrWebPath, StringComparison.OrdinalIgnoreCase))
        {
            fullPath = Path.Combine(GetWebRootPath(), "images", "zalo-qr.png");
        }
        else if (webPath.StartsWith(ContactQrWebPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var fileName = Path.GetFileName(webPath);
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                fullPath = Path.Combine(GetWebRootPath(), "images", "contact", fileName);
            }
        }

        if (fullPath != null && System.IO.File.Exists(fullPath))
        {
            try
            {
                System.IO.File.Delete(fullPath);
            }
            catch
            {
                // Ignore file lock during cleanup; DB reference is updated safely.
            }
        }
    }

    private string GetWebRootPath() =>
        string.IsNullOrWhiteSpace(_env.WebRootPath)
            ? Path.Combine(_env.ContentRootPath, "wwwroot")
            : _env.WebRootPath;
}
