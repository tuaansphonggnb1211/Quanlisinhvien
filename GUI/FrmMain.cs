using System;
using System.Windows.Forms;

namespace GUI
{
    public partial class FrmMain : Form
    {
        /// <summary>True nếu người dùng chọn "Đăng xuất" (Program sẽ quay lại FrmLogin).</summary>
        public bool IsLogout { get; private set; }

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            try
            {
                // Phân quyền bằng cách ẩn/hiện chức năng trên MenuStrip:
                // Admin/Giáo vụ toàn quyền; User chỉ xem thông tin & tra cứu điểm
                // (không thấy menu quản trị Danh mục: Khoa, Lớp, Môn học).
                bool admin = UserSession.IsAdmin;
                mnuDanhMuc.Visible = admin;
                mnuKhoa.Visible = admin;
                mnuLop.Visible = admin;
                mnuMonHoc.Visible = admin;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Mở Form con (MDI). Nếu đã mở thì kích hoạt lại, không mở trùng.</summary>
        private void OpenChild<T>() where T : Form, new()
        {
            try
            {
                foreach (Form f in MdiChildren)
                {
                    if (f is T)
                    {
                        if (f.WindowState == FormWindowState.Minimized) f.WindowState = FormWindowState.Normal;
                        f.Activate();
                        return;
                    }
                }

                T child = new T();
                child.MdiParent = this;
                child.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở chức năng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmDoiMatKhau frm = new FrmDoiMatKhau())
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    != DialogResult.Yes) return;
                IsLogout = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            try
            {
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuKhoa_Click(object sender, EventArgs e) { OpenChild<FrmKhoa>(); }

        private void mnuLop_Click(object sender, EventArgs e) { OpenChild<FrmLop>(); }

        private void mnuMonHoc_Click(object sender, EventArgs e) { OpenChild<FrmMonHoc>(); }

        private void mnuSinhVien_Click(object sender, EventArgs e) { OpenChild<FrmSinhVien>(); }

        private void mnuNhapDiem_Click(object sender, EventArgs e) { OpenChild<FrmNhapDiem>(); }

        private void mnuThongKe_Click(object sender, EventArgs e) { OpenChild<FrmThongKe>(); }
    }
}
