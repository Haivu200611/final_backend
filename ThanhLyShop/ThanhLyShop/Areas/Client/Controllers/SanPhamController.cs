using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using X.PagedList;
using X.PagedList.Extensions;

namespace ThanhLyShop.Areas.Client.Controllers
{
    [Area("Client")]
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;

        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        // Danh sách sản phẩm + tìm kiếm + lọc danh mục + phân trang
        public async Task<IActionResult> Index(
            string? tuKhoa, int? danhMucId, int? trang)
        {
            int soTrangHienTai = trang ?? 1;
            int soSanPhamMoiTrang = 9;

            var query = _context.SanPhams
                .Include(s => s.DanhMuc)
                .Where(s => s.SoLuong > 0) // Chỉ hiện hàng còn
                .AsQueryable();

            // Tìm kiếm theo tên
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(s => s.TenSanPham.Contains(tuKhoa)
                                      || s.MoTa.Contains(tuKhoa));
                ViewBag.TuKhoa = tuKhoa;
            }

            // Lọc theo danh mục
            if (danhMucId.HasValue)
            {
                query = query.Where(s => s.DanhMucId == danhMucId);
                ViewBag.DanhMucId = danhMucId;
            }

            query = query.OrderByDescending(s => s.NgayDang);

            var danhSach = await query
                .ToListAsync();

            var danhSachPhanTrang = danhSach
                .ToPagedList(soTrangHienTai, soSanPhamMoiTrang);

            // Lấy danh sách danh mục cho sidebar lọc
            ViewBag.DanhMucs = await _context.DanhMucs.ToListAsync();

            return View(danhSachPhanTrang);
        }

        // Xem chi tiết sản phẩm
        public async Task<IActionResult> ChiTiet(int id)
        {
            var sanPham = await _context.SanPhams
                .Include(s => s.DanhMuc)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sanPham == null) return NotFound();

            // Sản phẩm liên quan (cùng danh mục)
            var sanPhamLienQuan = await _context.SanPhams
                .Where(s => s.DanhMucId == sanPham.DanhMucId
                         && s.Id != id
                         && s.SoLuong > 0)
                .Take(4)
                .ToListAsync();

            ViewBag.SanPhamLienQuan = sanPhamLienQuan;

            return View(sanPham);
        }
    }
}