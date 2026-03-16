using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Filters;
using ThanhLyShop.Helpers;
using ThanhLyShop.Models;

namespace ThanhLyShop.Areas.Client.Controllers
{
    [Area("Client")]
    public class GioHangController : Controller
    {
        private readonly AppDbContext _context;

        public GioHangController(AppDbContext context)
        {
            _context = context;
        }

        // Xem giỏ hàng
        public IActionResult Index()
        {
            var gioHang = GioHangHelper.LayGioHang(HttpContext.Session);
            return View(gioHang);
        }

        // Thêm vào giỏ hàng
        [HttpPost]
        public async Task<IActionResult> ThemVaoGio(int sanPhamId, int soLuong = 1)
        {
            var sanPham = await _context.SanPhams.FindAsync(sanPhamId);
            if (sanPham == null) return NotFound();

            if (sanPham.SoLuong <= 0)
            {
                TempData["Loi"] = "Sản phẩm này đã hết hàng!";
                return RedirectToAction("ChiTiet", "SanPham",
                    new { area = "Client", id = sanPhamId });
            }

            var gioHang = GioHangHelper.LayGioHang(HttpContext.Session);

            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var item = gioHang.FirstOrDefault(x => x.SanPhamId == sanPhamId);
            if (item != null)
            {
                // Đã có → tăng số lượng
                item.SoLuong += soLuong;
            }
            else
            {
                // Chưa có → thêm mới
                gioHang.Add(new GioHangItem
                {
                    SanPhamId = sanPham.Id,
                    TenSanPham = sanPham.TenSanPham,
                    Gia = sanPham.Gia,
                    SoLuong = soLuong,
                    HinhAnh = sanPham.HinhAnh
                });
            }

            GioHangHelper.LuuGioHang(HttpContext.Session, gioHang);

            TempData["ThanhCong"] = $"Đã thêm '{sanPham.TenSanPham}' vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        // Cập nhật số lượng
        [HttpPost]
        public IActionResult CapNhatSoLuong(int sanPhamId, int soLuong)
        {
            var gioHang = GioHangHelper.LayGioHang(HttpContext.Session);
            var item = gioHang.FirstOrDefault(x => x.SanPhamId == sanPhamId);

            if (item != null)
            {
                if (soLuong <= 0)
                    gioHang.Remove(item);
                else
                    item.SoLuong = soLuong;
            }

            GioHangHelper.LuuGioHang(HttpContext.Session, gioHang);
            return RedirectToAction("Index");
        }

        // Xóa 1 sản phẩm khỏi giỏ
        [HttpPost]
        public IActionResult XoaKhoiGio(int sanPhamId)
        {
            var gioHang = GioHangHelper.LayGioHang(HttpContext.Session);
            var item = gioHang.FirstOrDefault(x => x.SanPhamId == sanPhamId);

            if (item != null)
                gioHang.Remove(item);

            GioHangHelper.LuuGioHang(HttpContext.Session, gioHang);
            TempData["ThanhCong"] = "Đã xóa sản phẩm khỏi giỏ hàng!";
            return RedirectToAction("Index");
        }

        // Hiện form thanh toán
        [HttpGet]
        [YeuCauDangNhap]
        public async Task<IActionResult> ThanhToan()
        {
            var gioHang = GioHangHelper.LayGioHang(HttpContext.Session);
            if (!gioHang.Any())
            {
                TempData["Loi"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index");
            }

            // Lấy địa chỉ mặc định từ tài khoản
            int nguoiDungId = HttpContext.Session.GetInt32("TaiKhoanId") ?? 0;
            var nguoiDung = await _context.NguoiDungs.FindAsync(nguoiDungId);
            ViewBag.DiaChiMacDinh = nguoiDung?.DiaChi ?? "";
            ViewBag.HoTen = nguoiDung?.HoTen ?? "";
            ViewBag.SoDienThoai = nguoiDung?.SoDienThoai ?? "";

            return View(gioHang);
        }

        // Xử lý thanh toán → tạo đơn hàng
        [HttpPost]
        [YeuCauDangNhap]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThanhToan(string diaChiGiao, string? ghiChu)
        {
            var gioHang = GioHangHelper.LayGioHang(HttpContext.Session);
            if (!gioHang.Any())
            {
                TempData["Loi"] = "Giỏ hàng trống!";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrEmpty(diaChiGiao))
            {
                TempData["Loi"] = "Vui lòng nhập địa chỉ giao hàng!";
                return RedirectToAction("ThanhToan");
            }

            int nguoiDungId = HttpContext.Session.GetInt32("TaiKhoanId") ?? 0;

            // Tạo đơn hàng mới
            var donHang = new DonHang
            {
                NguoiDungId = nguoiDungId,
                NgayDat = DateTime.Now,
                DiaChiGiao = diaChiGiao,
                GhiChu = ghiChu,
                TrangThai = "ChoDuyet",
                TongTien = gioHang.Sum(x => x.ThanhTien),
                DanhSachChiTiet = gioHang.Select(x => new ChiTietDonHang
                {
                    SanPhamId = x.SanPhamId,
                    SoLuong = x.SoLuong,
                    GiaTaiThoiDiemMua = x.Gia
                }).ToList()
            };

            _context.DonHangs.Add(donHang);

            // Trừ số lượng tồn kho
            foreach (var item in gioHang)
            {
                var sanPham = await _context.SanPhams.FindAsync(item.SanPhamId);
                if (sanPham != null)
                    sanPham.SoLuong -= item.SoLuong;
            }

            await _context.SaveChangesAsync();

            // Xóa giỏ hàng sau khi đặt thành công
            GioHangHelper.XoaGioHang(HttpContext.Session);

            TempData["ThanhCong"] = $"Đặt hàng thành công! Mã đơn: #{donHang.Id}";
            return RedirectToAction("DatHangThanhCong", new { id = donHang.Id });
        }

        // Trang đặt hàng thành công
        public async Task<IActionResult> DatHangThanhCong(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.DanhSachChiTiet)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (donHang == null) return NotFound();
            return View(donHang);
        }
    }
}