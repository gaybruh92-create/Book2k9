using Microsoft.AspNetCore.Authentication.Cookies;

namespace Bookstore2k9.Services;

public static class AuthSchemes
{
    public const string AdminCookie = CookieAuthenticationDefaults.AuthenticationScheme;
    public const string StudentCookie = "StudentCookie";
    public const string ExternalCookie = "ExternalCookie";
}
