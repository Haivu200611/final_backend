using System.ComponentModel.DataAnnotations;

namespace ThanhLyShop.Models
{
    // Bảng danh mục sản phẩm (VD: Điện tử, Nội thất, Quần áo...)
    public class DanhMuc
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự")]
        [Display(Name = "Tên danh mục")]
        public string TenDanhMuc { get; set; } = string.Empty;

        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        // 1 DanhMuc có nhiều SanPham (quan hệ 1-nhiều)
        public ICollection<SanPham> DanhSachSanPham { get; set; } = new List<SanPham>();
    }
}