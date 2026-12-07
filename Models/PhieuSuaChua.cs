namespace QuanLyTiemSuaXe.Models;

public class ChiTietPhieu
{
    public string TenPhuTung { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;
}

public class PhieuSuaChua
{
    public DateTime NgayLap { get; set; } = DateTime.Now;
    public string BienSo { get; set; } = "";
    public decimal TienCong { get; set; }
    public List<ChiTietPhieu> ChiTiet { get; set; } = new();
    // Tổng tiền = phụ tùng + công
    public decimal TongTien => ChiTiet.Sum(c => c.ThanhTien) + TienCong;
}
