using Microsoft.Data.Sqlite;
using QuanLyTiemSuaXe.Models;

namespace QuanLyTiemSuaXe.Data;

// Lưu dữ liệu bằng SQLite (file tiemsuaxe.db nằm cạnh file .exe).
// Dữ liệu được nạp vào List khi mở app; mỗi lần gọi LuuXxx() thì ghi lại xuống database.
public static class DataStore
{
    static readonly string ConnStr =
        $"Data Source={Path.Combine(AppContext.BaseDirectory, "tiemsuaxe.db")}";

    public static List<Xe> DsXe;
    public static List<LoaiXeMay> DsLoaiXe;
    public static List<PhuTung> DsPhuTung;
    public static List<PhieuSuaChua> DsPhieu;

    static DataStore()
    {
        TaoBang();
        DsXe = DocXe();
        DsLoaiXe = DocLoaiXe();
        DsPhuTung = DocPhuTung();
        DsPhieu = DocPhieu();
    }

    static SqliteConnection Mo()
    {
        var conn = new SqliteConnection(ConnStr);
        conn.Open();
        return conn;
    }

    static void Chay(SqliteConnection conn, string sql, params (string, object)[] ps)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (ten, giaTri) in ps) cmd.Parameters.AddWithValue(ten, giaTri);
        cmd.ExecuteNonQuery();
    }

    static void TaoBang()
    {
        using var conn = Mo();
        Chay(conn, @"CREATE TABLE IF NOT EXISTS Xe (
            BienSo TEXT PRIMARY KEY, LoaiXe TEXT, ChuXe TEXT, SDT TEXT,
            SoKm INTEGER, SoKmBaoDuongCuoi INTEGER, NgayBaoDuongCuoi TEXT)");
        Chay(conn, "CREATE TABLE IF NOT EXISTS LoaiXe (Ten TEXT PRIMARY KEY)");
        Chay(conn, @"CREATE TABLE IF NOT EXISTS PhuTung (
            Ten TEXT PRIMARY KEY, DonGia INTEGER, TonKho INTEGER)");
        Chay(conn, @"CREATE TABLE IF NOT EXISTS Phieu (
            Id INTEGER PRIMARY KEY AUTOINCREMENT, NgayLap TEXT, BienSo TEXT, TienCong INTEGER)");
        Chay(conn, @"CREATE TABLE IF NOT EXISTS ChiTietPhieu (
            PhieuId INTEGER, TenPhuTung TEXT, SoLuong INTEGER, DonGia INTEGER,
            FOREIGN KEY (PhieuId) REFERENCES Phieu(Id))");
        Chay(conn, "CREATE TABLE IF NOT EXISTS Meta (Khoa TEXT PRIMARY KEY, GiaTri TEXT)");
        NapDuLieuMau(conn);
    }

    // ---------- DỮ LIỆU MẪU (chỉ nạp 1 lần, xóa đi sẽ không tự hiện lại) ----------
    static readonly string[] LoaiXeMau =
    {
        "Honda Wave Alpha", "Honda Wave RSX", "Honda Blade", "Honda Future", "Honda Winner X",
        "Honda Vision", "Honda Air Blade", "Honda Lead", "Honda SH Mode", "Honda SH 150i",
        "Yamaha Sirius", "Yamaha Jupiter", "Yamaha Exciter 155", "Yamaha Janus", "Yamaha Grande",
        "Yamaha NVX", "Suzuki Raider", "Suzuki Axelo", "SYM Attila", "Piaggio Liberty", "Vespa Sprint"
    };

    static readonly (string Ten, long Gia, int Ton)[] PhuTungMau =
    {
        ("Nhớt động cơ 10W-40 (1 lít)", 95000, 50),
        ("Nhớt hộp số (120ml)", 30000, 40),
        ("Lọc gió", 85000, 30),
        ("Lọc nhớt", 60000, 20),
        ("Bugi NGK CR7HSA", 40000, 40),
        ("Má phanh trước", 90000, 25),
        ("Má phanh sau", 80000, 25),
        ("Lốp trước 70/90-17", 420000, 10),
        ("Lốp sau 80/90-17", 480000, 10),
        ("Săm xe", 70000, 20),
        ("Bộ nhông sên dĩa", 280000, 12),
        ("Dây curoa", 380000, 8),
        ("Ắc quy GS 12V-5Ah", 350000, 10),
        ("Bóng đèn pha", 45000, 30),
        ("Dây ga", 50000, 20),
        ("Dây phanh", 40000, 20),
        ("Dây côn", 45000, 20),
        ("Gương chiếu hậu (cặp)", 120000, 15),
        ("Công tắc đề", 60000, 10),
        ("Xích tải (sên)", 150000, 15)
    };

    static void NapDuLieuMau(SqliteConnection conn)
    {
        using var kiemTra = conn.CreateCommand();
        kiemTra.CommandText = "SELECT COUNT(*) FROM Meta WHERE Khoa = 'DaNapDuLieuMau'";
        if ((long)kiemTra.ExecuteScalar()! > 0) return;

        using var tran = conn.BeginTransaction();
        foreach (var ten in LoaiXeMau)
            Chay(conn, "INSERT OR IGNORE INTO LoaiXe (Ten) VALUES ($ten)", ("$ten", ten));
        foreach (var (ten, gia, ton) in PhuTungMau)
            Chay(conn, "INSERT OR IGNORE INTO PhuTung (Ten, DonGia, TonKho) VALUES ($ten, $gia, $ton)",
                ("$ten", ten), ("$gia", gia), ("$ton", ton));
        Chay(conn, "INSERT INTO Meta (Khoa, GiaTri) VALUES ('DaNapDuLieuMau', '1')");
        tran.Commit();
    }

    // ---------- ĐỌC ----------
    static List<Xe> DocXe()
    {
        var ds = new List<Xe>();
        using var conn = Mo();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT BienSo, LoaiXe, ChuXe, SDT, SoKm, SoKmBaoDuongCuoi, NgayBaoDuongCuoi FROM Xe";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            ds.Add(new Xe
            {
                BienSo = r.GetString(0), LoaiXe = r.GetString(1), ChuXe = r.GetString(2),
                SDT = r.GetString(3), SoKm = r.GetInt32(4), SoKmBaoDuongCuoi = r.GetInt32(5),
                NgayBaoDuongCuoi = DateTime.Parse(r.GetString(6), null, System.Globalization.DateTimeStyles.RoundtripKind)
            });
        }
        return ds;
    }

    static List<LoaiXeMay> DocLoaiXe()
    {
        var ds = new List<LoaiXeMay>();
        using var conn = Mo();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Ten FROM LoaiXe ORDER BY Ten";
        using var r = cmd.ExecuteReader();
        while (r.Read()) ds.Add(new LoaiXeMay { Ten = r.GetString(0) });
        return ds;
    }

    static List<PhuTung> DocPhuTung()
    {
        var ds = new List<PhuTung>();
        using var conn = Mo();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Ten, DonGia, TonKho FROM PhuTung ORDER BY Ten";
        using var r = cmd.ExecuteReader();
        while (r.Read())
            ds.Add(new PhuTung { Ten = r.GetString(0), DonGia = r.GetInt64(1), TonKho = r.GetInt32(2) });
        return ds;
    }

    static List<PhieuSuaChua> DocPhieu()
    {
        var ds = new List<PhieuSuaChua>();
        using var conn = Mo();
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT Id, NgayLap, BienSo, TienCong FROM Phieu ORDER BY Id";
            using var r = cmd.ExecuteReader();
            var ids = new List<long>();
            while (r.Read())
            {
                ids.Add(r.GetInt64(0));
                ds.Add(new PhieuSuaChua
                {
                    NgayLap = DateTime.Parse(r.GetString(1), null, System.Globalization.DateTimeStyles.RoundtripKind),
                    BienSo = r.GetString(2), TienCong = r.GetInt64(3)
                });
            }
            for (int i = 0; i < ds.Count; i++)
            {
                using var c2 = conn.CreateCommand();
                c2.CommandText = "SELECT TenPhuTung, SoLuong, DonGia FROM ChiTietPhieu WHERE PhieuId = $id";
                c2.Parameters.AddWithValue("$id", ids[i]);
                using var r2 = c2.ExecuteReader();
                while (r2.Read())
                    ds[i].ChiTiet.Add(new ChiTietPhieu
                    {
                        TenPhuTung = r2.GetString(0), SoLuong = r2.GetInt32(1), DonGia = r2.GetInt64(2)
                    });
            }
        }
        return ds;
    }

    // ---------- GHI ----------
    public static void LuuXe()
    {
        using var conn = Mo();
        using var tran = conn.BeginTransaction();
        Chay(conn, "DELETE FROM Xe");
        foreach (var x in DsXe)
            Chay(conn, "INSERT INTO Xe VALUES ($bs, $loai, $chu, $sdt, $km, $kmbd, $ngay)",
                ("$bs", x.BienSo), ("$loai", x.LoaiXe), ("$chu", x.ChuXe), ("$sdt", x.SDT),
                ("$km", x.SoKm), ("$kmbd", x.SoKmBaoDuongCuoi), ("$ngay", x.NgayBaoDuongCuoi.ToString("o")));
        tran.Commit();
    }

    public static void LuuLoaiXe()
    {
        using var conn = Mo();
        using var tran = conn.BeginTransaction();
        Chay(conn, "DELETE FROM LoaiXe");
        foreach (var l in DsLoaiXe)
            Chay(conn, "INSERT INTO LoaiXe (Ten) VALUES ($ten)", ("$ten", l.Ten));
        tran.Commit();
    }

    public static void LuuPhuTung()
    {
        using var conn = Mo();
        using var tran = conn.BeginTransaction();
        Chay(conn, "DELETE FROM PhuTung");
        foreach (var p in DsPhuTung)
            Chay(conn, "INSERT INTO PhuTung VALUES ($ten, $gia, $ton)",
                ("$ten", p.Ten), ("$gia", (long)p.DonGia), ("$ton", p.TonKho));
        tran.Commit();
    }

    public static void LuuPhieu()
    {
        using var conn = Mo();
        using var tran = conn.BeginTransaction();
        Chay(conn, "DELETE FROM ChiTietPhieu");
        Chay(conn, "DELETE FROM Phieu");
        foreach (var ph in DsPhieu)
        {
            Chay(conn, "INSERT INTO Phieu (NgayLap, BienSo, TienCong) VALUES ($ngay, $bs, $cong)",
                ("$ngay", ph.NgayLap.ToString("o")), ("$bs", ph.BienSo), ("$cong", (long)ph.TienCong));
            long id;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT last_insert_rowid()";
                id = (long)cmd.ExecuteScalar()!;
            }
            foreach (var c in ph.ChiTiet)
                Chay(conn, "INSERT INTO ChiTietPhieu VALUES ($pid, $ten, $sl, $gia)",
                    ("$pid", id), ("$ten", c.TenPhuTung), ("$sl", c.SoLuong), ("$gia", (long)c.DonGia));
        }
        tran.Commit();
    }
}
