using System.ComponentModel;
using QuanLyTiemSuaXe.Data;
using QuanLyTiemSuaXe.Helpers;
using QuanLyTiemSuaXe.Models;

namespace QuanLyTiemSuaXe.Forms;

public class FormLoaiXe : Form
{
    readonly BindingList<LoaiXeMay> _ds = new(DataStore.DsLoaiXe);
    readonly ErrorProvider ep = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    readonly DataGridView dgv = new();
    readonly TextBox txtTen = new() { MaxLength = 40, PlaceholderText = "Honda Wave Alpha" };

    public FormLoaiXe()
    {
        Text = "Quản lý loại xe";
        Size = new Size(640, 600);
        MinimumSize = new Size(560, 460);
        StartPosition = FormStartPosition.CenterParent;
        Theme.Ap(this);

        var btnThem = Theme.Nut("Thêm loại xe");
        var btnXoa = Theme.Nut("Xóa", KieuNut.Nguy);
        btnThem.Click += (_, _) => Them();
        btnXoa.Click += (_, _) => Xoa();
        AcceptButton = btnThem;

        var theNhap = new Card { Dock = DockStyle.Top, Height = 98 };
        theNhap.Controls.Add(Theme.LuoiNhap(new (string, Control, float)[]
        {
            ("Tên loại xe", txtTen, 100f)
        }, btnThem, btnXoa));
        ep.SetIconPadding(txtTen, -22);
        txtTen.TextChanged += (_, _) => ep.SetError(txtTen, "");

        Theme.Bang(dgv);
        dgv.DataSource = _ds;
        dgv.DataBindingComplete += (_, _) =>
        {
            if (dgv.Columns["Ten"] != null) dgv.Columns["Ten"]!.HeaderText = "Tên loại xe";
        };
        var theBang = new Card { Dock = DockStyle.Fill, Padding = new Padding(1) };
        theBang.Controls.Add(dgv);

        var than = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 20) };
        than.Controls.Add(theBang);
        than.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 14 });
        than.Controls.Add(theNhap);

        Controls.Add(than);
        Controls.Add(Theme.TieuDe("Quản lý loại xe", "Danh mục loại xe dùng để chọn khi thêm xe"));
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
