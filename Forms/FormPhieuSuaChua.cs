using System.ComponentModel;
using QuanLyTiemSuaXe.Data;
using QuanLyTiemSuaXe.Helpers;
using QuanLyTiemSuaXe.Models;

namespace QuanLyTiemSuaXe.Forms;

public class FormPhieuSuaChua : Form
{
    readonly BindingList<ChiTietPhieu> _ct = new();
    readonly ComboBox cboXe = new() { DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true };
    readonly ComboBox cboPT = new() { DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true };
    readonly NumericUpDown nudSL = new() { Minimum = 1, Maximum = 1000, Value = 1 };
    readonly NumericUpDown nudCong = new() { Maximum = 100000000, Increment = 10000, ThousandsSeparator = true };
    readonly Label lblTong = new();
    readonly DataGridView dgv = new();

    public FormPhieuSuaChua()
    {
        Text = "Lập phiếu sửa chữa";
        Size = new Size(900, 660);
        MinimumSize = new Size(780, 560);
        StartPosition = FormStartPosition.CenterParent;
        Theme.Ap(this);

        cboXe.DataSource = DataStore.DsXe.ToList();
        cboXe.Format += (_, e) => { if (e.ListItem is Xe x) e.Value = $"{x.BienSo} - {x.ChuXe}"; };
        cboPT.DataSource = DataStore.DsPhuTung.ToList();
        cboPT.Format += (_, e) =>
        {
            if (e.ListItem is PhuTung p) e.Value = $"{p.Ten}  ({p.DonGia:N0} đ, còn {p.TonKho})";
        };

        // ----- Thẻ chọn xe và phụ tùng -----
        var btnThemPT = Theme.Nut("Thêm phụ tùng");
        var btnBo = Theme.Nut("Bỏ dòng chọn", KieuNut.Phu);
        btnThemPT.Click += (_, _) => ThemPT();
        btnBo.Click += (_, _) => BoDong();
        var theNhap = new Card { Dock = DockStyle.Top, Height = 98 };
        theNhap.Controls.Add(Theme.LuoiNhap(new (string, Control, float)[]
        {
            ("Xe sửa chữa", cboXe, 30f),
            ("Phụ tùng", cboPT, 46f),
            ("Số lượng", nudSL, 12f)
        }, btnThemPT, btnBo));

        // ----- Bảng chi tiết phiếu -----
        Theme.Bang(dgv);
        dgv.DataSource = _ct;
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
            Dat("TenPhuTung", "Phụ tùng"); Dat("SoLuong", "Số lượng", "N0", true);
            Dat("DonGia", "Đơn giá (đ)", "N0", true); Dat("ThanhTien", "Thành tiền (đ)", "N0", true);
        };
        var theBang = new Card { Dock = DockStyle.Fill, Padding = new Padding(1) };
        theBang.Controls.Add(dgv);

        // ----- Thanh tiền công, tổng tiền, nút lưu -----
        var lblCong = new Label
        {
            Text = "Tiền công (đ)", AutoSize = true, Font = Theme.FontDam,
            Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 10, 0)
        };
        nudCong.BorderStyle = BorderStyle.FixedSingle;
        nudCong.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudCong.ValueChanged += (_, _) => CapNhatTong();
        lblTong.Dock = DockStyle.Fill;
        lblTong.TextAlign = ContentAlignment.MiddleRight;
        lblTong.Font = new Font("Segoe UI Semibold", 15f);
        lblTong.ForeColor = Theme.Chinh;
        lblTong.Margin = new Padding(0, 0, 20, 0);
        var btnHuy = Theme.Nut("Hủy", KieuNut.Phu);
        var btnLuu = Theme.Nut("Lưu phiếu");
        btnHuy.Anchor = AnchorStyles.Left;
        btnLuu.Anchor = AnchorStyles.Left;
        btnHuy.Click += (_, _) => Close();
        btnLuu.Click += (_, _) => Luu();

        var luoiDuoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1 };
        luoiDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        luoiDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        luoiDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        luoiDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        luoiDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        luoiDuoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        luoiDuoi.Controls.Add(lblCong, 0, 0);
        luoiDuoi.Controls.Add(nudCong, 1, 0);
        luoiDuoi.Controls.Add(lblTong, 2, 0);
        luoiDuoi.Controls.Add(btnHuy, 3, 0);
        luoiDuoi.Controls.Add(btnLuu, 4, 0);
        var thanhDuoi = new Card { Dock = DockStyle.Bottom, Height = 76 };
        thanhDuoi.Controls.Add(luoiDuoi);

        var than = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 20) };
        than.Controls.Add(theBang);
        than.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 14 });
        than.Controls.Add(thanhDuoi);
        than.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 14 });
        than.Controls.Add(theNhap);

        Controls.Add(than);
        Controls.Add(Theme.TieuDe("Lập phiếu sửa chữa", "Chọn xe, thêm phụ tùng đã dùng và nhập tiền công"));
        CapNhatTong();
    }

    void ThemPT()
    {
        if (cboPT.SelectedItem is not PhuTung p)
        {
            MessageBox.Show("Kho chưa có phụ tùng. Hãy nhập kho trước.");
            return;
        }
        int sl = (int)nudSL.Value;
        var daCo = _ct.Where(c => c.TenPhuTung == p.Ten).Sum(c => c.SoLuong);
        if (daCo + sl > p.TonKho) { MessageBox.Show($"Kho chỉ còn {p.TonKho} {p.Ten}."); return; }
        _ct.Add(new ChiTietPhieu { TenPhuTung = p.Ten, SoLuong = sl, DonGia = p.DonGia });
        CapNhatTong();
    }

    void BoDong()
    {
        if (dgv.CurrentRow?.DataBoundItem is ChiTietPhieu c)
        {
            _ct.Remove(c);
            CapNhatTong();
        }
    }

    decimal Tong() => _ct.Sum(c => c.ThanhTien) + nudCong.Value;
    void CapNhatTong() => lblTong.Text = $"Tổng tiền: {Tong():N0} đ";

    void Luu()
    {
        if (cboXe.SelectedItem is not Xe xe)
        {
            MessageBox.Show("Chưa có xe nào. Hãy thêm xe ở màn hình chính trước.");
            return;
        }
        if (_ct.Count == 0 && nudCong.Value == 0)
        {
            MessageBox.Show("Phiếu chưa có phụ tùng hoặc tiền công.");
            return;
        }
        var phieu = new PhieuSuaChua
        {
            BienSo = xe.BienSo, TienCong = nudCong.Value, ChiTiet = _ct.ToList()
        };
        foreach (var c in phieu.ChiTiet)
        {
            var p = DataStore.DsPhuTung.FirstOrDefault(x => x.Ten == c.TenPhuTung);
            if (p != null) p.TonKho -= c.SoLuong;
        }
        DataStore.DsPhieu.Add(phieu);
        DataStore.LuuPhieu();
        DataStore.LuuPhuTung();
        MessageBox.Show($"Đã lưu phiếu sửa chữa.\nTổng tiền: {phieu.TongTien:N0} đ");
        Close();
    }
}
