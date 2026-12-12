# Hệ thống Quản lý Đăng ký Môn học & Thu Học phí (SE104.R13 — Nhóm 25)

## Kiến trúc 3 lớp (ASP.NET Core MVC .NET 8 + SQL Server)
- `QLDKMH.DTO`: 19 lớp DTO ánh xạ 20 bảng CSDL + `DashboardKpiDTO`.
- `QLDKMH.DAL`: `DataProvider` (Singleton, Parameterized Query, `SqlTransaction`) + 10 lớp DAL.
- `QLDKMH.BUS`: 10 lớp BUS (chứa nghiệp vụ QĐ1–QĐ7, PBKDF2-SHA256) + `AppConfigBUS`.
- `QLDKMH.Web`: 11 Controllers + ActionFilter `[RequireScreen]` (RBAC theo `PHANQUYENMANHINH`) + Razor Views.

Quy tắc thang máy: `QLDKMH.Web` chỉ tham chiếu `QLDKMH.BUS` và `QLDKMH.DTO` (không tham chiếu trực tiếp `QLDKMH.DAL`).

## Hướng dẫn chạy nhanh
1. Nạp CSDL `QLDKMH_THUHP` bằng file `../../baocao_chuan_hoa/QLDKMH_THUHP.sql`:
   ```powershell
   sqlcmd -S localhost -E -C -I -f 65001 -i "..\..\baocao_chuan_hoa\QLDKMH_THUHP.sql"
   ```
2. Kiểm tra chuỗi kết nối trong `QLDKMH.Web/appsettings.json`.
3. Chạy ứng dụng:
   ```powershell
   dotnet run --project QLDKMH.Web
   ```

## Tài khoản kiểm thử mặc định
Khi khởi động lần đầu, hệ thống tự động băm PBKDF2-SHA256 cho 4 tài khoản mẫu:
| Tên đăng nhập | Vai trò | Mật khẩu |
|---|---|---|
| `admin` | Quản trị viên (`ADMIN`) | `Admin@123` |
| `daotao01` | Nhân viên Giáo vụ (`DAOTAO`) | `Daotao@123` |
| `taivu01` | Nhân viên Tài vụ (`TAIVU`) | `Taivu@123` |
| `24520501` | Sinh viên (`SINHVIEN`) | `Sv24520501@123` |
