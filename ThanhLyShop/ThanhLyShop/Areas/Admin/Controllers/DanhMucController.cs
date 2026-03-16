using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Filters;
using ThanhLyShop.Models;

namespace ThanhLyShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [YeuCauAdmin]
    public class DanhMucController : Controller
    {
        private readonly AppDbContext _context;

        public DanhMucController(AppDbContext context)
        {
            _context = context;
        }

        // Danh sách danh mục
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.DanhMucs
                .Include(d => d.DanhSachSanPham)
                .ToListAsync();
            return View(danhSach);
        }

        // Hiện form thêm mới
        [HttpGet]
        public IActionResult TaoMoi() => View();

        // Xử lý thêm mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(DanhMuc danhMuc)
        {
            if (!ModelState.IsValid)
                return View(danhMuc);

            _context.DanhMucs.Add(danhMuc);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Thêm danh mục thành công!";
            return RedirectToAction("Index");
        }

        // Hiện form sửa
        [HttpGet]
        public async Task<IActionResult> ChinhSua(int id)
        {
            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc == null) return NotFound();
            return View(danhMuc);
        }

        // Xử lý sửa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(DanhMuc danhMuc)
        {
            if (!ModelState.IsValid)
                return View(danhMuc);

            _context.DanhMucs.Update(danhMuc);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Cập nhật danh mục thành công!";
            return RedirectToAction("Index");
        }

        // Xóa danh mục
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc == null) return NotFound();

            bool coSanPham = await _context.SanPhams.AnyAsync(s => s.DanhMucId == id);
            if (coSanPham)
            {
                TempData["Loi"] = "Không thể xóa vì danh mục đang có sản phẩm!";
                return RedirectToAction("Index");
            }

            _context.DanhMucs.Remove(danhMuc);
            await _context.SaveChangesAsync();

            TempData["ThanhCong"] = "Xóa danh mục thành công!";
            return RedirectToAction("Index");
        }
    }
}