using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmLop : Form
    {
        private readonly LopBLL bll = new LopBLL();
        private readonly KhoaBLL khoaBll = new KhoaBLL();

        public FrmLop()
        {
            InitializeComponent();
        }

        private void FrmLop_Load(object sender, EventArgs e)
        {
            try
            {
                bool admin = UserSession.IsAdmin;
                btnThem.Visible = admin;
                btnSua.Visible = admin;
                btnXoa.Visible = admin;

                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "MaKhoa";
                cboKhoa.DataSource = khoaBll.GetAll();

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
            dgvLop.DataSource = bll.GetAll();
            SetHeader("MaLop", "Mã lớp");
            SetHeader("TenLop", "Tên lớp");
            SetHeader("MaKhoa", "Mã khoa");
            SetHeader("TenKhoa", "Tên khoa");
        }

        private void SetHeader(string column, string text)
        {
            if (dgvLop.Columns.Contains(column)) dgvLop.Columns[column].HeaderText = text;
        }

        private void ClearInput()
        {
            txtMaLop.Clear();
            txtTenLop.Clear();
            cboKhoa.SelectedIndex = -1;
            errorProvider.Clear();
            txtMaLop.Focus();
        }

        private bool ValidateInput()
        {
            errorProvider.Clear();
            string e1 = InputValidator.Required(txtMaLop.Text, "Mã lớp", 10);
            string e2 = InputValidator.Required(txtTenLop.Text, "Tên lớp", 100);
            string e3 = cboKhoa.SelectedIndex < 0 ? "Vui lòng chọn khoa." : "";
            errorProvider.SetError(txtMaLop, e1);
            errorProvider.SetError(txtTenLop, e2);
            errorProvider.SetError(cboKhoa, e3);
            return e1 == "" && e2 == "" && e3 == "";
        }

        private LopDTO GetInput()
        {
            return new LopDTO
            {
                MaLop = txtMaLop.Text.Trim(),
                TenLop = txtTenLop.Text.Trim(),
                MaKhoa = Convert.ToString(cboKhoa.SelectedValue)
            };
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvLop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow row = dgvLop.Rows[e.RowIndex];
                txtMaLop.Text = Convert.ToString(row.Cells["MaLop"].Value);
                txtTenLop.Text = Convert.ToString(row.Cells["TenLop"].Value);
                cboKhoa.SelectedValue = Convert.ToString(row.Cells["MaKhoa"].Value);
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
                MessageBox.Show("Thêm lớp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (string.IsNullOrWhiteSpace(txtMaLop.Text))
                {
                    MessageBox.Show("Vui lòng chọn lớp cần sửa trong danh sách.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!ValidateInput()) return;

                if (MessageBox.Show("Bạn có chắc muốn cập nhật lớp này?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string msg = bll.Update(GetInput());
                if (msg != "")
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Cập nhật lớp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (string.IsNullOrWhiteSpace(txtMaLop.Text))
                {
                    MessageBox.Show("Vui lòng chọn lớp cần xóa trong danh sách.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xóa lớp '" + txtMaLop.Text.Trim() + "'?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string msg = bll.Delete(txtMaLop.Text.Trim());
                if (msg != "")
                {
                    MessageBox.Show(msg, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Xóa lớp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
