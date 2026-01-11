using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly IBasvuruService _basvuruService;
        private readonly IOkulService _okulService;
        private readonly IDokumanService _dokumanService;
        private readonly IDokumanTipiService _dokumanTipiService;

        public HomeController(
            IBasvuruService basvuruService,
            IOkulService okulService,
            IDokumanService dokumanService,
            IDokumanTipiService dokumanTipiService)
        {
            _basvuruService = basvuruService;
            _okulService = okulService;
            _dokumanService = dokumanService;
            _dokumanTipiService = dokumanTipiService;
        }

        /// <summary>
        /// Başvuru chart verilerini döndürür
        /// </summary>
        [HttpGet("chart-data")]
        public IActionResult GetChartData(string? rol = null, int? okulId = null)
        {
            var basvurular = _basvuruService.GetAll().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi && okulId.HasValue)
            {
                basvurular = basvurular.Where(b => b.OkulId == okulId.Value).ToList();
            }

            // Başvuru durumları (Pie Chart)
            var durumlar = basvurular
                .GroupBy(b => b.Durum)
                .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                .ToList();

            // Son 6 ay trend (Line Chart)
            var son6Ay = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i).ToString("yyyy-MM"))
                .Reverse()
                .ToList();

            var trendData = son6Ay.Select(ay =>
            {
                var yil = int.Parse(ay.Split('-')[0]);
                var ayNum = int.Parse(ay.Split('-')[1]);
                return new
                {
                    Ay = new DateTime(yil, ayNum, 1).ToString("MMM yyyy"),
                    Sayi = basvurular.Count(b => b.BasvuruTarihi.Year == yil && b.BasvuruTarihi.Month == ayNum)
                };
            }).ToList();

            // Okul bazında istatistikler (Bar Chart) - En çok başvuru yapan 10 okul
            var okulIstatistikleri = basvurular
                .GroupBy(b => b.OkulId)
                .Select(g =>
                {
                    var okul = _okulService.GetById(g.Key);
                    return new
                    {
                        OkulId = g.Key,
                        OkulAdi = okul?.OkulAdi ?? "Bilinmeyen",
                        Sayi = g.Count()
                    };
                })
                .OrderByDescending(x => x.Sayi)
                .Take(10)
                .ToList();

            var result = new
            {
                durumlar = durumlar,
                trend = trendData,
                okulIstatistikleri = okulIstatistikleri
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Dashboard istatistiklerini döndürür
        /// </summary>
        [HttpGet("dashboard-data")]
        public IActionResult GetDashboardData(string? rol = null, int? okulId = null)
        {
            var basvurular = _basvuruService.GetAll().ToList();
            var okullar = _okulService.GetAll().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi && okulId.HasValue)
            {
                basvurular = basvurular.Where(b => b.OkulId == okulId.Value).ToList();
            }

            // İstatistikler
            var stats = new
            {
                toplamBasvuru = basvurular.Count,
                beklemedeBasvuru = basvurular.Count(b => b.Durum == "Beklemede"),
                onaylananBasvuru = basvurular.Count(b => b.Durum == "Onaylandı"),
                reddedilenBasvuru = basvurular.Count(b => b.Durum == "Reddedildi"),
                toplamOkul = okullar.Count,
                aktifOkul = okullar.Count(o => o.Durum),
                bugunBasvuru = basvurular.Count(b => b.BasvuruTarihi.Date == DateTime.Today)
            };

            // Grafik verileri
            var durumlar = basvurular
                .GroupBy(b => b.Durum)
                .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                .ToList();

            var son6Ay = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i).ToString("yyyy-MM"))
                .Reverse()
                .ToList();

            var trendData = son6Ay.Select(ay =>
            {
                var yil = int.Parse(ay.Split('-')[0]);
                var ayNum = int.Parse(ay.Split('-')[1]);
                return new
                {
                    Ay = new DateTime(yil, ayNum, 1).ToString("MMM yyyy"),
                    Sayi = basvurular.Count(b => b.BasvuruTarihi.Year == yil && b.BasvuruTarihi.Month == ayNum)
                };
            }).ToList();

            var result = new
            {
                stats = stats,
                charts = new
                {
                    durumPieChart = new
                    {
                        data = new
                        {
                            labels = durumlar.Select(d => d.Durum).ToArray(),
                            datasets = new[]
                            {
                                new
                                {
                                    data = durumlar.Select(d => d.Sayi).ToArray()
                                }
                            }
                        }
                    },
                    trendLineChart = new
                    {
                        data = new
                        {
                            labels = trendData.Select(t => t.Ay).ToArray(),
                            datasets = new[]
                            {
                                new
                                {
                                    label = "Başvuru Sayısı",
                                    data = trendData.Select(t => t.Sayi).ToArray()
                                }
                            }
                        }
                    }
                }
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Okul listesini döndürür (Admin için)
        /// </summary>
        [HttpGet("okullar")]
        public IActionResult GetOkullar(string? rol = null)
        {
            // Sadece Admin okul seçebilir
            if (rol != Roles.Admin)
            {
                return Ok(ApiResponse<List<object>>.SuccessResponse(new List<object>()));
            }

            var okullar = _okulService.GetAllWithIlce()
                .OrderBy(o => o.OkulAdi)
                .Select(o => new
                {
                    okulId = o.OkulId,
                    okulAdi = o.OkulAdi
                })
                .ToList();

            return Ok(ApiResponse<object>.SuccessResponse(okullar));
        }

        /// <summary>
        /// Doküman chart verilerini döndürür
        /// </summary>
        [HttpGet("dokuman-chart-data")]
        public IActionResult GetDokumanChartData(string? rol = null, int? okulId = null, int? seciliOkulId = null)
        {
            var dokumanlar = _dokumanService.GetAll().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi && okulId.HasValue)
            {
                dokumanlar = dokumanlar.Where(d => d.OkulId == okulId.Value).ToList();
            }
            // Admin için seçili okul filtresi
            else if (rol == Roles.Admin && seciliOkulId.HasValue && seciliOkulId.Value > 0)
            {
                dokumanlar = dokumanlar.Where(d => d.OkulId == seciliOkulId.Value).ToList();
            }

            // Doküman durumlarına göre dağılım (Pie Chart)
            var durumlar = dokumanlar
                .GroupBy(d => d.Durum ?? "Taslak")
                .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                .ToList();

            // Durum isimlerini Türkçe'ye çevir
            var durumMap = new Dictionary<string, string>
            {
                { "Taslak", "Taslak" },
                { "OnayBekliyor", "Onay Bekliyor" },
                { "Onaylandi", "Onaylandı" },
                { "Yayinda", "Yayında" },
                { "Arşivlendi", "Arşivlendi" }
            };

            var durumlarFormatted = durumlar.Select(d => new
            {
                Durum = durumMap.ContainsKey(d.Durum) ? durumMap[d.Durum] : d.Durum,
                Sayi = d.Sayi,
                DurumKey = d.Durum
            }).ToList();

            // Doküman tipi bazında dağılım (Bar Chart)
            var tipDagilimi = dokumanlar
                .Where(d => d.DokumanTipi != null)
                .GroupBy(d => d.DokumanTipi.TipAdi)
                .Select(g => new
                {
                    TipAdi = g.Key,
                    Sayi = g.Count()
                })
                .OrderByDescending(x => x.Sayi)
                .Take(10)
                .ToList();

            // Son 6 ay trend (Line Chart)
            var son6Ay = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i).ToString("yyyy-MM"))
                .Reverse()
                .ToList();

            var trendData = son6Ay.Select(ay =>
            {
                var yil = int.Parse(ay.Split('-')[0]);
                var ayNum = int.Parse(ay.Split('-')[1]);
                return new
                {
                    Ay = new DateTime(yil, ayNum, 1).ToString("MMM yyyy"),
                    Sayi = dokumanlar.Count(d => d.OlusturmaTarihi.Year == yil && d.OlusturmaTarihi.Month == ayNum)
                };
            }).ToList();

            // İstatistikler
            var stats = new
            {
                toplamDokuman = dokumanlar.Count,
                taslakDokuman = dokumanlar.Count(d => d.Durum == "Taslak"),
                onayBekleyenDokuman = dokumanlar.Count(d => d.Durum == "OnayBekliyor"),
                onaylananDokuman = dokumanlar.Count(d => d.Durum == "Onaylandi"),
                yayindakiDokuman = dokumanlar.Count(d => d.Durum == "Yayinda"),
                arsivlenenDokuman = dokumanlar.Count(d => d.Durum == "Arşivlendi")
            };

            var result = new
            {
                durumlar = durumlarFormatted,
                tipDagilimi = tipDagilimi,
                trend = trendData,
                stats = stats
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }
    }
}

