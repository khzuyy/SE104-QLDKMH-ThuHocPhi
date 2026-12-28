using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class ThamSoController : Controller
{
    [RequireScreen("vQuanLyThamSo")]
    public IActionResult Index()
    {
        ViewData["Title"] = "Cài đặt quy định";
        ViewData["ActiveScreen"] = "vQuanLyThamSo";
        ViewData["BreadcrumbGroup"] = "Tra cứu & Quản trị";
        ViewData["BreadcrumbTitle"] = "Cài đặt quy định";

        var vm = new ThamSoPageViewModel
        {
            ThamSos = ThamSoBUS.Instance.GetAllThamSo(),
            LoaiMons = ThamSoBUS.Instance.GetAllLoaiMon(),
            DoiTuongs = ThamSoBUS.Instance.GetAllDoiTuong(),
            HocKys = ThamSoBUS.Instance.GetAllHocKy()
        };

        return View("vQuanLyThamSo", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vQuanLyThamSo")]
    public IActionResult LuuThamSo(IFormCollection form)
    {
        var tsMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var lmMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var giaMap = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        var dtMap = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        var hkMap = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        var moMap = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
        var dongMap = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        foreach (var key in form.Keys)
        {
            var val = form[key].ToString().Trim();
            if (key.StartsWith("ts_", StringComparison.OrdinalIgnoreCase))
            {
                tsMap[key[3..]] = val;
            }
            else if (key.StartsWith("lm_", StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out var soTiet))
                    return Json(new { success = false, message = $"Giá trị số tiết cho loại môn {key[3..]} không hợp lệ." });
                lmMap[key[3..]] = soTiet;
            }
            else if (key.StartsWith("gia_", StringComparison.OrdinalIgnoreCase))
            {
                if (!decimal.TryParse(val, NumberStyles.Number, CultureInfo.InvariantCulture, out var gia))
                    return Json(new { success = false, message = $"Đơn giá tín chỉ cho loại môn {key[4..]} không hợp lệ." });
                giaMap[key[4..]] = gia;
            }
            else if (key.StartsWith("dt_", StringComparison.OrdinalIgnoreCase))
            {
                if (!decimal.TryParse(val, NumberStyles.Number, CultureInfo.InvariantCulture, out var pct))
                    return Json(new { success = false, message = $"Tỷ lệ miễn giảm cho đối tượng {key[3..]} không hợp lệ." });
                dtMap[key[3..]] = Math.Round(pct / 100m, 2);
            }
            else if (key.StartsWith("hk_", StringComparison.OrdinalIgnoreCase))
            {
                if (!DateTime.TryParseExact(val, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var han))
                    return Json(new { success = false, message = $"Hạn đóng học phí học kỳ {key[3..]} không hợp lệ." });
                hkMap[key[3..].Trim()] = han;
            }
            else if (val.Length > 0 && (key.StartsWith("mo_") || key.StartsWith("dong_")))
            {
                if (!DateTime.TryParseExact(val, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ngay))
                    return Json(new { success = false, message = "Thời gian đăng ký học phần không hợp lệ." });
                (key.StartsWith("mo_") ? moMap : dongMap)[key[(key.IndexOf('_') + 1)..].Trim()] = ngay;
            }
        }

        if (!tsMap.ContainsKey("AD_DKMonNgoaiCTH"))
            tsMap["AD_DKMonNgoaiCTH"] = "0";

        if (!User.IsInRole("ADMIN") &&
            ThamSoBUS.Instance.GetAllHocKy().Any(h => hkMap.TryGetValue(h.MaHocKy, out var han) && han.Date != h.HanDongHocPhi.Date))
            return Json(new { success = false, message = "Chỉ Quản trị viên được thay đổi hạn đóng học phí của học kỳ đã tạo." });

        // A semester with only one of the two dates filled in is rejected by the BUS (default date).
        var dkMap = moMap.Keys.Union(dongMap.Keys, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(k => k, k => (moMap.GetValueOrDefault(k), dongMap.GetValueOrDefault(k)));

        var ok = ThamSoBUS.Instance.LuuTatCa(tsMap, lmMap, dtMap, hkMap, out var msg, dkMap, giaMap);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vQuanLyThamSo")]
    public IActionResult KhoiPhucMacDinh()
    {
        var ok = ThamSoBUS.Instance.KhoiPhucMacDinh(out var msg);
        return Json(new { success = ok, message = msg });
    }
}
