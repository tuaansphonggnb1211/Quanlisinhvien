using Microsoft.Data.SqlClient;

namespace Phần_mềm_quản_lí_sinh_viên
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show("Vui lòng nhập đủ tên đăng nhập và mật khẩu.");
                return;
            }

            object? quyen = DbHelper.ExecuteScalar(
                "SELECT QuyenHan FROM TaiKhoan WHERE TenDangNhap = @u AND MatKhauHash = @p",
                new SqlParameter("@u", user),
                new SqlParameter("@p", PasswordHasher.Hash(pass)));

            if (quyen == null)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.");
                return;
            }

            PhienDangNhap.TenDangNhap = user;
            PhienDangNhap.QuyenHan = quyen.ToString()!;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}