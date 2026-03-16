using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Filters;
using ThanhLyShop.Models;
using X.PagedList;
using X.PagedList.Extensions;

namespace ThanhLyShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [YeuCauAdmin]
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env; // Dùng để lưu file ảnh

        public SanPhamController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Danh sách sản phẩm + tìm kiếm + phân trang
        public async Task<IActionResult> Index(string? tuKhoa, int? trang)
        {
            int soTrangHienTai = trang ?? 1;
            int soSanPhamMoiTrang = 8;

            var query = _context.SanPhams
                .Include(s => s.DanhMuc)
                .AsQueryable();

            // Tìm kiếm theo tên
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(s => s.TenSanPham.Contains(tuKhoa));
                ViewBag.TuKhoa = tuKhoa;
            }

            // Lấy toàn bộ ra list trước, rồi mới phân trang
            var danhSachTatCa = await query
                .OrderByDescending(s => s.NgayDang)
                .ToListAsync(); // ← ToListAsync thay vì ToPagedListAsync

            // Phân trang từ list
            var danhSach = danhSachTatCa.ToPagedList(soTrangHienTai, soSanPhamMoiTrang);

            return View(danhSach);
        }

        // Hiện form thêm sản phẩm
        [HttpGet]
        public async Task<IActionResult> TaoMoi()
        {
            // Đổ danh sách danh mục vào dropdown
            ViewBag.DanhMucs = new SelectList(
                await _context.DanhMucs.ToListAsync(), "Id", "TenDanhMuc");
            return View();
        }

        // Xử lý thêm sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(SanPham sanPham, IFormFile? fileAnh)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.DanhMucs = new SelectList(
                    await _context.DanhMucs.ToListAsync(), "Id", "TenDanhMuc");
                return View(sanPham);
            }

            // Xử lý upload ảnh
            if (fileAnh != null && fileAnh.Length > 0)
            {
                string tenFile = Guid.NewGuid().ToString() +
                                 Path.GetExtension(fileAnh.FileName);
                string duongDanLuu = Path.Combine(
                    _env.WebRootPath, "images", "sanpham", tenFile);

                // Tạo thư mục nếu chưa có
                Directory.CreateDirectory(Path.GetDirectoryName(duongDanLuu)!);

                using var stream = new FileStream(duongDanLuu, FileMode.Create);
                await fileAnh.CopyToAsync(stream);

                sanPham.HinhAnh = "/images/sanpham/" + tenFile;
            }

            sanPham.NgayDang = DateTime.Now;
            _context.SanPhams.Add(sanPham);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Thêm sản phẩm thành công!";
            return RedirectToAction("Index");
        }

        // Hiện form sửa
        [HttpGet]
        public async Task<IActionResult> ChinhSua(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            ViewBag.DanhMucs = new SelectList(
                await _context.DanhMucs.ToListAsync(), "Id", "TenDanhMuc",
                sanPham.DanhMucId); // Chọn sẵn danh mục hiện tại
            return View(sanPham);
        }

        // Xử lý sửa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(SanPham sanPham, IFormFile? fileAnh)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.DanhMucs = new SelectList(
                    await _context.DanhMucs.ToListAsync(), "Id", "TenDanhMuc");
                return View(sanPham);
            }

            // Xử lý ảnh mới nếu có upload
            if (fileAnh != null && fileAnh.Length > 0)
            {
                string tenFile = Guid.NewGuid().ToString() +
                                 Path.GetExtension(fileAnh.FileName);
                string duongDanLuu = Path.Combine(
                    _env.WebRootPath, "images", "sanpham", tenFile);

                Directory.CreateDirectory(Path.GetDirectoryName(duongDanLuu)!);

                using var stream = new FileStream(duongDanLuu, FileMode.Create);
                await fileAnh.CopyToAsync(stream);

                sanPham.HinhAnh = "/images/sanpham/" + tenFile;
            }

            _context.SanPhams.Update(sanPham);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Cập nhật sản phẩm thành công!";
            return RedirectToAction("Index");
        }

        // Xóa sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            _context.SanPhams.Remove(sanPham);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Xóa sản phẩm thành công!";
            return RedirectToAction("Index");
        }
    }
}