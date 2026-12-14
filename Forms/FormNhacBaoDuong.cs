using QuanLyTiemSuaXe.Data;
using QuanLyTiemSuaXe.Helpers;

namespace QuanLyTiemSuaXe.Forms;

public class FormNhacBaoDuong : Form
{
    const int KmDinhKy = 1500;   // đến hạn nếu chạy thêm >= 1500 km
    const int ThangDinhKy = 3;   // hoặc quá 3 tháng

    public FormNhacBaoDuong()
    {
        Text = "Xe đến hạn bảo dưỡng";
        Size = new Size(860, 600);
        MinimumSize = new Size(720, 480);
        StartPosition = FormStartPosition.CenterParent;
        Theme.Ap(this);

        var dsDenHan = DataStore.DsXe
            .Where(x => x.SoKm - x.SoKmBaoDuongCuoi >= KmDinhKy
                     || x.NgayBaoDuongCuoi.AddMonths(ThangDinhKy) <= DateTime.Today)
            .Select(x => new
            {
                x.BienSo, x.LoaiXe, x.ChuXe, x.SDT,
                KmDaChay = x.SoKm - x.SoKmBaoDuongCuoi,
                x.NgayBaoDuongCuoi
            }).ToList();

        var lblThongBao = new Label
        {
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.FontCoBan,
            Text = dsDenHan.Count > 0
                ? $"Có {dsDenHan.Count} xe đến hạn bảo dưỡng. Điều kiện: chạy thêm từ {KmDinhKy:N0} km hoặc quá {ThangDinhKy} tháng kể từ lần bảo dưỡng cuối."
                : $"Hiện chưa có xe nào đến hạn bảo dưỡng (điều kiện: chạy thêm từ {KmDinhKy:N0} km hoặc quá {ThangDinhKy} tháng).",
            ForeColor = dsDenHan.Count > 0 ? Theme.Nguy : Theme.ChuMo
        };
        var theThongBao = new Card { Dock = DockStyle.Top, Height = 60 };
        theThongBao.Controls.Add(lblThongBao);

        var dgv = new DataGridView();
        Theme.Bang(dgv);
        dgv.DataSource = dsDenHan;
        dgv.DataBindingComplete += (_, _) =>
        {
            void Dat(string col, string h, string? fmt = null, bool phai = false)
            {
                var c = dgv.Columns[col];
                if (c == null) return;
                c.HeaderText = h;
                if (fmt != null) c.DefaultCellStyle.Format = fmt;
                if (phai) c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            Dat("BienSo", "Biển số"); Dat("LoaiXe", "Loại xe"); Dat("ChuXe", "Chủ xe"); Dat("SDT", "SĐT");
            Dat("KmDaChay", "Km đã chạy từ lần bảo dưỡng cuối", "N0", true);
            Dat("NgayBaoDuongCuoi", "Ngày bảo dưỡng cuối", "dd/MM/yyyy");
        };
        var theBang = new Card { Dock = DockStyle.Fill, Padding = new Padding(1) };
        theBang.Controls.Add(dgv);

        var than = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 20) };
        than.Controls.Add(theBang);
        than.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 14 });
        than.Controls.Add(theThongBao);

        Controls.Add(than);
        Controls.Add(Theme.TieuDe("Nhắc bảo dưỡng", "Danh sách xe cần liên hệ khách để bảo dưỡng định kỳ"));
    }
}
