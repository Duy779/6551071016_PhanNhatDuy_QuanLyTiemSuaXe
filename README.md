# Quản lý tiệm sửa xe máy

Ứng dụng desktop quản lý tiệm sửa xe máy, xây dựng bằng C# WinForms (.NET 8) và lưu dữ liệu bằng SQLite.

## Thông tin sinh viên

| | |
|---|---|
| **Họ tên** | Phan Nhất Duy |
| **MSSV** | 6551071016 |
| **Lớp** | ITK65 |
| **Đề tài** | ĐT13 – Quản lý tiệm sửa xe máy |
| **Công nghệ** | C#, WinForms (.NET 8), SQLite (Microsoft.Data.Sqlite) |

## Mô tả

Ứng dụng giúp chủ tiệm quản lý xe của khách, kho phụ tùng, lập phiếu sửa chữa (tự tính tổng tiền và trừ tồn kho) và nhắc bảo dưỡng định kỳ. Dữ liệu được lưu trong file SQLite nên không bị mất khi tắt ứng dụng.

## Chức năng chính

1. **Quản lý xe:** thêm, xóa, xem danh sách xe (biển số, loại xe, chủ xe, SĐT, số km) và tìm kiếm nhanh theo biển số, chủ xe, SĐT.
2. **Quản lý loại xe:** danh mục loại xe có sẵn để chọn, có thể thêm hoặc xóa.
3. **Quản lý kho phụ tùng:** thêm phụ tùng mới, nhập thêm hàng, xem tồn kho và đơn giá; phụ tùng sắp hết hàng (tồn ≤ 5) được tô đỏ.
4. **Lập phiếu sửa chữa:** chọn xe, chọn nhiều phụ tùng, nhập tiền công. Tổng tiền = phụ tùng + công, khi lưu phiếu kho tự trừ số lượng đã dùng.
5. **Nhắc bảo dưỡng:** liệt kê xe đã chạy thêm từ 1.500 km hoặc quá 3 tháng kể từ lần bảo dưỡng cuối.

### Kiểm tra dữ liệu nhập

- **Biển số:** dạng `59-X1 123.45` hoặc `59-C1 1234`, tự viết hoa và chuẩn hóa, không cho trùng.
- **Loại xe:** chọn từ danh sách có sẵn (có nút `+` để thêm loại mới).
- **Chủ xe:** chỉ gồm chữ cái và khoảng trắng, tự viết hoa chữ cái đầu mỗi từ.
- **SĐT:** 10 số di động Việt Nam (đầu 03, 05, 07, 08, 09), chấp nhận `+84`, tự định dạng `0912 345 678`.
- **Phụ tùng:** đơn giá và số lượng nhập phải lớn hơn 0.
- Ô sai hiển thị dấu chấm than đỏ, rê chuột vào để xem nội dung lỗi.

## Cấu trúc project

```
QuanLyTiemSuaXe/
├── QuanLyTiemSuaXe.csproj      # Cấu hình project (.NET 8, WinForms, SQLite)
├── Program.cs                  # Điểm khởi chạy, mở FormMain
├── README.md
├── .gitignore
│
├── Models/                     # Các lớp dữ liệu
│   ├── Xe.cs                   # Xe: biển số, loại xe, chủ xe, SĐT, số km, bảo dưỡng cuối
│   ├── LoaiXeMay.cs            # Loại xe (danh mục)
│   ├── PhuTung.cs              # Phụ tùng: tên, đơn giá, tồn kho
│   └── PhieuSuaChua.cs         # Phiếu sửa chữa và chi tiết phiếu
│
├── Data/
│   └── DataStore.cs            # Đọc/ghi SQLite, tạo bảng, nạp dữ liệu mẫu
│
├── Helpers/
│   ├── Validator.cs            # Kiểm tra và chuẩn hóa dữ liệu nhập (Regex)
│   └── Theme.cs                # Màu sắc, font, kiểu nút/bảng/thẻ dùng chung cho giao diện
│
└── Forms/                      # Các màn hình
    ├── FormMain.cs             # Màn hình chính: quản lý xe, mở các form khác
    ├── FormLoaiXe.cs           # Quản lý danh mục loại xe
    ├── FormPhuTung.cs          # Quản lý kho phụ tùng
    ├── FormPhieuSuaChua.cs     # Lập phiếu sửa chữa
    └── FormNhacBaoDuong.cs     # Danh sách xe đến hạn bảo dưỡng
```

## Cơ sở dữ liệu

Dữ liệu lưu trong file `tiemsuaxe.db` (SQLite), tự tạo cạnh file `.exe` ở lần chạy đầu.

| Bảng | Cột | Ghi chú |
|---|---|---|
| `Xe` | BienSo (PK), LoaiXe, ChuXe, SDT, SoKm, SoKmBaoDuongCuoi, NgayBaoDuongCuoi | Danh sách xe |
| `LoaiXe` | Ten (PK) | Danh mục loại xe |
| `PhuTung` | Ten (PK), DonGia, TonKho | Kho phụ tùng |
| `Phieu` | Id (PK), NgayLap, BienSo, TienCong | Phiếu sửa chữa |
| `ChiTietPhieu` | PhieuId (FK), TenPhuTung, SoLuong, DonGia | Phụ tùng dùng trong phiếu |
| `Meta` | Khoa (PK), GiaTri | Đánh dấu đã nạp dữ liệu mẫu |

Ở lần chạy đầu, ứng dụng tự nạp **21 loại xe** (Honda, Yamaha, Suzuki, SYM, Piaggio, Vespa) và **20 phụ tùng** mẫu để dễ thao tác.

## Cài đặt và chạy

**Yêu cầu:** Windows, .NET 8 SDK.

```
git clone <link-repository>
cd <ten-thu-muc>
dotnet run
```

Hoặc mở file `QuanLyTiemSuaXe.csproj` bằng Visual Studio 2022 rồi nhấn F5. Lần đầu cần có mạng để tải thư viện SQLite.

Hoặc tải file `.zip` ở mục **Releases**, giải nén và chạy file `QuanLyTiemSuaXe.exe`.

## Tiến độ

- [x] Buổi 1: đăng ký đề tài, dựng giao diện, tạo repository
- [ ] Buổi 2: hoàn thiện chức năng
- [ ] Buổi 3: quay video demo, đóng gói `.exe`, phát hành Release

## Video demo

(Cập nhật link sau)

## Hướng dẫn sử dụng

### 1. Thêm xe (màn hình chính)

0. (Tùy chọn) Dùng ô **Tìm kiếm** phía trên bảng để lọc xe theo biển số, chủ xe, loại xe hoặc SĐT.
1. Nhập **Biển số** theo dạng `59-X1 123.45` (có thể gõ liền `59x112345`, ứng dụng tự định dạng).
2. Chọn **Loại xe** từ danh sách. Nếu chưa có, bấm nút **+** bên cạnh để thêm loại mới.
3. Nhập **Chủ xe**, **SĐT**, **Số km** hiện tại của xe.
4. Bấm **Thêm xe** (hoặc nhấn Enter). Nếu có ô sai, ứng dụng hiện dấu chấm than đỏ và đưa con trỏ tới ô cần sửa.
5. Muốn xóa xe: chọn một dòng trong bảng, bấm **Xóa xe** và xác nhận.

### 2. Quản lý loại xe

1. Bấm **Quản lý loại xe** ở thanh dưới màn hình chính (hoặc nút **+** cạnh ô Loại xe).
2. Nhập tên loại xe, bấm **Thêm loại xe**. Không cho trùng tên.
3. Muốn xóa: chọn dòng rồi bấm **Xóa**. Các xe đã thêm trước đó vẫn giữ nguyên.

### 3. Quản lý kho phụ tùng

1. Bấm **Kho phụ tùng**.
2. Nhập tên phụ tùng, đơn giá, số lượng rồi bấm **Thêm / nhập kho**.
3. Nếu nhập tên phụ tùng đã có, ứng dụng cộng thêm vào tồn kho và cập nhật đơn giá.
4. Muốn xóa: chọn dòng rồi bấm **Xóa**.

### 4. Lập phiếu sửa chữa

1. Bấm **Lập phiếu sửa chữa**.
2. Chọn **Xe** cần sửa.
3. Chọn **Phụ tùng** và **số lượng**, bấm **Thêm phụ tùng**. Lặp lại nếu dùng nhiều loại. Nếu số lượng vượt tồn kho, ứng dụng sẽ báo.
4. Nhập **Tiền công**. Tổng tiền (phụ tùng + công) hiển thị phía dưới.
5. Bấm **Lưu phiếu**. Phiếu được lưu và kho tự trừ số phụ tùng đã dùng.

### 5. Nhắc bảo dưỡng

1. Bấm **Nhắc bảo dưỡng**.
2. Danh sách hiển thị các xe đã chạy thêm từ 1.500 km hoặc quá 3 tháng kể từ lần bảo dưỡng cuối, kèm tên chủ xe và SĐT để liên hệ.

### Lưu ý

- Nên thêm xe và nhập kho phụ tùng trước khi lập phiếu.
- Dữ liệu được lưu tự động sau mỗi thao tác, tắt ứng dụng mở lại vẫn còn.
- Muốn xóa toàn bộ dữ liệu để bắt đầu lại: đóng ứng dụng và xóa file `tiemsuaxe.db` cạnh file `.exe`.
- Phiên bản hiện tại chưa có chức năng sửa thông tin xe hay cập nhật số km sau mỗi lần bảo dưỡng.
