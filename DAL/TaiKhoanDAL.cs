using System;
using System.Data;
using DTO;

namespace DAL
{
    public class TaiKhoanDAL
    {
        /// <summary>Trả về tài khoản nếu đúng tên đăng nhập + mật khẩu, ngược lại trả về null.</summary>
        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau)
        {
            string sql = "SELECT TenDangNhap, MatKhau, HoTen, VaiTro FROM TaiKhoan " +
                         "WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
            DataTable dt = DBConnect.GetDataTable(sql,
                DBConnect.Param("@TenDangNhap", tenDangNhap),
                DBConnect.Param("@MatKhau", matKhau));
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new TaiKhoanDTO
            {
                TenDangNhap = Convert.ToString(r["TenDangNhap"]),
                MatKhau = Convert.ToString(r["MatKhau"]),
                HoTen = Convert.ToString(r["HoTen"]),
                VaiTro = Convert.ToString(r["VaiTro"])
            };
        }

        /// <summary>Đổi mật khẩu; trả về số dòng cập nhật (0 nếu mật khẩu cũ sai).</summary>
        public int DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            string sql = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi " +
                         "WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhauCu";
            return DBConnect.ExecuteNonQuery(sql,
                DBConnect.Param("@MatKhauMoi", matKhauMoi),
                DBConnect.Param("@TenDangNhap", tenDangNhap),
                DBConnect.Param("@MatKhauCu", matKhauCu));
        }
    }
}
