using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Bookstore2k9.Services;

/// <summary>
/// Chính sách kiểm tra quyền truy cập khu vực Quản trị (chỉ chấp nhận tài khoản Email chủ shop).
/// </summary>
public static class AdminAccessPolicy
{
    public const string AllowedAdminEmail = "ducnam13082005@gmail.com";

    public static bool IsAuthorizedEmail(string? email) =>
        !string.IsNullOrWhiteSpace(email) &&
        string.Equals(email.Trim(), AllowedAdminEmail, StringComparison.OrdinalIgnoreCase);

    public static async Task<(bool IsAllowed, ClaimsPrincipal? Principal)> AuthorizeAsync(
        HttpContext httpContext,
        StudentAuthService studentAuth)
    {
        var student = await studentAuth.GetCurrentStudentAsync(httpContext);
        if (student != null)
        {
            if (!IsAuthorizedEmail(student.Email))
            {
                return (false, null);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, student.Id.ToString()),
                new(ClaimTypes.Name, student.FullName),
                new(ClaimTypes.GivenName, student.FullName),
                new(ClaimTypes.Email, student.Email),
                new(ClaimTypes.Role, "Admin")
            };
            var identity = new ClaimsIdentity(claims, AuthSchemes.StudentCookie);
            return (true, new ClaimsPrincipal(identity));
        }

        var adminAuth = await httpContext.AuthenticateAsync(AuthSchemes.AdminCookie);
        if (adminAuth.Succeeded && adminAuth.Principal != null)
        {
            var adminEmail = adminAuth.Principal.FindFirstValue(ClaimTypes.Email);
            if (IsAuthorizedEmail(adminEmail))
            {
                return (true, adminAuth.Principal);
            }

            await httpContext.SignOutAsync(AuthSchemes.AdminCookie);
        }

        return (false, null);
    }
}

/// <summary>
/// Attribute phân quyền khu vực Admin: chỉ cho phép ducanh13082007@gmail.com, chặn và chuyển hướng về trang chủ mọi tài khoản khác.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AdminEmailAuthorizeAttribute : TypeFilterAttribute
{
    public AdminEmailAuthorizeAttribute() : base(typeof(AdminEmailAuthorizeFilter))
    {
        Order = -100;
    }
}

public sealed class AdminEmailAuthorizeFilter : IAsyncAuthorizationFilter, IOrderedFilter
{
    private readonly StudentAuthService _studentAuth;

    public AdminEmailAuthorizeFilter(StudentAuthService studentAuth)
    {
        _studentAuth = studentAuth;
    }

    public int Order => -100;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var (isAllowed, principal) = await AdminAccessPolicy.AuthorizeAsync(context.HttpContext, _studentAuth);
        if (!isAllowed || principal == null)
        {
            context.Result = new RedirectToActionResult("Index", "Home", new { area = "" });
            return;
        }

        context.HttpContext.User = principal;
    }
}
