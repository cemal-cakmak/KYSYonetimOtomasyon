using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RaporController : ControllerBase
    {
        private readonly IBasvuruService _basvuruService;
        private readonly IOkulService _okulService;

        public RaporController(IBasvuruService basvuruService, IOkulService okulService)
        {
            _basvuruService = basvuruService;
            _okulService = okulService;
        }

        /// <summary>
        /// Başvuru raporu verilerini döndürür
        /// </summary>
        [HttpGet]
        public IActionResult GetRapor(
            DateTime? baslangicTarihi = null,
            DateTime? bitisTarihi = null,
            string? durum = null,
            int? okulId = null,
            string? rol = null,
            int? kullaniciOkulId = null)
        {
            var basvurular = _basvuruService.GetAll().AsQueryable();

            // Okul yetkilisi sadece kendi okulunun başvurularını görsün
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue)
            {
                basvurular = basvurular.Where(b => b.OkulId == kullaniciOkulId.Value);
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

            var result = new
            {
                istatistikler = new
                {
                    toplamBasvuru,
                    onaylananBasvuru,
                    bekleyenBasvuru,
                    reddedilenBasvuru
                },
                aylikTrend,
                okulIstatistikleri,
                basvurular = basvuruList.Select(b => new
                {
                    b.BasvuruId,
                    b.BasvuruNo,
                    b.BasvuruTarihi,
                    b.Durum,
                    b.Notlar,
                    OkulId = b.OkulId,
                    OkulAdi = _okulService.GetById(b.OkulId)?.OkulAdi
                })
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Chart verilerini döndürür
        /// </summary>
        [HttpGet("chart-data")]
        public IActionResult GetChartData(
            DateTime? baslangicTarihi = null,
            DateTime? bitisTarihi = null,
            string? durum = null,
            int? okulId = null,
            string? rol = null,
            int? kullaniciOkulId = null)
        {
            var basvurular = _basvuruService.GetAll().AsQueryable();

            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue)
            {
                basvurular = basvurular.Where(b => b.OkulId == kullaniciOkulId.Value);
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

            var result = new
            {
                durumlar,
                aylikTrend,
                okulIstatistikleri
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }
    }
}

