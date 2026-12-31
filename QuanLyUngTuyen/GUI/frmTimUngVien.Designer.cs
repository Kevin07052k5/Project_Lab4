namespace GUI
{
    partial class frmTimUngVien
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
            this.lblViTri = new System.Windows.Forms.Label();
            this.cboViTri = new System.Windows.Forms.ComboBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblKinhNghiemYC = new System.Windows.Forms.Label();
            this.txtKinhNghiemYC = new System.Windows.Forms.TextBox();
            this.lblMucLuong = new System.Windows.Forms.Label();
            this.txtMucLuong = new System.Windows.Forms.TextBox();
            this.lblSkill = new System.Windows.Forms.Label();
            this.txtSkill = new System.Windows.Forms.TextBox();
            this.lblUngVienPhuHop = new System.Windows.Forms.Label();
            this.dgvUngVienPhuHop = new System.Windows.Forms.DataGridView();
            this.colCVNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKinhNghiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMucLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnExport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUngVienPhuHop)).BeginInit();
            this.SuspendLayout();

            this.lblViTri.AutoSize = true;
            this.lblViTri.Location = new System.Drawing.Point(24, 23);
            this.lblViTri.Name = "lblViTri";
            this.lblViTri.Size = new System.Drawing.Size(87, 15);
            this.lblViTri.TabIndex = 0;
            this.lblViTri.Text = "Vị trí ứng tuyển";

            this.cboViTri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboViTri.FormattingEnabled = true;
            this.cboViTri.Location = new System.Drawing.Point(198, 19);
            this.cboViTri.Name = "cboViTri";
            this.cboViTri.Size = new System.Drawing.Size(324, 23);
            this.cboViTri.TabIndex = 1;
            this.cboViTri.SelectedIndexChanged += new System.EventHandler(this.cboViTri_SelectedIndexChanged);

            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Location = new System.Drawing.Point(25, 58);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(94, 15);
            this.lblMoTa.TabIndex = 2;
            this.lblMoTa.Text = "Thông tin mô tả";

            this.txtMoTa.Location = new System.Drawing.Point(197, 55);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.ReadOnly = true;
            this.txtMoTa.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMoTa.Size = new System.Drawing.Size(589, 64);
            this.txtMoTa.TabIndex = 3;

            this.lblKinhNghiemYC.AutoSize = true;
            this.lblKinhNghiemYC.Location = new System.Drawing.Point(23, 136);
            this.lblKinhNghiemYC.Name = "lblKinhNghiemYC";
            this.lblKinhNghiemYC.Size = new System.Drawing.Size(156, 15);
            this.lblKinhNghiemYC.TabIndex = 4;
            this.lblKinhNghiemYC.Text = "Yêu cầu kinh nghiệm ít nhất";

            this.txtKinhNghiemYC.Location = new System.Drawing.Point(198, 132);
            this.txtKinhNghiemYC.Name = "txtKinhNghiemYC";
            this.txtKinhNghiemYC.ReadOnly = true;
            this.txtKinhNghiemYC.Size = new System.Drawing.Size(181, 23);
            this.txtKinhNghiemYC.TabIndex = 5;

            this.lblMucLuong.AutoSize = true;
            this.lblMucLuong.Location = new System.Drawing.Point(432, 135);
            this.lblMucLuong.Name = "lblMucLuong";
            this.lblMucLuong.Size = new System.Drawing.Size(65, 15);
            this.lblMucLuong.TabIndex = 6;
            this.lblMucLuong.Text = "Mức lương";

            this.txtMucLuong.Location = new System.Drawing.Point(515, 132);
            this.txtMucLuong.Name = "txtMucLuong";
            this.txtMucLuong.ReadOnly = true;
            this.txtMucLuong.Size = new System.Drawing.Size(270, 23);
            this.txtMucLuong.TabIndex = 7;

            this.lblSkill.AutoSize = true;
            this.lblSkill.Location = new System.Drawing.Point(26, 173);
            this.lblSkill.Name = "lblSkill";
            this.lblSkill.Size = new System.Drawing.Size(28, 15);
            this.lblSkill.TabIndex = 8;
            this.lblSkill.Text = "Skill";

            this.txtSkill.Location = new System.Drawing.Point(197, 169);
            this.txtSkill.Name = "txtSkill";
            this.txtSkill.ReadOnly = true;
            this.txtSkill.Size = new System.Drawing.Size(325, 23);
            this.txtSkill.TabIndex = 9;

            this.lblUngVienPhuHop.AutoSize = true;
            this.lblUngVienPhuHop.Location = new System.Drawing.Point(24, 211);
            this.lblUngVienPhuHop.Name = "lblUngVienPhuHop";
            this.lblUngVienPhuHop.Size = new System.Drawing.Size(102, 15);
            this.lblUngVienPhuHop.TabIndex = 10;
            this.lblUngVienPhuHop.Text = "Ứng viên phù hợp";

            this.dgvUngVienPhuHop.AllowUserToAddRows = false;
            this.dgvUngVienPhuHop.AllowUserToDeleteRows = false;
            this.dgvUngVienPhuHop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUngVienPhuHop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUngVienPhuHop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCVNo,
            this.colHoTen,
            this.colEmail,
            this.colKinhNghiem,
            this.colMucLuong});
            this.dgvUngVienPhuHop.Location = new System.Drawing.Point(25, 233);
            this.dgvUngVienPhuHop.MultiSelect = false;
            this.dgvUngVienPhuHop.Name = "dgvUngVienPhuHop";
            this.dgvUngVienPhuHop.ReadOnly = true;
            this.dgvUngVienPhuHop.RowHeadersVisible = false;
            this.dgvUngVienPhuHop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUngVienPhuHop.Size = new System.Drawing.Size(761, 224);
            this.dgvUngVienPhuHop.TabIndex = 11;

            this.colCVNo.FillWeight = 55F;
            this.colCVNo.HeaderText = "CVNo";
            this.colCVNo.Name = "colCVNo";
            this.colCVNo.ReadOnly = true;

            this.colHoTen.FillWeight = 125F;
            this.colHoTen.HeaderText = "Họ Và tên";
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;

            this.colEmail.FillWeight = 130F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;

            this.colKinhNghiem.FillWeight = 90F;
            this.colKinhNghiem.HeaderText = "Kinh nghiệm";
            this.colKinhNghiem.Name = "colKinhNghiem";
            this.colKinhNghiem.ReadOnly = true;

            this.colMucLuong.FillWeight = 95F;
            this.colMucLuong.HeaderText = "Mức lương";
            this.colMucLuong.Name = "colMucLuong";
            this.colMucLuong.ReadOnly = true;

            this.btnExport.Location = new System.Drawing.Point(678, 469);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(107, 33);
            this.btnExport.TabIndex = 12;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(812, 516);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.dgvUngVienPhuHop);
            this.Controls.Add(this.lblUngVienPhuHop);
            this.Controls.Add(this.txtSkill);
            this.Controls.Add(this.lblSkill);
            this.Controls.Add(this.txtMucLuong);
            this.Controls.Add(this.lblMucLuong);
            this.Controls.Add(this.txtKinhNghiemYC);
            this.Controls.Add(this.lblKinhNghiemYC);
            this.Controls.Add(this.txtMoTa);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.cboViTri);
            this.Controls.Add(this.lblViTri);
            this.Name = "frmTimUngVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tìm ứng viên phù hợp";
            this.Load += new System.EventHandler(this.frmTimUngVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUngVienPhuHop)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblViTri;
        private System.Windows.Forms.ComboBox cboViTri;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label lblKinhNghiemYC;
        private System.Windows.Forms.TextBox txtKinhNghiemYC;
        private System.Windows.Forms.Label lblMucLuong;
        private System.Windows.Forms.TextBox txtMucLuong;
        private System.Windows.Forms.Label lblSkill;
        private System.Windows.Forms.TextBox txtSkill;
        private System.Windows.Forms.Label lblUngVienPhuHop;
        private System.Windows.Forms.DataGridView dgvUngVienPhuHop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCVNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKinhNghiem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMucLuong;
        private System.Windows.Forms.Button btnExport;
    }
}
