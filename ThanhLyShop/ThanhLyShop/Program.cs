using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Models;

var builder = WebApplication.CreateBuilder(args);

// ① Đăng ký DbContext - đọc connection string từ appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("KetNoiCSDL")));

// ② Đăng ký Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ③ Đăng ký MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ④ Tạo dữ liệu mẫu khi khởi động lần đầu
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Tự động tạo database nếu chưa có
    context.Database.Migrate();

    // Tạo danh mục mẫu nếu chưa có
    if (!context.DanhMucs.Any())
    {
        context.DanhMucs.AddRange(
            new DanhMuc { TenDanhMuc = "Dien tu", MoTa = "Dien thoai, laptop, may tinh..." },
            new DanhMuc { TenDanhMuc = "Noi that", MoTa = "Ban, ghe, tu, ke..." },
            new DanhMuc { TenDanhMuc = "Quan ao", MoTa = "Ao, quan, giay dep..." },
            new DanhMuc { TenDanhMuc = "Sach vo", MoTa = "Sach giao khoa, truyen..." }
        );
        context.SaveChanges();
    }

    // Tạo tài khoản Admin nếu chưa có
    if (!context.NguoiDungs.Any())
    {
        context.NguoiDungs.Add(new NguoiDung
        {
            HoTen = "Admin",
            Email = "admin@thanhlyshop.com",
            SoDienThoai = "0338440082",
            DiaChi = "Ha Noi",
            MatKhauHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            VaiTro = "Admin",
            NgayDangKy = DateTime.Now
        });
        context.SaveChanges();
    }
}

// ⑤ Cấu hình pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();       // Phải trước UseAuthorization
app.UseAuthorization();

// ⑥ Route cho Areas (Admin / Client)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// ⑦ Route mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();