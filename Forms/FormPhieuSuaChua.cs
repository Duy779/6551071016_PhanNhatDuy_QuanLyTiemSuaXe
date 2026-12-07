using System.ComponentModel;
using QuanLyTiemSuaXe.Data;
using QuanLyTiemSuaXe.Models;

namespace QuanLyTiemSuaXe.Forms;

public class FormPhieuSuaChua : Form
{
    readonly BindingList<ChiTietPhieu> _ct = new();
    readonly ComboBox cboXe = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly ComboBox cboPT = new() { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly NumericUpDown nudSL = new() { Width = 60, Minimum = 1, Maximum = 1000, Value = 1 };
    readonly NumericUpDown nudCong = new() { Width = 110, Maximum = 100000000, Increment = 10000, ThousandsSeparator = true };
    readonly Label lblTong = new() { AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), Text = "Tổng tiền: 0" };
    readonly DataGridView dgv = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public FormPhieuSuaChua()
    {
        Text = "Lập phiếu sửa chữa";
        Size = new Size(760, 500);
        StartPosition = FormStartPosition.CenterParent;

        cboXe.DataSource = DataStore.DsXe.ToList();
        cboXe.DisplayMember = "BienSo";
        cboPT.DataSource = DataStore.DsPhuTung.ToList();
        cboPT.DisplayMember = "Ten";

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(8) };
        var btnThem = new Button { Text = "Thêm phụ tùng", AutoSize = true };
        btnThem.Click += (_, _) => ThemPT();
        top.Controls.AddRange(new Control[]
        {
            new Label { Text = "Xe", AutoSize = true, Margin = new Padding(6, 6, 0, 0) }, cboXe,
            new Label { Text = "Phụ tùng", AutoSize = true, Margin = new Padding(6, 6, 0, 0) }, cboPT,
            new Label { Text = "SL", AutoSize = true, Margin = new Padding(6, 6, 0, 0) }, nudSL, btnThem
        });

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(8) };
        var btnLuu = new Button { Text = "Lưu phiếu", AutoSize = true };
        btnLuu.Click += (_, _) => Luu();
        nudCong.ValueChanged += (_, _) => CapNhatTong();
        bottom.Controls.AddRange(new Control[]
        {
            new Label { Text = "Tiền công", AutoSize = true, Margin = new Padding(6, 6, 0, 0) }, nudCong, lblTong, btnLuu
        });

        dgv.DataSource = _ct;
        Controls.Add(dgv);
        Controls.Add(top);
        Controls.Add(bottom);
    }

    void ThemPT()
    {
        if (cboPT.SelectedItem is not PhuTung p) { MessageBox.Show("Kho chưa có phụ tùng. Hãy nhập kho trước."); return; }
        int sl = (int)nudSL.Value;
        var daCo = _ct.Where(c => c.TenPhuTung == p.Ten).Sum(c => c.SoLuong);
        if (daCo + sl > p.TonKho) { MessageBox.Show($"Kho chỉ còn {p.TonKho} {p.Ten}."); return; }
        _ct.Add(new ChiTietPhieu { TenPhuTung = p.Ten, SoLuong = sl, DonGia = p.DonGia });
        CapNhatTong();
    }

    decimal Tong() => _ct.Sum(c => c.ThanhTien) + nudCong.Value;
    void CapNhatTong() => lblTong.Text = $"Tổng tiền: {Tong():N0} đ";

    void Luu()
    {
        if (cboXe.SelectedItem is not Xe xe) { MessageBox.Show("Chưa có xe nào. Hãy thêm xe ở màn hình chính trước."); return; }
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
        MessageBox.Show($"Đã lưu phiếu. Tổng tiền: {phieu.TongTien:N0} đ");
        Close();
    }
}
