namespace QuanLyTiemSuaXe.Helpers;

public enum KieuNut { Chinh, Phu, Nguy }

// Khung trắng có viền mỏng, dùng làm "thẻ" chứa nội dung
public class Card : Panel
{
    public Card()
    {
        BackColor = Color.White;
        Padding = new Padding(16);
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.Vien);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}

// Màu sắc, font và các hàm tạo control có kiểu dáng thống nhất cho toàn ứng dụng
public static class Theme
{
    static Color H(string hex) => ColorTranslator.FromHtml(hex);

    public static readonly Color Nen = H("#F1F5F9");
    public static readonly Color Header = H("#1E293B");
    public static readonly Color Chinh = H("#2563EB");
    public static readonly Color ChinhDam = H("#1D4ED8");
    public static readonly Color Nguy = H("#DC2626");
    public static readonly Color NguyDam = H("#B91C1C");
    public static readonly Color Chu = H("#0F172A");
    public static readonly Color ChuMo = H("#64748B");
    public static readonly Color Vien = H("#E2E8F0");
    public static readonly Color DongChan = H("#F8FAFC");
    public static readonly Color DongChon = H("#DBEAFE");

    public static readonly Font FontCoBan = new("Segoe UI", 10f);
    public static readonly Font FontDam = new("Segoe UI Semibold", 10f);
    public static readonly Font FontMuc = new("Segoe UI Semibold", 12f);
    public static readonly Font FontTieuDe = new("Segoe UI Semibold", 17f);
    public static readonly Font FontNho = new("Segoe UI", 9f);

    public static void Ap(Form f)
    {
        f.BackColor = Nen;
        f.ForeColor = Chu;
        f.Font = FontCoBan;
    }

    public static Button Nut(string text, KieuNut kieu = KieuNut.Chinh)
    {
        Color nen, hover, nhan, chu;
        switch (kieu)
        {
            case KieuNut.Chinh: nen = Chinh; hover = ChinhDam; nhan = H("#1E40AF"); chu = Color.White; break;
            case KieuNut.Nguy: nen = Nguy; hover = NguyDam; nhan = H("#991B1B"); chu = Color.White; break;
            default: nen = H("#E2E8F0"); hover = H("#CBD5E1"); nhan = H("#94A3B8"); chu = Chu; break;
        }
        var b = new Button
        {
            Text = text, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(0, 32), Padding = new Padding(12, 2, 12, 2),
            FlatStyle = FlatStyle.Flat, BackColor = nen, ForeColor = chu, Font = FontDam,
            Cursor = Cursors.Hand, UseVisualStyleBackColor = false, Margin = new Padding(0, 0, 8, 0)
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = hover;
        b.FlatAppearance.MouseDownBackColor = nhan;
        return b;
    }

    public static void Bang(DataGridView g)
    {
        g.Dock = DockStyle.Fill;
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.GridColor = Vien;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.RowHeadersVisible = false;
        g.RowTemplate.Height = 34;

        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 38;
        var hs = g.ColumnHeadersDefaultCellStyle;
        hs.BackColor = Header; hs.ForeColor = Color.White; hs.Font = FontDam;
        hs.SelectionBackColor = Header; hs.SelectionForeColor = Color.White;
        hs.Padding = new Padding(8, 0, 8, 0);
        hs.Alignment = DataGridViewContentAlignment.MiddleLeft;

        var ds = g.DefaultCellStyle;
        ds.BackColor = Color.White; ds.ForeColor = Chu; ds.Font = FontCoBan;
        ds.SelectionBackColor = DongChon; ds.SelectionForeColor = Chu;
        ds.Padding = new Padding(8, 0, 8, 0);
        g.AlternatingRowsDefaultCellStyle.BackColor = DongChan;
        g.AlternatingRowsDefaultCellStyle.SelectionBackColor = DongChon;
        g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Chu;
    }

    // Thanh tiêu đề màu tối ở đầu mỗi form
    public static Panel TieuDe(string tieuDe, string phu, Label? phai = null)
    {
        var p = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Header };
        p.Controls.Add(new Label
        {
            Text = tieuDe, Font = FontTieuDe, ForeColor = Color.White, AutoSize = true,
            Location = new Point(24, 10), BackColor = Color.Transparent
        });
        p.Controls.Add(new Label
        {
            Text = phu, Font = FontCoBan, ForeColor = H("#94A3B8"), AutoSize = true,
            Location = new Point(26, 46), BackColor = Color.Transparent
        });
        if (phai != null)
        {
            phai.Dock = DockStyle.Right; phai.AutoSize = false; phai.Width = 280;
            phai.TextAlign = ContentAlignment.MiddleRight; phai.ForeColor = Color.White;
            phai.Font = FontMuc; phai.BackColor = Color.Transparent;
            phai.Padding = new Padding(0, 0, 24, 0);
            p.Controls.Add(phai);
        }
        return p;
    }

    // Hàng ô nhập: nhãn nhỏ nằm trên mỗi ô, các nút nằm cuối hàng
    public static TableLayoutPanel LuoiNhap((string Nhan, Control Cot, float TiLe)[] cot, params Control[] nut)
    {
        var t = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = cot.Length + 1, RowCount = 2,
            BackColor = Color.Transparent
        };
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        for (int i = 0; i < cot.Length; i++)
        {
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, cot[i].TiLe));
            t.Controls.Add(new Label
            {
                Text = cot[i].Nhan, AutoSize = true, Font = FontNho, ForeColor = ChuMo,
                Margin = new Padding(0, 0, 0, 4)
            }, i, 0);
            var c = cot[i].Cot;
            if (c is TextBox tb) tb.BorderStyle = BorderStyle.FixedSingle;
            else if (c is NumericUpDown n) n.BorderStyle = BorderStyle.FixedSingle;
            c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            c.Margin = new Padding(0, 0, 12, 0);
            t.Controls.Add(c, i, 1);
        }
        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var fl = new FlowLayoutPanel
        {
            AutoSize = true, WrapContents = false, Margin = Padding.Empty, Anchor = AnchorStyles.Left
        };
        fl.Controls.AddRange(nut);
        t.Controls.Add(fl, cot.Length, 1);
        return t;
    }
}
