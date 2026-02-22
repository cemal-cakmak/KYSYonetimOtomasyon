using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using KYSYonetimOtomasyonWebUI.Hubs;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class MesajController : BaseController
    {
        private readonly IMesajService _mesajService;
        private readonly IKullaniciService _kullaniciService;
        private readonly IOkulService _okulService;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ISistemLogService _sistemLogService;

        public MesajController(
            IMesajService mesajService,
            IKullaniciService kullaniciService,
            IOkulService okulService,
            IHubContext<NotificationHub> hubContext,
            ISistemLogService sistemLogService)
        {
            _mesajService = mesajService;
            _kullaniciService = kullaniciService;
            _okulService = okulService;
            _hubContext = hubContext;
            _sistemLogService = sistemLogService;
        }

        /// <summary>
        /// Gelen mesajlar
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            var mesajlar = _mesajService.GetGelenMesajlar(kullaniciId);
            var okunmamisSayisi = _mesajService.GetOkunmamisMesajSayisi(kullaniciId);

            // Pagination
            int page = 1;
            int pageSize = 10;
            if (Request.Query.ContainsKey("page") && int.TryParse(Request.Query["page"], out int pageNum))
                page = pageNum;
            if (Request.Query.ContainsKey("pageSize") && int.TryParse(Request.Query["pageSize"], out int pageSizeNum))
                pageSize = pageSizeNum;

            var totalCount = mesajlar.Count;
            var pagedItems = mesajlar
                .OrderByDescending(m => m.GonderimTarihi)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagedResult = new Models.PagedResult<Mesaj>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };
            
            ViewBag.OkunmamisSayisi = okunmamisSayisi;
            ViewBag.PageSize = pageSize;
            return View(pagedResult);
        }

        /// <summary>
        /// Gönderilen mesajlar
        /// </summary>
        [HttpGet]
        public IActionResult Gonderilen(int page = 1, int pageSize = 10)
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            var mesajlar = _mesajService.GetGonderilenMesajlar(kullaniciId);
            
            // Pagination
            var totalCount = mesajlar.Count;
            var pagedItems = mesajlar
                .OrderByDescending(m => m.GonderimTarihi)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagedResult = new Models.PagedResult<Mesaj>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            ViewBag.PageSize = pageSize;
            return View(pagedResult);
        }

        /// <summary>
        /// Yeni mesaj gönderme formu
        /// </summary>
        [HttpGet]
        public IActionResult Yeni(int? aliciId = null, int? dokumanId = null, int? basvuruId = null)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            // Mesajlaşma: Okul Yetkilisi <-> Admin <-> İç Tetkik Görevlisi
            List<Kullanici> kullanicilar = new List<Kullanici>();

            if (rol == Roles.OkulYetkilisi)
            {
                // Okul Yetkilisi Admin ve İç Tetkik Görevlilerine mesaj gönderebilir
                kullanicilar = _kullaniciService.GetAll()
                    .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.IcTetkikGorevlisi) && k.AktifMi)
                    .ToList();
            }
            else if (rol == Roles.Admin)
            {
                // Admin herkese mesaj gönderebilir (Okul Yetkilileri, İç Tetkik Görevlileri ve Admin)
                kullanicilar = _kullaniciService.GetAll()
                    .Where(k => k.AktifMi && k.KullaniciId != kullaniciId) // Kendisine mesaj gönderemesin
                    .ToList();
            }
            else if (rol == Roles.IcTetkikGorevlisi)
            {
                // İç Tetkik Görevlisi Admin ve Okul Yetkililerine mesaj gönderebilir
                kullanicilar = _kullaniciService.GetAll()
                    .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.OkulYetkilisi) && k.AktifMi)
                    .ToList();
            }

            ViewBag.Kullanicilar = kullanicilar;
            ViewBag.SecilenAliciId = aliciId;

            // İlgili doküman veya başvuru bilgisi
            if (dokumanId.HasValue)
            {
                ViewBag.IlgiliDokumanId = dokumanId.Value;
            }
            if (basvuruId.HasValue)
            {
                ViewBag.IlgiliBasvuruId = basvuruId.Value;
            }

            return View();
        }

        /// <summary>
        /// Yeni mesaj gönderme (POST)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Yeni(Mesaj mesaj)
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            int kullaniciId = 0;
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            // Navigation property hatalarını ModelState'den kaldır (biz sadece ID'leri kullanıyoruz)
            ModelState.Remove("Gonderici");
            ModelState.Remove("Alici");
            ModelState.Remove("IlgiliDokuman");
            ModelState.Remove("IlgiliBasvuru");

            // ModelState hatalarını kontrol et (navigation property'ler hariç)
            if (!ModelState.IsValid)
            {
                var hatalar = string.Join(", ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                
                // Eğer sadece navigation property hataları varsa, bunları görmezden gel
                if (!string.IsNullOrEmpty(hatalar) && !hatalar.Contains("Alici field is required") && !hatalar.Contains("Gonderici field is required"))
                {
                    TempData["ErrorMessage"] = $"Form doğrulama hatası: {hatalar}";
                    
                    var rol = HttpContext.Session.GetString(SessionKeys.Rol);
                    List<Kullanici> kullanicilar = new List<Kullanici>();

                    if (rol == Roles.OkulYetkilisi)
                    {
                        kullanicilar = _kullaniciService.GetAll()
                            .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.IcTetkikGorevlisi) && k.AktifMi)
                            .ToList();
                    }
                    else if (rol == Roles.Admin)
                    {
                        kullanicilar = _kullaniciService.GetAll()
                            .Where(k => k.AktifMi && k.KullaniciId != kullaniciId) // Kendisine mesaj gönderemesin
                            .ToList();
                    }
                    else if (rol == Roles.IcTetkikGorevlisi)
                    {
                        kullanicilar = _kullaniciService.GetAll()
                            .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.OkulYetkilisi) && k.AktifMi)
                            .ToList();
                    }

                    ViewBag.Kullanicilar = kullanicilar;
                    return View(mesaj);
                }
            }

            // Alıcı kontrolü
            if (mesaj.AliciId <= 0)
            {
                TempData["ErrorMessage"] = "Lütfen bir alıcı seçin.";
                var rol = HttpContext.Session.GetString(SessionKeys.Rol);
                List<Kullanici> kullanicilar = new List<Kullanici>();

                if (rol == Roles.OkulYetkilisi)
                {
                    kullanicilar = _kullaniciService.GetAll()
                        .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.IcTetkikGorevlisi) && k.AktifMi)
                        .ToList();
                }
                else if (rol == Roles.Admin)
                {
kullanicilar = _kullaniciService.GetAll()
                            .Where(k => (k.Rol == Roles.OkulYetkilisi || k.Rol == Roles.IcTetkikGorevlisi) && k.AktifMi)
                        .ToList();
                }
                else if (rol == Roles.IcTetkikGorevlisi)
                {
                    kullanicilar = _kullaniciService.GetAll()
                        .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.OkulYetkilisi) && k.AktifMi)
                        .ToList();
                }

                ViewBag.Kullanicilar = kullanicilar;
                return View(mesaj);
            }

            // Alıcı kullanıcının var olduğunu kontrol et
            var alici = _kullaniciService.GetById(mesaj.AliciId);
            if (alici == null)
            {
                TempData["ErrorMessage"] = "Seçilen alıcı bulunamadı.";
                var rol = HttpContext.Session.GetString(SessionKeys.Rol);
                List<Kullanici> kullanicilar = new List<Kullanici>();

                if (rol == Roles.OkulYetkilisi)
                {
                    kullanicilar = _kullaniciService.GetAll()
                        .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.IcTetkikGorevlisi) && k.AktifMi)
                        .ToList();
                }
                else if (rol == Roles.Admin)
                {
kullanicilar = _kullaniciService.GetAll()
                            .Where(k => (k.Rol == Roles.OkulYetkilisi || k.Rol == Roles.IcTetkikGorevlisi) && k.AktifMi)
                        .ToList();
                }
                else if (rol == Roles.IcTetkikGorevlisi)
                {
                    kullanicilar = _kullaniciService.GetAll()
                        .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.OkulYetkilisi) && k.AktifMi)
                        .ToList();
                }

                ViewBag.Kullanicilar = kullanicilar;
                return View(mesaj);
            }

            mesaj.GondericiId = kullaniciId;
            mesaj.GonderimTarihi = DateTime.Now;
            mesaj.OkunduMu = false;
            mesaj.SilindiMi = false;
            mesaj.GondericiTarafindanSilindiMi = false;
            mesaj.AliciTarafindanSilindiMi = false;

            try
            {
                // Debug: Mesaj bilgilerini logla
                var debugInfo = $"Gönderen ID: {kullaniciId}, Alıcı ID: {mesaj.AliciId}, Başlık: {mesaj.Baslik}, İçerik Uzunluğu: {mesaj.Icerik?.Length ?? 0}";
                
                // Mesajı kaydet - Add() içinde SaveChanges() çağrılır ve MesajId otomatik set edilir
                _mesajService.Add(mesaj);

                // Mesaj ID kontrolü - Add() içinde zaten kontrol ediliyor ama burada da kontrol edelim
                if (mesaj.MesajId <= 0)
                {
                    throw new Exception($"Mesaj kaydedildi ancak MesajId set edilmedi. Debug: {debugInfo}");
                }

                // Mesajın veritabanına kaydedildiğini doğrula
                var kaydedilenMesaj = _mesajService.GetById(mesaj.MesajId);
                if (kaydedilenMesaj == null)
                {
                    throw new Exception($"Mesaj ID {mesaj.MesajId} ile veritabanında bulunamadı. Debug: {debugInfo}");
                }

                // Sistem loguna kaydet
                _sistemLogService.AddLog(
                    kullaniciId,
                    "MesajGonder",
                    $"Mesaj gönderildi: {mesaj.Baslik}",
                    $"Gönderen: {_kullaniciService.GetById(kullaniciId)?.KullaniciAdi} (ID: {kullaniciId}), Alıcı: {alici.KullaniciAdi} (ID: {mesaj.AliciId}), Mesaj ID: {mesaj.MesajId}",
                    "Mesaj",
                    "Mesaj",
                    mesaj.MesajId
                );

                // SignalR ile gerçek zamanlı bildirim gönder
                _hubContext.Clients.Group($"user_{mesaj.AliciId}").SendAsync("ReceiveNotification", new
                {
                    baslik = "Yeni Mesaj",
                    mesaj = $"{_kullaniciService.GetById(kullaniciId)?.Ad} {_kullaniciService.GetById(kullaniciId)?.Soyad} size mesaj gönderdi: {mesaj.Baslik}",
                    tip = "info",
                    link = $"/Mesaj/Detay/{mesaj.MesajId}"
                });

                // Okunmamış sayıyı güncelle
                var okunmamisSayisi = _mesajService.GetOkunmamisMesajSayisi(mesaj.AliciId);
                _hubContext.Clients.Group($"user_{mesaj.AliciId}").SendAsync("UpdateNotificationCount", okunmamisSayisi);
                _hubContext.Clients.Group($"user_{mesaj.AliciId}").SendAsync("UpdateMessageCount", okunmamisSayisi);

                // Başarı mesajı - toast bildirimi için
                TempData["SuccessMessage"] = $"Mesaj başarıyla gönderildi: {alici.Ad} {alici.Soyad} (Mesaj ID: {mesaj.MesajId})";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Mesaj gönderilirken bir hata oluştu: {ex.Message}";
                
                // Sistem loguna hata kaydet
                _sistemLogService.AddLog(
                    kullaniciId,
                    "MesajGonderHata",
                    $"Mesaj gönderme hatası: {ex.Message}",
                    $"Gönderen: {kullaniciId}, Alıcı: {mesaj.AliciId}, Başlık: {mesaj.Baslik}",
                    "Mesaj",
                    "Mesaj",
                    null
                );
                
                var rol = HttpContext.Session.GetString(SessionKeys.Rol);
                List<Kullanici> kullanicilar = new List<Kullanici>();

                if (rol == Roles.OkulYetkilisi)
                {
                    kullanicilar = _kullaniciService.GetAll()
                        .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.IcTetkikGorevlisi) && k.AktifMi)
                        .ToList();
                }
                else if (rol == Roles.Admin)
                {
                    kullanicilar = _kullaniciService.GetAll()
                        .Where(k => k.AktifMi && k.KullaniciId != kullaniciId)
                        .ToList();
                }
                else if (rol == Roles.IcTetkikGorevlisi)
                {
                    kullanicilar = _kullaniciService.GetAll()
                        .Where(k => (k.Rol == Roles.Admin || k.Rol == Roles.OkulYetkilisi) && k.AktifMi)
                        .ToList();
                }

                ViewBag.Kullanicilar = kullanicilar;
                return View(mesaj);
            }
        }

        /// <summary>
        /// Test: Tüm mesajları listele (sadece debug için)
        /// </summary>
        [HttpGet]
        public IActionResult TestMesajlar()
        {
            var tumMesajlar = _mesajService.GetAll();
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            int.TryParse(kullaniciIdStr, out int kullaniciId);

            var result = tumMesajlar.Select(m => new
            {
                MesajId = m.MesajId,
                GondericiId = m.GondericiId,
                AliciId = m.AliciId,
                Baslik = m.Baslik,
                GonderimTarihi = m.GonderimTarihi,
                OkunduMu = m.OkunduMu,
                SilindiMi = m.SilindiMi,
                AliciTarafindanSilindiMi = m.AliciTarafindanSilindiMi,
                GondericiTarafindanSilindiMi = m.GondericiTarafindanSilindiMi
            }).ToList();

            return Json(new
            {
                ToplamMesaj = tumMesajlar.Count,
                MevcutKullaniciId = kullaniciId,
                Mesajlar = result
            });
        }

        /// <summary>
        /// Mesaj detayı
        /// </summary>
        [HttpGet]
        public IActionResult Detay(int id)
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            var mesaj = _mesajService.GetByIdWithRelations(id);
            if (mesaj == null)
            {
                TempData["ErrorMessage"] = "Mesaj bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Mesajı sadece alıcı veya gönderen görebilir
            if (mesaj.AliciId != kullaniciId && mesaj.GondericiId != kullaniciId)
            {
                TempData["ErrorMessage"] = "Bu mesaja erişim yetkiniz yok.";
                return RedirectToAction(nameof(Index));
            }

            // Mesajı okundu işaretle (eğer alıcı ise)
            if (mesaj.AliciId == kullaniciId && !mesaj.OkunduMu)
            {
                _mesajService.MesajiOkunduIsaretle(id);
                
                // Mesaj okunduğunda SignalR ile mesaj sayısını güncelle
                var okunmamisSayisi = _mesajService.GetOkunmamisMesajSayisi(kullaniciId);
                _hubContext.Clients.Group($"user_{kullaniciId}").SendAsync("UpdateMessageCount", okunmamisSayisi);
            }

            return View(mesaj);
        }

        /// <summary>
        /// Mesajı sil
        /// </summary>
        [HttpPost]
        public IActionResult Sil([FromBody] int id)
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                return Json(new { success = false, message = "Kullanıcı bilgisi bulunamadı." });
            }

            var mesaj = _mesajService.GetById(id);
            if (mesaj == null)
            {
                return Json(new { success = false, message = "Mesaj bulunamadı." });
            }

            // Mesajı sadece alıcı veya gönderen silebilir
            if (mesaj.AliciId != kullaniciId && mesaj.GondericiId != kullaniciId)
            {
                return Json(new { success = false, message = "Bu mesajı silme yetkiniz yok." });
            }

            // Hangi taraftan silindiğini işaretle
            if (mesaj.GondericiId == kullaniciId)
            {
                mesaj.GondericiTarafindanSilindiMi = true;
            }
            else if (mesaj.AliciId == kullaniciId)
            {
                mesaj.AliciTarafindanSilindiMi = true;
            }

            // Her iki taraf da silmişse tamamen sil
            if (mesaj.GondericiTarafindanSilindiMi && mesaj.AliciTarafindanSilindiMi)
            {
                mesaj.SilindiMi = true;
            }

            _mesajService.Update(mesaj);

            return Json(new { success = true, message = "Mesaj silindi." });
        }

        /// <summary>
        /// Okunmamış mesaj sayısını döndür (AJAX)
        /// </summary>
        [HttpGet]
        public IActionResult GetOkunmamisSayisi()
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                return Json(new { count = 0 });
            }

            var sayi = _mesajService.GetOkunmamisMesajSayisi(kullaniciId);
            return Json(new { count = sayi });
        }
    }
}

