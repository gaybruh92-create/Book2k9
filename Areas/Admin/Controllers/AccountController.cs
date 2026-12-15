using Bookstore2k9.Areas.Admin.Models;
using Bookstore2k9.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore2k9.Areas.Admin.Controllers;

[Area("Admin")]
[AdminEmailAuthorize]
public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    [HttpGet("/Admin/Login")]
    public IActionResult LoginShortcut(string? returnUrl = null)
    {
        return Login(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        return Login(model.ReturnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AuthSchemes.AdminCookie);
        await HttpContext.SignOutAsync(AuthSchemes.StudentCookie);
        return RedirectToAction("Index", "Home", new { area = "" });
    }
}
