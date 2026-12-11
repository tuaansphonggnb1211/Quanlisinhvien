using System;
using DTO;

namespace GUI
{
    /// <summary>Lớp tĩnh lưu thông tin phiên đăng nhập hiện tại.</summary>
    public static class UserSession
    {
        public static TaiKhoanDTO CurrentUser { get; private set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        /// <summary>Admin/Giáo vụ: toàn quyền. Vai trò khác chỉ được xem thông tin và tra cứu điểm.</summary>
        public static bool IsAdmin
        {
            get
            {
                return CurrentUser != null &&
                       string.Equals(CurrentUser.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
            }
        }

        public static void SignIn(TaiKhoanDTO user)
        {
            CurrentUser = user;
        }

        public static void SignOut()
        {
            CurrentUser = null;
        }
    }
}
