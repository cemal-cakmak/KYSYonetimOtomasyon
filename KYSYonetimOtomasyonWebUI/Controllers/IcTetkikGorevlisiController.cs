using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class IcTetkikGorevlisiController : BaseController
    {
        private readonly IIcTetkikGorevlisiService _gorevlisiService;
        private readonly IIcTetkikBelgesiService _belgeService;
        private readonly ISistemLogService _sistemLogService;

        public IcTetkikGorevlisiController(
            IIcTetkikGorevlisiService gorevlisiService,
            IIcTetkikBelgesiService belgeService,
            ISistemLogService sistemLogService)
        {
            _gorevlisiService = gorevlisiService;
            _belgeService = belgeService;
            _sistemLogService = sistemLogService;
        }

        public IActionResult Index(int page = 1, int pageSize = 10)
        {
            // Sadece Admin iç tetkik görevlisi yönetimi yapabilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var gorevliler = _gorevlisiService.GetAllWithBelgeler();
            var totalCount = gorevliler.Count;
            var pagedItems = gorevliler
                .OrderByDescending(g => g.OlusturmaTarihi)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagedResult = new Models.PagedResult<IcTetkikGorevlisi>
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
            // Sadece Admin iç tetkik görevlisi ekleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Belgeler = _belgeService.GetActiveBelgeler();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IcTetkikGorevlisi gorevlisi, string sifre, string sifreTekrar, int[] seciliBelgeler, string[] belgeNo, DateTime?[] belgeTarihi, string[] belgeVerenKurum, string[] belgeNotlar)
        {
            // Sadece Admin iç tetkik görevlisi ekleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            // Ad, Soyad, Email, Şifre zorunlu kontrolü
            if (string.IsNullOrWhiteSpace(gorevlisi.Ad))
            {
                ModelState.AddModelError("Ad", "Ad alanı zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(gorevlisi.Soyad))
            {
                ModelState.AddModelError("Soyad", "Soyad alanı zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(gorevlisi.Email))
            {
                ModelState.AddModelError("Email", "Email alanı zorunludur.");
            }

            // Şifre kontrolü
            if (string.IsNullOrWhiteSpace(sifre))
            {
                ModelState.AddModelError("sifre", "Şifre alanı zorunludur.");
            }
            else if (sifre != sifreTekrar)
            {
                ModelState.AddModelError("sifreTekrar", "Şifreler eşleşmiyor.");
            }
            else if (sifre.Length < 6)
            {
                ModelState.AddModelError("sifre", "Şifre en az 6 karakter olmalıdır.");
            }

            // Aynı email ile kayıtlı görevli var mı kontrol et
            var mevcutGorevli = _gorevlisiService.GetAll()
                .FirstOrDefault(g => g.Email != null && g.Email.ToLower() == gorevlisi.Email.ToLower());
            if (mevcutGorevli != null)
            {
                ModelState.AddModelError("Email", "Bu email adresi ile kayıtlı bir iç tetkik görevlisi zaten mevcut.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Belgeler = _belgeService.GetActiveBelgeler();
                return View(gorevlisi);
            }

            // Belgeleri gorevlisi entity'sine ekle
            if (seciliBelgeler != null && seciliBelgeler.Length > 0)
            {
                for (int i = 0; i < seciliBelgeler.Length; i++)
                {
                    var belge = new IcTetkikGorevlisiBelge
                    {
                        BelgeId = seciliBelgeler[i],
                        BelgeNo = i < belgeNo.Length ? belgeNo[i] : null,
                        BelgeTarihi = i < belgeTarihi.Length ? belgeTarihi[i] : null,
                        BelgeVerenKurum = i < belgeVerenKurum.Length ? belgeVerenKurum[i] : null,
                        Notlar = i < belgeNotlar.Length ? belgeNotlar[i] : null,
                        OlusturmaTarihi = DateTime.Now
                    };
                    gorevlisi.IcTetkikGorevlisiBelgeler.Add(belge);
                }
            }

            // Şifreyi kaydet (hashleme yok - direkt kaydet)
            gorevlisi.Sifre = sifre;

            // İç tetkik görevlisini kaydet (belgelerle birlikte)
            _gorevlisiService.Add(gorevlisi);

            // Sistem loguna kaydet
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                _sistemLogService.AddLog(
                    kullaniciId,
                    "IcTetkikGorevlisiEkle",
                    $"İç tetkik görevlisi eklendi: {gorevlisi.Ad} {gorevlisi.Soyad}",
                    $"Email: {gorevlisi.Email}",
                    Roles.IcTetkikGorevlisi,
                    Roles.IcTetkikGorevlisi,
                    gorevlisi.IcTetkikGorevlisiId
                );
            }

            TempData["SuccessMessage"] = "İç tetkik görevlisi başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Sadece Admin iç tetkik görevlisi düzenleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            var gorevlisi = _gorevlisiService.GetByIdWithBelgeler(id);
            if (gorevlisi == null)
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Belgeler = _belgeService.GetActiveBelgeler();
            return View(gorevlisi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(IcTetkikGorevlisi gorevlisi, string sifre, string sifreTekrar, int[] seciliBelgeler, string[] belgeNo, DateTime?[] belgeTarihi, string[] belgeVerenKurum, string[] belgeNotlar)
        {
            // Sadece Admin iç tetkik görevlisi düzenleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            // Ad, Soyad, Email zorunlu kontrolü
            if (string.IsNullOrWhiteSpace(gorevlisi.Ad))
            {
                ModelState.AddModelError("Ad", "Ad alanı zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(gorevlisi.Soyad))
            {
                ModelState.AddModelError("Soyad", "Soyad alanı zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(gorevlisi.Email))
            {
                ModelState.AddModelError("Email", "Email alanı zorunludur.");
            }

            // Aynı email ile başka bir görevli var mı kontrol et (kendi kaydı hariç)
            if (!string.IsNullOrWhiteSpace(gorevlisi.Email))
            {
                var mevcutGorevli = _gorevlisiService.GetAll()
                    .FirstOrDefault(g => g.IcTetkikGorevlisiId != gorevlisi.IcTetkikGorevlisiId && 
                                         g.Email != null && g.Email.ToLower() == gorevlisi.Email.ToLower());
                if (mevcutGorevli != null)
                {
                    ModelState.AddModelError("Email", "Bu email adresi ile kayıtlı başka bir iç tetkik görevlisi mevcut.");
                }
            }

            // Şifre kontrolü (opsiyonel - sadece değiştirmek istiyorsa)
            if (!string.IsNullOrWhiteSpace(sifre))
            {
                if (sifre != sifreTekrar)
                {
                    ModelState.AddModelError("sifreTekrar", "Şifreler eşleşmiyor.");
                }
                else if (sifre.Length < 6)
                {
                    ModelState.AddModelError("sifre", "Şifre en az 6 karakter olmalıdır.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Belgeler = _belgeService.GetActiveBelgeler();
                return View(gorevlisi);
            }

            // Mevcut görevliyi al (track edilmiş entity)
            var mevcutGorevlisi = _gorevlisiService.GetById(gorevlisi.IcTetkikGorevlisiId);
            if (mevcutGorevlisi == null)
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Mevcut görevliyi güncelle (form'dan gelen değerlerle)
            mevcutGorevlisi.Ad = gorevlisi.Ad;
            mevcutGorevlisi.Soyad = gorevlisi.Soyad;
            mevcutGorevlisi.Email = gorevlisi.Email;
            mevcutGorevlisi.Telefon = gorevlisi.Telefon;
            mevcutGorevlisi.Adres = gorevlisi.Adres;
            mevcutGorevlisi.Unvan = gorevlisi.Unvan;
            mevcutGorevlisi.Notlar = gorevlisi.Notlar;
            mevcutGorevlisi.AktifMi = gorevlisi.AktifMi;

            // Şifre güncelleme (sadece yeni şifre girildiyse)
            if (!string.IsNullOrWhiteSpace(sifre))
            {
                mevcutGorevlisi.Sifre = sifre;
            }

            // Yeni belgeler listesini oluştur
            var belgeler = new List<IcTetkikGorevlisiBelge>();
            if (seciliBelgeler != null && seciliBelgeler.Length > 0)
            {
                for (int i = 0; i < seciliBelgeler.Length; i++)
                {
                    belgeler.Add(new IcTetkikGorevlisiBelge
                    {
                        IcTetkikGorevlisiId = mevcutGorevlisi.IcTetkikGorevlisiId,
                        BelgeId = seciliBelgeler[i],
                        BelgeNo = i < belgeNo.Length ? belgeNo[i] : null,
                        BelgeTarihi = i < belgeTarihi.Length ? belgeTarihi[i] : null,
                        BelgeVerenKurum = i < belgeVerenKurum.Length ? belgeVerenKurum[i] : null,
                        Notlar = i < belgeNotlar.Length ? belgeNotlar[i] : null,
                        OlusturmaTarihi = DateTime.Now
                    });
                }
            }

            _gorevlisiService.UpdateWithBelgeler(mevcutGorevlisi, belgeler);

            // Sistem loguna kaydet
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                _sistemLogService.AddLog(
                    kullaniciId,
                    "IcTetkikGorevlisiGuncelle",
                    $"İç tetkik görevlisi güncellendi: {gorevlisi.Ad} {gorevlisi.Soyad}",
                    $"ID: {gorevlisi.IcTetkikGorevlisiId}",
                    Roles.IcTetkikGorevlisi,
                    Roles.IcTetkikGorevlisi,
                    gorevlisi.IcTetkikGorevlisiId
                );
            }

            TempData["SuccessMessage"] = "İç tetkik görevlisi başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            // Sadece Admin iç tetkik görevlisi detaylarını görebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var gorevlisi = _gorevlisiService.GetByIdWithBelgeler(id);
            if (gorevlisi == null)
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(gorevlisi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            // Sadece Admin iç tetkik görevlisi silebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            var gorevlisi = _gorevlisiService.GetById(id);
            if (gorevlisi == null)
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            _gorevlisiService.Delete(gorevlisi);

            // Sistem loguna kaydet
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                _sistemLogService.AddLog(
                    kullaniciId,
                    "IcTetkikGorevlisiSil",
                    $"İç tetkik görevlisi silindi: {gorevlisi.Ad} {gorevlisi.Soyad}",
                    $"ID: {gorevlisi.IcTetkikGorevlisiId}",
                    Roles.IcTetkikGorevlisi,
                    Roles.IcTetkikGorevlisi,
                    gorevlisi.IcTetkikGorevlisiId
                );
            }

            TempData["SuccessMessage"] = "İç tetkik görevlisi başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}

