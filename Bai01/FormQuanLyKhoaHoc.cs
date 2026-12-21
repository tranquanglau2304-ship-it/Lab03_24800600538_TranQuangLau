namespace Bai01;

public partial class FormQuanLyKhoaHoc : Form
{
    private readonly HashSet<string> maKhoaHocDaCo = new(StringComparer.OrdinalIgnoreCase);

    public FormQuanLyKhoaHoc()
    {
        InitializeComponent();
    }

    private void btnThemKhoaHoc_Click(object? sender, EventArgs e)
    {
        string ma = txtMaKhoaHoc.Text.Trim();
        string ten = txtTenKhoaHoc.Text.Trim();
        int soTinChi = (int)nudSoTinChi.Value;

        if (ma.Length == 0)
        {
            MessageBox.Show("Vui lòng nhập mã khóa học!", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMaKhoaHoc.Focus();
            return;
        }
        if (ten.Length == 0)
        {
            MessageBox.Show("Vui lòng nhập tên khóa học!", "Thiếu thông tin",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenKhoaHoc.Focus();
            return;
        }
        if (!maKhoaHocDaCo.Add(ma))
        {
            MessageBox.Show($"Mã khóa học \"{ma}\" đã tồn tại!", "Trùng dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMaKhoaHoc.Focus();
            return;
        }

        lstKhoaHoc.Items.Add($"{ma} - {ten} ({soTinChi} tín chỉ)");

        txtMaKhoaHoc.Clear();
        txtTenKhoaHoc.Clear();
        nudSoTinChi.Value = 1;
        txtMaKhoaHoc.Focus();
    }
}
