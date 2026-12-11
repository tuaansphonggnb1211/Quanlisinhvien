namespace GUI
{
    partial class FrmNhapDiem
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
            this.grpChon = new System.Windows.Forms.GroupBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.lblMon = new System.Windows.Forms.Label();
            this.cboMon = new System.Windows.Forms.ComboBox();
            this.dgvDiem = new System.Windows.Forms.DataGridView();
            this.btnLuu = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.SuspendLayout();
            // 
            // grpChon
            // 
            this.grpChon.Location = new System.Drawing.Point(12, 10);
            this.grpChon.Name = "grpChon";
            this.grpChon.Size = new System.Drawing.Size(876, 70);
            this.grpChon.TabIndex = 0;
            this.grpChon.Text = "Chọn lớp và môn học";
            this.grpChon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // 
            // lblLop
            // 
            this.lblLop.Location = new System.Drawing.Point(15, 32);
            this.lblLop.Name = "lblLop";
            this.lblLop.TabIndex = 1;
            this.lblLop.Text = "Lớp:";
            this.lblLop.AutoSize = true;
            // 
            // cboLop
            // 
            this.cboLop.Location = new System.Drawing.Point(55, 29);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(250, 23);
            this.cboLop.TabIndex = 2;
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.FormattingEnabled = true;
            this.cboLop.SelectedIndexChanged += new System.EventHandler(this.cboChon_SelectedIndexChanged);
            // 
            // lblMon
            // 
            this.lblMon.Location = new System.Drawing.Point(330, 32);
            this.lblMon.Name = "lblMon";
            this.lblMon.TabIndex = 3;
            this.lblMon.Text = "Môn học:";
            this.lblMon.AutoSize = true;
            // 
            // cboMon
            // 
            this.cboMon.Location = new System.Drawing.Point(400, 29);
            this.cboMon.Name = "cboMon";
            this.cboMon.Size = new System.Drawing.Size(250, 23);
            this.cboMon.TabIndex = 4;
            this.cboMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMon.FormattingEnabled = true;
            this.cboMon.SelectedIndexChanged += new System.EventHandler(this.cboChon_SelectedIndexChanged);
            // 
            // dgvDiem
            // 
            this.dgvDiem.Location = new System.Drawing.Point(12, 95);
            this.dgvDiem.Name = "dgvDiem";
            this.dgvDiem.Size = new System.Drawing.Size(876, 380);
            this.dgvDiem.TabIndex = 5;
            this.dgvDiem.AllowUserToAddRows = false;
            this.dgvDiem.AllowUserToDeleteRows = false;
            this.dgvDiem.AllowUserToResizeRows = false;
            this.dgvDiem.ReadOnly = false;
            this.dgvDiem.MultiSelect = false;
            this.dgvDiem.RowHeadersVisible = false;
            this.dgvDiem.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiem.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.dgvDiem.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiem_CellClick);
            this.dgvDiem.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiem_CellValueChanged);
            this.dgvDiem.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiem_CellEndEdit);
            this.dgvDiem.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvDiem_DataError);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(12, 512);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(120, 32);
            this.btnLuu.TabIndex = 6;
            this.btnLuu.Text = "Lưu điểm";
            this.btnLuu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom;
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // add controls to parents
            // 
            this.grpChon.Controls.Add(this.lblLop);
            this.grpChon.Controls.Add(this.cboLop);
            this.grpChon.Controls.Add(this.lblMon);
            this.grpChon.Controls.Add(this.cboMon);
            // 
            // FrmNhapDiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.grpChon);
            this.Controls.Add(this.dgvDiem);
            this.Controls.Add(this.btnLuu);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Name = "FrmNhapDiem";
            this.Text = "Nhập điểm";
            this.Load += new System.EventHandler(this.FrmNhapDiem_Load);
            this.errorProvider.ContainerControl = this;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpChon;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.ComboBox cboMon;
        private System.Windows.Forms.DataGridView dgvDiem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
