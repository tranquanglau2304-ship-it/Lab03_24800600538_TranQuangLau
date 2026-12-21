using System.Globalization;

namespace Bai02;

public partial class FormChiTietSinhVien : Form
{
    private readonly List<string> danhSachMaHienCo;
    private readonly bool cheDoSua;

    /// <summary>Kết quả trả về Form cha sau khi bấm Lưu thành công.</summary>
    public SinhVien? KetQua { get; private set; }

    /// <param name="sv">null = Thêm mới; khác null = Sửa sinh viên đó.</param>
    /// <param name="danhSachMaHienCo">Danh sách Mã SV đang có để kiểm tra trùng.</param>
    public FormChiTietSinhVien(SinhVien? sv, List<string> danhSachMaHienCo)
    {
        InitializeComponent();
        this.danhSachMaHienCo = danhSachMaHienCo;
        this.cheDoSua = sv != null;

        cboKhoa.Items.AddRange(DuLieuChung.DanhSachKhoa);
        cboKhoa.SelectedIndex = 0;
        dtpNgaySinh.Value = new DateTime(2000, 1, 1);
        rdoNam.Checked = true;

        if (sv == null)
        {
            this.Text = "Thêm sinh viên mới";
        }
        else
        {
            this.Text = "Sửa thông tin sinh viên";
            txtMaSV.Text = sv.MaSV;
            txtMaSV.Enabled = false; // Mã SV là khóa định danh, không cho sửa
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            cboKhoa.SelectedItem = sv.Khoa;
            txtDiemTB.Text = sv.DiemTB?.ToString(CultureInfo.InvariantCulture) ?? "";
        }
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        string maSV = txtMaSV.Text.Trim();
        string hoTen = txtHoTen.Text.Trim();

        if (maSV.Length == 0)
        {
            MessageBox.Show("Mã SV không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMaSV.Focus();
            return;
        }
        if (hoTen.Length == 0)
        {
            MessageBox.Show("Họ tên không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return;
        }
        if (!cheDoSua && danhSachMaHienCo.Any(m => m.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show($"Mã SV \"{maSV}\" đã tồn tại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMaSV.Focus();
            return;
        }

        double? diemTB = null;
        string diemText = txtDiemTB.Text.Trim();
        if (diemText.Length > 0)
        {
            if (!double.TryParse(diemText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double d) || d < 0 || d > 10)
            {
                MessageBox.Show("Điểm TB phải là số hợp lệ trong khoảng 0 - 10!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiemTB.Focus();
                return;
            }
            diemTB = d;
        }

        KetQua = new SinhVien
        {
            MaSV = maSV,
            HoTen = hoTen,
            NgaySinh = dtpNgaySinh.Value.Date,
            GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
            Khoa = cboKhoa.SelectedItem?.ToString() ?? "",
            DiemTB = diemTB
        };

        this.DialogResult = DialogResult.OK; // tự đóng Form
    }
}
