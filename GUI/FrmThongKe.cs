using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using ClosedXML.Excel;

namespace GUI
{
    public partial class FrmThongKe : Form
    {
        private readonly ThongKeBLL bll = new ThongKeBLL();

        public FrmThongKe()
        {
            InitializeComponent();
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                cboLoai.Items.Clear();
                cboLoai.Items.Add("Số lượng sinh viên theo Khoa");
                cboLoai.Items.Add("Số lượng sinh viên theo Lớp");
                cboLoai.Items.Add("Tỷ lệ qua môn theo môn học");
                cboLoai.Items.Add("Danh sách sinh viên");
                cboLoai.Items.Add("Bảng điểm");
                cboLoai.SelectedIndex = 0;
                LoadThongKe();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LoadThongKe()
        {
            DataTable dt;
            switch (cboLoai.SelectedIndex)
            {
                case 0: dt = bll.SoLuongTheoKhoa(); break;
                case 1: dt = bll.SoLuongTheoLop(); break;
                case 2: dt = bll.TyLeQuaMon(); break;
                case 3: dt = bll.DanhSachSinhVien(); break;
                case 4: dt = bll.BangDiem(); break;
                default:
                    MessageBox.Show("Vui lòng chọn loại thống kê.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
            }
            dgvThongKe.DataSource = dt;
            if (dgvThongKe.Columns.Contains("Ngày sinh"))
                dgvThongKe.Columns["Ngày sinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            lblTong.Text = "Số dòng: " + dt.Rows.Count;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            try
            {
                LoadThongKe();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>Xuất dữ liệu đang hiển thị trên lưới ra file .xlsx bằng ClosedXML + SaveFileDialog.</summary>
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable source = dgvThongKe.DataSource as DataTable;
                if (source == null || source.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất. Hãy nhấn 'Thống kê' trước.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    sfd.Title = "Lưu file Excel";
                    sfd.FileName = "ThongKe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    DataTable copy = source.Copy();
                    copy.TableName = "ThongKe";
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        IXLWorksheet ws = wb.Worksheets.Add(copy, "ThongKe");
                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Xuất file Excel thành công:\n" + sfd.FileName, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xuất file Excel (file có thể đang được mở ở chương trình khác): " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
