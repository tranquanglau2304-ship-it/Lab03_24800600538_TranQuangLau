namespace Bai02;

public class SinhVien
{
    public string MaSV { get; set; } = "";
    public string HoTen { get; set; } = "";
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; } = "";
    public string Khoa { get; set; } = "";
    public double? DiemTB { get; set; } // null = chưa có điểm
}

public static class DuLieuChung
{
    public static readonly string[] DanhSachKhoa =
    {
        "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật Công trình", "Ngôn ngữ Anh", "Dược"
    };
}
