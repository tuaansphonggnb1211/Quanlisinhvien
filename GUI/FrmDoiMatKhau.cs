using System;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class FrmDoiMatKhau : Form
    {
        private readonly TaiKhoanBLL bll = new TaiKhoanBLL();

        public FrmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider.Clear();
                string e1 = InputValidator.Required(txtMatKhauCu.Text, "Mật khẩu cũ");
                string e2 = InputValidator.Required(txtMatKhauMoi.Text, "Mật khẩu mới");
                if (e2 == "" && txtMatKhauMoi.Text.Length < 6) e2 = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                string e3 = InputValidator.Required(txtXacNhan.Text, "Mật khẩu xác nhận");
                if (e3 == "" && txtXacNhan.Text != txtMatKhauMoi.Text) e3 = "Mật khẩu xác nhận không khớp.";
                errorProvider.SetError(txtMatKhauCu, e1);
                errorProvider.SetError(txtMatKhauMoi, e2);
                errorProvider.SetError(txtXacNhan, e3);
                if (e1 != "" || e2 != "" || e3 != "") return;

                string msg = bll.DoiMatKhau(UserSession.CurrentUser.TenDangNhap,
                    txtMatKhauCu.Text, txtMatKhauMoi.Text, txtXacNhan.Text);
                if (msg != "")
                {
                    MessageBox.Show(msg, "Đổi mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đổi mật khẩu thành công.", "Đổi mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
