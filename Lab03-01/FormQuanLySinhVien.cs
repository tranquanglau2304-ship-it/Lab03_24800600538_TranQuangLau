using System.ComponentModel;

namespace Lab03_01
{
    public partial class FormQuanLySinhVien : Form
    {
        private readonly List<SinhVien> _danhSach = new();

        public FormQuanLySinhVien()
        {
            InitializeComponent();

            cboKhoa.Items.AddRange(new object[]
            {
                "Công nghệ thông tin",
                "Quản trị kinh doanh",
                "Kỹ thuật Công trình",
                "Kế toán",
                "Ngôn ngữ Anh"
            });
            cboKhoa.SelectedIndex = 0;

            _danhSach.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.2 });
            _danhSach.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bình", NgaySinh = new DateTime(2003, 8, 20), GioiTinh = "Nữ", Khoa = "Quản trị kinh doanh", DiemTB = 7.5 });
            _danhSach.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cường", NgaySinh = new DateTime(2004, 1, 15), GioiTinh = "Nam", Khoa = "Kỹ thuật Công trình", DiemTB = null });

            dgvSinhVien.AutoGenerateColumns = false;
            HienThiDanhSach();
        }

        // ===================== Hiển thị =====================
        private void HienThiDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            IEnumerable<SinhVien> ketQua = _danhSach;

            if (tuKhoa != "")
            {
                ketQua = _danhSach.Where(sv =>
                    sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.Khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
            }

            dgvSinhVien.DataSource = new BindingList<SinhVien>(ketQua.ToList());
            dgvSinhVien.ClearSelection();
        }

        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            cboKhoa.SelectedIndex = 0;
            txtMaSV.ReadOnly = false;
            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        // Đọc & kiểm tra dữ liệu nhập; trả về null nếu không hợp lệ
        private SinhVien? DocDuLieuNhap()
        {
            string ma = txtMaSV.Text.Trim();
            string ten = txtHoTen.Text.Trim();

            if (ma == "" || ten == "")
            {
                MessageBox.Show("Vui lòng nhập Mã SV và Họ tên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            double? diem = null;
            if (txtDiemTB.Text.Trim() != "")
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out double d) || d < 0 || d > 10)
                {
                    MessageBox.Show("Điểm TB phải là số từ 0 đến 10!", "Dữ liệu không hợp lệ",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return null;
                }
                diem = d;
            }

            return new SinhVien
            {
                MaSV = ma,
                HoTen = ten,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                Khoa = cboKhoa.Text,
                DiemTB = diem
            };
        }

        // ===================== Các nút chức năng =====================
        private void btnThem_Click(object sender, EventArgs e)
        {
            var sv = DocDuLieuNhap();
            if (sv == null) return;

            if (_danhSach.Any(x => x.MaSV.Equals(sv.MaSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Mã SV \"{sv.MaSV}\" đã tồn tại!", "Trùng mã",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            _danhSach.Add(sv);
            HienThiDanhSach();
            LamMoi();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            var sv = DocDuLieuNhap();
            if (sv == null) return;

            var cu = _danhSach.FirstOrDefault(x => x.MaSV.Equals(sv.MaSV, StringComparison.OrdinalIgnoreCase));
            if (cu == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên có Mã SV này để cập nhật!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cu.HoTen = sv.HoTen;
            cu.NgaySinh = sv.NgaySinh;
            cu.GioiTinh = sv.GioiTinh;
            cu.Khoa = sv.Khoa;
            cu.DiemTB = sv.DiemTB;

            HienThiDanhSach();
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaSV.Text.Trim();
            var sv = _danhSach.FirstOrDefault(x => x.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase));
            if (sv == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa trong danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var kq = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {sv.HoTen} ({sv.MaSV})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            _danhSach.Remove(sv);
            HienThiDanhSach();
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoi();
            HienThiDanhSach();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        // Click 1 dòng → đổ ngược thông tin lên các ô nhập
        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not SinhVien sv || !dgvSinhVien.CurrentRow.Selected)
                return;

            txtMaSV.Text = sv.MaSV;
            txtMaSV.ReadOnly = true; // không cho sửa khóa chính khi cập nhật
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh != "Nam";
            txtDiemTB.Text = sv.DiemTB?.ToString() ?? "";

            int idx = cboKhoa.FindStringExact(sv.Khoa);
            cboKhoa.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }
}
