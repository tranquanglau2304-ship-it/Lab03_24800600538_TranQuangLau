namespace Lab03_01
{
    public class SinhVien
    {
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "Nam";
        public string Khoa { get; set; } = "";
        public double? DiemTB { get; set; }

        // Dùng để hiển thị trên DataGridView
        public string NgaySinhHienThi => NgaySinh.ToString("dd/MM/yyyy");
        public string DiemTBHienThi => DiemTB.HasValue ? DiemTB.Value.ToString("0.0#") : "Chưa có";
    }
}
