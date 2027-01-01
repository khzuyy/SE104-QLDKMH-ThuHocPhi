<div id="top" align="center">

# Cổng Đăng Ký Môn Học & Thu Học Phí Sinh Viên (QLDKMH_THUHP)

**Hệ thống Web quản lý đào tạo, đăng ký học phần, thu học phí nhiều đợt và thống kê công nợ theo chuẩn 3 lớp ASP.NET Core MVC & SQL Server.**

[![.NET 8.0](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-0B4F6C?style=flat-square&logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2019--2025-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![xUnit Tests](https://img.shields.io/badge/Tests-28%2F28%20Passed-16A34A?style=flat-square&logo=checkmarx&logoColor=white)](#-kiểm-thử--hiệu-năng)
[![Architecture](https://img.shields.io/badge/Architecture-3--Tier%20MVC-1E293B?style=flat-square)](#-kiến-trúc--cấu-trúc-dự-án)
[![UIT SE104](https://img.shields.io/badge/UIT-SE104.R13%20|%20Nhóm%2025-B91C1C?style=flat-square)](#-nhóm-thực-hiện)

<p>
  <a href="#-tính-năng-chính">Tính năng</a> •
  <a href="#-giao-diện-minh-họa">Giao diện</a> •
  <a href="#-kiến-trúc--cấu-trúc-dự-án">Kiến trúc</a> •
  <a href="#-cài-đặt--khởi-chạy-nhanh">Cài đặt</a> •
  <a href="#-kiểm-thử--hiệu-năng">Kiểm thử</a> •
  <a href="#-tài-liệu--báo-cáo-đồ-án">Báo cáo</a>
</p>

<img src="docs/screenshots/dashboard.png" alt="Trang chủ tổng quan hệ thống QLDKMH_THUHP" width="90%" />

</div>

---

## Tổng quan

**QLDKMH_THUHP** là đồ án môn học **Nhập môn Công nghệ Phần mềm (SE104.R13)** tại Trường Đại học Công nghệ Thông tin – ĐHQG TP.HCM. Hệ thống số hóa toàn bộ quy trình học vụ và tài chính sinh viên từ tiếp nhận hồ sơ, thiết lập chương trình học, mở lớp học phần đến đăng ký môn học trực tuyến, thu học phí nhiều đợt và chốt báo cáo công nợ cuối kỳ.

### Điểm nổi bật kỹ thuật
- **Kiến trúc 3 lớp chặt chẽ (Elevator Rule):** Cưỡng chế ở mức Project Reference — `QLDKMH.Web` chỉ tham chiếu `QLDKMH.BUS` và `QLDKMH.DTO`, tuyệt đối không truy xuất trực tiếp `QLDKMH.DAL`.
- **Giao dịch nguyên tử ACID (`SqlTransaction`):** Ngăn tranh chấp chỗ cuối cùng khi nhiều sinh viên đăng ký đồng thời (`WHERE SoLuongDaDangKy < SoLuongToiDa`), đóng băng đơn giá tại thời điểm lập phiếu và trừ lùi công nợ nhiều đợt chính xác.
- **Bảo mật & Phân quyền động RBAC:** Mật khẩu băm `PBKDF2-SHA256` (100.000 vòng + salt ngẫu nhiên 16 byte), xác thực Cookie (`HttpOnly`), bộ lọc `[RequireScreen]` đọc trực tiếp ma trận `PHANQUYENMANHINH` và trả `HTTP 403` khi vượt quyền.
- **Cấu hình quy định động (Không cần sửa code):** Quản trị viên có thể thay đổi trực tiếp giới hạn tuổi (`18–25`), định mức tiết/tín chỉ (`15/30`), sĩ số (`15–80`), giới hạn tín chỉ (`10–24`), đơn giá tín chỉ (`27.000đ`/`37.000đ`) và tỷ lệ miễn giảm (`80%/50%/30%/0%`).

---

## ✨ Tính năng chính

| Phân hệ | Mã UC / QĐ | Vai trò | Mô tả nghiệp vụ cốt lõi |
| :--- | :--- | :--- | :--- |
| **Xác thực & Tài khoản** | `UC00`, `UC09` | Tất cả / `ADMIN` | Đăng nhập theo vai trò, đổi mật khẩu, quản trị tài khoản, khóa/mở và cấu hình ma trận phân quyền 13 màn hình. |
| **Hồ sơ Sinh viên** | `UC01` (`QĐ1`) | `DAOTAO` | Tiếp nhận/cập nhật/xóa (bảo vệ khóa ngoại), kiểm tra biên tuổi `18–25`, tự động áp dụng mức ưu tiên cao nhất (Vùng sâu/xa `30%`). |
| **Danh mục Môn học** | `UC02` (`QĐ2`) | `DAOTAO` | Quản lý môn Lý thuyết/Thực hành, tự tính số tín chỉ theo định mức `15`/`30` tiết và gán môn tiên quyết (`0..1`). |
| **Chương trình học** | `UC03` (`QĐ3`) | `DAOTAO` | Thiết lập khung đào tạo theo Khoa/Ngành/Học kỳ (`1–8`), chống trùng cặp `(MaNganh, MaMonHoc)`. |
| **Môn học mở & Học kỳ** | `UC04` (`QĐ4`) | `DAOTAO` | Khởi tạo học kỳ kèm hạn đóng học phí, mở lớp học phần theo CTH với sĩ số quy định (`15–80`). |
| **Đăng ký Học phần** | `UC05` (`QĐ5`) | `SINHVIEN`, `DAOTAO` | Chọn lớp mở, kiểm tra môn tiên quyết, định mức `10–24` TC, tính học phí & miễn giảm tự động. |
| **Thu Học phí & Biên lai** | `UC06` (`QĐ6`) | `TAIVU` | Tra cứu dư nợ theo MSSV/Số phiếu, thu nhiều đợt (`Tiền mặt`/`Chuyển khoản`), cảnh báo & xác nhận đặc cách quá hạn. |
| **Báo cáo & Tra cứu** | `UC07` (`QĐ7`) | `TAIVU` / Tất cả | Lọc danh sách SV chưa hoàn thành học phí, chốt snapshot bất biến (`BAOCAO`), xuất CSV chuẩn **UTF-8 BOM** và tra cứu 4 phạm vi (cô lập theo MSSV). |
| **Tham số quy định** | `UC08` | `ADMIN` | Cập nhật tập trung 6 nhóm tham số quy định `QĐ1–QĐ7` và khôi phục mặc định chỉ với một thao tác. |

---

## 🖼️ Giao diện minh họa

<table>
  <tr>
    <td width="50%" align="center">
      <b>Đăng ký học phần (Vai trò Sinh viên)</b><br/>
      <img src="docs/screenshots/dang-ky-hoc-phan.png" alt="Màn hình đăng ký học phần" />
    </td>
    <td width="50%" align="center">
      <b>Thu học phí nhiều đợt &amp; Cảnh báo quá hạn</b><br/>
      <img src="docs/screenshots/thu-hoc-phi.png" alt="Màn hình thu học phí" />
    </td>
  </tr>
  <tr>
    <td width="50%" align="center">
      <b>Báo cáo công nợ &amp; Chốt sổ cuối kỳ</b><br/>
      <img src="docs/screenshots/bao-cao-cong-no.png" alt="Màn hình báo cáo công nợ" />
    </td>
    <td width="50%" align="center">
      <b>Quản lý tài khoản &amp; Ma trận phân quyền</b><br/>
      <img src="docs/screenshots/phan-quyen.png" alt="Màn hình quản lý tài khoản và phân quyền" />
    </td>
  </tr>
</table>

<details>
<summary>📷 Xem thêm màn hình Đăng nhập (vDangNhap)</summary>
<p align="center">
  <img src="docs/screenshots/login.png" alt="Màn hình đăng nhập" width="75%" />
</p>
</details>

---

## 🏛️ Kiến trúc & Cấu trúc dự án

### Luồng phụ thuộc 3 lớp (Elevator Rule)

```mermaid
flowchart LR
    Web["QLDKMH.Web\n(Controllers, RequireScreenAttribute, Razor Views)"]
    BUS["QLDKMH.BUS\n(10 BUS Singletons, AppConfigBUS, QĐ1–QĐ7)"]
    DAL["QLDKMH.DAL\n(DataProvider, 10 DALs, SqlTransaction)"]
    DTO["QLDKMH.DTO\n(19 Entities, DashboardKpiDTO)"]
    DB[("SQL Server\nQLDKMH_THUHP\n20 Bảng • 2 Views")]

    Web --> BUS
    BUS --> DAL
    DAL --> DB
    Web -.-> DTO
    BUS -.-> DTO
    DAL -.-> DTO
```

### Cấu trúc thư mục

```text
SE104-QLDKMH-ThuHocPhi/
├── QLDKMH_THUHP.sln                # Giải pháp Visual Studio / .NET 8
├── QLDKMH.DTO/                     # 19 thực thể POCO + DashboardKpiDTO + DtoRowHelper
├── QLDKMH.DAL/                     # DataProvider (Singleton, SqlParameter, SqlTransaction) + 10 DAL
├── QLDKMH.BUS/                     # AppConfigBUS + 10 BUS thực thi QĐ1–QĐ7 & PBKDF2-SHA256
├── QLDKMH.Web/                     # 11 Controllers, Filter RBAC, 13 Razor Views, Bootstrap 5 UI
├── QLDKMH.Tests/                   # Bộ kiểm thử tự động xUnit (28 test cases)
├── database/
│   └── QLDKMH_THUHP.sql            # Script khởi tạo 20 bảng, 2 Views, 8 Indexes & dữ liệu mẫu UTF-8
├── design-system/
│   └── MASTER.md                   # Design tokens & quy chuẩn giao diện Cổng UIT
└── docs/
    ├── Nhom25_BaoCaoDoAn_HoanChinh_SE104.pdf   # Báo cáo hoàn chỉnh bản PDF (kèm bookmark)
    ├── Nhom25_BaoCaoDoAn_HoanChinh_SE104.docx  # Báo cáo hoàn chỉnh bản Word (.docx)
    └── screenshots/                            # Ảnh chụp giao diện thực tế
```

---

## 🛠️ Công nghệ sử dụng

| Thành phần | Công nghệ / Thư viện | Phiên bản |
| :--- | :--- | :--- |
| **Framework & Ngôn ngữ** | .NET SDK, ASP.NET Core MVC, C# | `8.0.428` / `C# 12` |
| **Cơ sở dữ liệu** | Microsoft SQL Server (`sqlcmd` CLI) | `2019 – 2025` |
| **Truy xuất dữ liệu** | `Microsoft.Data.SqlClient` (ADO.NET thuần) | `5.2.2 LTS` |
| **Giao diện (Frontend)** | Razor Views, Bootstrap, Bootstrap Icons, Inter Font | `5.3.3` / `1.11.3` |
| **Kiểm thử tự động** | xUnit, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` | `2.5.3` |

---

## 🚀 Cài đặt & Khởi chạy nhanh

### Yêu cầu môi trường
- Windows 10/11 (64-bit) hoặc Windows Server
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`8.0+`)
- [Microsoft SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) (hoặc SQL Server Express) kèm công cụ `sqlcmd`

### Các bước thực hiện

**1. Tải mã nguồn về máy**
```powershell
git clone https://github.com/khzuyy/SE104-QLDKMH-ThuHocPhi.git
cd SE104-QLDKMH-ThuHocPhi
```

**2. Khởi tạo cơ sở dữ liệu `QLDKMH_THUHP` (chuẩn tiếng Việt UTF-8)**
```powershell
sqlcmd -S localhost -E -C -I -f 65001 -i "database\QLDKMH_THUHP.sql"
```
> **Lưu ý:** Giữ nguyên cả hai cờ `-I` (bật `QUOTED_IDENTIFIER` để tạo Filtered Index `UX_TAIKHOAN_MSSV`) và `-f 65001` (bảo toàn UTF-8).

**3. Kiểm tra cấu hình chuỗi kết nối**

Mở `QLDKMH.Web/appsettings.json` và đối chiếu `DefaultConnection`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=QLDKMH_THUHP;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Linux / SQL Server chạy bằng Docker:** không có Windows authentication, ghi đè chuỗi kết nối bằng biến môi trường (không sửa `appsettings.json`, không commit mật khẩu):
```bash
export SA_PASSWORD='<mật khẩu mạnh của bạn>'
docker run -d --name qldkmh-sql -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD="$SA_PASSWORD" -p 127.0.0.1:1433:1433 mcr.microsoft.com/mssql/server:2022-latest
# đợi SQL Server khởi động xong (khoảng 30 giây)
docker cp database/QLDKMH_THUHP.sql qldkmh-sql:/tmp/
docker exec qldkmh-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -C -I -f 65001 -i /tmp/QLDKMH_THUHP.sql
export ConnectionStrings__DefaultConnection="Server=localhost;Database=QLDKMH_THUHP;User Id=sa;Password=$SA_PASSWORD;TrustServerCertificate=True;"
```
Chạy test trên database riêng: tạo `QLDKMH_THUHP_TEST` từ cùng script (đổi tên database), rồi trỏ `ConnectionStrings__DefaultConnection` vào đó trước khi `dotnet test`.

**4. Khởi chạy ứng dụng Web**
```powershell
dotnet run --project QLDKMH.Web
```
Mở trình duyệt tại **`http://localhost:5006`**.

**Chạy ngoài môi trường Development:** hãy dùng một database mới tạo từ script. Trên database mới, ứng dụng không đặt mật khẩu mẫu; chỉ tài khoản `admin` được đặt mật khẩu đầu tiên từ biến môi trường `AdminInitialPassword` (tối thiểu 8 ký tự, có chữ hoa, chữ số, ký tự đặc biệt). Database đã từng chạy ở Development vẫn giữ các mật khẩu mẫu (và `AdminInitialPassword` không ghi đè chúng): phải đổi mật khẩu hoặc khóa các tài khoản đó trước khi đưa vào dùng thật. Ứng dụng tự chuyển sang HTTPS nên máy chủ cần có chứng chỉ.

### Sao lưu và phục hồi CSDL

Đường dẫn tệp `.bak` là đường dẫn trên máy chạy SQL Server, tài khoản dịch vụ SQL Server phải ghi được vào đó. `restore.sql` **ghi đè toàn bộ** database, hãy tắt ứng dụng web trước khi chạy.

```powershell
sqlcmd -S localhost -E -C -b -v DB="QLDKMH_THUHP" FILE="C:\Backup\qldkmh.bak" -i database\backup.sql
sqlcmd -S localhost -E -C -b -v DB="QLDKMH_THUHP" FILE="C:\Backup\qldkmh.bak" -i database\restore.sql
```

Với Docker:
```bash
docker cp database/backup.sql qldkmh-sql:/tmp/
docker exec qldkmh-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -C -b -v DB="QLDKMH_THUHP" FILE="/var/opt/mssql/data/qldkmh.bak" -i /tmp/backup.sql
docker cp qldkmh-sql:/var/opt/mssql/data/qldkmh.bak ./qldkmh.bak   # giữ bản sao ngoài container
```

<details>
<summary>🔧 Xử lý các lỗi cài đặt thường gặp</summary>

- **Dùng SQL Server Express (`SQLEXPRESS`):** Thay `-S localhost` bằng `-S .\SQLEXPRESS` khi chạy `sqlcmd` và sửa `Server=.\SQLEXPRESS` trong `QLDKMH.Web/appsettings.json`.
- **Lỗi `Msg 1934` hoặc lỗi dấu tiếng Việt:** Xóa database `QLDKMH_THUHP` (mất toàn bộ dữ liệu trong đó) rồi chạy lại bước 2 với đầy đủ cờ `-I -f 65001`. Chạy lại script trên database đã có bảng chỉ bổ sung các cột mới còn thiếu, không đụng dữ liệu.
- **Trùng cổng mặc định `5006`:** Chạy kèm tham số cổng tùy chọn: `dotnet run --project QLDKMH.Web --urls http://localhost:5050`.

</details>

---

## 🔑 Tài khoản trải nghiệm

Trong lần khởi chạy đầu tiên ở môi trường Development, hệ thống tự động băm `PBKDF2-SHA256` cho 4 tài khoản mẫu đại diện đủ 4 tác nhân:

| Tên đăng nhập | Vai trò (`MaVaiTro`) | Mật khẩu | Phạm vi truy cập |
| :--- | :--- | :--- | :--- |
| `admin` | Quản trị viên (`ADMIN`) | `Admin@123` | Toàn quyền cấu hình tham số, quản lý tài khoản & mọi phân hệ |
| `daotao01` | Nhân viên Giáo vụ (`DAOTAO`) | `Daotao@123` | Hồ sơ SV, Môn học, Chương trình học, Môn học mở, Hỗ trợ ĐKHP |
| `taivu01` | Nhân viên Tài vụ (`TAIVU`) | `Taivu@123` | Thu học phí nhiều đợt, In biên lai, Báo cáo công nợ & Xuất CSV |
| `24520501` | Sinh viên (`SINHVIEN`) | `Sv24520501@123` | Đăng ký học phần cá nhân (`14 TC` mẫu, giảm `30%`) & Tra cứu công nợ |

---

## 🧪 Kiểm thử & Hiệu năng

Dự án tích hợp bộ kiểm thử tự động **xUnit (`QLDKMH.Tests`)** chạy trực tiếp trên SQL Server thật và tự động dọn dữ liệu kiểm thử sau mỗi lần chạy:

```powershell
dotnet test QLDKMH_THUHP.sln --verbosity normal
```

| Hạng mục kiểm định | Kết quả đo thực tế | Trạng thái |
| :--- | :--- | :--- |
| **Biên dịch giải pháp (`dotnet build`)** | `0 Warning(s)`, `0 Error(s)` | ✅ Đạt |
| **Bộ kiểm thử tự động (`QLDKMH.Tests`)** | `28/28 Passed`, `0 Failed` (`2.96 giây`) | ✅ Đạt |
| **Đua sĩ số chỗ cuối (`Task.WhenAll`)** | `1/2` luồng thành công, sĩ số giữ nguyên `15/15` | ✅ Đạt |
| **Bảo mật RBAC / CSRF / SQL Injection** | `10/10` vượt quyền trả `HTTP 403`; thiếu CSRF trả `HTTP 400` | ✅ Đạt |
| **Độ trễ phản hồi HTTP & Xuất CSV BOM** | Trung bình `6,1 – 21,0 ms` (`P95 <= 47,8 ms`), đủ `EF BB BF` | ✅ Đạt |

---

## 📚 Tài liệu & Báo cáo đồ án

- 📕 **Báo cáo hoàn chỉnh (PDF — có Mục lục & Bookmark):** [`docs/Nhom25_BaoCaoDoAn_HoanChinh_SE104.pdf`](docs/Nhom25_BaoCaoDoAn_HoanChinh_SE104.pdf)
- 📘 **Báo cáo hoàn chỉnh (Word — Chương 1–6 & Kết luận):** [`docs/Nhom25_BaoCaoDoAn_HoanChinh_SE104.docx`](docs/Nhom25_BaoCaoDoAn_HoanChinh_SE104.docx)
- 🗄️ **Kịch bản CSDL SQL Server:** [`database/QLDKMH_THUHP.sql`](database/QLDKMH_THUHP.sql)
- 🎨 **Hệ thống thiết kế giao diện:** [`design-system/MASTER.md`](design-system/MASTER.md)

---

## 👥 Nhóm thực hiện

**Môn học:** Nhập môn Công nghệ Phần mềm (`SE104.R13`) — Khoa Công nghệ Phần mềm, **UIT (ĐHQG TP.HCM)**  
**Giảng viên hướng dẫn:** TS. Nguyễn Thị Xuân Hương

| STT | MSSV | Họ và tên | Vai trò |
| :---: | :--- | :--- | :--- |
| 1 | `24520518` | Vũ Minh Hiếu | Nhóm trưởng |
| 2 | `24520501` | Nguyễn Duy Hiếu | Thành viên |
| 3 | `24520491` | Lê Đình Hiếu | Thành viên |
| 4 | `24520370` | Hà Phan Khánh Duy | Thành viên |

<div align="right">
  <a href="#top">⬆️ Về đầu trang</a>
</div>
