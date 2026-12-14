using System.ComponentModel;
using QuanLyTiemSuaXe.Data;
using QuanLyTiemSuaXe.Helpers;
using QuanLyTiemSuaXe.Models;

namespace QuanLyTiemSuaXe.Forms;

public class FormPhuTung : Form
{
    const int NguongSapHet = 5;

    readonly BindingList<PhuTung> _ds = new(DataStore.DsPhuTung);
    readonly ErrorProvider ep = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    readonly DataGridView dgv = new();
    readonly TextBox txtTen = new() { MaxLength = 60, PlaceholderText = "Nhớt động cơ 10W-40" };
    readonly NumericUpDown nudGia = new() { Maximum = 100000000, Increment = 1000, ThousandsSeparator = true };
    readonly NumericUpDown nudTon = new() { Maximum = 100000, ThousandsSeparator = true };

    public FormPhuTung()
    {
        Text = "Kho phụ tùng";
        Size = new Size(820, 620);
        MinimumSize = new Size(700, 500);
        StartPosition = FormStartPosition.CenterParent;
        Theme.Ap(this);

        var btnThem = Theme.Nut("Thêm / nhập kho");
        var btnXoa = Theme.Nut("Xóa", KieuNut.Nguy);
        btnThem.Click += (_, _) => Them();
        btnXoa.Click += (_, _) => Xoa();
        AcceptButton = btnThem;

        var theNhap = new Card { Dock = DockStyle.Top, Height = 98 };
        theNhap.Controls.Add(Theme.LuoiNhap(new (string, Control, float)[]
        {
            ("Tên phụ tùng", txtTen, 46f),
            ("Đơn giá (đ)", nudGia, 24f),
            ("Số lượng nhập", nudTon, 18f)
        }, btnThem, btnXoa));
        ep.SetIconPadding(txtTen, -22);
        ep.SetIconPadding(nudGia, -42);
        ep.SetIconPadding(nudTon, -42);
        foreach (var c in new Control[] { txtTen, nudGia, nudTon })
            c.TextChanged += (s, _) => ep.SetError((Control)s!, "");

        Theme.Bang(dgv);
        dgv.DataSource = _ds;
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
            Dat("Ten", "Tên phụ tùng"); Dat("DonGia", "Đơn giá (đ)", "N0", true); Dat("TonKho", "Tồn kho", "N0", true);
        };
        // Tô đỏ các phụ tùng sắp hết hàng
        dgv.CellFormatting += (_, e) =>
        {
            if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is PhuTung p && p.TonKho <= NguongSapHet)
            {
                e.CellStyle.ForeColor = Theme.Nguy;
                e.CellStyle.Font = Theme.FontDam;
            }
        };

        var lblChuThich = new Label
        {
            Text = $"Phụ tùng tồn kho từ {NguongSapHet} trở xuống được tô đỏ (sắp hết hàng).",
            Dock = DockStyle.Bottom, Height = 28, ForeColor = Theme.ChuMo, Font = Theme.FontNho,
            TextAlign = ContentAlignment.BottomLeft
        };
        var theBang = new Card { Dock = DockStyle.Fill, Padding = new Padding(1) };
        theBang.Controls.Add(dgv);

        var than = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 16) };
        than.Controls.Add(theBang);
        than.Controls.Add(lblChuThich);
        than.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 14 });
        than.Controls.Add(theNhap);

        Controls.Add(than);
        Controls.Add(Theme.TieuDe("Kho phụ tùng", "Quản lý tồn kho và đơn giá phụ tùng"));
    }

    void Them()
    {
        if (!Validator.TryTenPhuTung(txtTen.Text, out var ten, out var loi))
        {
            ep.SetError(txtTen, loi); txtTen.Focus(); return;
        }
        ep.SetError(txtTen, "");
        if (nudGia.Value <= 0) { ep.SetError(nudGia, "Đơn giá phải lớn hơn 0."); nudGia.Focus(); return; }
        ep.SetError(nudGia, "");
        if (nudTon.Value <= 0) { ep.SetError(nudTon, "Số lượng nhập phải lớn hơn 0."); nudTon.Focus(); return; }
        ep.SetError(nudTon, "");

        var co = _ds.FirstOrDefault(p => p.Ten.Equals(ten, StringComparison.OrdinalIgnoreCase));
        if (co != null) { co.TonKho += (int)nudTon.Value; co.DonGia = nudGia.Value; _ds.ResetBindings(); }
        else _ds.Add(new PhuTung { Ten = ten, DonGia = nudGia.Value, TonKho = (int)nudTon.Value });
        DataStore.LuuPhuTung();
        txtTen.Clear(); nudGia.Value = 0; nudTon.Value = 0;
        txtTen.Focus();
    }

    void Xoa()
    {
        if (dgv.CurrentRow?.DataBoundItem is not PhuTung p)
        {
            MessageBox.Show("Hãy chọn một phụ tùng để xóa.");
            return;
        }
        if (MessageBox.Show($"Xóa phụ tùng \"{p.Ten}\" khỏi kho?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _ds.Remove(p);
            DataStore.LuuPhuTung();
        }
    }
}
