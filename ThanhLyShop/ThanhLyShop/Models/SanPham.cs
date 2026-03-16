using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThanhLyShop.Models
{
    // Bảng sản phẩm thanh lý
    public class SanPham
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(200, ErrorMessage = "Tên sản phẩm tối đa 200 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string TenSanPham { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mô tả")]
        [Display(Name = "Mô tả")]
        public string MoTa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Range(1000, 999999999, ErrorMessage = "Giá phải từ 1,000đ trở lên")]
        [Display(Name = "Giá bán (VNĐ)")]
        [Column(TypeName = "decimal(18,0)")]
        public decimal Gia { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(0, 9999, ErrorMessage = "Số lượng phải từ 0 đến 9999")]
        [Display(Name = "Số lượng còn lại")]
        public int SoLuong { get; set; }

        [Display(Name = "Hình ảnh")]
        public string? HinhAnh { get; set; } // Lưu đường dẫn ảnh

        [Display(Name = "Tình trạng")]
        public string TinhTrang { get; set; } = "Còn hàng"; // Còn hàng / Hết hàng

        [Display(Name = "Ngày đăng")]
        public DateTime NgayDang { get; set; } = DateTime.Now;

        // Khóa ngoại - liên kết với DanhMuc
        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int DanhMucId { get; set; }

        // Navigation property - EF Core dùng cái này để JOIN bảng
        public DanhMuc? DanhMuc { get; set; }
    }
}