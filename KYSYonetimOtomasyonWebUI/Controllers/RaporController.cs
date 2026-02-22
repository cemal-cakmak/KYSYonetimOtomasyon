using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class RaporController : BaseController
    {
        private readonly IBasvuruService _basvuruService;
        private readonly IOkulService _okulService;

        public RaporController(IBasvuruService basvuruService, IOkulService okulService)
        {
            _basvuruService = basvuruService;
            _okulService = okulService;
        }

        public IActionResult Index(DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null, string? durum = null, int? okulId = null)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var basvurular = _basvuruService.GetAll().AsQueryable();

            // Okul yetkilisi sadece kendi okulunun başvurularını görsün
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int kullaniciOkulId))
                {
                    basvurular = basvurular.Where(b => b.OkulId == kullaniciOkulId);
                }
            }

            // Filtreleme
            if (baslangicTarihi.HasValue)
            {
                basvurular = basvurular.Where(b => b.BasvuruTarihi >= baslangicTarihi.Value);
            }

            if (bitisTarihi.HasValue)
            {
                basvurular = basvurular.Where(b => b.BasvuruTarihi <= bitisTarihi.Value.AddDays(1));
            }

            if (!string.IsNullOrEmpty(durum))
            {
                basvurular = basvurular.Where(b => b.Durum == durum);
            }

            if (okulId.HasValue)
            {
                basvurular = basvurular.Where(b => b.OkulId == okulId.Value);
            }

            var basvuruList = basvurular.ToList();

            // İstatistikler
            var toplamBasvuru = basvuruList.Count;
            var onaylananBasvuru = basvuruList.Count(b => b.Durum == "Onaylandı");
            var bekleyenBasvuru = basvuruList.Count(b => b.Durum == "Beklemede");
            var reddedilenBasvuru = basvuruList.Count(b => b.Durum == "Reddedildi");

            // Aylık trend verisi
            var aylikTrend = basvuruList
                .GroupBy(b => new { b.BasvuruTarihi.Year, b.BasvuruTarihi.Month })
                .Select(g => new
                {
                    Ay = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    Sayi = g.Count()
                })
                .OrderBy(x => x.Ay)
                .ToList();

            // Okul bazında istatistikler
            var okulIstatistikleri = basvuruList
                .GroupBy(b => b.OkulId)
                .Select(g => new
                {
                    OkulId = g.Key,
                    OkulAdi = _okulService.GetById(g.Key)?.OkulAdi ?? "Bilinmeyen",
                    BasvuruSayisi = g.Count()
                })
                .OrderByDescending(x => x.BasvuruSayisi)
                .Take(10)
                .ToList();

            ViewBag.ToplamBasvuru = toplamBasvuru;
            ViewBag.OnaylananBasvuru = onaylananBasvuru;
            ViewBag.BekleyenBasvuru = bekleyenBasvuru;
            ViewBag.ReddedilenBasvuru = reddedilenBasvuru;
            ViewBag.AylikTrend = aylikTrend;
            ViewBag.OkulIstatistikleri = okulIstatistikleri;
            ViewBag.Basvurular = basvuruList;
            ViewBag.Okullar = _okulService.GetAll();
            ViewBag.BaslangicTarihi = baslangicTarihi?.ToString("yyyy-MM-dd");
            ViewBag.BitisTarihi = bitisTarihi?.ToString("yyyy-MM-dd");
            ViewBag.Durum = durum;
            ViewBag.OkulId = okulId;

            return View();
        }

        [HttpGet]
        public IActionResult GetChartData(DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null, string? durum = null, int? okulId = null)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var basvurular = _basvuruService.GetAll().AsQueryable();

            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int kullaniciOkulId))
                {
                    basvurular = basvurular.Where(b => b.OkulId == kullaniciOkulId);
                }
            }

            if (baslangicTarihi.HasValue)
                basvurular = basvurular.Where(b => b.BasvuruTarihi >= baslangicTarihi.Value);
            if (bitisTarihi.HasValue)
                basvurular = basvurular.Where(b => b.BasvuruTarihi <= bitisTarihi.Value.AddDays(1));
            if (!string.IsNullOrEmpty(durum))
                basvurular = basvurular.Where(b => b.Durum == durum);
            if (okulId.HasValue)
                basvurular = basvurular.Where(b => b.OkulId == okulId.Value);

            var basvuruList = basvurular.ToList();

            var durumlar = basvuruList
                .GroupBy(b => b.Durum)
                .Select(g => new { durum = g.Key, sayi = g.Count() })
                .ToList();

            var aylikTrend = basvuruList
                .GroupBy(b => new { b.BasvuruTarihi.Year, b.BasvuruTarihi.Month })
                .Select(g => new
                {
                    ay = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    sayi = g.Count()
                })
                .OrderBy(x => x.ay)
                .ToList();

            var okulIstatistikleri = basvuruList
                .GroupBy(b => b.OkulId)
                .Select(g => new
                {
                    okulId = g.Key,
                    okulAdi = _okulService.GetById(g.Key)?.OkulAdi ?? "Bilinmeyen",
                    sayi = g.Count()
                })
                .OrderByDescending(x => x.sayi)
                .Take(10)
                .ToList();

            return Json(new
            {
                durumlar,
                aylikTrend,
                okulIstatistikleri
            });
        }
    }
}

