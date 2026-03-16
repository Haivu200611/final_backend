using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;

namespace ThanhLyShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy 8 sản phẩm mới nhất cho trang chủ
            var sanPhamMoi = await _context.SanPhams
                .Include(s => s.DanhMuc)
                .Where(s => s.SoLuong > 0)
                .OrderByDescending(s => s.NgayDang)
                .Take(8)
                .ToListAsync();

            return View(sanPhamMoi);
        }
    }
}