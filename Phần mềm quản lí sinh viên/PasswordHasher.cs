using System.Security.Cryptography;
using System.Text;

namespace Phần_mềm_quản_lí_sinh_viên
{
    public static class PasswordHasher
    {
 
        public static string Hash(string input)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }

    public static class PhienDangNhap
    {
        public static string TenDangNhap { get; set; } = "";
        public static string QuyenHan { get; set; } = "";
    }
}