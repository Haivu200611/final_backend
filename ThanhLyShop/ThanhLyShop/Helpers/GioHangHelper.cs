using System.Text.Json;
using ThanhLyShop.Models;

namespace ThanhLyShop.Helpers
{
    // Class giúp đọc và ghi giỏ hàng vào Session
    public class GioHangHelper
    {
        private const string KeyGioHang = "GioHang";

        // Lấy giỏ hàng từ Session
        public static List<GioHangItem> LayGioHang(ISession session)
        {
            string? json = session.GetString(KeyGioHang);
            if (string.IsNullOrEmpty(json))
                return new List<GioHangItem>();

            return JsonSerializer.Deserialize<List<GioHangItem>>(json)
                   ?? new List<GioHangItem>();
        }

        // Lưu giỏ hàng vào Session
        public static void LuuGioHang(ISession session, List<GioHangItem> gioHang)
        {
            string json = JsonSerializer.Serialize(gioHang);
            session.SetString(KeyGioHang, json);
        }

        // Xóa toàn bộ giỏ hàng
        public static void XoaGioHang(ISession session)
        {
            session.Remove(KeyGioHang);
        }

        // Đếm tổng số sản phẩm trong giỏ
        public static int DemSoLuong(ISession session)
        {
            return LayGioHang(session).Sum(x => x.SoLuong);
        }
    }
}