using System.Security.Claims;
using Bookstore2k9.Data;
using Bookstore2k9.Models;
using Bookstore2k9.Models.ViewModels;
using Bookstore2k9.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookstore2k9.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly StudentAuthService _studentAuth;
    private readonly IAntiforgery _antiforgery;
    private readonly PasswordHasher<StudentUser> _passwordHasher = new();

    public AccountController(
        AppDbContext context,
        IConfiguration configuration,
        StudentAuthService studentAuth,
        IAntiforgery antiforgery)
    {
        _context = context;
        _configuration = configuration;
        _studentAuth = studentAuth;
        _antiforgery = antiforgery;
    }

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl = null, string tab = "login")
    {
        if (await _studentAuth.GetCurrentStudentAsync(HttpContext) != null)
        {
            return RedirectToLocal(returnUrl);
        }

        return View("Login", BuildAuthPageModel(tab, returnUrl));
    }

    [HttpGet]
    public Task<IActionResult> Register(string? returnUrl = null)
    {
        return Login(returnUrl, "register");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([Bind(Prefix = "Login")] StudentLoginViewModel model)
    {
        var pageVm = BuildAuthPageModel("login", model.ReturnUrl);
        pageVm.Login = model;

        if (!ModelState.IsValid)
        {
            return View("Login", pageVm);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        var user = await _context.StudentUsers.FirstOrDefaultAsync(u => u.Email.ToLower() == email);

        if (user == null || string.IsNullOrEmpty(user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Email chưa tồn tại hoặc tài khoản này đăng nhập bằng Google/Facebook.");
            return View("Login", pageVm);
        }

        var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (verify == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác.");
            return View("Login", pageVm);
        }

        await SignInStudentAsync(user, model.RememberMe);
        TempData["Success"] = $"Chào mừng {user.FullName} đã quay lại Bookstore!";
        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register([Bind(Prefix = "Register")] StudentRegisterViewModel model)
    {
        var pageVm = BuildAuthPageModel("register", model.ReturnUrl);
        pageVm.Register = model;

        if (!ModelState.IsValid)
        {
            return View("Login", pageVm);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        if (await _context.StudentUsers.AnyAsync(u => u.Email.ToLower() == email))
        {
            ModelState.AddModelError("Register.Email", "Email này đã được đăng ký tài khoản rồi.");
            return View("Login", pageVm);
        }

        var user = new StudentUser
        {
            FullName = model.FullName.Trim(),
            Email = email,
            PhoneNumber = model.PhoneNumber?.Trim(),
            Provider = "Local",
            CreatedAt = DateTime.Now
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        _context.StudentUsers.Add(user);
        await _context.SaveChangesAsync();

        await SignInStudentAsync(user, isPersistent: true);
        TempData["Success"] = $"Đăng ký thành công! Chào mừng {user.FullName} gia nhập cộng đồng 2k9.";
        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ExternalLogin(string provider, string? returnUrl = null)
    {
        var isGoogle = string.Equals(provider, "Google", StringComparison.OrdinalIgnoreCase);
        var isFacebook = string.Equals(provider, "Facebook", StringComparison.OrdinalIgnoreCase);

        if (!isGoogle && !isFacebook)
        {
            return BadRequest();
        }

        if (isGoogle && !IsGoogleConfigured())
        {
            TempData["Info"] = "Đăng nhập Google hiện chưa được cấu hình ClientId/ClientSecret trong appsettings.json (mục Authentication:Google). Bạn có thể điền key thật để bật hoặc đăng ký nhanh bằng Email ngay bên dưới!";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        if (isFacebook && !IsFacebookConfigured())
        {
            TempData["Info"] = "Đăng nhập Facebook hiện chưa được cấu hình AppId/AppSecret trong appsettings.json (mục Authentication:Facebook). Bạn có thể điền key thật để bật hoặc đăng ký nhanh bằng Email ngay bên dưới!";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var schemeName = isGoogle ? "Google" : "Facebook";
        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
        return Challenge(properties, schemeName);
    }

    [HttpGet]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        if (!string.IsNullOrEmpty(remoteError))
        {
            TempData["Error"] = $"Lỗi xác thực từ nhà cung cấp: {remoteError}";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var authResult = await HttpContext.AuthenticateAsync(AuthSchemes.ExternalCookie);
        if (!authResult.Succeeded || authResult.Principal == null)
        {
            TempData["Error"] = "Không thể lấy thông tin từ nhà cung cấp đăng nhập.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var principal = authResult.Principal;
        var provider = authResult.Properties?.Items.TryGetValue(".AuthScheme", out var scheme) == true
            ? (scheme ?? "External")
            : (principal.Identity?.AuthenticationType ?? "External");

        var providerId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = principal.FindFirstValue(ClaimTypes.Email)?.Trim().ToLowerInvariant();
        var fullName = principal.FindFirstValue(ClaimTypes.Name) ?? email ?? "Học viên 2k9";
        var avatarUrl = principal.FindFirstValue("picture") ?? principal.FindFirstValue("urn:google:picture");

        if (string.IsNullOrEmpty(email))
        {
            email = $"{provider.ToLowerInvariant()}_{providerId ?? Guid.NewGuid().ToString("n")}@bookstore2k9.local";
        }

        var user = await FindOrCreateSocialStudentAsync(provider, providerId, email, fullName, avatarUrl);
        await HttpContext.SignOutAsync(AuthSchemes.ExternalCookie);
        await SignInStudentAsync(user, isPersistent: true);

        TempData["Success"] = $"Đăng nhập bằng {provider} thành công! Chào {user.FullName}.";
        return RedirectToLocal(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickSocialLogin(
        string provider,
        string email,
        string fullName,
        string? returnUrl = null)
    {
        var isGoogle = string.Equals(provider, "Google", StringComparison.OrdinalIgnoreCase);
        var isFacebook = string.Equals(provider, "Facebook", StringComparison.OrdinalIgnoreCase);
        if (!isGoogle && !isFacebook)
        {
            return BadRequest();
        }

        var normalizedProvider = isGoogle ? "Google" : "Facebook";
        var normalizedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail) ||
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(normalizedEmail))
        {
            TempData["Error"] = "Vui lòng nhập địa chỉ Email hợp lệ để tiếp tục.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var displayName = string.IsNullOrWhiteSpace(fullName)
            ? normalizedEmail.Split('@')[0]
            : fullName.Trim();
        if (displayName.Length > 120)
        {
            displayName = displayName[..120];
        }

        var defaultAvatar = isGoogle ? "/images/avatar-google.svg" : "/images/avatar-facebook.svg";
        var providerId = $"quick-{normalizedProvider.ToLowerInvariant()}-{normalizedEmail}";

        var user = await FindOrCreateSocialStudentAsync(
            normalizedProvider,
            providerId,
            normalizedEmail,
            displayName,
            defaultAvatar);

        await SignInStudentAsync(user, isPersistent: true);
        TempData["Success"] = $"Đăng nhập bằng {normalizedProvider} thành công! Chào {user.FullName}.";
        return RedirectToLocal(returnUrl);
    }

    private async Task<StudentUser> FindOrCreateSocialStudentAsync(
        string provider,
        string? providerId,
        string email,
        string fullName,
        string? avatarUrl)
    {
        var user = await _context.StudentUsers
            .FirstOrDefaultAsync(u => (u.Provider == provider && u.ProviderId == providerId) || u.Email.ToLower() == email);

        if (user == null)
        {
            user = new StudentUser
            {
                FullName = fullName,
                Email = email,
                AvatarUrl = avatarUrl,
                Provider = provider,
                ProviderId = providerId,
                CreatedAt = DateTime.Now
            };
            _context.StudentUsers.Add(user);
        }
        else
        {
            user.FullName = string.IsNullOrWhiteSpace(user.FullName) ? fullName : user.FullName;
            if (!string.IsNullOrWhiteSpace(avatarUrl)) user.AvatarUrl = avatarUrl;
            if (string.IsNullOrWhiteSpace(user.ProviderId) ||
                user.ProviderId.StartsWith("quick-", StringComparison.OrdinalIgnoreCase))
            {
                user.ProviderId = providerId;
            }
        }

        await _context.SaveChangesAsync();
        return user;
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        if (!await ValidateSharedAntiforgeryAsync())
        {
            return BadRequest();
        }

        await HttpContext.SignOutAsync(AuthSchemes.StudentCookie);
        TempData["Success"] = "Bạn đã đăng xuất tài khoản học viên.";
        return RedirectToAction("Index", "Home");
    }

    private async Task<bool> ValidateSharedAntiforgeryAsync()
    {
        try
        {
            await _antiforgery.ValidateRequestAsync(HttpContext);
            return true;
        }
        catch (AntiforgeryValidationException)
        {
            var stuAuth = await HttpContext.AuthenticateAsync(AuthSchemes.StudentCookie);
            if (!stuAuth.Succeeded || stuAuth.Principal == null)
            {
                return false;
            }

            var prevUser = HttpContext.User;
            try
            {
                HttpContext.User = stuAuth.Principal;
                await _antiforgery.ValidateRequestAsync(HttpContext);
                return true;
            }
            catch (AntiforgeryValidationException)
            {
                return false;
            }
            finally
            {
                HttpContext.User = prevUser;
            }
        }
    }

    [Authorize(AuthenticationSchemes = AuthSchemes.StudentCookie)]
    [HttpGet]
    public async Task<IActionResult> SavedBooks()
    {
        var student = await _studentAuth.GetCurrentStudentAsync(HttpContext);
        if (student == null) return RedirectToAction(nameof(Login));

        var savedBooks = await _context.SavedBooks
            .AsNoTracking()
            .Include(sb => sb.Book)
            .ThenInclude(b => b!.Category)
            .Where(sb => sb.StudentUserId == student.Id && sb.Book != null && sb.Book.IsActive)
            .OrderByDescending(sb => sb.SavedAt)
            .ToListAsync();

        ViewBag.Student = student;
        return View(savedBooks);
    }

    [Authorize(AuthenticationSchemes = AuthSchemes.StudentCookie)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveSavedBook(int bookId)
    {
        var student = await _studentAuth.GetCurrentStudentAsync(HttpContext);
        if (student == null) return RedirectToAction(nameof(Login));

        var item = await _context.SavedBooks
            .FirstOrDefaultAsync(sb => sb.StudentUserId == student.Id && sb.BookId == bookId);
        if (item != null)
        {
            _context.SavedBooks.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã bỏ cuốn sách khỏi tủ sách đã lưu.";
        }

        return RedirectToAction(nameof(SavedBooks));
    }

    [Authorize(AuthenticationSchemes = AuthSchemes.StudentCookie)]
    [HttpGet]
    public async Task<IActionResult> MyReservations()
    {
        var student = await _studentAuth.GetCurrentStudentAsync(HttpContext);
        if (student == null) return RedirectToAction(nameof(Login));

        var reservedList = await _context.UsedBooks
            .AsNoTracking()
            .Include(u => u.Category)
            .Where(u => u.IsReserved && !u.IsSold && u.ReservedBy != null &&
                        (u.ReservedBy.Contains(student.FullName) ||
                         u.ReservedBy.Contains(student.Email) ||
                         (!string.IsNullOrEmpty(student.PhoneNumber) && u.ReservedBy.Contains(student.PhoneNumber))))
            .OrderByDescending(u => u.ReservedAt)
            .ToListAsync();

        ViewBag.Student = student;
        return View(reservedList);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleSavedBook([FromBody] SavedBookToggleRequest req)
    {
        var student = await _studentAuth.GetCurrentStudentAsync(HttpContext);
        if (student == null)
        {
            return Json(new { authenticated = false });
        }

        var bookExists = await _context.Books.AnyAsync(b => b.Id == req.BookId && b.IsActive);
        if (!bookExists)
        {
            return NotFound();
        }

        var existing = await _context.SavedBooks
            .FirstOrDefaultAsync(sb => sb.StudentUserId == student.Id && sb.BookId == req.BookId);

        bool isSaved;
        if (existing != null)
        {
            _context.SavedBooks.Remove(existing);
            isSaved = false;
        }
        else
        {
            _context.SavedBooks.Add(new SavedBook
            {
                StudentUserId = student.Id,
                BookId = req.BookId,
                SavedAt = DateTime.Now
            });
            isSaved = true;
        }

        await _context.SaveChangesAsync();
        var items = await GetSavedItemsDtoAsync(student.Id);
        return Json(new { authenticated = true, isSaved, count = items.Count, items });
    }

    [HttpPost]
    public async Task<IActionResult> SyncLocalSavedBooks([FromBody] SyncSavedBooksRequest req)
    {
        var student = await _studentAuth.GetCurrentStudentAsync(HttpContext);
        if (student == null)
        {
            return Json(new { authenticated = false });
        }

        var incomingIds = (req.BookIds ?? new List<int>()).Distinct().ToList();
        if (incomingIds.Any())
        {
            var validBookIds = await _context.Books
                .Where(b => b.IsActive && incomingIds.Contains(b.Id))
                .Select(b => b.Id)
                .ToListAsync();

            var alreadySaved = await _context.SavedBooks
                .Where(sb => sb.StudentUserId == student.Id)
                .Select(sb => sb.BookId)
                .ToListAsync();

            var toAdd = validBookIds.Except(alreadySaved).ToList();
            foreach (var bid in toAdd)
            {
                _context.SavedBooks.Add(new SavedBook
                {
                    StudentUserId = student.Id,
                    BookId = bid,
                    SavedAt = DateTime.Now
                });
            }

            if (toAdd.Any())
            {
                await _context.SaveChangesAsync();
            }
        }

        var items = await GetSavedItemsDtoAsync(student.Id);
        return Json(new { authenticated = true, count = items.Count, items });
    }

    private async Task<List<object>> GetSavedItemsDtoAsync(int studentId)
    {
        return await _context.SavedBooks
            .AsNoTracking()
            .Include(sb => sb.Book)
            .Where(sb => sb.StudentUserId == studentId && sb.Book != null && sb.Book.IsActive)
            .OrderByDescending(sb => sb.SavedAt)
            .Select(sb => (object)new
            {
                id = sb.BookId.ToString(),
                title = sb.Book!.Title,
                author = sb.Book.Author,
                salePrice = sb.Book.SalePrice.ToString("N0") + "đ",
                imageUrl = string.IsNullOrWhiteSpace(sb.Book.ImageUrl) ? "/images/placeholder-book.svg" : sb.Book.ImageUrl,
                url = "/Books/Details/" + sb.BookId,
                affiliateUrl = sb.Book.AffiliateUrl
            })
            .ToListAsync();
    }

    private async Task SignInStudentAsync(StudentUser user, bool isPersistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new("Provider", user.Provider)
        };

        if (!string.IsNullOrWhiteSpace(user.AvatarUrl))
        {
            claims.Add(new("AvatarUrl", user.AvatarUrl));
        }

        var identity = new ClaimsIdentity(claims, AuthSchemes.StudentCookie);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            AuthSchemes.StudentCookie,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = isPersistent,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14)
            });
    }

    private StudentAuthPageViewModel BuildAuthPageModel(string tab, string? returnUrl)
    {
        return new StudentAuthPageViewModel
        {
            ActiveTab = string.Equals(tab, "register", StringComparison.OrdinalIgnoreCase) ? "register" : "login",
            ReturnUrl = returnUrl,
            GoogleConfigured = IsGoogleConfigured(),
            FacebookConfigured = IsFacebookConfigured(),
            Login = new StudentLoginViewModel { ReturnUrl = returnUrl },
            Register = new StudentRegisterViewModel { ReturnUrl = returnUrl }
        };
    }

    private bool IsGoogleConfigured() =>
        !string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientId"]) &&
        !string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientSecret"]);

    private bool IsFacebookConfigured() =>
        !string.IsNullOrWhiteSpace(_configuration["Authentication:Facebook:AppId"]) &&
        !string.IsNullOrWhiteSpace(_configuration["Authentication:Facebook:AppSecret"]);

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }
}
