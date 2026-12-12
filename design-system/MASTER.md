# Design System Master — QLDKMH & Thu Học phí (UIT — Nhóm 25)

Tài liệu chuẩn hóa giao diện (Single Source of Truth) cho toàn bộ 13 màn hình Razor Views trong `QLDKMH.Web`, được kiểm chứng theo bộ mockup Chương 3 (`baocao_chuan_hoa/ui_mockups/`) và chuẩn `ui-ux-pro-max`.

## 1. Bảng màu & Độ tương phản (WCAG AA ≥ 4.5:1)
| Token CSS | Giá trị | Vai trò |
|---|---|---|
| `--uit-red` | `#B91C1C` | Màu nhấn chính UIT (CTA, active menu, cảnh báo nợ) |
| `--uit-red-hover` | `#991B1B` | Hover của nút chính |
| `--uit-red-soft` / `--uit-red-border` | `#FEF2F2` / `#FECACA` | Nền & viền active sidebar, badge cảnh báo |
| `--uit-navy` | `#0F172A` | Tiêu đề chính, số KPI, chữ nhấn mạnh |
| `--uit-text` | `#1E293B` | Chữ nội dung chính |
| `--uit-muted` | `#475569` | Nhãn phụ, mô tả, header bảng (tương phản ~7.5:1) |
| `--uit-bg` / `--uit-surface` | `#F8FAFC` / `#FFFFFF` | Nền trang & nền card/sidebar/topbar |
| `--uit-border` | `#E2E8F0` | Đường viền card, input, bảng |
| `--uit-green-bg` / `--uit-green-text` | `#ECFDF5` / `#047857` | Trạng thái hợp lệ, đã đóng HP, hạn đóng |
| `--uit-blue-bg` / `--uit-blue-text` | `#EFF6FF` / `#1D4ED8` | Nhãn vai trò, Use Case |

## 2. Typography & Số liệu
- Font chính: `"Be Vietnam Pro", "Inter", system-ui, sans-serif`.
- Cỡ chữ: Body `14px`, phụ đề `13.25px`, chú thích phụ tối thiểu `12px` (`11px` chỉ dùng cho nhãn in đậm/chữ hoa).
- Tiêu đề trang (`.uit-page-title`): `21px`, `font-weight: 700`, `text-wrap: balance`.
- Mọi số liệu tài chính, tín chỉ, sĩ số, ngày tháng phải dùng `font-variant-numeric: tabular-nums` (class `.uit-tabular`, mặc định trên `.uit-kpi-value` và `.uit-table td`).

## 3. Quy chuẩn Accessibility & Tương tác (WCAG 2.2 AA)
- **Skip link & Landmark:** Có `.skip-link` nhảy tới `#mainContent`; `<aside>`, `<header>`, `<nav>`, `<main>`, `<section>` dùng đúng ngữ nghĩa.
- **ARIA cho Icon & Sidebar:**
  - Icon trang trí bên cạnh chữ bắt buộc gắn `aria-hidden="true"`.
  - Nút chỉ có icon (ví dụ nút mắt mật khẩu, nút đóng modal, menu mobile) bắt buộc có `aria-label` rõ ràng (và `aria-pressed` / `aria-expanded` nếu có trạng thái).
  - Mục sidebar đang active gắn `aria-current="page"`.
- **Focus & Reduced Motion:**
  - `html { scroll-padding-top: 76px; }` chống sticky topbar che mất phần tử focus.
  - Mọi thành phần tương tác giữ `:focus-visible` ring rõ ràng (`2px solid #B91C1C`).
  - Hỗ trợ `@media (prefers-reduced-motion: reduce)`.
- **Validation & Form:**
  - Luôn ẩn `.validation-summary-valid` (`display: none !important`) để không hiện khung đỏ rỗng.
  - Khi có lỗi server-side (`.validation-summary-errors`), tự động focus vào summary và giữ nguyên inline errors (`asp-validation-for`) gắn `aria-describedby`.
  - Cho phép paste và password manager (`autocomplete`).

## 4. Thư viện Component chuẩn cho Đợt 1 – 2 – 3
- Layout CRUD danh mục (BM1, BM2, BM3, BM4): `.uit-page-header` → lưới 2 cột (`.uit-card` bảng + `.uit-filter-bar` bên trái, `.uit-card` form chi tiết bên phải hoặc Modal).
- Phản hồi thao tác: gọi `showUitToast(msg, 'success' | 'danger' | 'warning')`.
- Xác nhận xóa: bắt buộc gọi `confirmUitDelete(msg, callback)`.
