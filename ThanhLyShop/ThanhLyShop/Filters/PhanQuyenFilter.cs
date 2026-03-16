using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ThanhLyShop.Filters
{
    // Dán [YeuCauDangNhap] lên Controller/Action nào cần đăng nhập mới vào được
    public class YeuCauDangNhap : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            string? email = session.GetString("TaiKhoanEmail");

            if (string.IsNullOrEmpty(email))
            {
                context.Result = new RedirectToActionResult(
                    "DangNhap", "TaiKhoan", new { area = "" });
            }
        }
    }

    // Dán [YeuCauAdmin] lên Controller/Action chỉ Admin mới được vào
    // → Chặn URL Hacking: user thường gõ thẳng /Admin/... vẫn bị chặn
    public class YeuCauAdmin : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            string? email = session.GetString("TaiKhoanEmail");
            string? vaiTro = session.GetString("TaiKhoanVaiTro");

            // Chưa đăng nhập → về trang đăng nhập
            if (string.IsNullOrEmpty(email))
            {
                context.Result = new RedirectToActionResult(
                    "DangNhap", "TaiKhoan", new { area = "" });
                return;
            }

            // Đăng nhập rồi nhưng không phải Admin → về trang chủ
            if (vaiTro != "Admin")
            {
                context.Result = new RedirectToActionResult(
                    "Index", "Home", new { area = "" });
            }
        }
    }

    // Dán [YeuCauKhachHang] lên action chỉ dành cho khách đã đăng nhập
    // VD: Đặt hàng, Xem đơn hàng của tôi...
    public class YeuCauKhachHang : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            string? email = session.GetString("TaiKhoanEmail");

            if (string.IsNullOrEmpty(email))
            {
                context.Result = new RedirectToActionResult(
                    "DangNhap", "TaiKhoan", new { area = "" });
            }
        }
    }
}