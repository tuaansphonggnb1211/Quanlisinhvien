namespace Phần_mềm_quản_lí_sinh_viên
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            using (var login = new FormLogin())
            {
                if (login.ShowDialog() == DialogResult.OK)
                    Application.Run(new FormMain());
            }
        }
    }
}