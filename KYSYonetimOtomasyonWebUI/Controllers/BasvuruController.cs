using KYSYonetim.DtoLayer.Dtos.Basvuru;
using KYSYonetim.DtoLayer.Dtos.Okul;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using KYSYonetimOtomasyonWebUI.Hubs;
using System.Linq;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class BasvuruController : BaseController
    {
        private readonly IBasvuruService _basvuruService;
        private readonly IOkulService _okulService;
        private readonly IBasvuruDurumLogService _durumLogService;
        private readonly IBildirimService _bildirimService;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IKullaniciService _kullaniciService;

        public BasvuruController(IBasvuruService basvuruService, IOkulService okulService, IBasvuruDurumLogService durumLogService, IBildirimService bildirimService, IHubContext<NotificationHub> hubContext, IKullaniciService kullaniciService)
        {
            _basvuruService = basvuruService;
            _okulService = okulService;
            _durumLogService = durumLogService;
            _bildirimService = bildirimService;
            _hubContext = hubContext;
            _kullaniciService = kullaniciService;
        }

        public IActionResult Index(int page = 1, int pageSize = 10)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            List<Basvuru> basvurular;

            // Okul yetkilisi sadece kendi okulunun başvurularını görsün
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilginiz bulunamadı. Lütfen yönetici ile iletişime geçin.";
                    return RedirectToAction("Index", "Home");
                }

                basvurular = _basvuruService.GetAll().Where(b => b.OkulId == okulId).ToList();
            }
            else
            {
                // Admin tüm başvuruları görsün
                basvurular = _basvuruService.GetAll();
            }

            var totalCount = basvurular.Count;
            var pagedItems = basvurular
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BasvuruGetDto
                {
                    BasvuruId = b.BasvuruId,
                    OkulId = b.OkulId,
                    BasvuruNo = b.BasvuruNo,
                    BasvuruTarihi = b.BasvuruTarihi,
                    Durum = b.Durum,
                    Notlar = b.Notlar
                }).ToList();

            var pagedResult = new Models.PagedResult<BasvuruGetDto>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            ViewBag.PageSize = pageSize;
            return View(pagedResult);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            List<Okul> okullar;

            // Okul yetkilisi sadece kendi okulunu seçebilir
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilginiz bulunamadı. Lütfen yönetici ile iletişime geçin.";
                    return RedirectToAction("Index", "Home");
                }

                var okul = _okulService.GetById(okulId);
                okullar = okul != null ? new List<Okul> { okul } : new List<Okul>();
            }
            else
            {
                okullar = _okulService.GetAll();
            }

            ViewBag.Okullar = okullar.Select(o => new OkulGetDto
            {
                OkulId = o.OkulId,
                OkulAdi = o.OkulAdi ?? string.Empty,
                Adres = o.Adres,
                Telefon = o.Telefon,
                Email = o.Email,
                CalisanSayisi = o.CalisanSayisi,
                MudurAdi = o.MudurAdi,
                MudurSoyadi = o.MudurSoyadi,
                KurumKodu = o.KurumKodu,
                IlceId = o.IlceId,
                IlceAdi = o.Ilce?.IlceAdi,
                OlusturmaTarihi = o.OlusturmaTarihi,
                Durum = o.Durum
            }).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(BasvuruCreateDto dto)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            
            // Okul yetkilisi sadece kendi okulu için başvuru oluşturabilir
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int okulId) || dto.OkulId != okulId)
                {
                    TempData["ErrorMessage"] = "Sadece kendi okulunuz için başvuru oluşturabilirsiniz.";
                    return RedirectToAction(nameof(Index));
                }
            }

            if (!ModelState.IsValid)
            {
                List<Okul> okullar;
                if (rol == Roles.OkulYetkilisi)
                {
                    var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                    if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int okulId))
                    {
                        okullar = new List<Okul>();
                    }
                    else
                    {
                        var okul = _okulService.GetById(okulId);
                        okullar = okul != null ? new List<Okul> { okul } : new List<Okul>();
                    }
                }
                else
                {
                    okullar = _okulService.GetAll();
                }
                ViewBag.Okullar = okullar.Select(o => new OkulGetDto
                {
                    OkulId = o.OkulId,
                    OkulAdi = o.OkulAdi ?? string.Empty,
                    Adres = o.Adres,
                    Telefon = o.Telefon,
                    Email = o.Email,
                    CalisanSayisi = o.CalisanSayisi,
                    MudurAdi = o.MudurAdi,
                    MudurSoyadi = o.MudurSoyadi,
                    KurumKodu = o.KurumKodu,
                    IlceId = o.IlceId,
                    IlceAdi = o.Ilce?.IlceAdi,
                    OlusturmaTarihi = o.OlusturmaTarihi,
                    Durum = o.Durum
                }).ToList();
                return View(dto);
            }

            var basvuru = new Basvuru
            {
                OkulId = dto.OkulId,
                BasvuruNo = dto.BasvuruNo,
                BasvuruTarihi = DateTime.Now,
                Durum = dto.Durum,
                Notlar = dto.Notlar
            };

            _basvuruService.Add(basvuru);
            TempData["SuccessMessage"] = "Başvuru başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var basvuru = _basvuruService.GetById(id);
            if (basvuru == null)
                return NotFound();

            var okullarEdit = _okulService.GetAll();
            ViewBag.Okullar = okullarEdit.Select(o => new OkulGetDto
            {
                OkulId = o.OkulId,
                OkulAdi = o.OkulAdi ?? string.Empty,
                Adres = o.Adres,
                Telefon = o.Telefon,
                Email = o.Email,
                CalisanSayisi = o.CalisanSayisi,
                MudurAdi = o.MudurAdi,
                MudurSoyadi = o.MudurSoyadi,
                KurumKodu = o.KurumKodu,
                IlceId = o.IlceId,
                IlceAdi = o.Ilce?.IlceAdi,
                OlusturmaTarihi = o.OlusturmaTarihi,
                Durum = o.Durum
            }).ToList();

            var dto = new BasvuruUpdateDto
            {
                BasvuruId = basvuru.BasvuruId,
                OkulId = basvuru.OkulId,
                BasvuruNo = basvuru.BasvuruNo,
                Durum = basvuru.Durum,
                Notlar = basvuru.Notlar
            };

            return View(dto);
        }

        [HttpPost]
        public IActionResult Edit(BasvuruUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var okullarPost = _okulService.GetAll();
                ViewBag.Okullar = okullarPost.Select(o => new OkulGetDto
                {
                    OkulId = o.OkulId,
                    OkulAdi = o.OkulAdi ?? string.Empty,
                    Adres = o.Adres,
                    Telefon = o.Telefon,
                    Email = o.Email,
                    CalisanSayisi = o.CalisanSayisi,
                    MudurAdi = o.MudurAdi,
                    MudurSoyadi = o.MudurSoyadi,
                    KurumKodu = o.KurumKodu,
                    IlceId = o.IlceId,
                    IlceAdi = o.Ilce?.IlceAdi,
                    OlusturmaTarihi = o.OlusturmaTarihi,
                    Durum = o.Durum
                }).ToList();
                return View(dto);
            }

            var basvuru = _basvuruService.GetById(dto.BasvuruId);
            if (basvuru == null)
                return NotFound();

            basvuru.OkulId = dto.OkulId;
            basvuru.BasvuruNo = dto.BasvuruNo;
            basvuru.Durum = dto.Durum;
            basvuru.Notlar = dto.Notlar;

            _basvuruService.Update(basvuru);
            TempData["SuccessMessage"] = "Başvuru başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Detail(int id)
        {
            var basvuru = _basvuruService.GetById(id);
            if (basvuru == null)
                return NotFound();

            // Okul yetkilisi sadece kendi okulunun başvurularını görebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int okulId) || basvuru.OkulId != okulId)
                {
                    TempData["ErrorMessage"] = "Bu başvuruyu görüntüleme yetkiniz bulunmamaktadır.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var okul = _okulService.GetById(basvuru.OkulId);
            var durumLoglar = _durumLogService.GetAll().Where(l => l.BasvuruId == id).OrderByDescending(l => l.DegisiklikTarihi).ToList();

            ViewBag.Okul = okul != null ? new OkulGetDto
            {
                OkulId = okul.OkulId,
                OkulAdi = okul.OkulAdi ?? string.Empty,
                Adres = okul.Adres,
                Telefon = okul.Telefon,
                Email = okul.Email,
                CalisanSayisi = okul.CalisanSayisi,
                MudurAdi = okul.MudurAdi,
                MudurSoyadi = okul.MudurSoyadi,
                KurumKodu = okul.KurumKodu,
                IlceId = okul.IlceId,
                IlceAdi = okul.Ilce?.IlceAdi,
                OlusturmaTarihi = okul.OlusturmaTarihi,
                Durum = okul.Durum
            } : null;
            ViewBag.DurumLoglar = durumLoglar.Select(l => new BasvuruDurumLogGetDto
            {
                LogId = l.LogId,
                BasvuruId = l.BasvuruId,
                EskiDurum = l.EskiDurum,
                YeniDurum = l.YeniDurum,
                DegisiklikTarihi = l.DegisiklikTarihi,
                Kullanici = l.Kullanici,
                Aciklama = l.Aciklama
            }).ToList();

            var dto = new BasvuruGetDto
            {
                BasvuruId = basvuru.BasvuruId,
                OkulId = basvuru.OkulId,
                BasvuruNo = basvuru.BasvuruNo,
                BasvuruTarihi = basvuru.BasvuruTarihi,
                Durum = basvuru.Durum,
                Notlar = basvuru.Notlar
            };

            return View(dto);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string yeniDurum, string aciklama)
        {
            var basvuru = _basvuruService.GetById(id);
            if (basvuru == null)
                return NotFound();

            var eskiDurum = basvuru.Durum;
            basvuru.Durum = yeniDurum;
            _basvuruService.Update(basvuru);

            // Durum değişikliğini logla
            var log = new BasvuruDurumLog
            {
                BasvuruId = id,
                EskiDurum = eskiDurum,
                YeniDurum = yeniDurum,
                DegisiklikTarihi = DateTime.Now,
                Kullanici = "Admin", // TODO: Gerçek kullanıcı adı
                Aciklama = aciklama
            };
            _durumLogService.Add(log);

            // Bildirim gönder
            var okul = _okulService.GetById(basvuru.OkulId);
            if (okul != null)
            {
                // Okul yetkilisine bildirim gönder
                var okulYetkilisi = _kullaniciService.GetAll()
                    .FirstOrDefault(k => k.OkulId == basvuru.OkulId && k.Rol == Roles.OkulYetkilisi && k.AktifMi);

                if (okulYetkilisi != null)
                {
                    var bildirimMesaji = $"Başvurunuz (No: {basvuru.BasvuruNo ?? basvuru.BasvuruId.ToString()}) durumu '{yeniDurum}' olarak güncellendi.";
                    if (!string.IsNullOrEmpty(aciklama))
                    {
                        bildirimMesaji += $" Açıklama: {aciklama}";
                    }

                    var bildirimTipi = yeniDurum == "Onaylandı" ? "Başarı" : yeniDurum == "Reddedildi" ? "Uyarı" : "Bilgi";
                    
                    _bildirimService.SendNotification(
                        okulYetkilisi.KullaniciId,
                        $"Başvuru Durum Güncellemesi",
                        bildirimMesaji,
                        bildirimTipi,
                        $"/Basvuru/Detail/{basvuru.BasvuruId}"
                    );

                    // SignalR ile gerçek zamanlı bildirim gönder
                    _hubContext.Clients.Group($"user_{okulYetkilisi.KullaniciId}").SendAsync("ReceiveNotification", new
                    {
                        baslik = "Başvuru Durum Güncellemesi",
                        mesaj = bildirimMesaji,
                        tip = bildirimTipi,
                        link = $"/Basvuru/Detail/{basvuru.BasvuruId}"
                    });

                    // Okunmamış sayıyı güncelle
                    var unreadCount = _bildirimService.GetUnreadCountByKullaniciId(okulYetkilisi.KullaniciId);
                    _hubContext.Clients.Group($"user_{okulYetkilisi.KullaniciId}").SendAsync("UpdateNotificationCount", unreadCount);
                }
            }

            TempData["SuccessMessage"] = $"Başvuru durumu '{yeniDurum}' olarak güncellendi.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        [HttpPost]
        public IActionResult UpdateNotes(int id, string notlar)
        {
            var basvuru = _basvuruService.GetById(id);
            if (basvuru == null)
                return NotFound();

            basvuru.Notlar = notlar;
            _basvuruService.Update(basvuru);

            TempData["SuccessMessage"] = "Notlar başarıyla güncellendi.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var basvuru = _basvuruService.GetById(id);
            if (basvuru == null)
                return NotFound();

            _basvuruService.Delete(basvuru);
            TempData["SuccessMessage"] = "Başvuru başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}

