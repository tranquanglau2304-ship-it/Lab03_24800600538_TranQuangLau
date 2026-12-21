using System.Globalization;

namespace Bai01;

public partial class FormQuanLySinhVien : Form
{
    private readonly List<SinhVien> danhSachSV = new();
    private string? maDangSua = null; // null = chế độ nhập mới

    public FormQuanLySinhVien()
    {
        InitializeComponent();
    }

    private void FormQuanLySinhVien_Load(object? sender, EventArgs e)
    {
        KhoiTaoDuLieuMau();
        cboKhoa.Items.AddRange(DuLieuChung.DanhSachKhoa);
        cboKhoa.SelectedIndex = 0;
        KhoiTaoCotDataGridView();
        rdoNam.Checked = true;
        dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        HienThiDanhSach();
    }

    private void KhoiTaoDuLieuMau()
    {
        danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.2 });
        danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2003, 8, 20), GioiTinh = "Nữ", Khoa = "Quản trị kinh doanh", DiemTB = 7.5 });
        danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cường", NgaySinh = new DateTime(2004, 1, 15), GioiTinh = "Nam", Khoa = "Kỹ thuật Công trình", DiemTB = null });
    }

    private void KhoiTaoCotDataGridView()
    {
        dgvSinhVien.AutoGenerateColumns = false;
        dgvSinhVien.Columns.Clear();
        dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMaSV", HeaderText = "Mã SV", DataPropertyName = nameof(SinhVien.MaSV) });
        dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHoTen", HeaderText = "Họ và Tên", DataPropertyName = nameof(SinhVien.HoTen) });
        dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colNgaySinh", HeaderText = "Ngày sinh", DataPropertyName = nameof(SinhVien.NgaySinh),
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGioiTinh", HeaderText = "Giới tính", DataPropertyName = nameof(SinhVien.GioiTinh) });
        dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKhoa", HeaderText = "Khoa", DataPropertyName = nameof(SinhVien.Khoa) });
        dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDiemTB", HeaderText = "Điểm TB", DataPropertyName = nameof(SinhVien.DiemTB) });
    }

    // Hiển thị danh sách (có áp dụng bộ lọc tìm kiếm hiện tại)
    private void HienThiDanhSach()
    {
        string tuKhoa = txtTimKiem.Text.Trim();
        IEnumerable<SinhVien> ds = danhSachSV;

        if (tuKhoa.Length > 0)
        {
            ds = ds.Where(sv =>
                sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                sv.Khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
        }

        dgvSinhVien.DataSource = ds.ToList();
        dgvSinhVien.ClearSelection();

        lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";
        var thongKe = danhSachSV.GroupBy(s => s.Khoa).Select(g => $"{g.Key}: {g.Count()}");
        lblThongKe.Text = "Theo khoa — " + string.Join(" | ", thongKe);
    }

    private void LamMoiONhap()
    {
        txtMaSV.Clear();
        txtHoTen.Clear();
        txtDiemTB.Clear();
        dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        rdoNam.Checked = true;
        cboKhoa.SelectedIndex = 0;
        txtMaSV.Enabled = true;
        maDangSua = null;
        dgvSinhVien.ClearSelection();
    }

    // Kiểm tra dữ liệu nhập chung cho Thêm/Sửa. Trả về false nếu có lỗi.
    private bool KiemTraDuLieu(bool kiemTraMa, out double? diemTB)
    {
        diemTB = null;

        if (kiemTraMa)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Mã SV không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }
            string ma = txtMaSV.Text.Trim();
            if (danhSachSV.Any(s => s.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Mã SV \"{ma}\" đã tồn tại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }
        }

        if (string.IsNullOrWhiteSpace(txtHoTen.Text))
        {
            MessageBox.Show("Họ tên không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return false;
        }

        string text = txtDiemTB.Text.Trim();
        if (text.Length > 0)
        {
            if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double d) || d < 0 || d > 10)
            {
                MessageBox.Show("Điểm TB phải là số hợp lệ trong khoảng 0 - 10!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiemTB.Focus();
                return false;
            }
            diemTB = d;
        }
        return true;
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        if (maDangSua != null)
        {
            MessageBox.Show("Đang ở chế độ sửa. Bấm \"Làm mới\" trước khi thêm sinh viên mới.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!KiemTraDuLieu(true, out double? diemTB)) return;

        danhSachSV.Add(new SinhVien
        {
            MaSV = txtMaSV.Text.Trim(),
            HoTen = txtHoTen.Text.Trim(),
            NgaySinh = dtpNgaySinh.Value.Date,
            GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
            Khoa = cboKhoa.SelectedItem?.ToString() ?? "",
            DiemTB = diemTB
        });

        HienThiDanhSach();
        LamMoiONhap();
        MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv) return;

        txtMaSV.Text = sv.MaSV;
        txtHoTen.Text = sv.HoTen;
        dtpNgaySinh.Value = sv.NgaySinh;
        rdoNam.Checked = sv.GioiTinh == "Nam";
        rdoNu.Checked = sv.GioiTinh == "Nữ";
        cboKhoa.SelectedItem = sv.Khoa;
        txtDiemTB.Text = sv.DiemTB?.ToString(CultureInfo.InvariantCulture) ?? "";

        maDangSua = sv.MaSV;
        txtMaSV.Enabled = false; // Mã SV là khóa định danh, không cho sửa
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        if (maDangSua == null)
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!KiemTraDuLieu(false, out double? diemTB)) return;

        SinhVien? sv = danhSachSV.FirstOrDefault(s => s.MaSV == maDangSua);
        if (sv == null) return;

        sv.HoTen = txtHoTen.Text.Trim();
        sv.NgaySinh = dtpNgaySinh.Value.Date;
        sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
        sv.Khoa = cboKhoa.SelectedItem?.ToString() ?? "";
        sv.DiemTB = diemTB;

        HienThiDanhSach();
        LamMoiONhap();
        MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (maDangSua == null)
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SinhVien? sv = danhSachSV.FirstOrDefault(s => s.MaSV == maDangSua);
        if (sv == null) return;

        var kq = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên \"{sv.HoTen}\"?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (kq == DialogResult.Yes)
        {
            danhSachSV.Remove(sv);
            HienThiDanhSach();
            LamMoiONhap();
        }
    }

    private void btnLamMoi_Click(object? sender, EventArgs e) => LamMoiONhap();

    private void txtTimKiem_TextChanged(object? sender, EventArgs e)
    {
        HienThiDanhSach();
    }

    // Hiển thị "Chưa có" khi DiemTB == null
    private void dgvSinhVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex >= 0 && dgvSinhVien.Columns[e.ColumnIndex].Name == "colDiemTB" && e.Value == null)
        {
            e.Value = "Chưa có";
            e.FormattingApplied = true;
        }
    }
}
