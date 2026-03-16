using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Helpers;
using ThanhLyShop.Models;
using ThanhLyShop.ViewModels;

namespace ThanhLyShop.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly AppDbContext _context;

        public TaiKhoanController(AppDbContext context)
        {
            _context = context;
        }

        // ================================
        // ĐĂNG KÝ
        // ================================

        // GET: /TaiKhoan/DangKy → Hiện form đăng ký
        [HttpGet]
        public IActionResult DangKy()
        {
            // Nếu đã đăng nhập rồi thì chuyển về trang chủ
            if (HttpContext.Session.GetString("TaiKhoanEmail") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: /TaiKhoan/DangKy → Xử lý form đăng ký
        [HttpPost]
        [ValidateAntiForgeryToken] // Chống tấn công CSRF
        public async Task<IActionResult> DangKy(DangKyViewModel model)
        {
            // Kiểm tra validate có lỗi không
            if (!ModelState.IsValid)
                return View(model);

            // Kiểm tra email đã tồn tại chưa
            bool emailDaTonTai = await _context.NguoiDungs
                .AnyAsync(x => x.Email == model.Email);

            if (emailDaTonTai)
            {
                ModelState.AddModelError("Email", "Email này đã được đăng ký");
                return View(model);
            }

            // Tạo người dùng mới
            var nguoiDungMoi = new NguoiDung
            {
                HoTen = model.HoTen,
                Email = model.Email,
                SoDienThoai = model.SoDienThoai,
                DiaChi = model.DiaChi,
                MatKhauHash = MatKhauHelper.MaHoa(model.MatKhau), // Mã hóa mật khẩu
                VaiTro = "KhachHang",
                NgayDangKy = DateTime.Now
            };

            _context.NguoiDungs.Add(nguoiDungMoi);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("DangNhap");
        }

        // ================================
        // ĐĂNG NHẬP
        // ================================

        // GET: /TaiKhoan/DangNhap → Hiện form đăng nhập
        [HttpGet]
        public IActionResult DangNhap()
        {
            if (HttpContext.Session.GetString("TaiKhoanEmail") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: /TaiKhoan/DangNhap → Xử lý đăng nhập
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(DangNhapViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Tìm người dùng theo email
            var nguoiDung = await _context.NguoiDungs
                .FirstOrDefaultAsync(x => x.Email == model.Email);

            // Kiểm tra email và mật khẩu
            if (nguoiDung == null || !MatKhauHelper.KiemTra(model.MatKhau, nguoiDung.MatKhauHash))
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View(model);
            }

            // Lưu thông tin vào Session
            HttpContext.Session.SetInt32("TaiKhoanId", nguoiDung.Id);
            HttpContext.Session.SetString("TaiKhoanEmail", nguoiDung.Email);
            HttpContext.Session.SetString("TaiKhoanHoTen", nguoiDung.HoTen);
            HttpContext.Session.SetString("TaiKhoanVaiTro", nguoiDung.VaiTro);

            // Phân quyền: Admin vào trang quản trị, KhachHang vào trang chủ
            if (nguoiDung.VaiTro == "Admin")
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        // ================================
        // ĐĂNG XUẤT
        // ================================

        public IActionResult DangXuat()
        {
            // Xóa toàn bộ Session
            HttpContext.Session.Clear();
            TempData["ThanhCong"] = "Đã đăng xuất thành công!";
            return RedirectToAction("DangNhap");
        }
    }
}