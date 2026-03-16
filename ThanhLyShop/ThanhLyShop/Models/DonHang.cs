using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThanhLyShop.Models
{
    public class DonHang
    {
        public int Id { get; set; }

        [Display(Name = "Mã đơn hàng")]
        public string MaDonHang { get; set; } = string.Empty;

        [Display(Name = "Ngày đặt")]
        public DateTime NgayDat { get; set; } = DateTime.Now;

        [Display(Name = "Tổng tiền")]
        [Column(TypeName = "decimal(18,0)")]
        public decimal TongTien { get; set; }

        // Trạng thái: "ChoDuyet" / "DangGiao" / "HoanThanh" / "DaHuy"
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "ChoDuyet";

        [Display(Name = "Địa chỉ giao hàng")]
        public string DiaChiGiao { get; set; } = string.Empty;

        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        // Khóa ngoại
        public int NguoiDungId { get; set; }
        public NguoiDung? NguoiDung { get; set; }

        // 1 DonHang có nhiều ChiTietDonHang
        public ICollection<ChiTietDonHang> DanhSachChiTiet { get; set; } = new List<ChiTietDonHang>();
    }
}