namespace Phần_mềm_quản_lí_sinh_viên
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            lblXinChao.Text = $"Xin chào, {PhienDangNhap.TenDangNhap} ({PhienDangNhap.QuyenHan})";
        }

        private void DangPhatTrien(string ten)
        {
            MessageBox.Show(ten + " đang được phát triển.");
        }

        private void btnSinhVien_Click(object sender, EventArgs e) => DangPhatTrien("Quản lý sinh viên");
        private void btnMonHoc_Click(object sender, EventArgs e) => DangPhatTrien("Quản lý môn học");
        private void btnDiem_Click(object sender, EventArgs e) => DangPhatTrien("Quản lý điểm");
        private void btnThongKe_Click(object sender, EventArgs e) => DangPhatTrien("Thống kê");
        private void btnKhoaLop_Click(object sender, EventArgs e) => DangPhatTrien("Quản lý khoa, lớp");
        private void btnDangXuat_Click(object sender, EventArgs e) => Close();

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}