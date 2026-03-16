using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThanhLyShop.Data;
using ThanhLyShop.Filters;

namespace ThanhLyShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [YeuCauAdmin]
    public class ThongKeController : Controller
    {
        private readonly AppDbContext _context;

        public ThongKeController(AppDbContext context)
        {
            _context = context;
        }

        // ===== THỐNG KÊ DOANH THU =====
        public async Task<IActionResult> Index()
        {
            int namHienTai = DateTime.Now.Year;

            var doanhThuTheoThang = await _context.DonHangs
                .Where(d => d.TrangThai == "HoanThanh"
                       && d.NgayDat.Year == namHienTai)
                .GroupBy(d => d.NgayDat.Month)
                .Select(g => new
                {
                    Thang = g.Key,
                    DoanhThu = g.Sum(d => d.TongTien)
                })
                .OrderBy(x => x.Thang)
                .ToListAsync();

            decimal[] mangDoanhThu = new decimal[12];
            foreach (var item in doanhThuTheoThang)
                mangDoanhThu[item.Thang - 1] = item.DoanhThu;

            ViewBag.NamHienTai = namHienTai;
            ViewBag.DoanhThuTheoThang = mangDoanhThu;
            ViewBag.TongDoanhThu = mangDoanhThu.Sum();
            ViewBag.TongDonHoanThanh = await _context.DonHangs
                .CountAsync(d => d.TrangThai == "HoanThanh");
            ViewBag.TongDonHuy = await _context.DonHangs
                .CountAsync(d => d.TrangThai == "DaHuy");

            var topSanPham = await _context.ChiTietDonHangs
                .Include(ct => ct.SanPham)
                .Include(ct => ct.DonHang)
                .Where(ct => ct.DonHang!.TrangThai == "HoanThanh")
                .GroupBy(ct => new { ct.SanPhamId, ct.SanPham!.TenSanPham })
                .Select(g => new
                {
                    TenSanPham = g.Key.TenSanPham,
                    TongSoLuong = g.Sum(ct => ct.SoLuong),
                    TongDoanhThu = g.Sum(ct => ct.SoLuong * ct.GiaTaiThoiDiemMua)
                })
                .OrderByDescending(x => x.TongSoLuong)
                .Take(5)
                .ToListAsync();

            ViewBag.TopSanPham = topSanPham;

            return View();
        }

        // ===== EXPORT EXCEL =====
        public async Task<IActionResult> ExportExcel()
        {
            var donHangs = await _context.DonHangs
                .Include(d => d.NguoiDung)
                .Include(d => d.DanhSachChiTiet)
                    .ThenInclude(ct => ct.SanPham)
                .Where(d => d.TrangThai == "HoanThanh")
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Doanh Thu");

            // Tiêu đề cột
            sheet.Cell(1, 1).Value = "Mã ĐH";
            sheet.Cell(1, 2).Value = "Khách Hàng";
            sheet.Cell(1, 3).Value = "Ngày Đặt";
            sheet.Cell(1, 4).Value = "Sản Phẩm";
            sheet.Cell(1, 5).Value = "Tổng Tiền";
            sheet.Cell(1, 6).Value = "Trạng Thái";

            // Định dạng tiêu đề
            var tieuDe = sheet.Range("A1:F1");
            tieuDe.Style.Font.Bold = true;
            tieuDe.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            tieuDe.Style.Font.FontColor = XLColor.White;
            tieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Đổ dữ liệu
            int dong = 2;
            foreach (var dh in donHangs)
            {
                sheet.Cell(dong, 1).Value = dh.Id;
                sheet.Cell(dong, 2).Value = dh.NguoiDung?.HoTen ?? "";
                sheet.Cell(dong, 3).Value = dh.NgayDat.ToString("dd/MM/yyyy");
                sheet.Cell(dong, 4).Value = string.Join(", ",
                    dh.DanhSachChiTiet.Select(ct => ct.SanPham?.TenSanPham));
                sheet.Cell(dong, 5).Value = (double)dh.TongTien;
                sheet.Cell(dong, 5).Style.NumberFormat.Format = "#,##0";
                sheet.Cell(dong, 6).Value = dh.TrangThai;

                if (dong % 2 == 0)
                    sheet.Row(dong).Style.Fill.BackgroundColor = XLColor.LightCyan;

                dong++;
            }

            // Dòng tổng cộng
            sheet.Cell(dong, 4).Value = "TỔNG CỘNG:";
            sheet.Cell(dong, 4).Style.Font.Bold = true;
            sheet.Cell(dong, 5).FormulaA1 = $"SUM(E2:E{dong - 1})";
            sheet.Cell(dong, 5).Style.Font.Bold = true;
            sheet.Cell(dong, 5).Style.NumberFormat.Format = "#,##0";

            sheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            string tenFile = $"DoanhThu_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                tenFile);
        }

        // ===== EXPORT PDF =====
        public async Task<IActionResult> ExportPdf()
        {
            var donHangs = await _context.DonHangs
                .Include(d => d.NguoiDung)
                .Where(d => d.TrangThai == "HoanThanh")
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            using var stream = new MemoryStream();
            var document = new Document(PageSize.A4, 40, 40, 60, 40);
            PdfWriter.GetInstance(document, stream);
            document.Open();

            // Màu sắc dùng chung
            var mauNenHeader = new BaseColor(26, 26, 46);
            var mauTrang = new BaseColor(255, 255, 255);
            var mauXamNhat = new BaseColor(240, 248, 255);
            var mauXam = new BaseColor(220, 220, 220);
            var mauDen = new BaseColor(0, 0, 0);

            // Font
            string fontPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                "arial.ttf");

            BaseFont baseFont;
            try
            {
                baseFont = BaseFont.CreateFont(
                    fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            }
            catch
            {
                baseFont = BaseFont.CreateFont(
                    BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            }

            var fontTieuDe = new iTextSharp.text.Font(
                baseFont, 18, iTextSharp.text.Font.BOLD, mauDen);
            var fontBold = new iTextSharp.text.Font(
                baseFont, 10, iTextSharp.text.Font.BOLD, mauDen);
            var fontTrang = new iTextSharp.text.Font(
                baseFont, 10, iTextSharp.text.Font.BOLD, mauTrang);
            var fontThuong = new iTextSharp.text.Font(
                baseFont, 9, iTextSharp.text.Font.NORMAL, mauDen);

            // Tiêu đề báo cáo
            document.Add(new Paragraph("BAO CAO DOANH THU\n", fontTieuDe)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 5
            });

            document.Add(new Paragraph(
                $"Xuat ngay: {DateTime.Now:dd/MM/yyyy HH:mm}\n\n", fontThuong)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 15
            });

            // Bảng dữ liệu
            var bang = new PdfPTable(5) { WidthPercentage = 100 };
            bang.SetWidths(new float[] { 1f, 3f, 2f, 2f, 2f });

            // Hàm thêm ô header
            void ThemCotHeader(string text)
            {
                bang.AddCell(new PdfPCell(new Phrase(text, fontTrang))
                {
                    BackgroundColor = mauNenHeader,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 8
                });
            }

            // Hàm thêm ô dữ liệu
            void ThemCot(string text, BaseColor mauNen,
                int align = Element.ALIGN_LEFT)
            {
                bang.AddCell(new PdfPCell(new Phrase(text, fontThuong))
                {
                    BackgroundColor = mauNen,
                    HorizontalAlignment = align,
                    Padding = 6
                });
            }

            // Header
            ThemCotHeader("Ma DH");
            ThemCotHeader("Khach Hang");
            ThemCotHeader("Ngay Dat");
            ThemCotHeader("Tong Tien");
            ThemCotHeader("Trang Thai");

            // Dữ liệu
            decimal tongCong = 0;
            bool dongChan = false;

            foreach (var dh in donHangs)
            {
                var mauNen = dongChan ? mauXamNhat : mauTrang;

                ThemCot($"#{dh.Id}", mauNen, Element.ALIGN_CENTER);
                ThemCot(dh.NguoiDung?.HoTen ?? "", mauNen);
                ThemCot(dh.NgayDat.ToString("dd/MM/yyyy"), mauNen,
                    Element.ALIGN_CENTER);
                ThemCot($"{dh.TongTien:N0}d", mauNen, Element.ALIGN_RIGHT);
                ThemCot(dh.TrangThai, mauNen, Element.ALIGN_CENTER);

                tongCong += dh.TongTien;
                dongChan = !dongChan;
            }

            // Dòng tổng cộng
            bang.AddCell(new PdfPCell(new Phrase(""))
            {
                Border = 0,
                Colspan = 3
            });

            bang.AddCell(new PdfPCell(new Phrase("TONG CONG:", fontBold))
            {
                HorizontalAlignment = Element.ALIGN_RIGHT,
                Padding = 8,
                BackgroundColor = mauXam
            });

            bang.AddCell(new PdfPCell(new Phrase($"{tongCong:N0}d", fontBold))
            {
                HorizontalAlignment = Element.ALIGN_RIGHT,
                Padding = 8,
                BackgroundColor = mauXam
            });

            document.Add(bang);
            document.Close();

            string tenFile = $"BaoCaoDoanhThu_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            return File(stream.ToArray(), "application/pdf", tenFile);
        }
    }
}