namespace Phần_mềm_quản_lí_sinh_viên
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblXinChao = new Label();
            btnKhoaLop = new Button();
            btnSinhVien = new Button();
            btnMonHoc = new Button();
            btnDiem = new Button();
            btnThongKe = new Button();
            btnDangXuat = new Button();
            SuspendLayout();
            // 
            // lblXinChao
            // 
            lblXinChao.AutoSize = true;
            lblXinChao.Location = new Point(12, 49);
            lblXinChao.Name = "lblXinChao";
            lblXinChao.Size = new Size(66, 20);
            lblXinChao.TabIndex = 0;
            lblXinChao.Text = "Xin chào";
            lblXinChao.Click += label1_Click;
            // 
            // btnKhoaLop
            // 
            btnKhoaLop.Location = new Point(84, 9);
            btnKhoaLop.Name = "btnKhoaLop";
            btnKhoaLop.Size = new Size(173, 29);
            btnKhoaLop.TabIndex = 1;
            btnKhoaLop.Text = "Quản lý khoa, lớp";
            btnKhoaLop.UseVisualStyleBackColor = true;
            btnKhoaLop.Click += btnKhoaLop_Click;
            // 
            // btnSinhVien
            // 
            btnSinhVien.Location = new Point(263, 9);
            btnSinhVien.Name = "btnSinhVien";
            btnSinhVien.Size = new Size(154, 29);
            btnSinhVien.TabIndex = 2;
            btnSinhVien.Text = "Quản lý sinh viên";
            btnSinhVien.UseVisualStyleBackColor = true;
            btnSinhVien.Click += btnSinhVien_Click;
            // 
            // btnMonHoc
            // 
            btnMonHoc.Location = new Point(423, 9);
            btnMonHoc.Name = "btnMonHoc";
            btnMonHoc.Size = new Size(165, 29);
            btnMonHoc.TabIndex = 3;
            btnMonHoc.Text = "Quản lý môn học";
            btnMonHoc.UseVisualStyleBackColor = true;
            btnMonHoc.Click += btnMonHoc_Click;
            // 
            // btnDiem
            // 
            btnDiem.Location = new Point(594, 9);
            btnDiem.Name = "btnDiem";
            btnDiem.Size = new Size(142, 29);
            btnDiem.TabIndex = 4;
            btnDiem.Text = "Quản lý điểm";
            btnDiem.UseVisualStyleBackColor = true;
            btnDiem.Click += btnDiem_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Location = new Point(742, 9);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(118, 29);
            btnThongKe.TabIndex = 5;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Location = new Point(866, 9);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(94, 29);
            btnDangXuat.TabIndex = 6;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 503);
            Controls.Add(btnDangXuat);
            Controls.Add(btnThongKe);
            Controls.Add(btnDiem);
            Controls.Add(btnMonHoc);
            Controls.Add(btnSinhVien);
            Controls.Add(btnKhoaLop);
            Controls.Add(lblXinChao);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lí sinh viên";
            Load += FormMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblXinChao;
        private Button btnKhoaLop;
        private Button btnSinhVien;
        private Button btnMonHoc;
        private Button btnDiem;
        private Button btnThongKe;
        private Button btnDangXuat;
    }
}