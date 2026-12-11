using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmSinhVien : Form
    {
        private readonly SinhVienBLL bll = new SinhVienBLL();
        private readonly KhoaBLL khoaBll = new KhoaBLL();
        private readonly LopBLL lopBll = new LopBLL();
        private bool isLoading = false;   // chặn sự kiện SelectedIndexChanged khi đang nạp ComboBox

        public FrmSinhVien()
        {
            InitializeComponent();
        }

        private void FrmSinhVien_Load(object sender, EventArgs e)
        {
            try
            {
                bool admin = UserSession.IsAdmin;
                btnThem.Visible = admin;
                btnSua.Visible = admin;
                btnXoa.Visible = admin;

                dtpNgaySinh.MinDate = new DateTime(1900, 1, 1);
                dtpNgaySinh.MaxDate = DateTime.Today;

                // ComboBox Lớp trong phần nhập liệu
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "MaLop";
                cboLop.DataSource = lopBll.GetAll();

                LoadKhoaFilter();
                LoadSinhVien();
                ClearInput();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- Lọc dây chuyền Khoa -> Lớp ----------
        private void LoadKhoaFilter()
        {
            isLoading = true;
            DataTable dt = khoaBll.GetAll();
            DataRow all = dt.NewRow();
            all["MaKhoa"] = "";
            all["TenKhoa"] = "-- Tất cả khoa --";
            dt.Rows.InsertAt(all, 0);
            cboLocKhoa.DisplayMember = "TenKhoa";
            cboLocKhoa.ValueMember = "MaKhoa";
            cboLocKhoa.DataSource = dt;
            cboLocKhoa.SelectedIndex = 0;
            isLoading = false;
            LoadLopFilter();
        }

        private void LoadLopFilter()
        {
            isLoading = true;
            string maKhoa = Convert.ToString(cboLocKhoa.SelectedValue);
            DataTable dt = string.IsNullOrEmpty(maKhoa) ? lopBll.GetAll() : lopBll.GetByKhoa(maKhoa);
            DataRow all = dt.NewRow();
            all["MaLop"] = "";
            all["TenLop"] = "-- Tất cả lớp --";
            dt.Rows.InsertAt(all, 0);
            cboLocLop.DisplayMember = "TenLop";
            cboLocLop.ValueMember = "MaLop";
            cboLocLop.DataSource = dt;
            cboLocLop.SelectedIndex = 0;
            isLoading = false;
        }

        private void cboLocKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            try
            {
                LoadLopFilter();
                LoadSinhVien();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void cboLocLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            try
            {
                LoadSinhVien();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSinhVien();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }


        // ---------- Dữ liệu ----------
        private void LoadSinhVien()
        {
            string keyword = txtTimKiem.Text.Trim();
            string maKhoa = Convert.ToString(cboLocKhoa.SelectedValue);
            string maLop = Convert.ToString(cboLocLop.SelectedValue);
            dgvSinhVien.DataSource = bll.Search(keyword, maKhoa, maLop);

            SetHeader("MaSV", "Mã SV");
            SetHeader("HoTen", "Họ tên");
            SetHeader("NgaySinh", "Ngày sinh");
            SetHeader("GioiTinh", "Giới tính");
            SetHeader("DiaChi", "Địa chỉ");
            SetHeader("SDT", "SĐT");
            SetHeader("Email", "Email");
            SetHeader("TenLop", "Lớp");
            SetHeader("TenKhoa", "Khoa");
            if (dgvSinhVien.Columns.Contains("MaLop")) dgvSinhVien.Columns["MaLop"].Visible = false;
            if (dgvSinhVien.Columns.Contains("MaKhoa")) dgvSinhVien.Columns["MaKhoa"].Visible = false;
            if (dgvSinhVien.Columns.Contains("NgaySinh"))
                dgvSinhVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void SetHeader(string column, string text)
        {
            if (dgvSinhVien.Columns.Contains(column)) dgvSinhVien.Columns[column].HeaderText = text;
        }

        private void ClearInput()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            dtpNgaySinh.Value = new DateTime(2004, 1, 1);
            rdoNam.Checked = true;
            txtDiaChi.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            cboLop.SelectedIndex = -1;
            errorProvider.Clear();
            txtMaSV.Focus();
        }

        private bool ValidateInput()
        {
            errorProvider.Clear();
            string e1 = InputValidator.Required(txtMaSV.Text, "Mã sinh viên", 15);
            string e2 = InputValidator.Required(txtHoTen.Text, "Họ tên", 100);
            string e3 = InputValidator.DateNotInFuture(dtpNgaySinh.Value, "Ngày sinh");
            string e4 = InputValidator.MaxLength(txtDiaChi.Text, 200, "Địa chỉ");
            string e5 = InputValidator.Phone(txtSDT.Text);
            string e6 = InputValidator.Email(txtEmail.Text);
            string e7 = cboLop.SelectedIndex < 0 ? "Vui lòng chọn lớp." : "";
            errorProvider.SetError(txtMaSV, e1);
            errorProvider.SetError(txtHoTen, e2);
            errorProvider.SetError(dtpNgaySinh, e3);
            errorProvider.SetError(txtDiaChi, e4);
            errorProvider.SetError(txtSDT, e5);
            errorProvider.SetError(txtEmail, e6);
            errorProvider.SetError(cboLop, e7);
            return e1 == "" && e2 == "" && e3 == "" && e4 == "" && e5 == "" && e6 == "" && e7 == "";
        }

        private SinhVienDTO GetInput()
        {
            return new SinhVienDTO
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                DiaChi = txtDiaChi.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                MaLop = Convert.ToString(cboLop.SelectedValue)
            };
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ---------- CellClick đổ dữ liệu lên Control ----------
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
                txtMaSV.Text = Convert.ToString(row.Cells["MaSV"].Value);
                txtHoTen.Text = Convert.ToString(row.Cells["HoTen"].Value);

                DateTime ngaySinh = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                if (ngaySinh < dtpNgaySinh.MinDate) ngaySinh = dtpNgaySinh.MinDate;
                if (ngaySinh > dtpNgaySinh.MaxDate) ngaySinh = dtpNgaySinh.MaxDate;
                dtpNgaySinh.Value = ngaySinh;

                bool nam = Convert.ToString(row.Cells["GioiTinh"].Value) == "Nam";
                rdoNam.Checked = nam;
                rdoNu.Checked = !nam;

                txtDiaChi.Text = Convert.ToString(row.Cells["DiaChi"].Value);
                txtSDT.Text = Convert.ToString(row.Cells["SDT"].Value);
                txtEmail.Text = Convert.ToString(row.Cells["Email"].Value);
                cboLop.SelectedValue = Convert.ToString(row.Cells["MaLop"].Value);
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
                MessageBox.Show("Thêm sinh viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSinhVien();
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
                if (string.IsNullOrWhiteSpace(txtMaSV.Text))
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần sửa trong danh sách.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (!ValidateInput()) return;

                if (MessageBox.Show("Bạn có chắc muốn cập nhật sinh viên này?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string msg = bll.Update(GetInput());
                if (msg != "")
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Cập nhật sinh viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSinhVien();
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
                if (string.IsNullOrWhiteSpace(txtMaSV.Text))
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xóa trong danh sách.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xóa sinh viên '" + txtMaSV.Text.Trim() + "'?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string msg = bll.Delete(txtMaSV.Text.Trim());
                if (msg != "")
                {
                    MessageBox.Show(msg, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Xóa sinh viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSinhVien();
                ClearInput();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

    }
}
