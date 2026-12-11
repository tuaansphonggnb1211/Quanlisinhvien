using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class FrmNhapDiem : Form
    {
        private readonly LopBLL lopBll = new LopBLL();
        private readonly MonHocBLL monBll = new MonHocBLL();
        private readonly KetQuaHocTapBLL kqBll = new KetQuaHocTapBLL();
        private string loadedMaMon = "";      // môn của bảng điểm đang hiển thị
        private bool isLoading = false;       // chặn sự kiện khi đang nạp ComboBox
        private bool isCalculating = false;   // chặn lặp CellValueChanged khi gán điểm tổng kết

        public FrmNhapDiem()
        {
            InitializeComponent();
        }

        private void FrmNhapDiem_Load(object sender, EventArgs e)
        {
            try
            {
                // Phân quyền: User chỉ tra cứu điểm, không lưu
                btnLuu.Visible = UserSession.IsAdmin;

                isLoading = true;
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "MaLop";
                cboLop.DataSource = lopBll.GetAll();
                cboLop.SelectedIndex = -1;

                cboMon.DisplayMember = "TenMon";
                cboMon.ValueMember = "MaMon";
                cboMon.DataSource = monBll.GetAll();
                cboMon.SelectedIndex = -1;
                isLoading = false;
            }
            catch (Exception ex)
            {
                isLoading = false;
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Chọn Lớp và Môn xong thì tự nạp danh sách sinh viên + điểm.</summary>
        private void cboChon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            try
            {
                LoadBangDiem();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void LoadBangDiem()
        {
            errorProvider.Clear();
            if (cboLop.SelectedIndex < 0 || cboMon.SelectedIndex < 0) return;

            string maLop = Convert.ToString(cboLop.SelectedValue);
            string maMon = Convert.ToString(cboMon.SelectedValue);
            DataTable dt = kqBll.GetBangDiem(maLop, maMon);
            dgvDiem.DataSource = dt;
            loadedMaMon = maMon;
            SetupColumns();
        }

        private void SetupColumns()
        {
            bool admin = UserSession.IsAdmin;
            Header("MaSV", "Mã SV", true);
            Header("HoTen", "Họ tên", true);
            Header("DiemQuaTrinh", "Điểm quá trình", !admin);
            Header("DiemThi", "Điểm thi", !admin);
            Header("DiemTongKet", "Điểm tổng kết", true);
            Header("XepLoai", "Xếp loại", true);
        }

        private void Header(string column, string text, bool readOnly)
        {
            if (!dgvDiem.Columns.Contains(column)) return;
            dgvDiem.Columns[column].HeaderText = text;
            dgvDiem.Columns[column].ReadOnly = readOnly;
            dgvDiem.Columns[column].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        /// <summary>Bấm vào ô điểm thì vào chế độ nhập ngay (chỉ Admin).</summary>
        private void dgvDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (!UserSession.IsAdmin || e.RowIndex < 0 || e.ColumnIndex < 0) return;
                string col = dgvDiem.Columns[e.ColumnIndex].Name;
                if (col == "DiemQuaTrinh" || col == "DiemThi")
                {
                    dgvDiem.CurrentCell = dgvDiem.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    dgvDiem.BeginEdit(true);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>Giá trị ô điểm thay đổi: tự tính điểm tổng kết và xếp loại (công thức ở tầng BLL).</summary>
        private void dgvDiem_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (isCalculating || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            try
            {
                string col = dgvDiem.Columns[e.ColumnIndex].Name;
                if (col != "DiemQuaTrinh" && col != "DiemThi") return;

                DataRowView drv = dgvDiem.Rows[e.RowIndex].DataBoundItem as DataRowView;
                if (drv == null) return;

                isCalculating = true;
                object qt = drv["DiemQuaTrinh"];
                object thi = drv["DiemThi"];
                bool hopLe = qt != DBNull.Value && thi != DBNull.Value &&
                             InputValidator.InRange(Convert.ToDouble(qt), 0, 10, "") == "" &&
                             InputValidator.InRange(Convert.ToDouble(thi), 0, 10, "") == "";
                if (hopLe)
                {
                    double tk = KetQuaHocTapBLL.TinhDiemTongKet(Convert.ToDouble(qt), Convert.ToDouble(thi));
                    drv["DiemTongKet"] = tk;
                    drv["XepLoai"] = KetQuaHocTapBLL.XepLoai(tk);
                }
                else
                {
                    drv["DiemTongKet"] = DBNull.Value;
                    drv["XepLoai"] = DBNull.Value;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                isCalculating = false;
            }
        }

        /// <summary>Nhập xong ô điểm: kiểm tra điểm trong khoảng 0-10.</summary>
        private void dgvDiem_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (!UserSession.IsAdmin || e.RowIndex < 0) return;
                string col = dgvDiem.Columns[e.ColumnIndex].Name;
                if (col != "DiemQuaTrinh" && col != "DiemThi") return;

                DataRowView drv = dgvDiem.Rows[e.RowIndex].DataBoundItem as DataRowView;
                if (drv == null) return;

                object v = drv[col];
                if (v == DBNull.Value) return;

                string err = InputValidator.InRange(Convert.ToDouble(v), 0, 10,
                    col == "DiemThi" ? "Điểm thi" : "Điểm quá trình");
                if (err != "")
                {
                    MessageBox.Show(err, "Điểm không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    drv[col] = DBNull.Value;   // CellValueChanged sẽ tính lại điểm tổng kết
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void dgvDiem_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            try
            {
                e.ThrowException = false;
                MessageBox.Show("Điểm không hợp lệ. Vui lòng nhập số từ 0 đến 10 (ví dụ: 7.5).",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                dgvDiem.EndEdit();
                DataTable dt = dgvDiem.DataSource as DataTable;
                if (dt == null || dt.Rows.Count == 0 || loadedMaMon == "")
                {
                    MessageBox.Show("Vui lòng chọn lớp và môn học để nhập điểm.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                List<KetQuaHocTapDTO> list = new List<KetQuaHocTapDTO>();
                foreach (DataRow r in dt.Rows)
                {
                    bool coQT = r["DiemQuaTrinh"] != DBNull.Value;
                    bool coThi = r["DiemThi"] != DBNull.Value;
                    if (!coQT && !coThi) continue;   // chưa nhập điểm -> bỏ qua
                    if (coQT != coThi)
                    {
                        MessageBox.Show("Sinh viên " + r["MaSV"] + " chưa nhập đủ điểm quá trình và điểm thi.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    list.Add(new KetQuaHocTapDTO
                    {
                        MaSV = Convert.ToString(r["MaSV"]),
                        MaMon = loadedMaMon,
                        DiemQuaTrinh = Convert.ToDouble(r["DiemQuaTrinh"]),
                        DiemThi = Convert.ToDouble(r["DiemThi"])
                    });
                }

                if (list.Count == 0)
                {
                    MessageBox.Show("Chưa có điểm nào để lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("Lưu điểm của " + list.Count + " sinh viên?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string msg = kqBll.Save(list);
                if (msg != "")
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Lưu điểm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBangDiem();   // nạp lại để hiển thị kết quả đã lưu
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}
