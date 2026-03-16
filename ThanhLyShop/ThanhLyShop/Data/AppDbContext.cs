using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Models;

namespace ThanhLyShop.Data
{
    // AppDbContext là "cầu nối" giữa code C# và SQL Server
    // Mỗi DbSet<T> tương ứng với 1 bảng trong database
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Mỗi dòng này = 1 bảng trong SQL Server
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Đặt tên bảng cho dễ nhìn trong SQL Server
            modelBuilder.Entity<NguoiDung>().ToTable("NguoiDung");
            modelBuilder.Entity<DanhMuc>().ToTable("DanhMuc");
            modelBuilder.Entity<SanPham>().ToTable("SanPham");
            modelBuilder.Entity<DonHang>().ToTable("DonHang");
            modelBuilder.Entity<ChiTietDonHang>().ToTable("ChiTietDonHang");

            // Tạo dữ liệu mẫu cho DanhMuc
            modelBuilder.Entity<DanhMuc>().HasData(
                new DanhMuc { Id = 1, TenDanhMuc = "Điện tử", MoTa = "Điện thoại, laptop, máy tính..." },
                new DanhMuc { Id = 2, TenDanhMuc = "Nội thất", MoTa = "Bàn, ghế, tủ, kệ..." },
                new DanhMuc { Id = 3, TenDanhMuc = "Quần áo", MoTa = "Áo, quần, giày dép..." },
                new DanhMuc { Id = 4, TenDanhMuc = "Sách vở", MoTa = "Sách giáo khoa, truyện..." }
            );
        }
    }
}