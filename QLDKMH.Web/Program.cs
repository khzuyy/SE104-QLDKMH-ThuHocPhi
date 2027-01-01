using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.WebEncoders;
using QLDKMH.BUS;
using QLDKMH.Web.Filters;

// Money and dates use Vietnamese formatting on any host. Form binding follows this culture too.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("vi-VN");

var builder = WebApplication.CreateBuilder(args);

var connStr = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Thiếu chuỗi kết nối DefaultConnection trong appsettings.json.");

AppConfigBUS.ConfigureDatabase(connStr);
if (builder.Environment.IsDevelopment())
    TaiKhoanBUS.Instance.EnsureDemoPasswordsSeeded();
else
    TaiKhoanBUS.Instance.KhoiTaoMatKhauAdmin(builder.Configuration["AdminInitialPassword"]);

// Xuất trực tiếp ký tự Unicode tiếng Việt UTF-8 thay vì HTML entity &#x...
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

builder.Services.AddControllersWithViews(options => options.Filters.Add<LayoutDataFilter>());
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "QLDKMH_UIT_Auth_v2";
        options.LoginPath = "/TaiKhoan/DangNhap";
        options.AccessDeniedPath = "/TaiKhoan/TuChoiTruyCap";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        // A locked, deleted or re-assigned account loses its session on the very next request.
        options.Events.OnValidatePrincipal = async context =>
        {
            var user = context.Principal!;
            if (!TaiKhoanBUS.Instance.PhienConHieuLuc(user.Identity?.Name, user.FindFirstValue(ClaimTypes.Role)))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
