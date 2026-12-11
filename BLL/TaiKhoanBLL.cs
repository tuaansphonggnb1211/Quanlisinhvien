using System;
using DAL;
using DTO;

namespace BLL
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();

        /// <summary>Đăng nhập. Trả về "" nếu thành công (tài khoản trả qua tham số out).</summary>
        public string DangNhap(string tenDangNhap, string matKhau, out TaiKhoanDTO taiKhoan)
        {
            taiKhoan = null;
            string err = InputValidator.Required(tenDangNhap, "Tên đăng nhập");
            if (err != "") return err;
            err = InputValidator.Required(matKhau, "Mật khẩu");
            if (err != "") return err;

            taiKhoan = dal.DangNhap(tenDangNhap.Trim(), matKhau);
            if (taiKhoan == null) return "Tên đăng nhập hoặc mật khẩu không đúng.";
            return "";
        }

        /// <summary>Đổi mật khẩu. Trả về "" nếu thành công, ngược lại trả về thông báo lỗi.</summary>
        public string DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi, string xacNhan)
        {
            string err = InputValidator.Required(matKhauCu, "Mật khẩu cũ");
            if (err != "") return err;
            err = InputValidator.Required(matKhauMoi, "Mật khẩu mới");
            if (err != "") return err;
            if (matKhauMoi.Length < 6) return "Mật khẩu mới phải có ít nhất 6 ký tự.";
            if (matKhauMoi.Length > 100) return "Mật khẩu mới không được dài quá 100 ký tự.";
            if (matKhauMoi == matKhauCu) return "Mật khẩu mới phải khác mật khẩu cũ.";
            if (matKhauMoi != xacNhan) return "Mật khẩu xác nhận không khớp.";

            int rows = dal.DoiMatKhau(tenDangNhap, matKhauCu, matKhauMoi);
            if (rows == 0) return "Mật khẩu cũ không đúng.";
            return "";
        }
    }
}
