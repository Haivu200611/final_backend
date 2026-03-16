using Org.BouncyCastle.Crypto.Generators;

namespace ThanhLyShop.Helpers
{
    // Class này dùng để mã hóa mật khẩu trước khi lưu vào DB
    // TUYỆT ĐỐI không lưu mật khẩu dạng plain text → bị trừ điểm nặng!
    public class MatKhauHelper
    {
        // Mã hóa mật khẩu bằng BCrypt
        public static string MaHoa(string matKhau)
        {
            return BCrypt.Net.BCrypt.HashPassword(matKhau);
        }

        // Kiểm tra mật khẩu nhập vào có khớp với mật khẩu đã mã hóa không
        public static bool KiemTra(string matKhauNhapVao, string matKhauDaMaHoa)
        {
            return BCrypt.Net.BCrypt.Verify(matKhauNhapVao, matKhauDaMaHoa);
        }
    }
}