using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace GUI
{
    static class Program
    {
        /// <summary>Luồng chạy: Program -> FrmLogin -> FrmMain (đăng xuất sẽ quay lại FrmLogin).</summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Dùng dấu '.' làm dấu thập phân thống nhất khi nhập điểm (7.5)
            CultureInfo culture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            while (true)
            {
                using (FrmLogin login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                FrmMain main = new FrmMain();
                Application.Run(main);
                bool logout = main.IsLogout;
                main.Dispose();
                UserSession.SignOut();
                if (!logout) return;
            }
        }
    }
}
