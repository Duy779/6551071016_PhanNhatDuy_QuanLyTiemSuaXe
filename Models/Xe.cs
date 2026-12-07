namespace QuanLyTiemSuaXe.Models;

public class Xe
{
    public string BienSo { get; set; } = "";
    public string LoaiXe { get; set; } = "";
    public string ChuXe { get; set; } = "";
    public string SDT { get; set; } = "";
    public int SoKm { get; set; }
    public int SoKmBaoDuongCuoi { get; set; }
    public DateTime NgayBaoDuongCuoi { get; set; } = DateTime.Today;
}
