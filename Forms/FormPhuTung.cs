using System.ComponentModel;
using QuanLyTiemSuaXe.Data;
using QuanLyTiemSuaXe.Models;

namespace QuanLyTiemSuaXe.Forms;

public class FormPhuTung : Form
{
    readonly BindingList<PhuTung> _ds = new(DataStore.DsPhuTung);
    readonly DataGridView dgv = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    readonly ErrorProvider ep = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    readonly TextBox txtTen = new() { Width = 160, MaxLength = 60 };
    readonly NumericUpDown nudGia = new() { Width = 100, Maximum = 100000000, Increment = 1000, ThousandsSeparator = true };
    readonly NumericUpDown nudTon = new() { Width = 70, Maximum = 100000 };

    public FormPhuTung()
    {
        Text = "Kho phụ tùng";
        Size = new Size(650, 450);
        StartPosition = FormStartPosition.CenterParent;

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(8) };
        top.Controls.AddRange(new Control[]
        {
            new Label { Text = "Tên", AutoSize = true, Margin = new Padding(6, 6, 0, 0) }, txtTen,
            new Label { Text = "Đơn giá", AutoSize = true, Margin = new Padding(6, 6, 0, 0) }, nudGia,
            new Label { Text = "Tồn kho", AutoSize = true, Margin = new Padding(6, 6, 0, 0) }, nudTon
        });
        var btnThem = new Button { Text = "Thêm / nhập kho", AutoSize = true };
        var btnXoa = new Button { Text = "Xóa", AutoSize = true };
        btnThem.Click += (_, _) => Them();
        btnXoa.Click += (_, _) =>
        {
            if (dgv.CurrentRow?.DataBoundItem is PhuTung p) { _ds.Remove(p); DataStore.LuuPhuTung(); }
        };
        top.Controls.Add(btnThem);
        top.Controls.Add(btnXoa);

        dgv.DataSource = _ds;
        dgv.DataBindingComplete += (_, _) =>
        {
            if (dgv.Columns["Ten"] != null) dgv.Columns["Ten"]!.HeaderText = "Tên phụ tùng";
            if (dgv.Columns["DonGia"] != null) { dgv.Columns["DonGia"]!.HeaderText = "Đơn giá"; dgv.Columns["DonGia"]!.DefaultCellStyle.Format = "N0"; }
            if (dgv.Columns["TonKho"] != null) dgv.Columns["TonKho"]!.HeaderText = "Tồn kho";
        };

        Controls.Add(dgv);
        Controls.Add(top);
    }

    void Them()
    {
        if (!Helpers.Validator.TryTenPhuTung(txtTen.Text, out var ten, out var loi))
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
}
