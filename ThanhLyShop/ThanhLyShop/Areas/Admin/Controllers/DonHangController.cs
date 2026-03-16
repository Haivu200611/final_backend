using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Filters;

namespace ThanhLyShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [YeuCauAdmin]
    public class DonHangController : Controller
    {
        private readonly AppDbContext _context;

        public DonHangController(AppDbContext context)
        {
            _context = context;
        }

        // Danh sách đơn hàng + lọc theo trạng thái
        public async Task<IActionResult> Index(string? trangThai)
        {
            var query = _context.DonHangs
                .Include(d => d.NguoiDung)
                .AsQueryable();

            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(d => d.TrangThai == trangThai);
                ViewBag.TrangThaiLoc = trangThai;
            }

            var danhSach = await query
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            // Đếm theo từng trạng thái để hiện badge
            ViewBag.SoChoDuyet = await _context.DonHangs
                .CountAsync(d => d.TrangThai == "ChoDuyet");
            ViewBag.SoDangGiao = await _context.DonHangs
                .CountAsync(d => d.TrangThai == "DangGiao");
            ViewBag.SoHoanThanh = await _context.DonHangs
                .CountAsync(d => d.TrangThai == "HoanThanh");
            ViewBag.SoDaHuy = await _context.DonHangs
                .CountAsync(d => d.TrangThai == "DaHuy");

            return View(danhSach);
        }

        // Xem chi tiết đơn hàng
        public async Task<IActionResult> ChiTiet(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.NguoiDung)
                .Include(d => d.DanhSachChiTiet)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (donHang == null) return NotFound();
            return View(donHang);
        }

        // Cập nhật trạng thái đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int id, string trangThai)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return NotFound();

            donHang.TrangThai = trangThai;
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = $"Đã cập nhật trạng thái thành: {trangThai}";
            return RedirectToAction("ChiTiet", new { id });
        }
    }
}