using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Models;

namespace ThanhLyShop.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NguoiDung>().ToTable("NguoiDung");
            modelBuilder.Entity<DanhMuc>().ToTable("DanhMuc");
            modelBuilder.Entity<SanPham>().ToTable("SanPham");
            modelBuilder.Entity<DonHang>().ToTable("DonHang");
            modelBuilder.Entity<ChiTietDonHang>().ToTable("ChiTietDonHang");

            // Dữ liệu mẫu DanhMuc
            modelBuilder.Entity<DanhMuc>().HasData(
                new DanhMuc { Id = 1, TenDanhMuc = "Dien tu", MoTa = "Dien thoai, laptop..." },
                new DanhMuc { Id = 2, TenDanhMuc = "Noi that", MoTa = "Ban, ghe, tu, ke..." },
                new DanhMuc { Id = 3, TenDanhMuc = "Quan ao", MoTa = "Ao, quan, giay dep..." },
                new DanhMuc { Id = 4, TenDanhMuc = "Sach vo", MoTa = "Sach giao khoa, truyen..." }
            );

            // ✅ Hash cố định - KHÔNG dùng BCrypt.HashPassword() ở đây
            // Đây là hash của chuỗi "Admin@123" đã tạo sẵn
            modelBuilder.Entity<NguoiDung>().HasData(
                new NguoiDung
                {
                    Id = 1,
                    HoTen = "Admin",
                    Email = "admin@thanhlyshop.com",
                    SoDienThoai = "0338440082",
                    DiaChi = "Ha Noi",
                    MatKhauHash = "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.",
                    VaiTro = "Admin",
                    NgayDangKy = new DateTime(2026, 3, 16)
                }
            );
        }
    }
}