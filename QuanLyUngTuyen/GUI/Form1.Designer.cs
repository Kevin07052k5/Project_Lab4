namespace GUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuUngTuyen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTimUngVien = new System.Windows.Forms.ToolStripMenuItem();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.clbKyNang = new System.Windows.Forms.CheckedListBox();
            this.lblKyNang = new System.Windows.Forms.Label();
            this.txtLuong = new System.Windows.Forms.TextBox();
            this.lblLuong = new System.Windows.Forms.Label();
            this.txtKinhNghiem = new System.Windows.Forms.TextBox();
            this.lblKinhNghiem = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.dgvUngVien = new System.Windows.Forms.DataGridView();
            this.colCVNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWorkExp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUngVien)).BeginInit();
            this.SuspendLayout();

            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuUngTuyen,
            this.mnuChucNang});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1012, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";

            this.mnuUngTuyen.Name = "mnuUngTuyen";
            this.mnuUngTuyen.Size = new System.Drawing.Size(74, 20);
            this.mnuUngTuyen.Text = "Ứng tuyển";

            this.mnuChucNang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTimUngVien});
            this.mnuChucNang.Name = "mnuChucNang";
            this.mnuChucNang.Size = new System.Drawing.Size(76, 20);
            this.mnuChucNang.Text = "Chức năng";

            this.mnuTimUngVien.Name = "mnuTimUngVien";
            this.mnuTimUngVien.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.mnuTimUngVien.Size = new System.Drawing.Size(235, 22);
            this.mnuTimUngVien.Text = "Tìm ứng viên phù hợp";
            this.mnuTimUngVien.Click += new System.EventHandler(this.mnuTimUngVien_Click);

            this.grpThongTin.Controls.Add(this.btnXoa);
            this.grpThongTin.Controls.Add(this.btnCapNhat);
            this.grpThongTin.Controls.Add(this.clbKyNang);
            this.grpThongTin.Controls.Add(this.lblKyNang);
            this.grpThongTin.Controls.Add(this.txtLuong);
            this.grpThongTin.Controls.Add(this.lblLuong);
            this.grpThongTin.Controls.Add(this.txtKinhNghiem);
            this.grpThongTin.Controls.Add(this.lblKinhNghiem);
            this.grpThongTin.Controls.Add(this.txtEmail);
            this.grpThongTin.Controls.Add(this.lblEmail);
            this.grpThongTin.Controls.Add(this.txtHoTen);
            this.grpThongTin.Controls.Add(this.lblHoTen);
            this.grpThongTin.Location = new System.Drawing.Point(14, 34);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(341, 496);
            this.grpThongTin.TabIndex = 1;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông Tin ứng viên";

            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(17, 29);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(96, 15);
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ Tên Ứng Viên";

            this.txtHoTen.Location = new System.Drawing.Point(19, 49);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(299, 23);
            this.txtHoTen.TabIndex = 1;

            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(18, 82);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(36, 15);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email";

            this.txtEmail.Location = new System.Drawing.Point(19, 101);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(297, 23);
            this.txtEmail.TabIndex = 3;

            this.lblKinhNghiem.AutoSize = true;
            this.lblKinhNghiem.Location = new System.Drawing.Point(16, 136);
            this.lblKinhNghiem.Name = "lblKinhNghiem";
            this.lblKinhNghiem.Size = new System.Drawing.Size(113, 15);
            this.lblKinhNghiem.TabIndex = 4;
            this.lblKinhNghiem.Text = "Số năm kinh nghiệm";

            this.txtKinhNghiem.Location = new System.Drawing.Point(18, 155);
            this.txtKinhNghiem.Name = "txtKinhNghiem";
            this.txtKinhNghiem.Size = new System.Drawing.Size(298, 23);
            this.txtKinhNghiem.TabIndex = 5;

            this.lblLuong.AutoSize = true;
            this.lblLuong.Location = new System.Drawing.Point(18, 189);
            this.lblLuong.Name = "lblLuong";
            this.lblLuong.Size = new System.Drawing.Size(128, 15);
            this.lblLuong.TabIndex = 6;
            this.lblLuong.Text = "Mức lương mong muốn";

            this.txtLuong.Location = new System.Drawing.Point(20, 209);
            this.txtLuong.Name = "txtLuong";
            this.txtLuong.Size = new System.Drawing.Size(296, 23);
            this.txtLuong.TabIndex = 7;

            this.lblKyNang.AutoSize = true;
            this.lblKyNang.Location = new System.Drawing.Point(17, 244);
            this.lblKyNang.Name = "lblKyNang";
            this.lblKyNang.Size = new System.Drawing.Size(52, 15);
            this.lblKyNang.TabIndex = 8;
            this.lblKyNang.Text = "Kỹ Năng";

            this.clbKyNang.CheckOnClick = true;
            this.clbKyNang.FormattingEnabled = true;
            this.clbKyNang.Location = new System.Drawing.Point(19, 264);
            this.clbKyNang.Name = "clbKyNang";
            this.clbKyNang.Size = new System.Drawing.Size(298, 172);
            this.clbKyNang.TabIndex = 9;

            this.btnCapNhat.Location = new System.Drawing.Point(45, 449);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(108, 33);
            this.btnCapNhat.TabIndex = 10;
            this.btnCapNhat.Text = "Cập Nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);

            this.btnXoa.Location = new System.Drawing.Point(182, 450);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(105, 32);
            this.btnXoa.TabIndex = 11;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.dgvUngVien.AllowUserToAddRows = false;
            this.dgvUngVien.AllowUserToDeleteRows = false;
            this.dgvUngVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUngVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUngVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCVNo,
            this.colFullName,
            this.colEmail,
            this.colWorkExp,
            this.colSalary});
            this.dgvUngVien.Location = new System.Drawing.Point(369, 41);
            this.dgvUngVien.MultiSelect = false;
            this.dgvUngVien.Name = "dgvUngVien";
            this.dgvUngVien.ReadOnly = true;
            this.dgvUngVien.RowHeadersVisible = false;
            this.dgvUngVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUngVien.Size = new System.Drawing.Size(628, 488);
            this.dgvUngVien.TabIndex = 2;
            this.dgvUngVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUngVien_CellClick);

            this.colCVNo.FillWeight = 55F;
            this.colCVNo.HeaderText = "CVNo";
            this.colCVNo.Name = "colCVNo";
            this.colCVNo.ReadOnly = true;

            this.colFullName.FillWeight = 120F;
            this.colFullName.HeaderText = "Full Name";
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;

            this.colEmail.FillWeight = 130F;
            this.colEmail.HeaderText = "Email Address";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;

            this.colWorkExp.FillWeight = 100F;
            this.colWorkExp.HeaderText = "Work Experience Year";
            this.colWorkExp.Name = "colWorkExp";
            this.colWorkExp.ReadOnly = true;

            this.colSalary.FillWeight = 95F;
            this.colSalary.HeaderText = "Expected Salary";
            this.colSalary.Name = "colSalary";
            this.colSalary.ReadOnly = true;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1012, 545);
            this.Controls.Add(this.dgvUngVien);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý thông tin hồ sơ ứng viên";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUngVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuUngTuyen;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNang;
        private System.Windows.Forms.ToolStripMenuItem mnuTimUngVien;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblKinhNghiem;
        private System.Windows.Forms.TextBox txtKinhNghiem;
        private System.Windows.Forms.Label lblLuong;
        private System.Windows.Forms.TextBox txtLuong;
        private System.Windows.Forms.Label lblKyNang;
        private System.Windows.Forms.CheckedListBox clbKyNang;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvUngVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCVNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWorkExp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalary;
    }
}
