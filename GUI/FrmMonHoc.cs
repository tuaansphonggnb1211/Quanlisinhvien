using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmMonHoc : Form
    {
        private readonly MonHocBLL bll = new MonHocBLL();

        public FrmMonHoc()
        {
            InitializeComponent();
        }

        private void FrmMonHoc_Load(object sender, EventArgs e)
        {
            try
            {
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
            dgvMonHoc.DataSource = bll.GetAll();
            SetHeader("MaMon", "Mã môn");
            SetHeader("TenMon", "Tên môn");
            SetHeader("SoTinChi", "Số tín chỉ");
        }

        private void SetHeader(string column, string text)
        {
            if (dgvMonHoc.Columns.Contains(column)) dgvMonHoc.Columns[column].HeaderText = text;
        }

        private void ClearInput()
        {
            txtMaMon.Clear();
            txtTenMon.Clear();
            txtSoTinChi.Clear();
            errorProvider.Clear();
            txtMaMon.Focus();
        }

        private bool ValidateInput(out int soTinChi)
        {
            errorProvider.Clear();
            string e1 = InputValidator.Required(txtMaMon.Text, "Mã môn", 10);
            string e2 = InputValidator.Required(txtTenMon.Text, "Tên môn", 100);
            string e3 = InputValidator.IntInRange(txtSoTinChi.Text, 1, 10, "Số tín chỉ", out soTinChi);
            errorProvider.SetError(txtMaMon, e1);
            errorProvider.SetError(txtTenMon, e2);
            errorProvider.SetError(txtSoTinChi, e3);
            return e1 == "" && e2 == "" && e3 == "";
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow row = dgvMonHoc.Rows[e.RowIndex];
                txtMaMon.Text = Convert.ToString(row.Cells["MaMon"].Value);
                txtTenMon.Text = Convert.ToString(row.Cells["TenMon"].Value);
                txtSoTinChi.Text = Convert.ToString(row.Cells["SoTinChi"].Value);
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
                int soTinChi;
                if (!ValidateInput(out soTinChi)) return;

                MonHocDTO mon = new MonHocDTO
                {
                    MaMon = txtMaMon.Text.Trim(),
                    TenMon = txtTenMon.Text.Trim(),
                    SoTinChi = soTinChi
                };
                string msg = bll.Insert(mon);
                if (msg != "")
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Thêm môn học thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (string.IsNullOrWhiteSpace(txtMaMon.Text))
                {
                    MessageBox.Show("Vui lòng chọn môn học cần sửa trong danh sách.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                int soTinChi;
                if (!ValidateInput(out soTinChi)) return;

                if (MessageBox.Show("Bạn có chắc muốn cập nhật môn học này?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                MonHocDTO mon = new MonHocDTO
                {
                    MaMon = txtMaMon.Text.Trim(),
                    TenMon = txtTenMon.Text.Trim(),
                    SoTinChi = soTinChi
                };
                string msg = bll.Update(mon);
                if (msg != "")
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Cập nhật môn học thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (string.IsNullOrWhiteSpace(txtMaMon.Text))
                {
                    MessageBox.Show("Vui lòng chọn môn học cần xóa trong danh sách.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xóa môn học '" + txtMaMon.Text.Trim() + "'?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string msg = bll.Delete(txtMaMon.Text.Trim());
                if (msg != "")
                {
                    MessageBox.Show(msg, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Xóa môn học thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
