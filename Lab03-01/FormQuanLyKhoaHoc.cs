namespace Lab03_01
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
        }

        private void btnThemKhoaHoc_Click(object sender, EventArgs e)
        {
            string ma = txtMaKhoaHoc.Text.Trim();
            string ten = txtTenKhoaHoc.Text.Trim();

            if (ma == "" || ten == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã khóa học và Tên khóa học!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var item in lstKhoaHoc.Items)
            {
                if (item.ToString()!.StartsWith(ma + " - ", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"Mã khóa học \"{ma}\" đã tồn tại!",
                        "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaKhoaHoc.Focus();
                    return;
                }
            }

            lstKhoaHoc.Items.Add($"{ma} - {ten} ({nudSoTinChi.Value} tín chỉ)");

            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            nudSoTinChi.Value = 1;
            txtMaKhoaHoc.Focus();
        }
    }
}
