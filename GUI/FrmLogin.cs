using System;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmLogin : Form
    {
        private readonly TaiKhoanBLL bll = new TaiKhoanBLL();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider.Clear();
                string err1 = InputValidator.Required(txtTenDangNhap.Text, "Tên đăng nhập");
                string err2 = InputValidator.Required(txtMatKhau.Text, "Mật khẩu");
                errorProvider.SetError(txtTenDangNhap, err1);
                errorProvider.SetError(txtMatKhau, err2);
                if (err1 != "" || err2 != "") return;

                TaiKhoanDTO taiKhoan;
                string msg = bll.DangNhap(txtTenDangNhap.Text.Trim(), txtMatKhau.Text, out taiKhoan);
                if (msg != "")
                {
                    MessageBox.Show(msg, "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                UserSession.SignIn(taiKhoan);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đăng nhập. Hãy kiểm tra chuỗi kết nối trong App.config và SQL Server.\n\nChi tiết: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
