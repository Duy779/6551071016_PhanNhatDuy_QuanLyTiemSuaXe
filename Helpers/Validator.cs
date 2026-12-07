using System.Globalization;
using System.Text.RegularExpressions;

namespace QuanLyTiemSuaXe.Helpers;

// Các hàm kiểm tra và chuẩn hóa dữ liệu nhập. Mỗi hàm trả về true nếu hợp lệ,
// đồng thời trả về chuỗi đã chuẩn hóa (ketQua) hoặc thông báo lỗi (loi).
public static class Validator
{
    static readonly Regex BienSoRegex = new(@"^(\d{2})([A-Z]{1,2}\d?)(\d{4,5})$", RegexOptions.Compiled);
    static readonly Regex SdtRegex = new(@"^0[35789]\d{8}$", RegexOptions.Compiled);
    static readonly Regex TenNguoiRegex = new(@"^[\p{L}\p{M} ]+$", RegexOptions.Compiled);
    static readonly Regex LoaiXeRegex = new(@"^[\p{L}\p{M}\d \-./]+$", RegexOptions.Compiled);
    static readonly CultureInfo Vi = new("vi-VN");

    static string GomKhoangTrang(string s) => Regex.Replace(s.Trim(), @"\s+", " ");

    // Bỏ khoảng trắng, dấu - và . để so sánh biển số (tránh trùng do khác cách gõ)
    public static string KhoaBienSo(string s) => Regex.Replace(s.ToUpperInvariant(), @"[\s\-\.]", "");

    // Biển số xe máy: 59-X1 123.45 (5 số) hoặc 59-C1 1234 (4 số)
    public static bool TryBienSo(string input, out string ketQua, out string loi)
    {
        ketQua = ""; loi = "";
        var s = KhoaBienSo(input);
        if (s.Length == 0) { loi = "Vui lòng nhập biển số."; return false; }
        var m = BienSoRegex.Match(s);
        if (!m.Success || int.Parse(m.Groups[1].Value) < 11)
        {
            loi = "Biển số không hợp lệ. Ví dụ: 59-X1 123.45 hoặc 59-C1 1234.";
            return false;
        }
        var so = m.Groups[3].Value;
        var phanSo = so.Length == 5 ? $"{so[..3]}.{so[3..]}" : so;
        ketQua = $"{m.Groups[1].Value}-{m.Groups[2].Value} {phanSo}";
        return true;
    }

    // Loại xe: bắt buộc, 2-40 ký tự (chữ, số, khoảng trắng, - . /)
    public static bool TryLoaiXe(string input, out string ketQua, out string loi)
    {
        ketQua = GomKhoangTrang(input); loi = "";
        if (ketQua.Length == 0) { loi = "Vui lòng nhập loại xe."; return false; }
        if (ketQua.Length < 2 || ketQua.Length > 40 || !LoaiXeRegex.IsMatch(ketQua))
        {
            loi = "Loại xe từ 2-40 ký tự, chỉ gồm chữ, số, khoảng trắng. Ví dụ: Honda Wave Alpha.";
            return false;
        }
        return true;
    }

    // Họ tên chủ xe: chỉ chữ cái và khoảng trắng, tự viết hoa chữ đầu mỗi từ
    public static bool TryHoTen(string input, out string ketQua, out string loi)
    {
        ketQua = GomKhoangTrang(input); loi = "";
        if (ketQua.Length == 0) { loi = "Vui lòng nhập tên chủ xe."; return false; }
        if (ketQua.Length < 2 || ketQua.Length > 50 || !TenNguoiRegex.IsMatch(ketQua))
        {
            loi = "Tên chủ xe từ 2-50 ký tự, chỉ gồm chữ cái và khoảng trắng.";
            return false;
        }
        ketQua = Vi.TextInfo.ToTitleCase(ketQua.ToLower(Vi));
        return true;
    }

    // SĐT di động VN: 10 số, đầu 03/05/07/08/09 (chấp nhận +84 hoặc 84), hiển thị 0912 345 678
    public static bool TrySdt(string input, out string ketQua, out string loi)
    {
        ketQua = ""; loi = "";
        var s = Regex.Replace(input, @"[\s\.\-]", "");
        if (s.Length == 0) { loi = "Vui lòng nhập số điện thoại."; return false; }
        if (s.StartsWith("+84")) s = "0" + s[3..];
        else if (s.StartsWith("84") && s.Length == 11) s = "0" + s[2..];
        if (!SdtRegex.IsMatch(s))
        {
            loi = "SĐT không hợp lệ: gồm 10 số, bắt đầu 03, 05, 07, 08 hoặc 09.";
            return false;
        }
        ketQua = $"{s[..4]} {s[4..7]} {s[7..]}";
        return true;
    }

    // Tên phụ tùng: bắt buộc, 2-60 ký tự
    public static bool TryTenPhuTung(string input, out string ketQua, out string loi)
    {
        ketQua = GomKhoangTrang(input); loi = "";
        if (ketQua.Length == 0) { loi = "Vui lòng nhập tên phụ tùng."; return false; }
        if (ketQua.Length < 2 || ketQua.Length > 60)
        {
            loi = "Tên phụ tùng từ 2-60 ký tự.";
            return false;
        }
        return true;
    }
}
