using Bookstore2k9.Data;
using Bookstore2k9.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient();
builder.Services.AddScoped<SiteInfoService>();
builder.Services.AddScoped<StudentAuthService>();
builder.Services.AddScoped<UsedBookReservationService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var authBuilder = builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = AuthSchemes.AdminCookie;
        options.DefaultAuthenticateScheme = AuthSchemes.AdminCookie;
        options.DefaultChallengeScheme = AuthSchemes.AdminCookie;
    })
    .AddCookie(AuthSchemes.AdminCookie, options =>
    {
        options.LoginPath = "/Admin/Account/Login";
        options.LogoutPath = "/Admin/Account/Logout";
        options.AccessDeniedPath = "/Admin/Account/Login";
        options.Cookie.Name = "Bookstore2k9.AdminAuth";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    })
    .AddCookie(AuthSchemes.StudentCookie, options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "Bookstore2k9.StudentAuth";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
    })
    .AddCookie(AuthSchemes.ExternalCookie, options =>
    {
        options.Cookie.Name = "Bookstore2k9.ExternalTemp";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
    });

var googleClientId = builder.Configuration["Authentication:Google:ClientId"]?.Trim();
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]?.Trim();
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    authBuilder.AddGoogle(options =>
    {
        options.SignInScheme = AuthSchemes.ExternalCookie;
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        options.ClaimActions.MapJsonKey("picture", "picture");
        options.Events.OnRemoteFailure = context =>
        {
            var reason = context.Failure?.Message ?? "Đăng nhập Google đã bị hủy hoặc thất bại.";
            context.Response.Redirect("/Account/ExternalLoginCallback?remoteError=" + Uri.EscapeDataString(reason));
            context.HandleResponse();
            return Task.CompletedTask;
        };
    });
}

var fbAppId = builder.Configuration["Authentication:Facebook:AppId"]?.Trim();
var fbAppSecret = builder.Configuration["Authentication:Facebook:AppSecret"]?.Trim();
if (!string.IsNullOrWhiteSpace(fbAppId) && !string.IsNullOrWhiteSpace(fbAppSecret))
{
    authBuilder.AddFacebook(options =>
    {
        options.SignInScheme = AuthSchemes.ExternalCookie;
        options.AppId = fbAppId;
        options.AppSecret = fbAppSecret;
        options.CallbackPath = "/signin-facebook";
        options.Fields.Add("picture");
        options.Events.OnCreatingTicket = context =>
        {
            if (context.User.TryGetProperty("picture", out var pictureObj) &&
                pictureObj.TryGetProperty("data", out var pictureData) &&
                pictureData.TryGetProperty("url", out var urlProp))
            {
                var picUrl = urlProp.GetString();
                if (!string.IsNullOrWhiteSpace(picUrl))
                {
                    context.Identity?.AddClaim(new System.Security.Claims.Claim("picture", picUrl));
                }
            }
            return Task.CompletedTask;
        };
        options.Events.OnRemoteFailure = context =>
        {
            var reason = context.Failure?.Message ?? "Đăng nhập Facebook đã bị hủy hoặc thất bại.";
            context.Response.Redirect("/Account/ExternalLoginCallback?remoteError=" + Uri.EscapeDataString(reason));
            context.HandleResponse();
            return Task.CompletedTask;
        };
    });
}

builder.Services.AddAuthorization();

var app = builder.Build();

// Seed dữ liệu mẫu (không dùng EnsureCreated)
if (!EF.IsDesignTime)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate();
        DbSeeder.Seed(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi khi migrate hoặc seed dữ liệu khởi tạo.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
