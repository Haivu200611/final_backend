using System.ComponentModel.DataAnnotations.Schema;

namespace ThanhLyShop.Models
{
    // Bảng chi tiết từng sản phẩm trong đơn hàng
    public class ChiTietDonHang
    {
        public int Id { get; set; }

        public int SoLuong { get; set; }

        // Lưu giá TẠI THỜI ĐIỂM mua (vì giá có thể thay đổi sau này)
        [Column(TypeName = "decimal(18,0)")]
        public decimal GiaTaiThoiDiemMua { get; set; }

        // Khóa ngoại
        public int DonHangId { get; set; }
        public DonHang? DonHang { get; set; }

        public int SanPhamId { get; set; }
        public SanPham? SanPham { get; set; }
    }
}