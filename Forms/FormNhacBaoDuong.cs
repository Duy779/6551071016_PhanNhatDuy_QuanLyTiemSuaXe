using QuanLyTiemSuaXe.Data;

namespace QuanLyTiemSuaXe.Forms;

public class FormNhacBaoDuong : Form
{
    const int KmDinhKy = 1500;   // đến hạn nếu chạy thêm >= 1500 km
    const int ThangDinhKy = 3;   // hoặc quá 3 tháng

    public FormNhacBaoDuong()
    {
        Text = "Xe đến hạn bảo dưỡng";
        Size = new Size(700, 420);
        StartPosition = FormStartPosition.CenterParent;

        var dsDenHan = DataStore.DsXe
            .Where(x => x.SoKm - x.SoKmBaoDuongCuoi >= KmDinhKy
                     || x.NgayBaoDuongCuoi.AddMonths(ThangDinhKy) <= DateTime.Today)
            .Select(x => new
            {
                BienSo = x.BienSo, ChuXe = x.ChuXe, SDT = x.SDT,
                KmDaChay = x.SoKm - x.SoKmBaoDuongCuoi,
                NgayBaoDuongCuoi = x.NgayBaoDuongCuoi.ToString("dd/MM/yyyy")
            }).ToList();

        var dgv = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, DataSource = dsDenHan
        };
        var lbl = new Label
        {
            Dock = DockStyle.Top, Height = 30, Padding = new Padding(8, 8, 0, 0),
            Text = $"Điều kiện: chạy thêm ≥ {KmDinhKy} km hoặc quá {ThangDinhKy} tháng. Có {dsDenHan.Count} xe đến hạn."
        };
        Controls.Add(dgv);
        Controls.Add(lbl);
    }
}
