using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using KYSYonetimOtomasyonWebUI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Linq;
using KYSYonetim.EntityLayer.Constants;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IBasvuruService _basvuruService;
        private readonly IOkulService _okulService;
        private readonly IDokumanService _dokumanService;
        private readonly IDokumanTipiService _dokumanTipiService;

        public HomeController(
            ILogger<HomeController> logger,
            IBasvuruService basvuruService,
            IOkulService okulService,
            IDokumanService dokumanService,
            IDokumanTipiService dokumanTipiService)
        {
            _logger = logger;
            _basvuruService = basvuruService;
            _okulService = okulService;
            _dokumanService = dokumanService;
            _dokumanTipiService = dokumanTipiService;
        }

        [Authorize]
        public IActionResult Index()
        {
            // İç Tetkik Görevlisi ise değerlendirme sayfasına yönlendir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol == Roles.IcTetkikGorevlisi)
            {
                return RedirectToAction("Index", "IcTetkikDegerlendirme");
            }

            ViewData["Title"] = "Dashboard";
            return View();
        }

        [HttpGet]
        public IActionResult GetChartData()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var basvurular = _basvuruService.GetAll().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                {
                    basvurular = basvurular.Where(b => b.OkulId == okulId).ToList();
                }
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
                .Select(g => {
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

            return Json(new
            {
                durumlar = durumlar,
                trend = trendData,
                okulIstatistikleri = okulIstatistikleri
            });
        }

        [HttpGet]
        public IActionResult GetDashboardData()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var basvurular = _basvuruService.GetAll().ToList();
            var okullar = _okulService.GetAll().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                {
                    basvurular = basvurular.Where(b => b.OkulId == okulId).ToList();
                }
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

            return Json(new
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
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Admin için okul listesini döndürür (JSON)
        /// </summary>
        [HttpGet]
        public IActionResult GetOkullar()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            // Sadece Admin okul seçebilir
            if (rol != Roles.Admin)
            {
                return Json(new List<object>());
            }

            var okullar = _okulService.GetAllWithIlce()
                .OrderBy(o => o.OkulAdi)
                .Select(o => new
                {
                    okulId = o.OkulId,
                    okulAdi = o.OkulAdi
                })
                .ToList();

            return Json(okullar);
        }

        /// <summary>
        /// Admin için seçili okulu session'a kaydeder
        /// </summary>
        [HttpPost]
        public IActionResult SeciliOkuluKaydet([FromBody] SeciliOkulModel model)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            // Sadece Admin okul seçebilir
            if (rol != Roles.Admin)
            {
                return Json(new { success = false, message = "Bu işlem sadece Admin için geçerlidir." });
            }

            if (model.OkulId == 0)
            {
                // Tüm okullar seçildi, session'dan temizle
                HttpContext.Session.Remove(SessionKeys.SeciliOkulId);
                HttpContext.Session.Remove(SessionKeys.SeciliOkulAdi);
                return Json(new { success = true, message = "Tüm okullar seçildi." });
            }

            // Okul var mı kontrol et
            var okul = _okulService.GetById(model.OkulId);
            if (okul == null)
            {
                return Json(new { success = false, message = "Okul bulunamadı." });
            }

            // Session'a kaydet
            HttpContext.Session.SetString(SessionKeys.SeciliOkulId, model.OkulId.ToString());
            HttpContext.Session.SetString(SessionKeys.SeciliOkulAdi, okul.OkulAdi);

            return Json(new { success = true, message = "Okul seçildi.", okulAdi = okul.OkulAdi });
        }

        /// <summary>
        /// Doküman istatistikleri için grafik verilerini döndürür
        /// </summary>
        [HttpGet]
        public IActionResult GetDokumanChartData()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var dokumanlar = _dokumanService.GetAll().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                {
                    dokumanlar = dokumanlar.Where(d => d.OkulId == okulId).ToList();
                }
            }
            // Admin için seçili okul filtresi
            else if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (!string.IsNullOrEmpty(seciliOkulIdStr) && int.TryParse(seciliOkulIdStr, out int seciliOkulId) && seciliOkulId > 0)
                {
                    dokumanlar = dokumanlar.Where(d => d.OkulId == seciliOkulId).ToList();
                }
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

            return Json(new
            {
                durumlar = durumlarFormatted,
                tipDagilimi = tipDagilimi,
                trend = trendData,
                stats = stats
            });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class SeciliOkulModel
    {
        public int OkulId { get; set; }
    }
}
