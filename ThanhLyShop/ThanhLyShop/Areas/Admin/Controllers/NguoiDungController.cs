using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Filters;

namespace ThanhLyShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [YeuCauAdmin]
    public class NguoiDungController : Controller
    {
        private readonly AppDbContext _context;

        public NguoiDungController(AppDbContext context)
        {
            _context = context;
        }

        // Danh sách người dùng + tìm kiếm
        public async Task<IActionResult> Index(string? tuKhoa)
        {
            var query = _context.NguoiDungs.AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(n => n.HoTen.Contains(tuKhoa)
                                      || n.Email.Contains(tuKhoa));
                ViewBag.TuKhoa = tuKhoa;
            }

            var danhSach = await query
                .OrderByDescending(n => n.NgayDangKy)
                .ToListAsync();

            return View(danhSach);
        }

        // Khóa / Mở khóa tài khoản (đổi vai trò)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiVaiTro(int id)
        {
            var nguoiDung = await _context.NguoiDungs.FindAsync(id);
            if (nguoiDung == null) return NotFound();

            // Không cho đổi vai trò của chính mình
            int? idHienTai = HttpContext.Session.GetInt32("TaiKhoanId");
            if (nguoiDung.Id == idHienTai)
            {
                TempData["Loi"] = "Không thể thay đổi vai trò của chính mình!";
                return RedirectToAction("Index");
            }

            // Đổi qua lại giữa Admin và KhachHang
            nguoiDung.VaiTro = nguoiDung.VaiTro == "Admin" ? "KhachHang" : "Admin";
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = $"Đã đổi vai trò của {nguoiDung.HoTen} thành {nguoiDung.VaiTro}!";
            return RedirectToAction("Index");
        }

        // Xóa người dùng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var nguoiDung = await _context.NguoiDungs.FindAsync(id);
            if (nguoiDung == null) return NotFound();

            int? idHienTai = HttpContext.Session.GetInt32("TaiKhoanId");
            if (nguoiDung.Id == idHienTai)
            {
                TempData["Loi"] = "Không thể xóa tài khoản của chính mình!";
                return RedirectToAction("Index");
            }

            _context.NguoiDungs.Remove(nguoiDung);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Xóa người dùng thành công!";
            return RedirectToAction("Index");
        }
    }
}