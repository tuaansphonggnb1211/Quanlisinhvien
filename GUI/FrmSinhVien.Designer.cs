namespace GUI
{
    partial class FrmSinhVien
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblLocKhoa = new System.Windows.Forms.Label();
            this.cboLocKhoa = new System.Windows.Forms.ComboBox();
            this.lblLocLop = new System.Windows.Forms.Label();
            this.cboLocLop = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.rdoNam = new System.Windows.Forms.RadioButton();
            this.rdoNu = new System.Windows.Forms.RadioButton();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.SuspendLayout();
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Location = new System.Drawing.Point(12, 8);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(976, 60);
            this.grpTimKiem.TabIndex = 0;
            this.grpTimKiem.Text = "Tìm kiếm & lọc dữ liệu";
            this.grpTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.Location = new System.Drawing.Point(15, 27);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 1;
            this.lblTimKiem.Text = "Mã SV / Họ tên:";
            this.lblTimKiem.AutoSize = true;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(125, 24);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(170, 23);
            this.txtTimKiem.TabIndex = 2;
            // 
            // lblLocKhoa
            // 
            this.lblLocKhoa.Location = new System.Drawing.Point(310, 27);
            this.lblLocKhoa.Name = "lblLocKhoa";
            this.lblLocKhoa.TabIndex = 3;
            this.lblLocKhoa.Text = "Khoa:";
            this.lblLocKhoa.AutoSize = true;
            // 
            // cboLocKhoa
            // 
            this.cboLocKhoa.Location = new System.Drawing.Point(355, 24);
            this.cboLocKhoa.Name = "cboLocKhoa";
            this.cboLocKhoa.Size = new System.Drawing.Size(190, 23);
            this.cboLocKhoa.TabIndex = 4;
            this.cboLocKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocKhoa.FormattingEnabled = true;
            this.cboLocKhoa.SelectedIndexChanged += new System.EventHandler(this.cboLocKhoa_SelectedIndexChanged);
            // 
            // lblLocLop
            // 
            this.lblLocLop.Location = new System.Drawing.Point(560, 27);
            this.lblLocLop.Name = "lblLocLop";
            this.lblLocLop.TabIndex = 5;
            this.lblLocLop.Text = "Lớp:";
            this.lblLocLop.AutoSize = true;
            // 
            // cboLocLop
            // 
            this.cboLocLop.Location = new System.Drawing.Point(597, 24);
            this.cboLocLop.Name = "cboLocLop";
            this.cboLocLop.Size = new System.Drawing.Size(170, 23);
            this.cboLocLop.TabIndex = 6;
            this.cboLocLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLop.FormattingEnabled = true;
            this.cboLocLop.SelectedIndexChanged += new System.EventHandler(this.cboLocLop_SelectedIndexChanged);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(782, 22);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(85, 28);
            this.btnTimKiem.TabIndex = 7;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // grpThongTin
            // 
            this.grpThongTin.Location = new System.Drawing.Point(12, 76);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(976, 150);
            this.grpThongTin.TabIndex = 8;
            this.grpThongTin.Text = "Thông tin sinh viên";
            this.grpThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // lblMaSV
            // 
            this.lblMaSV.Location = new System.Drawing.Point(15, 33);
            this.lblMaSV.Name = "lblMaSV";
            this.lblMaSV.TabIndex = 9;
            this.lblMaSV.Text = "Mã SV:";
            this.lblMaSV.AutoSize = true;
            // 
            // txtMaSV
            // 
            this.txtMaSV.Location = new System.Drawing.Point(95, 30);
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.Size = new System.Drawing.Size(140, 23);
            this.txtMaSV.TabIndex = 10;
            this.txtMaSV.MaxLength = 15;
            // 
            // lblHoTen
            // 
            this.lblHoTen.Location = new System.Drawing.Point(260, 33);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.TabIndex = 11;
            this.lblHoTen.Text = "Họ tên:";
            this.lblHoTen.AutoSize = true;
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(330, 30);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(200, 23);
            this.txtHoTen.TabIndex = 12;
            this.txtHoTen.MaxLength = 100;
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.Location = new System.Drawing.Point(555, 33);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.TabIndex = 13;
            this.lblNgaySinh.Text = "Ngày sinh:";
            this.lblNgaySinh.AutoSize = true;
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Location = new System.Drawing.Point(630, 30);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(130, 23);
            this.dtpNgaySinh.TabIndex = 14;
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.Location = new System.Drawing.Point(785, 33);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.TabIndex = 15;
            this.lblGioiTinh.Text = "Giới tính:";
            this.lblGioiTinh.AutoSize = true;
            // 
            // rdoNam
            // 
            this.rdoNam.Location = new System.Drawing.Point(850, 31);
            this.rdoNam.Name = "rdoNam";
            this.rdoNam.Size = new System.Drawing.Size(50, 21);
            this.rdoNam.TabIndex = 16;
            this.rdoNam.Text = "Nam";
            this.rdoNam.Checked = true;
            this.rdoNam.AutoSize = true;
            // 
            // rdoNu
            // 
            this.rdoNu.Location = new System.Drawing.Point(905, 31);
            this.rdoNu.Name = "rdoNu";
            this.rdoNu.Size = new System.Drawing.Size(50, 21);
            this.rdoNu.TabIndex = 17;
            this.rdoNu.Text = "Nữ";
            this.rdoNu.AutoSize = true;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Location = new System.Drawing.Point(15, 71);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.TabIndex = 18;
            this.lblDiaChi.Text = "Địa chỉ:";
            this.lblDiaChi.AutoSize = true;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(95, 68);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(435, 23);
            this.txtDiaChi.TabIndex = 19;
            this.txtDiaChi.MaxLength = 200;
            // 
            // lblLop
            // 
            this.lblLop.Location = new System.Drawing.Point(555, 71);
            this.lblLop.Name = "lblLop";
            this.lblLop.TabIndex = 20;
            this.lblLop.Text = "Lớp:";
            this.lblLop.AutoSize = true;
            // 
            // cboLop
            // 
            this.cboLop.Location = new System.Drawing.Point(630, 68);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(190, 23);
            this.cboLop.TabIndex = 21;
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.FormattingEnabled = true;
            // 
            // lblSDT
            // 
            this.lblSDT.Location = new System.Drawing.Point(15, 109);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.TabIndex = 22;
            this.lblSDT.Text = "SĐT:";
            this.lblSDT.AutoSize = true;
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(95, 106);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(140, 23);
            this.txtSDT.TabIndex = 23;
            this.txtSDT.MaxLength = 15;
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(260, 109);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 24;
            this.lblEmail.Text = "Email:";
            this.lblEmail.AutoSize = true;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(330, 106);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 23);
            this.txtEmail.TabIndex = 25;
            this.txtEmail.MaxLength = 100;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(12, 232);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(100, 32);
            this.btnThem.TabIndex = 26;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(120, 232);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(100, 32);
            this.btnSua.TabIndex = 27;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(228, 232);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 32);
            this.btnXoa.TabIndex = 28;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // dgvSinhVien
            // 
            this.dgvSinhVien.Location = new System.Drawing.Point(12, 275);
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.Size = new System.Drawing.Size(976, 355);
            this.dgvSinhVien.TabIndex = 29;
            this.dgvSinhVien.AllowUserToAddRows = false;
            this.dgvSinhVien.AllowUserToDeleteRows = false;
            this.dgvSinhVien.AllowUserToResizeRows = false;
            this.dgvSinhVien.ReadOnly = true;
            this.dgvSinhVien.MultiSelect = false;
            this.dgvSinhVien.RowHeadersVisible = false;
            this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVien.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvSinhVien.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.dgvSinhVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSinhVien_CellClick);
            // 
            // add controls to parents
            // 
            this.grpTimKiem.Controls.Add(this.lblTimKiem);
            this.grpTimKiem.Controls.Add(this.txtTimKiem);
            this.grpTimKiem.Controls.Add(this.lblLocKhoa);
            this.grpTimKiem.Controls.Add(this.cboLocKhoa);
            this.grpTimKiem.Controls.Add(this.lblLocLop);
            this.grpTimKiem.Controls.Add(this.cboLocLop);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpThongTin.Controls.Add(this.lblMaSV);
            this.grpThongTin.Controls.Add(this.txtMaSV);
            this.grpThongTin.Controls.Add(this.lblHoTen);
            this.grpThongTin.Controls.Add(this.txtHoTen);
            this.grpThongTin.Controls.Add(this.lblNgaySinh);
            this.grpThongTin.Controls.Add(this.dtpNgaySinh);
            this.grpThongTin.Controls.Add(this.lblGioiTinh);
            this.grpThongTin.Controls.Add(this.rdoNam);
            this.grpThongTin.Controls.Add(this.rdoNu);
            this.grpThongTin.Controls.Add(this.lblDiaChi);
            this.grpThongTin.Controls.Add(this.txtDiaChi);
            this.grpThongTin.Controls.Add(this.lblLop);
            this.grpThongTin.Controls.Add(this.cboLop);
            this.grpThongTin.Controls.Add(this.lblSDT);
            this.grpThongTin.Controls.Add(this.txtSDT);
            this.grpThongTin.Controls.Add(this.lblEmail);
            this.grpThongTin.Controls.Add(this.txtEmail);
            // 
            // FrmSinhVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.dgvSinhVien);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Name = "FrmSinhVien";
            this.Text = "Quản lý Sinh viên";
            this.Load += new System.EventHandler(this.FrmSinhVien_Load);
            this.errorProvider.ContainerControl = this;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocKhoa;
        private System.Windows.Forms.ComboBox cboLocKhoa;
        private System.Windows.Forms.Label lblLocLop;
        private System.Windows.Forms.ComboBox cboLocLop;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.RadioButton rdoNam;
        private System.Windows.Forms.RadioButton rdoNu;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
