using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Filters;

namespace ThanhLyShop.Areas.Client.Controllers
{
    [Area("Client")]
    [YeuCauDangNhap] // Phải đăng nhập mới xem được
    public class DonHangController : Controller
    {
        private readonly AppDbContext _context;

        public DonHangController(AppDbContext context)
        {
            _context = context;
        }

        // Xem đơn hàng của tôi
        public async Task<IActionResult> DonHangCuaToi()
        {
            int nguoiDungId = HttpContext.Session.GetInt32("TaiKhoanId") ?? 0;

            var danhSach = await _context.DonHangs
                .Include(d => d.DanhSachChiTiet)
                    .ThenInclude(ct => ct.SanPham)
                .Where(d => d.NguoiDungId == nguoiDungId)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(danhSach);
        }

        // Xem chi tiết đơn hàng
        public async Task<IActionResult> ChiTiet(int id)
        {
            int nguoiDungId = HttpContext.Session.GetInt32("TaiKhoanId") ?? 0;

            var donHang = await _context.DonHangs
                .Include(d => d.DanhSachChiTiet)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(d => d.Id == id
                                    && d.NguoiDungId == nguoiDungId);

            // Chặn xem đơn hàng của người khác
            if (donHang == null)
            {
                TempData["Loi"] = "Không tìm thấy đơn hàng!";
                return RedirectToAction("DonHangCuaToi");
            }

            return View(donHang);
        }

        // Hủy đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDon(int id)
        {
            int nguoiDungId = HttpContext.Session.GetInt32("TaiKhoanId") ?? 0;

            var donHang = await _context.DonHangs
                .Include(d => d.DanhSachChiTiet)
                .FirstOrDefaultAsync(d => d.Id == id
                                    && d.NguoiDungId == nguoiDungId);

            if (donHang == null)
            {
                TempData["Loi"] = "Không tìm thấy đơn hàng!";
                return RedirectToAction("DonHangCuaToi");
            }

            // Chỉ hủy được đơn đang Chờ Duyệt
            if (donHang.TrangThai != "ChoDuyet")
            {
                TempData["Loi"] = "Chỉ có thể hủy đơn hàng đang chờ duyệt!";
                return RedirectToAction("ChiTiet", new { id });
            }

            // Hoàn lại số lượng tồn kho
            foreach (var ct in donHang.DanhSachChiTiet)
            {
                var sanPham = await _context.SanPhams.FindAsync(ct.SanPhamId);
                if (sanPham != null)
                    sanPham.SoLuong += ct.SoLuong;
            }

            donHang.TrangThai = "DaHuy";
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Đã hủy đơn hàng thành công!";
            return RedirectToAction("DonHangCuaToi");
        }
    }
}