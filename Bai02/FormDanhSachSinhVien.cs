namespace Bai02;

public partial class FormDanhSachSinhVien : Form
{
    private readonly List<SinhVien> danhSachSV = new();

    public FormDanhSachSinhVien()
    {
        InitializeComponent();
    }

    private void FormDanhSachSinhVien_Load(object? sender, EventArgs e)
    {
        danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12), GioiTinh = "Nam", Khoa = "Công nghệ thông tin", DiemTB = 8.2 });
        danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2003, 8, 20), GioiTinh = "Nữ", Khoa = "Quản trị kinh doanh", DiemTB = 7.5 });
        danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cường", NgaySinh = new DateTime(2004, 1, 15), GioiTinh = "Nam", Khoa = "Kỹ thuật Công trình", DiemTB = null });

        KhoiTaoCotDataGridView();
        LoadDanhSach();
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

    // Nạp lại DataGridView; giữ chọn dòng theo mã SV nếu có
    private void LoadDanhSach(string? maCanChon = null)
    {
        dgvSinhVien.DataSource = danhSachSV.ToList();
        dgvSinhVien.ClearSelection();

        if (maCanChon != null)
        {
            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                if (row.DataBoundItem is SinhVien sv && sv.MaSV == maCanChon)
                {
                    row.Selected = true;
                    dgvSinhVien.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }
        lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";
    }

    private SinhVien? LaySinhVienDangChon()
    {
        if (dgvSinhVien.SelectedRows.Count == 0) return null;
        return dgvSinhVien.SelectedRows[0].DataBoundItem as SinhVien;
    }

    // ===================== Thêm mới =====================
    private void btnThem_Click(object? sender, EventArgs e)
    {
        // Truyền danh sách Mã SV hiện có để Form con kiểm tra trùng
        var danhSachMa = danhSachSV.Select(s => s.MaSV).ToList();

        using var form = new FormChiTietSinhVien(null, danhSachMa);
        if (form.ShowDialog(this) == DialogResult.OK && form.KetQua != null)
        {
            danhSachSV.Add(form.KetQua);
            LoadDanhSach(form.KetQua.MaSV);
        }
    }

    // ===================== Sửa =====================
    private void btnSua_Click(object? sender, EventArgs e)
    {
        SinhVien? sv = LaySinhVienDangChon();
        if (sv == null)
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var danhSachMa = danhSachSV.Select(s => s.MaSV).ToList();

        using var form = new FormChiTietSinhVien(sv, danhSachMa);
        if (form.ShowDialog(this) == DialogResult.OK && form.KetQua != null)
        {
            int index = danhSachSV.FindIndex(s => s.MaSV == sv.MaSV);
            if (index >= 0) danhSachSV[index] = form.KetQua;
            LoadDanhSach(form.KetQua.MaSV);
        }
    }

    // ===================== Xóa =====================
    private void btnXoa_Click(object? sender, EventArgs e)
    {
        SinhVien? sv = LaySinhVienDangChon();
        if (sv == null)
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var kq = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên \"{sv.HoTen}\" ({sv.MaSV})?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (kq == DialogResult.Yes)
        {
            danhSachSV.Remove(sv);
            LoadDanhSach();
        }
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
