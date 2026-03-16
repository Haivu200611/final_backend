using System.ComponentModel.DataAnnotations;

namespace ThanhLyShop.Models
{
    // Bảng người dùng (cả Admin lẫn User thường)
    public class NguoiDung
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^(0[3|5|7|8|9])+([0-9]{8})$",
            ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        // Lưu mật khẩu đã được mã hóa (KHÔNG bao giờ lưu plain text!)
        public string MatKhauHash { get; set; } = string.Empty;

        // "Admin" hoặc "KhachHang"
        [Display(Name = "Vai trò")]
        public string VaiTro { get; set; } = "KhachHang";

        [Display(Name = "Ngày đăng ký")]
        public DateTime NgayDangKy { get; set; } = DateTime.Now;

        public ICollection<DonHang> DanhSachDonHang { get; set; } = new List<DonHang>();
    }
}
