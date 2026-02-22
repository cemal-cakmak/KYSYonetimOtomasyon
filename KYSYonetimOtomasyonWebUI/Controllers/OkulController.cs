using KYSYonetim.DtoLayer.Dtos.Okul;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class OkulController : BaseController
    {
        private readonly IOkulService _okulService;
        private readonly IIlceService _ilceService;
        private readonly IBasvuruService _basvuruService;
        private readonly IIcTetkikGorevlisiService _icTetkikGorevlisiService;
        private readonly IIcTetkikGorevlisiAtamaService _icTetkikGorevlisiAtamaService;
        private readonly IKullaniciService _kullaniciService;
        private readonly ISistemLogService _sistemLogService;
        private readonly ILogger<OkulController> _logger;

        public OkulController(
            IOkulService okulService, 
            IIlceService ilceService, 
            IBasvuruService basvuruService,
            IIcTetkikGorevlisiService icTetkikGorevlisiService,
            IIcTetkikGorevlisiAtamaService icTetkikGorevlisiAtamaService,
            IKullaniciService kullaniciService,
            ISistemLogService sistemLogService,
            ILogger<OkulController> logger)
        {
            _okulService = okulService;
            _ilceService = ilceService;
            _basvuruService = basvuruService;
            _icTetkikGorevlisiService = icTetkikGorevlisiService;
            _icTetkikGorevlisiAtamaService = icTetkikGorevlisiAtamaService;
            _kullaniciService = kullaniciService;
            _sistemLogService = sistemLogService;
            _logger = logger;
        }

        public IActionResult Index(int page = 1, int pageSize = 10)
        {
            var rol = GetRol();
            List<Okul> okullar;

            // Okul yetkilisi sadece kendi okulunu görsün
            if (IsOkulYetkilisi())
            {
                var okulId = GetOkulId();
                if (!okulId.HasValue)
                {
                    SetErrorMessage("Okul bilginiz bulunamadı. Lütfen yönetici ile iletişime geçin.");
                    return RedirectToAction("Index", "Home");
                }

                var okul = _okulService.GetByIdWithIlce(okulId.Value);
                okullar = okul != null ? new List<Okul> { okul } : new List<Okul>();
            }
            else
            {
                // Admin tüm okulları görsün
                okullar = _okulService.GetAllWithIlce();
            }

            var totalCount = okullar.Count;
            var pagedItems = okullar
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OkulGetDto
                {
                    OkulId = o.OkulId,
                    OkulAdi = o.OkulAdi,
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

            var pagedResult = new Models.PagedResult<OkulGetDto>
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
            // Sadece Admin okul ekleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Ilceler = _ilceService.GetAll().Where(i => i.AktifMi).OrderBy(i => i.IlceAdi).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(OkulCreateDto dto)
        {
            // Sadece Admin okul ekleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Ilceler = _ilceService.GetAll().Where(i => i.AktifMi).OrderBy(i => i.IlceAdi).ToList();
                return View(dto);
            }

            var okul = new Okul
            {
                OkulAdi = dto.OkulAdi,
                KurumKodu = dto.KurumKodu,
                IlceId = dto.IlceId,
                Adres = dto.Adres,
                Telefon = dto.Telefon,
                Email = dto.Email,
                CalisanSayisi = dto.CalisanSayisi,
                MudurAdi = dto.MudurAdi,
                MudurSoyadi = dto.MudurSoyadi,
                KysTemsilcisi = dto.KysTemsilcisi,
                OlusturmaTarihi = DateTime.Now,
                Durum = true
            };

            _okulService.Add(okul);
            TempData["SuccessMessage"] = "Okul başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var okul = _okulService.GetByIdWithIlce(id);
            if (okul == null)
                return NotFound();

            // Okul yetkilisi sadece kendi okulunu düzenleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int kullaniciOkulId) || kullaniciOkulId != okul.OkulId)
                {
                    TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var dto = new OkulUpdateDto
            {
                OkulId = okul.OkulId,
                OkulAdi = okul.OkulAdi,
                KurumKodu = okul.KurumKodu,
                IlceId = okul.IlceId,
                Adres = okul.Adres,
                Telefon = okul.Telefon,
                Email = okul.Email,
                CalisanSayisi = okul.CalisanSayisi,
                MudurAdi = okul.MudurAdi,
                MudurSoyadi = okul.MudurSoyadi,
                KysTemsilcisi = okul.KysTemsilcisi,
                Durum = okul.Durum
            };

            ViewBag.Ilceler = _ilceService.GetAll().Where(i => i.AktifMi).OrderBy(i => i.IlceAdi).ToList();
            return View(dto);
        }

        [HttpPost]
        public IActionResult Edit(OkulUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Ilceler = _ilceService.GetAll().Where(i => i.AktifMi).OrderBy(i => i.IlceAdi).ToList();
                return View(dto);
            }

            var okul = _okulService.GetById(dto.OkulId);
            if (okul == null)
                return NotFound();

            okul.OkulAdi = dto.OkulAdi;
            okul.KurumKodu = dto.KurumKodu;
            okul.IlceId = dto.IlceId;
            okul.Adres = dto.Adres;
            okul.Telefon = dto.Telefon;
            okul.Email = dto.Email;
            okul.CalisanSayisi = dto.CalisanSayisi;
            okul.MudurAdi = dto.MudurAdi;
            okul.MudurSoyadi = dto.MudurSoyadi;
            okul.KysTemsilcisi = dto.KysTemsilcisi;
            okul.Durum = dto.Durum;

            _okulService.Update(okul);
            TempData["SuccessMessage"] = "Okul başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // Okul yetkilisi okul silemez
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol == Roles.OkulYetkilisi)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            var okul = _okulService.GetById(id);
            if (okul == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Okula bağlı kullanıcıları kontrol et (SetNull ile otomatik NULL olacak)
            var bagliKullanicilar = _kullaniciService.GetByOkulId(id);
            if (bagliKullanicilar != null && bagliKullanicilar.Any())
            {
                // Kullanıcıların OkulId'si SetNull constraint ile otomatik NULL olacak
                // Sistem loguna kaydet
                var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
                if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
                {
                    _sistemLogService.AddLog(
                        kullaniciId,
                        "OkulSil",
                        $"Okul silindi: {okul.OkulAdi} (Bağlı {bagliKullanicilar.Count} kullanıcının OkulId'si otomatik NULL yapıldı)",
                        $"Okul ID: {id}",
                        "Okul",
                        "Okul",
                        id
                    );
                }
            }

            // NOT: Başvuru, Dokuman, DokumanSablonOkul, OtomatikAlan, IcTetkikGorevlisiAtama
            // kayıtları Cascade delete ile otomatik silinecek, manuel kontrol gerekmez

            try
            {
                _okulService.Delete(okul);
                
                // Silme işleminin başarılı olduğunu doğrula
                var silinenOkul = _okulService.GetById(id);
                if (silinenOkul != null)
                {
                    _logger.LogWarning("Okul silme işlemi başarısız: Okul hala veritabanında mevcut. Okul ID: {OkulId}", id);
                    TempData["ErrorMessage"] = "Okul silinemedi: Veritabanı hatası. Lütfen log dosyasını kontrol edin.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Okul başarıyla silindi." + 
                        (bagliKullanicilar != null && bagliKullanicilar.Any() 
                            ? $" ({bagliKullanicilar.Count} kullanıcının okul bağlantısı kaldırıldı.)" 
                            : "");
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "Okul silinirken SQL hatası oluştu. Okul ID: {OkulId}, Hata Numarası: {Number}, Hata: {Message}", id, sqlEx.Number, sqlEx.Message);
                
                // Foreign key constraint hatası kontrolü
                if (sqlEx.Number == 547) // Foreign key constraint violation
                {
                    TempData["ErrorMessage"] = $"Okul silinemedi: Bu okula bağlı kayıtlar bulunmaktadır. Lütfen SQL script'i çalıştırdığınızdan emin olun. Hata: {sqlEx.Message}";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Okul silinirken veritabanı hatası oluştu (Hata No: {sqlEx.Number}): {sqlEx.Message}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Okul silinirken hata oluştu. Okul ID: {OkulId}, Hata: {Message}, StackTrace: {StackTrace}", id, ex.Message, ex.StackTrace);
                TempData["ErrorMessage"] = $"Okul silinirken bir hata oluştu: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Detail(int id)
        {
            var okul = _okulService.GetByIdWithIlce(id);
            if (okul == null)
                return NotFound();

            // Okul yetkilisi sadece kendi okulunu görebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int kullaniciOkulId) || kullaniciOkulId != okul.OkulId)
                {
                    TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                    return RedirectToAction(nameof(Index));
                }
            }

            // Okul başvurularını getir
            var basvurular = _basvuruService.GetAll().Where(b => b.OkulId == id).ToList();
            
            // İstatistikler
            var toplamBasvuru = basvurular.Count;
            var onaylananBasvuru = basvurular.Count(b => b.Durum == "Onaylandı");
            var bekleyenBasvuru = basvurular.Count(b => b.Durum == "Beklemede");
            var reddedilenBasvuru = basvurular.Count(b => b.Durum == "Reddedildi");

            // İç tetkik görevlisi atamalarını getir
            var atamalar = _icTetkikGorevlisiAtamaService.GetByOkulId(id);
            var aktifAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(id);

            ViewBag.Basvurular = basvurular;
            ViewBag.ToplamBasvuru = toplamBasvuru;
            ViewBag.OnaylananBasvuru = onaylananBasvuru;
            ViewBag.BekleyenBasvuru = bekleyenBasvuru;
            ViewBag.ReddedilenBasvuru = reddedilenBasvuru;
            ViewBag.Atamalar = atamalar;
            ViewBag.AktifAtama = aktifAtama;

            var dto = new OkulGetDto
            {
                OkulId = okul.OkulId,
                OkulAdi = okul.OkulAdi,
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
            };
            return View(dto);
        }

        /// <summary>
        /// İç Tetkik Görevlisi Atama Sayfası
        /// </summary>
        [HttpGet]
        public IActionResult IcTetkikGorevlisiAtama(int okulId)
        {
            // Sadece Admin atama yapabilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Detail), new { id = okulId });
            }

            var okul = _okulService.GetById(okulId);
            if (okul == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Aktif iç tetkik görevlilerini getir
            var gorevliler = _icTetkikGorevlisiService.GetActiveGorevliler()
                .OrderBy(g => g.Ad)
                .ThenBy(g => g.Soyad)
                .ToList();

            // Mevcut atamayı getir
            var mevcutAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(okulId);

            var okulDto = new OkulGetDto
            {
                OkulId = okul.OkulId,
                OkulAdi = okul.OkulAdi,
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
            };
            ViewBag.Okul = okulDto;
            ViewBag.Gorevliler = gorevliler;
            ViewBag.MevcutAtama = mevcutAtama;

            return View();
        }

        /// <summary>
        /// İç Tetkik Görevlisi Atama İşlemi
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IcTetkikGorevlisiAtama(int okulId, int icTetkikGorevlisiId, string? aciklama, DateTime? bitisTarihi)
        {
            // Sadece Admin atama yapabilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Detail), new { id = okulId });
            }

            var okul = _okulService.GetById(okulId);
            if (okul == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var gorevlisi = _icTetkikGorevlisiService.GetById(icTetkikGorevlisiId);
            if (gorevlisi == null)
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bulunamadı.";
                return RedirectToAction(nameof(Detail), new { id = okulId });
            }

            // Mevcut aktif atamayı kontrol et ve kapat
            var mevcutAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(okulId);
            if (mevcutAtama != null)
            {
                // Eğer aynı görevli atanıyorsa, sadece güncelle
                if (mevcutAtama.IcTetkikGorevlisiId == icTetkikGorevlisiId)
                {
                    mevcutAtama.Aciklama = aciklama;
                    mevcutAtama.BitisTarihi = bitisTarihi;
                    mevcutAtama.GuncellemeTarihi = DateTime.Now;
                    _icTetkikGorevlisiAtamaService.Update(mevcutAtama);
                }
                else
                {
                    // Eski atamayı kapat
                    mevcutAtama.Durum = "Tamamlandi";
                    mevcutAtama.BitisTarihi = DateTime.Now;
                    mevcutAtama.GuncellemeTarihi = DateTime.Now;
                    _icTetkikGorevlisiAtamaService.Update(mevcutAtama);

                    // Yeni atama oluştur
                    var yeniAtama = new IcTetkikGorevlisiAtama
                    {
                        OkulId = okulId,
                        IcTetkikGorevlisiId = icTetkikGorevlisiId,
                        AtamaTarihi = DateTime.Now,
                        BitisTarihi = bitisTarihi,
                        Durum = "Aktif",
                        Aciklama = aciklama
                    };

                    var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
                    if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
                    {
                        yeniAtama.AtayanKullaniciId = kullaniciId;
                    }

                    _icTetkikGorevlisiAtamaService.Add(yeniAtama);
                }
            }
            else
            {
                // Yeni atama oluştur
                var yeniAtama = new IcTetkikGorevlisiAtama
                {
                    OkulId = okulId,
                    IcTetkikGorevlisiId = icTetkikGorevlisiId,
                    AtamaTarihi = DateTime.Now,
                    BitisTarihi = bitisTarihi,
                    Durum = "Aktif",
                    Aciklama = aciklama
                };

                var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
                if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
                {
                    yeniAtama.AtayanKullaniciId = kullaniciId;
                }

                _icTetkikGorevlisiAtamaService.Add(yeniAtama);
            }

            // Sistem loguna kaydet
            var logKullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (!string.IsNullOrEmpty(logKullaniciIdStr) && int.TryParse(logKullaniciIdStr, out int logKullaniciId))
            {
                _sistemLogService.AddLog(
                    logKullaniciId,
                    "IcTetkikGorevlisiAtama",
                    $"İç tetkik görevlisi atandı: {gorevlisi.Ad} {gorevlisi.Soyad} - {okul.OkulAdi}",
                    aciklama ?? "İç tetkik görevlisi atandı.",
                    "Okul",
                    "IcTetkikGorevlisiAtama",
                    okulId
                );
            }

            TempData["SuccessMessage"] = "İç tetkik görevlisi başarıyla atandı.";
            return RedirectToAction(nameof(Detail), new { id = okulId });
        }

        /// <summary>
        /// İç Tetkik Görevlisi Atamasını İptal Et
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IcTetkikGorevlisiAtamaIptal(int okulId, int atamaId)
        {
            // Sadece Admin atama iptal edebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Detail), new { id = okulId });
            }

            var atama = _icTetkikGorevlisiAtamaService.GetById(atamaId);
            if (atama == null || atama.OkulId != okulId)
            {
                TempData["ErrorMessage"] = "Atama bulunamadı.";
                return RedirectToAction(nameof(Detail), new { id = okulId });
            }

            atama.Durum = "Iptal";
            atama.BitisTarihi = DateTime.Now;
            atama.GuncellemeTarihi = DateTime.Now;
            _icTetkikGorevlisiAtamaService.Update(atama);

            // Sistem loguna kaydet
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                _sistemLogService.AddLog(
                    kullaniciId,
                    "IcTetkikGorevlisiAtamaIptal",
                    $"İç tetkik görevlisi ataması iptal edildi: {atama.IcTetkikGorevlisi?.Ad} {atama.IcTetkikGorevlisi?.Soyad} - {atama.Okul?.OkulAdi}",
                    "Atama iptal edildi.",
                    "Okul",
                    "IcTetkikGorevlisiAtama",
                    okulId
                );
            }

            TempData["SuccessMessage"] = "Atama başarıyla iptal edildi.";
            return RedirectToAction(nameof(Detail), new { id = okulId });
        }
    }
}

