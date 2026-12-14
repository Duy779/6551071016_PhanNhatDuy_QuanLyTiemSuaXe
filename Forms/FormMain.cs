using QuanLyTiemSuaXe.Data;
using QuanLyTiemSuaXe.Helpers;
using QuanLyTiemSuaXe.Models;

namespace QuanLyTiemSuaXe.Forms;

public class FormMain : Form
{
    readonly ErrorProvider ep = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    readonly DataGridView dgv = new();
    readonly TextBox txtBienSo = new() { MaxLength = 14, CharacterCasing = CharacterCasing.Upper, PlaceholderText = "59-X1 123.45" };
    readonly ComboBox cboLoaiXe = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtChuXe = new() { MaxLength = 50, PlaceholderText = "Nguyễn Văn A" };
    readonly TextBox txtSDT = new() { MaxLength = 15, PlaceholderText = "0912 345 678" };
    readonly NumericUpDown nudKm = new() { Maximum = 999999, ThousandsSeparator = true };
    readonly TextBox txtTim = new() { Width = 320, PlaceholderText = "Tìm theo biển số, chủ xe, SĐT..." };
    readonly Label lblThongKe = new();

    public FormMain()
    {
        Text = "Quản lý tiệm sửa xe máy";
        Size = new Size(1180, 700);
        MinimumSize = new Size(1000, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Theme.Ap(this);

        NapLoaiXe();

        // ----- Nút -----
        var btnThem = Theme.Nut("Thêm xe");
        var btnXoa = Theme.Nut("Xóa xe", KieuNut.Nguy);
        var btnLoai = Theme.Nut("+", KieuNut.Phu);
        btnLoai.AutoSize = false;
        btnLoai.Size = new Size(34, 30);
        btnLoai.Padding = Padding.Empty;
        btnLoai.Margin = new Padding(6, 0, 0, 0);
        new ToolTip().SetToolTip(btnLoai, "Thêm / quản lý loại xe");
        btnThem.Click += (_, _) => ThemXe();
        btnXoa.Click += (_, _) => XoaXe();
        btnLoai.Click += (_, _) => MoQuanLyLoaiXe();
        AcceptButton = btnThem; // nhấn Enter = Thêm xe

        // ----- Thẻ nhập liệu -----
        var oLoai = new TableLayoutPanel
        {
            Height = 30, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty,
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };
        oLoai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        oLoai.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40));
        cboLoaiXe.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboLoaiXe.Margin = Padding.Empty;
        oLoai.Controls.Add(cboLoaiXe, 0, 0);
        oLoai.Controls.Add(btnLoai, 1, 0);

        var theNhap = new Card { Dock = DockStyle.Top, Height = 98 };
        theNhap.Controls.Add(Theme.LuoiNhap(new (string, Control, float)[]
        {
            ("Biển số", txtBienSo, 18f),
            ("Loại xe", oLoai, 26f),
            ("Chủ xe", txtChuXe, 24f),
            ("Số điện thoại", txtSDT, 18f),
            ("Số km hiện tại", nudKm, 14f)
        }, btnThem, btnXoa));

        ep.SetIconPadding(txtBienSo, -22);
        ep.SetIconPadding(cboLoaiXe, -42);
        ep.SetIconPadding(txtChuXe, -22);
        ep.SetIconPadding(txtSDT, -22);

        // ----- Thanh tìm kiếm -----
        var lblDs = new Label
        {
            Text = "Danh sách xe", Font = Theme.FontMuc, AutoSize = true, Anchor = AnchorStyles.Left
        };
        txtTim.BorderStyle = BorderStyle.FixedSingle;
        txtTim.Anchor = AnchorStyles.Right;
        var thanhTim = new TableLayoutPanel { Dock = DockStyle.Top, Height = 48, ColumnCount = 2, RowCount = 1 };
        thanhTim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        thanhTim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340));
        thanhTim.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        thanhTim.Controls.Add(lblDs, 0, 0);
        thanhTim.Controls.Add(txtTim, 1, 0);
        txtTim.TextChanged += (_, _) => LamMoi();
        // Nhấn Enter trong ô tìm kiếm không được kích hoạt nút Thêm xe
        txtTim.GotFocus += (_, _) => AcceptButton = null;
        txtTim.LostFocus += (_, _) => AcceptButton = btnThem;

        // ----- Bảng danh sách -----
        Theme.Bang(dgv);
        dgv.DataBindingComplete += (_, _) => DatTieuDe();
        var theBang = new Card { Dock = DockStyle.Fill, Padding = new Padding(1) };
        theBang.Controls.Add(dgv);

        var than = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 8) };
        than.Controls.Add(theBang);
        than.Controls.Add(thanhTim);
        than.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 14 });
        than.Controls.Add(theNhap);

        // ----- Thanh chức năng phía dưới -----
        var flDuoi = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        flDuoi.Controls.Add(MoForm("Lập phiếu sửa chữa", () => new FormPhieuSuaChua(), KieuNut.Chinh));
        flDuoi.Controls.Add(MoForm("Kho phụ tùng", () => new FormPhuTung()));
        flDuoi.Controls.Add(MoForm("Quản lý loại xe", () => new FormLoaiXe()));
        flDuoi.Controls.Add(MoForm("Nhắc bảo dưỡng", () => new FormNhacBaoDuong()));
        var thanhDuoi = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(20, 8, 20, 14) };
        thanhDuoi.Controls.Add(flDuoi);

        Controls.Add(than);
        Controls.Add(thanhDuoi);
        Controls.Add(Theme.TieuDe("Quản lý tiệm sửa xe máy",
            "Quản lý xe, kho phụ tùng, phiếu sửa chữa và nhắc bảo dưỡng", lblThongKe));

        // ----- Kiểm tra dữ liệu nhập -----
        foreach (var c in new Control[] { txtBienSo, cboLoaiXe, txtChuXe, txtSDT })
            c.TextChanged += (s, _) => ep.SetError((Control)s!, "");
        txtBienSo.Leave += (_, _) => { if (txtBienSo.Text.Length > 0) KiemTraBienSo(); };
        txtChuXe.Leave += (_, _) => { if (txtChuXe.Text.Length > 0) KiemTraChuXe(); };
        txtSDT.Leave += (_, _) => { if (txtSDT.Text.Length > 0) KiemTraSdt(); };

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

        LamMoi();
    }

    Button MoForm(string text, Func<Form> tao, KieuNut kieu = KieuNut.Phu)
    {
        var b = Theme.Nut(text, kieu);
        b.Click += (_, _) => { using var f = tao(); f.ShowDialog(this); NapLoaiXe(); };
        return b;
    }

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

    // Hiển thị lại bảng theo từ khóa tìm kiếm
    void LamMoi()
    {
        IEnumerable<Xe> kq = DataStore.DsXe;
        var tuKhoa = txtTim.Text.Trim();
        if (tuKhoa.Length > 0)
        {
            var k = tuKhoa.ToLowerInvariant();
            var kBs = Validator.KhoaBienSo(tuKhoa);
            var kSdt = new string(tuKhoa.Where(char.IsDigit).ToArray());
            kq = kq.Where(x =>
                x.ChuXe.ToLowerInvariant().Contains(k)
                || x.LoaiXe.ToLowerInvariant().Contains(k)
                || (kBs.Length > 0 && Validator.KhoaBienSo(x.BienSo).Contains(kBs))
                || (kSdt.Length > 0 && x.SDT.Replace(" ", "").Contains(kSdt)));
        }
        dgv.DataSource = kq.ToList();
        lblThongKe.Text = $"Tổng số xe: {DataStore.DsXe.Count}";
    }

    void DatTieuDe()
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
        Dat("SoKm", "Số km", "N0", true);
        Dat("SoKmBaoDuongCuoi", "Km bảo dưỡng cuối", "N0", true);
        Dat("NgayBaoDuongCuoi", "Ngày bảo dưỡng cuối", "dd/MM/yyyy");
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
        if (DataStore.DsXe.Any(x => Validator.KhoaBienSo(x.BienSo) == khoa))
        {
            ep.SetError(txtBienSo, "Biển số này đã có trong danh sách.");
            txtBienSo.Focus();
            return;
        }

        DataStore.DsXe.Add(new Xe
        {
            BienSo = txtBienSo.Text, LoaiXe = ((LoaiXeMay)cboLoaiXe.SelectedItem!).Ten, ChuXe = txtChuXe.Text,
            SDT = txtSDT.Text, SoKm = (int)nudKm.Value, SoKmBaoDuongCuoi = (int)nudKm.Value
        });
        DataStore.LuuXe();

        txtTim.Clear();
        txtBienSo.Clear(); txtChuXe.Clear(); txtSDT.Clear(); nudKm.Value = 0;
        cboLoaiXe.SelectedIndex = -1;
        foreach (var c in new Control[] { txtBienSo, cboLoaiXe, txtChuXe, txtSDT }) ep.SetError(c, "");
        LamMoi();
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
            DataStore.DsXe.Remove(x);
            DataStore.LuuXe();
            LamMoi();
        }
    }
}
