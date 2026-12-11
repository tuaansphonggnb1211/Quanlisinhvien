using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmKhoa : Form
    {
        private readonly KhoaBLL bll = new KhoaBLL();

        public FrmKhoa()
        {
            InitializeComponent();
        }

        private void FrmKhoa_Load(object sender, EventArgs e)
        {
            try
            {
                // Phân quyền: chỉ Admin được thêm/sửa/xóa
                bool admin = UserSession.IsAdmin;
                btnThem.Visible = admin;
                btnSua.Visible = admin;
                btnXoa.Visible = admin;

                LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void LoadData()
        {
            dgvKhoa.DataSource = bll.GetAll();
            SetHeader("MaKhoa", "Mã khoa");
            SetHeader("TenKhoa", "Tên khoa");
        }

        private void SetHeader(string column, string text)
        {
            if (dgvKhoa.Columns.Contains(column)) dgvKhoa.Columns[column].HeaderText = text;
        }

        private void ClearInput()
        {
            txtMaKhoa.Clear();
            txtTenKhoa.Clear();
            errorProvider.Clear();
            txtMaKhoa.Focus();
        }

        private bool ValidateInput()
        {
            errorProvider.Clear();
            string e1 = InputValidator.Required(txtMaKhoa.Text, "Mã khoa", 10);
            string e2 = InputValidator.Required(txtTenKhoa.Text, "Tên khoa", 100);
            errorProvider.SetError(txtMaKhoa, e1);
            errorProvider.SetError(txtTenKhoa, e2);
            return e1 == "" && e2 == "";
        }

        private KhoaDTO GetInput()
        {
            return new KhoaDTO { MaKhoa = txtMaKhoa.Text.Trim(), TenKhoa = txtTenKhoa.Text.Trim() };
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow row = dgvKhoa.Rows[e.RowIndex];
                txtMaKhoa.Text = Convert.ToString(row.Cells["MaKhoa"].Value);
                txtTenKhoa.Text = Convert.ToString(row.Cells["TenKhoa"].Value);
                errorProvider.Clear();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                string msg = bll.Insert(GetInput());
                if (msg != "")
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Thêm khoa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaKhoa.Text))
                {
                    MessageBox.Show("Vui lòng chọn khoa cần sửa trong danh sách.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!ValidateInput()) return;

                if (MessageBox.Show("Bạn có chắc muốn cập nhật khoa này?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string msg = bll.Update(GetInput());
                if (msg != "")
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Cập nhật khoa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaKhoa.Text))
                {
                    MessageBox.Show("Vui lòng chọn khoa cần xóa trong danh sách.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xóa khoa '" + txtMaKhoa.Text.Trim() + "'?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string msg = bll.Delete(txtMaKhoa.Text.Trim());
                if (msg != "")
                {
                    MessageBox.Show(msg, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Xóa khoa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

    }
}
