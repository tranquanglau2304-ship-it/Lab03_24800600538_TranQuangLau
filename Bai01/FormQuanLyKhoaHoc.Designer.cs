#nullable disable
namespace Bai01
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

        private void InitializeComponent()
        {
            lblMaKhoaHoc = new Label();
            txtMaKhoaHoc = new TextBox();
            lblTenKhoaHoc = new Label();
            txtTenKhoaHoc = new TextBox();
            lblSoTinChi = new Label();
            nudSoTinChi = new NumericUpDown();
            btnThemKhoaHoc = new Button();
            lblDanhSach = new Label();
            lstKhoaHoc = new ListBox();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            SuspendLayout();
            //
            // lblMaKhoaHoc
            //
            lblMaKhoaHoc.AutoSize = true;
            lblMaKhoaHoc.Location = new Point(24, 28);
            lblMaKhoaHoc.Name = "lblMaKhoaHoc";
            lblMaKhoaHoc.Text = "Mã khóa học:";
            //
            // txtMaKhoaHoc
            //
            txtMaKhoaHoc.Location = new Point(130, 25);
            txtMaKhoaHoc.Name = "txtMaKhoaHoc";
            txtMaKhoaHoc.Size = new Size(150, 23);
            txtMaKhoaHoc.TabIndex = 0;
            //
            // lblTenKhoaHoc
            //
            lblTenKhoaHoc.AutoSize = true;
            lblTenKhoaHoc.Location = new Point(24, 68);
            lblTenKhoaHoc.Name = "lblTenKhoaHoc";
            lblTenKhoaHoc.Text = "Tên khóa học:";
            //
            // txtTenKhoaHoc
            //
            txtTenKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenKhoaHoc.Location = new Point(130, 65);
            txtTenKhoaHoc.Name = "txtTenKhoaHoc";
            txtTenKhoaHoc.Size = new Size(366, 23);
            txtTenKhoaHoc.TabIndex = 1;
            //
            // lblSoTinChi
            //
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(24, 108);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Text = "Số tín chỉ:";
            //
            // nudSoTinChi
            //
            nudSoTinChi.Location = new Point(130, 105);
            nudSoTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new Size(60, 23);
            nudSoTinChi.TabIndex = 2;
            nudSoTinChi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnThemKhoaHoc
            //
            btnThemKhoaHoc.BackColor = Color.FromArgb(25, 135, 84);
            btnThemKhoaHoc.FlatAppearance.BorderSize = 0;
            btnThemKhoaHoc.FlatStyle = FlatStyle.Flat;
            btnThemKhoaHoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemKhoaHoc.ForeColor = Color.White;
            btnThemKhoaHoc.Location = new Point(210, 100);
            btnThemKhoaHoc.Name = "btnThemKhoaHoc";
            btnThemKhoaHoc.Size = new Size(110, 32);
            btnThemKhoaHoc.TabIndex = 3;
            btnThemKhoaHoc.Text = "+ Thêm";
            btnThemKhoaHoc.UseVisualStyleBackColor = false;
            btnThemKhoaHoc.Click += btnThemKhoaHoc_Click;
            //
            // lblDanhSach
            //
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDanhSach.Location = new Point(24, 152);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Text = "Danh sách khóa học:";
            //
            // lstKhoaHoc
            //
            lstKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstKhoaHoc.FormattingEnabled = true;
            lstKhoaHoc.Location = new Point(24, 176);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.Size = new Size(472, 244);
            lstKhoaHoc.TabIndex = 4;
            //
            // FormQuanLyKhoaHoc
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 440);
            Controls.Add(lblMaKhoaHoc);
            Controls.Add(txtMaKhoaHoc);
            Controls.Add(lblTenKhoaHoc);
            Controls.Add(txtTenKhoaHoc);
            Controls.Add(lblSoTinChi);
            Controls.Add(nudSoTinChi);
            Controls.Add(btnThemKhoaHoc);
            Controls.Add(lblDanhSach);
            Controls.Add(lstKhoaHoc);
            Name = "FormQuanLyKhoaHoc";
            Text = "Quản lý Khóa học";
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblMaKhoaHoc;
        private TextBox txtMaKhoaHoc;
        private Label lblTenKhoaHoc;
        private TextBox txtTenKhoaHoc;
        private Label lblSoTinChi;
        private NumericUpDown nudSoTinChi;
        private Button btnThemKhoaHoc;
        private Label lblDanhSach;
        private ListBox lstKhoaHoc;
    }
}
