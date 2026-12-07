# Quản lý tiệm sửa xe máy

- **Họ tên:** <HỌ TÊN CỦA BẠN>
- **MSSV:** <MSSV>
- **Môn học / Lớp:** <TÊN MÔN – LỚP>
- **Công nghệ:** C# WinForms (.NET 8), lưu trữ dữ liệu bằng SQLite (Microsoft.Data.Sqlite)

## Mô tả
Ứng dụng desktop giúp tiệm sửa xe máy quản lý xe của khách, kho phụ tùng, lập phiếu sửa chữa và nhắc bảo dưỡng định kỳ.

## Chức năng
1. Quản lý xe và khách hàng (thêm, xóa, xem danh sách), chọn loại xe từ danh sách có sẵn
2. Quản lý kho phụ tùng (thêm mới, nhập kho)
3. Lập phiếu sửa chữa: tổng tiền = phụ tùng + tiền công, tự trừ tồn kho
4. Quản lý danh mục loại xe (thêm, xóa)
5. Nhắc bảo dưỡng theo km / tháng
6. Lưu dữ liệu vào SQLite (tiemsuaxe.db), không mất khi tắt ứng dụng

## Cấu trúc
- `Models/`: Xe, PhuTung, PhieuSuaChua
- `Data/DataStore.cs`: đọc/ghi SQLite (bảng Xe, LoaiXe, PhuTung, Phieu, ChiTietPhieu), tự nạp dữ liệu mẫu loại xe và phụ tùng ở lần chạy đầu
- `Forms/`: FormMain, FormPhieuSuaChua, FormPhuTung, FormLoaiXe, FormNhacBaoDuong

## Chạy thử
```
dotnet run
```
Yêu cầu .NET 8 SDK, Windows.

## Tiến độ
- [x] Buổi 1: đăng ký đề tài, dựng giao diện, tạo repo
- [ ] Buổi 2: hoàn thiện chức năng
- [ ] Buổi 3: video demo, đóng gói .exe, phát hành Release

## Video demo
(cập nhật sau)

## Kiểm tra dữ liệu nhập
- Biển số: định dạng `59-X1 123.45` hoặc `59-C1 1234`, tự viết hoa và chuẩn hóa, không cho trùng
- Loại xe: chọn từ danh sách (có nút + để thêm loại mới)
- Chủ xe: chỉ chữ cái, tự viết hoa chữ đầu mỗi từ
- SĐT: 10 số di động VN (03/05/07/08/09), chấp nhận +84, tự định dạng `0912 345 678`
- Phụ tùng: đơn giá và số lượng nhập phải lớn hơn 0
