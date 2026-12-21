#nullable disable
namespace Bai02
{
    partial class FormChiTietSinhVien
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
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            lblDiemTB = new Label();
            txtDiemTB = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            //
            // lblMaSV
            //
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(30, 33);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Text = "Mã SV:";
            //
            // txtMaSV
            //
            txtMaSV.Location = new Point(130, 30);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(230, 23);
            txtMaSV.TabIndex = 0;
            //
            // lblHoTen
            //
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(30, 73);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ và tên:";
            //
            // txtHoTen
            //
            txtHoTen.Location = new Point(130, 70);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(230, 23);
            txtHoTen.TabIndex = 1;
            //
            // lblNgaySinh
            //
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(30, 113);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Text = "Ngày sinh:";
            //
            // dtpNgaySinh
            //
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(130, 109);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(230, 23);
            dtpNgaySinh.TabIndex = 2;
            //
            // lblGioiTinh
            //
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(30, 153);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Text = "Giới tính:";
            //
            // rdoNam
            //
            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Location = new Point(130, 151);
            rdoNam.Name = "rdoNam";
            rdoNam.TabIndex = 3;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            //
            // rdoNu
            //
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(200, 151);
            rdoNu.Name = "rdoNu";
            rdoNu.TabIndex = 4;
            rdoNu.Text = "Nữ";
            //
            // lblKhoa
            //
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(30, 193);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Text = "Khoa:";
            //
            // cboKhoa
            //
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(130, 189);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(230, 23);
            cboKhoa.TabIndex = 5;
            //
            // lblDiemTB
            //
            lblDiemTB.AutoSize = true;
            lblDiemTB.Location = new Point(30, 233);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Text = "Điểm TB:";
            //
            // txtDiemTB
            //
            txtDiemTB.Location = new Point(130, 230);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(100, 23);
            txtDiemTB.TabIndex = 6;
            //
            // btnLuu
            //
            btnLuu.BackColor = Color.FromArgb(25, 135, 84);
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(110, 290);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(110, 38);
            btnLuu.TabIndex = 7;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            //
            // btnHuy
            //
            btnHuy.BackColor = Color.FromArgb(108, 117, 125);
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(240, 290);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(110, 38);
            btnHuy.TabIndex = 8;
            btnHuy.Text = "✕ Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            //
            // FormChiTietSinhVien
            //
            AcceptButton = btnLuu;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnHuy;
            ClientSize = new Size(400, 360);
            Controls.Add(lblMaSV);
            Controls.Add(txtMaSV);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblNgaySinh);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblGioiTinh);
            Controls.Add(rdoNam);
            Controls.Add(rdoNu);
            Controls.Add(lblKhoa);
            Controls.Add(cboKhoa);
            Controls.Add(lblDiemTB);
            Controls.Add(txtDiemTB);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormChiTietSinhVien";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết sinh viên";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Label lblKhoa;
        private ComboBox cboKhoa;
        private Label lblDiemTB;
        private TextBox txtDiemTB;
        private Button btnLuu;
        private Button btnHuy;
    }
}
