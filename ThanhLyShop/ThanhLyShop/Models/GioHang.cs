namespace ThanhLyShop.Models
{
    // Đại diện cho 1 sản phẩm trong giỏ hàng
    // Lưu trong Session dạng JSON, không lưu vào Database
    public class GioHangItem
    {
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }

        // Tự tính thành tiền = Giá x Số lượng
        public decimal ThanhTien => Gia * SoLuong;
    }
}