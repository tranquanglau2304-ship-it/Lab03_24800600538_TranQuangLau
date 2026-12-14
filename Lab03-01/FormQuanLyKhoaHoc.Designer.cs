namespace Lab03_01
{
    partial class FormQuanLyKhoaHoc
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMaKhoaHoc = new Label();
            lblTenKhoaHoc = new Label();
            lblSoTinChi = new Label();
            lblDanhSach = new Label();
            txtMaKhoaHoc = new TextBox();
            txtTenKhoaHoc = new TextBox();
            nudSoTinChi = new NumericUpDown();
            btnThemKhoaHoc = new Button();
            lstKhoaHoc = new ListBox();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            SuspendLayout();
            // 
            // lblMaKhoaHoc
            // 
            lblMaKhoaHoc.AutoSize = true;
            lblMaKhoaHoc.Location = new Point(25, 25);
            lblMaKhoaHoc.Name = "lblMaKhoaHoc";
            lblMaKhoaHoc.Size = new Size(79, 20);
            lblMaKhoaHoc.Text = "Mã khóa học:";
            // 
            // lblTenKhoaHoc
            // 
            lblTenKhoaHoc.AutoSize = true;
            lblTenKhoaHoc.Location = new Point(25, 65);
            lblTenKhoaHoc.Name = "lblTenKhoaHoc";
            lblTenKhoaHoc.Size = new Size(85, 20);
            lblTenKhoaHoc.Text = "Tên khóa học:";
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(25, 105);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(65, 20);
            lblSoTinChi.Text = "Số tín chỉ:";
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDanhSach.Location = new Point(25, 150);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(120, 20);
            lblDanhSach.Text = "Danh sách khóa học:";
            // 
            // txtMaKhoaHoc
            // 
            txtMaKhoaHoc.Location = new Point(135, 22);
            txtMaKhoaHoc.Name = "txtMaKhoaHoc";
            txtMaKhoaHoc.Size = new Size(160, 27);
            txtMaKhoaHoc.TabIndex = 0;
            // 
            // txtTenKhoaHoc
            // 
            txtTenKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenKhoaHoc.Location = new Point(135, 62);
            txtTenKhoaHoc.Name = "txtTenKhoaHoc";
            txtTenKhoaHoc.Size = new Size(375, 27);
            txtTenKhoaHoc.TabIndex = 1;
            // 
            // nudSoTinChi
            // 
            nudSoTinChi.Location = new Point(135, 102);
            nudSoTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new Size(70, 27);
            nudSoTinChi.TabIndex = 2;
            nudSoTinChi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThemKhoaHoc
            // 
            btnThemKhoaHoc.BackColor = Color.SeaGreen;
            btnThemKhoaHoc.FlatStyle = FlatStyle.Flat;
            btnThemKhoaHoc.FlatAppearance.BorderSize = 0;
            btnThemKhoaHoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemKhoaHoc.ForeColor = Color.White;
            btnThemKhoaHoc.Location = new Point(225, 98);
            btnThemKhoaHoc.Name = "btnThemKhoaHoc";
            btnThemKhoaHoc.Size = new Size(110, 34);
            btnThemKhoaHoc.TabIndex = 3;
            btnThemKhoaHoc.Text = "+ Thêm";
            btnThemKhoaHoc.UseVisualStyleBackColor = false;
            btnThemKhoaHoc.Click += btnThemKhoaHoc_Click;
            // 
            // lstKhoaHoc
            // 
            lstKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstKhoaHoc.FormattingEnabled = true;
            lstKhoaHoc.ItemHeight = 20;
            lstKhoaHoc.Location = new Point(25, 175);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.Size = new Size(485, 144);
            lstKhoaHoc.TabIndex = 4;
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 345);
            Controls.Add(lstKhoaHoc);
            Controls.Add(btnThemKhoaHoc);
            Controls.Add(nudSoTinChi);
            Controls.Add(txtTenKhoaHoc);
            Controls.Add(txtMaKhoaHoc);
            Controls.Add(lblDanhSach);
            Controls.Add(lblSoTinChi);
            Controls.Add(lblTenKhoaHoc);
            Controls.Add(lblMaKhoaHoc);
            Name = "FormQuanLyKhoaHoc";
            Text = "Quản lý Khóa học";
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaKhoaHoc;
        private Label lblTenKhoaHoc;
        private Label lblSoTinChi;
        private Label lblDanhSach;
        private TextBox txtMaKhoaHoc;
        private TextBox txtTenKhoaHoc;
        private NumericUpDown nudSoTinChi;
        private Button btnThemKhoaHoc;
        private ListBox lstKhoaHoc;
    }
}
