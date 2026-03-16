using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Filters;

namespace ThanhLyShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [YeuCauAdmin]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TongSanPham = await _context.SanPhams.CountAsync();
            ViewBag.TongDonHang = await _context.DonHangs.CountAsync();
            ViewBag.TongNguoiDung = await _context.NguoiDungs
                .CountAsync(n => n.VaiTro == "KhachHang");
            ViewBag.DoanhThuTongCong = await _context.DonHangs
                .Where(d => d.TrangThai == "HoanThanh")
                .SumAsync(d => (decimal?)d.TongTien) ?? 0;

            return View();
        }
    }
}