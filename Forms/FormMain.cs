using System.ComponentModel;
using QuanLyTiemSuaXe.Data;
using QuanLyTiemSuaXe.Helpers;
using QuanLyTiemSuaXe.Models;

namespace QuanLyTiemSuaXe.Forms;

public class FormMain : Form
{
    readonly BindingList<Xe> _ds = new(DataStore.DsXe);
    readonly ErrorProvider ep = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    readonly DataGridView dgv = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    readonly TextBox txtBienSo = new() { Width = 115, MaxLength = 14, CharacterCasing = CharacterCasing.Upper, PlaceholderText = "59-X1 123.45" };
    readonly ComboBox cboLoaiXe = new() { Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtChuXe = new() { Width = 140, MaxLength = 50, PlaceholderText = "Nguyễn Văn A" };
    readonly TextBox txtSDT = new() { Width = 110, MaxLength = 15, PlaceholderText = "0912 345 678" };
    readonly NumericUpDown nudKm = new() { Width = 80, Maximum = 999999 };

    public FormMain()
    {
        Text = "Quản lý tiệm sửa xe máy";
        Size = new Size(1150, 560);
        StartPosition = FormStartPosition.CenterScreen;

        NapLoaiXe();

        var btnLoaiXe = new Button { Text = "+", Size = new Size(30, 25) };
        new ToolTip().SetToolTip(btnLoaiXe, "Thêm / quản lý loại xe");
        btnLoaiXe.Click += (_, _) => MoQuanLyLoaiXe();

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(8) };
        top.Controls.AddRange(new Control[]
        {
            Lbl("Biển số"), txtBienSo, Lbl("Loại xe"), cboLoaiXe, btnLoaiXe, Lbl("Chủ xe"), txtChuXe,
            Lbl("SĐT"), txtSDT, Lbl("Số km"), nudKm
        });
        var btnThem = new Button { Text = "Thêm xe", AutoSize = true };
        var btnXoa = new Button { Text = "Xóa xe", AutoSize = true };
        btnThem.Click += (_, _) => ThemXe();
        btnXoa.Click += (_, _) => XoaXe();
        top.Controls.Add(btnThem);
        top.Controls.Add(btnXoa);
        AcceptButton = btnThem; // nhấn Enter = Thêm xe

        // Xóa báo lỗi khi người dùng sửa lại; kiểm tra khi rời ô
        foreach (var c in new Control[] { txtBienSo, cboLoaiXe, txtChuXe, txtSDT })
            c.TextChanged += (s, _) => ep.SetError((Control)s!, "");
        txtBienSo.Leave += (_, _) => { if (txtBienSo.Text.Length > 0) KiemTraBienSo(); };
        txtChuXe.Leave += (_, _) => { if (txtChuXe.Text.Length > 0) KiemTraChuXe(); };
        txtSDT.Leave += (_, _) => { if (txtSDT.Text.Length > 0) KiemTraSdt(); };

        // Chặn ký tự không hợp lệ ngay khi gõ
        txtBienSo.KeyPress += (_, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && "-. ".IndexOf(e.KeyChar) < 0)
                e.Handled = true;
        };
        txtChuXe.KeyPress += (_, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        };
        txtSDT.KeyPress += (_, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != ' ')
                e.Handled = true;
        };

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(8) };
        bottom.Controls.Add(MoForm("Lập phiếu sửa chữa", () => new FormPhieuSuaChua()));
        bottom.Controls.Add(MoForm("Kho phụ tùng", () => new FormPhuTung()));
        bottom.Controls.Add(MoForm("Quản lý loại xe", () => new FormLoaiXe()));
        bottom.Controls.Add(MoForm("Nhắc bảo dưỡng", () => new FormNhacBaoDuong()));

        dgv.DataSource = _ds;
        dgv.DataBindingComplete += (_, _) => DatTieuDe();

        Controls.Add(dgv);
        Controls.Add(top);
        Controls.Add(bottom);
    }

    static Label Lbl(string t) => new() { Text = t, AutoSize = true, Margin = new Padding(6, 6, 0, 0) };

    // Nạp lại danh sách loại xe vào ô chọn, giữ nguyên lựa chọn hiện tại nếu còn
    void NapLoaiXe()
    {
        var dangChon = (cboLoaiXe.SelectedItem as LoaiXeMay)?.Ten;
        cboLoaiXe.DataSource = DataStore.DsLoaiXe.OrderBy(l => l.Ten).ToList();
        cboLoaiXe.DisplayMember = "Ten";
        cboLoaiXe.SelectedIndex = -1;
        if (dangChon != null)
            foreach (var item in cboLoaiXe.Items)
                if (item is LoaiXeMay l && l.Ten == dangChon) { cboLoaiXe.SelectedItem = item; break; }
    }

    void MoQuanLyLoaiXe()
    {
        using var f = new FormLoaiXe();
        f.ShowDialog(this);
        NapLoaiXe();
    }

    Button MoForm(string text, Func<Form> tao)
    {
        var b = new Button { Text = text, AutoSize = true };
        b.Click += (_, _) => { using var f = tao(); f.ShowDialog(this); NapLoaiXe(); };
        return b;
    }

    void DatTieuDe()
    {
        void Dat(string col, string h) { if (dgv.Columns[col] != null) dgv.Columns[col]!.HeaderText = h; }
        Dat("BienSo", "Biển số"); Dat("LoaiXe", "Loại xe"); Dat("ChuXe", "Chủ xe");
        Dat("SDT", "SĐT"); Dat("SoKm", "Số km");
        Dat("SoKmBaoDuongCuoi", "Km bảo dưỡng cuối"); Dat("NgayBaoDuongCuoi", "Ngày bảo dưỡng cuối");
        if (dgv.Columns["NgayBaoDuongCuoi"] != null)
            dgv.Columns["NgayBaoDuongCuoi"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
    }

    // ---- Kiểm tra từng ô: hợp lệ thì tự chuẩn hóa nội dung, sai thì hiện biểu tượng lỗi ----
    bool KiemTraBienSo()
    {
        if (!Validator.TryBienSo(txtBienSo.Text, out var kq, out var loi)) { ep.SetError(txtBienSo, loi); return false; }
        txtBienSo.Text = kq; ep.SetError(txtBienSo, ""); return true;
    }
    bool KiemTraLoaiXe()
    {
        if (cboLoaiXe.SelectedItem is not LoaiXeMay)
        {
            ep.SetError(cboLoaiXe, "Vui lòng chọn loại xe (bấm + để thêm loại mới).");
            return false;
        }
        ep.SetError(cboLoaiXe, ""); return true;
    }
    bool KiemTraChuXe()
    {
        if (!Validator.TryHoTen(txtChuXe.Text, out var kq, out var loi)) { ep.SetError(txtChuXe, loi); return false; }
        txtChuXe.Text = kq; ep.SetError(txtChuXe, ""); return true;
    }
    bool KiemTraSdt()
    {
        if (!Validator.TrySdt(txtSDT.Text, out var kq, out var loi)) { ep.SetError(txtSDT, loi); return false; }
        txtSDT.Text = kq; ep.SetError(txtSDT, ""); return true;
    }

    void ThemXe()
    {
        // dùng & (không phải &&) để kiểm tra hết mọi ô và hiện đủ các lỗi
        bool ok = KiemTraBienSo() & KiemTraLoaiXe() & KiemTraChuXe() & KiemTraSdt();
        if (!ok)
        {
            foreach (var c in new Control[] { txtBienSo, cboLoaiXe, txtChuXe, txtSDT })
                if (ep.GetError(c) != "") { c.Focus(); break; }
            return;
        }

        var khoa = Validator.KhoaBienSo(txtBienSo.Text);
        if (_ds.Any(x => Validator.KhoaBienSo(x.BienSo) == khoa))
        {
            ep.SetError(txtBienSo, "Biển số này đã có trong danh sách.");
            txtBienSo.Focus();
            return;
        }

        _ds.Add(new Xe
        {
            BienSo = txtBienSo.Text, LoaiXe = ((LoaiXeMay)cboLoaiXe.SelectedItem!).Ten, ChuXe = txtChuXe.Text,
            SDT = txtSDT.Text, SoKm = (int)nudKm.Value, SoKmBaoDuongCuoi = (int)nudKm.Value
        });
        DataStore.LuuXe();

        txtBienSo.Clear(); txtChuXe.Clear(); txtSDT.Clear(); nudKm.Value = 0;
        cboLoaiXe.SelectedIndex = -1;
        foreach (var c in new Control[] { txtBienSo, cboLoaiXe, txtChuXe, txtSDT }) ep.SetError(c, "");
        txtBienSo.Focus();
    }

    void XoaXe()
    {
        if (dgv.CurrentRow?.DataBoundItem is not Xe x)
        {
            MessageBox.Show("Hãy chọn một xe trong danh sách để xóa.");
            return;
        }
        if (MessageBox.Show($"Xóa xe {x.BienSo} của {x.ChuXe}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _ds.Remove(x);
            DataStore.LuuXe();
        }
    }
}
