using System.ComponentModel;
using QuanLyTiemSuaXe.Data;
using QuanLyTiemSuaXe.Helpers;
using QuanLyTiemSuaXe.Models;

namespace QuanLyTiemSuaXe.Forms;

public class FormLoaiXe : Form
{
    readonly BindingList<LoaiXeMay> _ds = new(DataStore.DsLoaiXe);
    readonly ErrorProvider ep = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    readonly DataGridView dgv = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    readonly TextBox txtTen = new() { Width = 220, MaxLength = 40, PlaceholderText = "Honda Wave Alpha" };

    public FormLoaiXe()
    {
        Text = "Quản lý loại xe";
        Size = new Size(520, 450);
        StartPosition = FormStartPosition.CenterParent;

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(8) };
        var btnThem = new Button { Text = "Thêm loại xe", AutoSize = true };
        var btnXoa = new Button { Text = "Xóa", AutoSize = true };
        btnThem.Click += (_, _) => Them();
        btnXoa.Click += (_, _) => Xoa();
        top.Controls.AddRange(new Control[]
        {
            new Label { Text = "Tên loại xe", AutoSize = true, Margin = new Padding(6, 6, 0, 0) },
            txtTen, btnThem, btnXoa
        });
        AcceptButton = btnThem;
        txtTen.TextChanged += (_, _) => ep.SetError(txtTen, "");

        dgv.DataSource = _ds;
        dgv.DataBindingComplete += (_, _) =>
        {
            if (dgv.Columns["Ten"] != null) dgv.Columns["Ten"]!.HeaderText = "Tên loại xe";
        };

        Controls.Add(dgv);
        Controls.Add(top);
    }

    void Them()
    {
        if (!Validator.TryLoaiXe(txtTen.Text, out var ten, out var loi))
        {
            ep.SetError(txtTen, loi); txtTen.Focus(); return;
        }
        if (_ds.Any(l => l.Ten.Equals(ten, StringComparison.OrdinalIgnoreCase)))
        {
            ep.SetError(txtTen, "Loại xe này đã có trong danh sách."); txtTen.Focus(); return;
        }
        _ds.Add(new LoaiXeMay { Ten = ten });
        DataStore.LuuLoaiXe();
        txtTen.Clear();
        txtTen.Focus();
    }

    void Xoa()
    {
        if (dgv.CurrentRow?.DataBoundItem is not LoaiXeMay l)
        {
            MessageBox.Show("Hãy chọn một loại xe để xóa.");
            return;
        }
        if (MessageBox.Show($"Xóa loại xe \"{l.Ten}\" khỏi danh sách?\n(Các xe đã thêm trước đó vẫn giữ nguyên.)",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _ds.Remove(l);
            DataStore.LuuLoaiXe();
        }
    }
}
