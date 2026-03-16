using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký DbContext - đọc connection string từ appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("KetNoiCSDL")));

// Đăng ký Session (dùng để lưu thông tin đăng nhập và giỏ hàng)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session hết hạn sau 30 phút
    options.Cookie.HttpOnly = true; // Bảo mật: JS không đọc được cookie
    options.Cookie.IsEssential = true;
});

// Đăng ký MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Cấu hình pipeline xử lý request
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();       // Cho phép dùng file CSS/JS/ảnh trong wwwroot
app.UseRouting();
app.UseSession();           // PHẢI đặt trước UseAuthorization
app.UseAuthorization();

// Cấu hình routing cho Areas (Admin và Client)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Route mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();