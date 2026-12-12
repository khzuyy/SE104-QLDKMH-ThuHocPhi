# Hệ thống Quản lý Đăng ký Môn học & Thu Học phí (SE104.R13 — Nhóm 25)

## Kiến trúc 3 lớp (ASP.NET Core MVC .NET 8 + SQL Server)
- `QLDKMH.DTO`: 19 lớp DTO ánh xạ 20 bảng CSDL + `DashboardKpiDTO`.
- `QLDKMH.DAL`: `DataProvider` (Singleton, Parameterized Query, `SqlTransaction`) + 10 lớp DAL.
- `QLDKMH.BUS`: 10 lớp BUS (chứa nghiệp vụ QĐ1–QĐ7, PBKDF2-SHA256) + `AppConfigBUS`.
- `QLDKMH.Web`: 11 Controllers + ActionFilter `[RequireScreen]` (RBAC theo `PHANQUYENMANHINH`) + Razor Views.
- `QLDKMH.Tests`: Bộ kiểm thử tự động xUnit kiểm chứng giá trị biên, quy định QĐ1–QĐ7, bảo mật RBAC và toàn vẹn giao dịch đồng thời `SqlTransaction`.

Quy tắc thang máy: `QLDKMH.Web` chỉ tham chiếu `QLDKMH.BUS` và `QLDKMH.DTO` (không tham chiếu trực tiếp `QLDKMH.DAL`).

## Hướng dẫn chạy nhanh
1. Nạp CSDL `QLDKMH_THUHP` bằng file `database/QLDKMH_THUHP.sql` *(cờ `-I` bật `QUOTED_IDENTIFIER`, cờ `-f 65001` giữ chuẩn tiếng Việt UTF-8)*:
   ```powershell
   sqlcmd -S localhost -E -C -I -f 65001 -i "database\QLDKMH_THUHP.sql"
   ```
   *(Nếu máy dùng SQL Server Express, đổi `-S localhost` thành `-S .\SQLEXPRESS`.)*
2. Kiểm tra chuỗi kết nối trong `QLDKMH.Web/appsettings.json` (`Server=localhost` hoặc `Server=.\SQLEXPRESS`).
3. Chạy ứng dụng (cần **.NET 8 SDK**):
   ```powershell
   dotnet run --project QLDKMH.Web
   ```
   Mở `http://localhost:5006` trên trình duyệt.
4. Chạy bộ kiểm thử tự động xUnit (kết nối CSDL `QLDKMH_THUHP` và tự dọn dữ liệu kiểm thử):
   ```powershell
   dotnet test QLDKMH_THUHP.sln --verbosity normal
   ```

## Trạng thái các phân hệ
- **Đã hoàn thiện 100% (10/10 Use Cases — 13/13 màn hình):**
  - Xác thực, Đổi mật khẩu & Phân quyền (`UC00`), Trang chủ tổng quan dữ liệu thật theo vai trò
  - **Đợt 1:** Hồ sơ sinh viên (`UC01`), Danh mục môn học (`UC02`), Cài đặt quy định & tham số (`UC08`), Quản lý tài khoản & phân quyền (`UC09`)
  - **Đợt 2:** Chương trình học (`UC03`), Môn học mở & Học kỳ (`UC04`)
  - **Đợt 3:** Đăng ký học phần (`UC05`), Thu học phí & In biên lai (`UC06`), Báo cáo công nợ & Xuất CSV (`UC07`), Tra cứu đa tiêu chí (`TraCuu`)

## Tài khoản kiểm thử mặc định
Khi khởi động lần đầu, hệ thống tự động băm PBKDF2-SHA256 cho 4 tài khoản mẫu:
| Tên đăng nhập | Vai trò | Mật khẩu |
|---|---|---|
| `admin` | Quản trị viên (`ADMIN`) | `Admin@123` |
| `daotao01` | Nhân viên Giáo vụ (`DAOTAO`) | `Daotao@123` |
| `taivu01` | Nhân viên Tài vụ (`TAIVU`) | `Taivu@123` |
| `24520501` | Sinh viên (`SINHVIEN`) | `Sv24520501@123` |

## Tài liệu báo cáo đồ án
- Báo cáo Word (Chương 1–6, Kết luận và Tài liệu tham khảo): [`docs/Nhom25_BaoCaoDoAn_HoanChinh_SE104.docx`](docs/Nhom25_BaoCaoDoAn_HoanChinh_SE104.docx)
- Báo cáo PDF (bản xuất nộp cuối kỳ có mục lục & bookmark): [`docs/Nhom25_BaoCaoDoAn_HoanChinh_SE104.pdf`](docs/Nhom25_BaoCaoDoAn_HoanChinh_SE104.pdf)
