using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using DTO;

namespace DAL
{
    public class TaiKhoanDAL
    {
        /// <summary>Mã hóa SHA-256, ra chuỗi hex viết hoa (khớp với dữ liệu trong file SQL).</summary>
        public static string BamMatKhau(string matKhau)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau ?? ""));
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }

        /// <summary>Trả về tài khoản nếu đúng tên đăng nhập + mật khẩu, ngược lại trả về null.</summary>
        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau)
        {
            string sql = "SELECT TenDangNhap, HoTen, VaiTro FROM TaiKhoan " +
                         "WHERE TenDangNhap = @TenDangNhap AND MatKhauHash = @MatKhauHash";
            DataTable dt = DBConnect.GetDataTable(sql,
                DBConnect.Param("@TenDangNhap", tenDangNhap),
                DBConnect.Param("@MatKhauHash", BamMatKhau(matKhau)));
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new TaiKhoanDTO
            {
                TenDangNhap = Convert.ToString(r["TenDangNhap"]),
                MatKhau = "",
                HoTen = Convert.ToString(r["HoTen"]),
                VaiTro = Convert.ToString(r["VaiTro"])
            };
        }

        /// <summary>Đổi mật khẩu; trả về số dòng cập nhật (0 nếu mật khẩu cũ sai).</summary>
        public int DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            string sql = "UPDATE TaiKhoan SET MatKhauHash = @MatKhauMoi " +
                         "WHERE TenDangNhap = @TenDangNhap AND MatKhauHash = @MatKhauCu";
            return DBConnect.ExecuteNonQuery(sql,
                DBConnect.Param("@MatKhauMoi", BamMatKhau(matKhauMoi)),
                DBConnect.Param("@TenDangNhap", tenDangNhap),
                DBConnect.Param("@MatKhauCu", BamMatKhau(matKhauCu)));
        }
    }
}