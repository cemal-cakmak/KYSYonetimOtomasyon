using KYSYonetim.DtoLayer.Dtos.Kullanici;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using KYSYonetimOtomasyonWebUI.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.Extensions.Logging;
using KYSYonetim.EntityLayer.Constants;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class KullaniciController : BaseController
    {
        private readonly IKullaniciService _kullaniciService;
        private readonly IOkulService _okulService;
        private readonly ISistemLogService _sistemLogService;
        private readonly IIcTetkikGorevlisiService _icTetkikGorevlisiService;
        private readonly ILogger<KullaniciController> _logger;

        public KullaniciController(
            IKullaniciService kullaniciService, 
            IOkulService okulService, 
            ISistemLogService sistemLogService,
            IIcTetkikGorevlisiService icTetkikGorevlisiService,
            ILogger<KullaniciController> logger)
        {
            _kullaniciService = kullaniciService;
            _okulService = okulService;
            _sistemLogService = sistemLogService;
            _icTetkikGorevlisiService = icTetkikGorevlisiService;
            _logger = logger;
        }

        public IActionResult Index(int page = 1, int pageSize = 10)
        {
            // Sadece Admin kullanıcı yönetimi yapabilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var kullanicilar = _kullaniciService.GetAllWithOkul();
            var totalCount = kullanicilar.Count;
            var pagedItems = kullanicilar
                .OrderByDescending(k => k.OlusturmaTarihi)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(k => new KullaniciGetDto
                {
                    KullaniciId = k.KullaniciId,
                    KullaniciAdi = k.KullaniciAdi,
                    Email = k.Email,
                    Rol = k.Rol,
                    Ad = k.Ad,
                    Soyad = k.Soyad,
                    OkulId = k.OkulId,
                    OkulAdi = k.Okul?.OkulAdi,
                    AktifMi = k.AktifMi,
                    OlusturmaTarihi = k.OlusturmaTarihi,
                    SonGirisTarihi = k.SonGirisTarihi
                }).ToList();

            var pagedResult = new Models.PagedResult<KullaniciGetDto>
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
            // Sadece Admin kullanıcı ekleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(KullaniciCreateDto dto)
        {
            // Sadece Admin kullanıcı ekleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }

            // Kullanıcı adı ve email kontrolü
            var existingKullanici = _kullaniciService.GetByKullaniciAdi(dto.KullaniciAdi);
            if (existingKullanici != null)
            {
                ModelState.AddModelError("KullaniciAdi", "Bu kullanıcı adı zaten kullanılıyor.");
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }

            var existingEmail = _kullaniciService.GetByEmail(dto.Email);
            if (existingEmail != null)
            {
                ModelState.AddModelError("Email", "Bu email adresi zaten kullanılıyor.");
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }

            // OkulYetkilisi için OkulId zorunlu
            if (dto.Rol == Roles.OkulYetkilisi && !dto.OkulId.HasValue)
            {
                ModelState.AddModelError("OkulId", "Okul yetkilisi için okul seçimi zorunludur.");
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }

            // Şifre tekrar kontrolü (DTO'da Compare attribute var ama manuel kontrol de yapıyoruz)
            if (dto.Sifre != dto.SifreTekrar)
            {
                ModelState.AddModelError("SifreTekrar", "Şifreler eşleşmiyor.");
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }

            // Şifre politikası kontrolü
            if (!SifrePolitikasiHelper.SifreGecerliMi(dto.Sifre, out string hataMesaji))
            {
                ModelState.AddModelError("Sifre", hataMesaji);
                ViewBag.SifreGereksinimleri = SifrePolitikasiHelper.SifreGereksinimleri();
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }

            var kullanici = new Kullanici
            {
                KullaniciAdi = dto.KullaniciAdi,
                Email = dto.Email,
                SifreHash = dto.Sifre, // Manager'da hashlenecek
                Rol = dto.Rol,
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                OkulId = dto.OkulId,
                AktifMi = dto.AktifMi,
                OlusturmaTarihi = DateTime.Now,
                IlkGirisMi = dto.Rol == Roles.OkulYetkilisi // OkulYetkilisi için ilk giriş bayrağı
            };

            try
            {
                _kullaniciService.Add(kullanici);
                _logger.LogInformation("Kullanıcı oluşturuldu. KullaniciId: {KullaniciId}, KullaniciAdi: {KullaniciAdi}, Rol: {Rol}", 
                    kullanici.KullaniciId, kullanici.KullaniciAdi, kullanici.Rol);
                TempData["SuccessMessage"] = "Kullanıcı başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı oluşturulurken hata. KullaniciAdi: {KullaniciAdi}", dto.KullaniciAdi);
                TempData["ErrorMessage"] = "Kullanıcı eklenirken bir hata oluştu. Lütfen tekrar deneyin.";
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Sadece Admin kullanıcı düzenleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            var kullanici = _kullaniciService.GetById(id);
            if (kullanici == null)
                return NotFound();

            var dto = new KullaniciUpdateDto
            {
                KullaniciId = kullanici.KullaniciId,
                KullaniciAdi = kullanici.KullaniciAdi,
                Email = kullanici.Email,
                Rol = kullanici.Rol,
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                OkulId = kullanici.OkulId,
                AktifMi = kullanici.AktifMi
            };

            ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
            return View(dto);
        }

        [HttpPost]
        public IActionResult Edit(KullaniciUpdateDto dto)
        {
            // Sadece Admin kullanıcı düzenleyebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }

            var existingKullanici = _kullaniciService.GetById(dto.KullaniciId);
            if (existingKullanici == null)
                return NotFound();

            // Kullanıcı adı kontrolü (kendisi hariç) - sadece kullanıcı adı değiştiyse kontrol et
            if (existingKullanici.KullaniciAdi != dto.KullaniciAdi)
            {
                var existingKullaniciAdi = _kullaniciService.GetByKullaniciAdi(dto.KullaniciAdi);
                if (existingKullaniciAdi != null && existingKullaniciAdi.KullaniciId != dto.KullaniciId)
                {
                    ModelState.AddModelError("KullaniciAdi", "Bu kullanıcı adı zaten kullanılıyor.");
                    ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                    return View(dto);
                }
            }

            // Email kontrolü (kendisi hariç) - sadece email değiştiyse kontrol et
            if (existingKullanici.Email != dto.Email)
            {
                var existingEmail = _kullaniciService.GetByEmail(dto.Email);
                if (existingEmail != null && existingEmail.KullaniciId != dto.KullaniciId)
                {
                    ModelState.AddModelError("Email", "Bu email adresi zaten kullanılıyor.");
                    ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                    return View(dto);
                }
            }

            // OkulYetkilisi için OkulId zorunlu
            if (dto.Rol == Roles.OkulYetkilisi && !dto.OkulId.HasValue)
            {
                ModelState.AddModelError("OkulId", "Okul yetkilisi için okul seçimi zorunludur.");
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }

            existingKullanici.KullaniciAdi = dto.KullaniciAdi;
            existingKullanici.Email = dto.Email;
            existingKullanici.Rol = dto.Rol;
            existingKullanici.Ad = dto.Ad;
            existingKullanici.Soyad = dto.Soyad;
            existingKullanici.OkulId = dto.OkulId;
            existingKullanici.AktifMi = dto.AktifMi;

            // Şifre değiştirilmişse güncelle
            // Şifre alanı boş veya sadece boşluk karakterlerinden oluşuyorsa güncelleme yapma
            if (!string.IsNullOrWhiteSpace(dto.Sifre))
            {
                // Şifre tekrar kontrolü
                if (dto.Sifre != dto.SifreTekrar)
                {
                    ModelState.AddModelError("SifreTekrar", "Şifreler eşleşmiyor.");
                    ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                    return View(dto);
                }

                // Şifre politikası kontrolü
                if (!SifrePolitikasiHelper.SifreGecerliMi(dto.Sifre, out string hataMesaji))
                {
                    ModelState.AddModelError("Sifre", hataMesaji);
                    ViewBag.SifreGereksinimleri = SifrePolitikasiHelper.SifreGereksinimleri();
                    ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                    return View(dto);
                }
                // Şifreyi direkt atama yap (trim yapma çünkü şifrelerde boşluk olabilir)
                existingKullanici.SifreHash = dto.Sifre;
            }
            // Şifre boşsa eski şifre korunur (değişiklik yapılmaz)

            try
            {
                _kullaniciService.Update(existingKullanici);
                _logger.LogInformation("Kullanıcı güncellendi. KullaniciId: {KullaniciId}, KullaniciAdi: {KullaniciAdi}", 
                    existingKullanici.KullaniciId, existingKullanici.KullaniciAdi);
                TempData["SuccessMessage"] = "Kullanıcı başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı güncellenirken hata. KullaniciId: {KullaniciId}", dto.KullaniciId);
                TempData["ErrorMessage"] = "Kullanıcı güncellenirken bir hata oluştu. Lütfen tekrar deneyin.";
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // Sadece Admin kullanıcı silebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            var kullanici = _kullaniciService.GetById(id);
            if (kullanici == null)
                return NotFound();

            // Kendi kullanıcısını silemez
            var currentKullaniciId = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (currentKullaniciId != null && int.TryParse(currentKullaniciId, out int currentId) && currentId == id)
            {
                TempData["ErrorMessage"] = "Kendi kullanıcınızı silemezsiniz.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var kullaniciAdi = kullanici.KullaniciAdi;
                _kullaniciService.Delete(kullanici);
                _logger.LogInformation("Kullanıcı silindi. KullaniciId: {KullaniciId}, KullaniciAdi: {KullaniciAdi}", 
                    id, kullaniciAdi);
                TempData["SuccessMessage"] = "Kullanıcı başarıyla silindi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kullanıcı silinirken hata. KullaniciId: {KullaniciId}", id);
                TempData["ErrorMessage"] = "Kullanıcı silinirken bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult Profil()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            
            // İç Tetkik Görevlisi için özel profil sayfası
            if (rol == Roles.IcTetkikGorevlisi)
            {
                var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
                if (string.IsNullOrEmpty(icTetkikGorevlisiIdStr) || !int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
                {
                    TempData["ErrorMessage"] = "İç tetkik görevlisi bilgisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }

                var gorevlisi = _icTetkikGorevlisiService.GetById(icTetkikGorevlisiId);
                if (gorevlisi == null)
                {
                    TempData["ErrorMessage"] = "İç tetkik görevlisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Gorevlisi = gorevlisi;
                return View("IcTetkikGorevlisiProfil");
            }

            // Normal kullanıcı için mevcut profil sayfası
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            var kullanici = _kullaniciService.GetById(kullaniciId);
            if (kullanici == null)
            {
                TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            var dto = new KullaniciUpdateDto
            {
                KullaniciId = kullanici.KullaniciId,
                KullaniciAdi = kullanici.KullaniciAdi,
                Email = kullanici.Email,
                Rol = kullanici.Rol,
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                OkulId = kullanici.OkulId,
                AktifMi = kullanici.AktifMi
            };

            ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
            return View(dto);
        }

        [HttpPost]
        public IActionResult Profil(KullaniciUpdateDto dto)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            
            // İç Tetkik Görevlisi için özel profil güncelleme
            if (rol == Roles.IcTetkikGorevlisi)
            {
                return IcTetkikGorevlisiProfil();
            }

            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            // Kullanıcı sadece kendi profilini güncelleyebilir
            if (dto.KullaniciId != kullaniciId)
            {
                TempData["ErrorMessage"] = "Yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                return View(dto);
            }

            var existingKullanici = _kullaniciService.GetById(dto.KullaniciId);
            if (existingKullanici == null)
                return NotFound();

            // Kullanıcı adı kontrolü (kendisi hariç) - sadece kullanıcı adı değiştiyse kontrol et
            if (existingKullanici.KullaniciAdi != dto.KullaniciAdi)
            {
                var existingKullaniciAdi = _kullaniciService.GetByKullaniciAdi(dto.KullaniciAdi);
                if (existingKullaniciAdi != null && existingKullaniciAdi.KullaniciId != dto.KullaniciId)
                {
                    ModelState.AddModelError("KullaniciAdi", "Bu kullanıcı adı zaten kullanılıyor.");
                    ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                    return View(dto);
                }
            }

            // Email kontrolü (kendisi hariç) - sadece email değiştiyse kontrol et
            if (existingKullanici.Email != dto.Email)
            {
                var existingEmail = _kullaniciService.GetByEmail(dto.Email);
                if (existingEmail != null && existingEmail.KullaniciId != dto.KullaniciId)
                {
                    ModelState.AddModelError("Email", "Bu email adresi zaten kullanılıyor.");
                    ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                    return View(dto);
                }
            }

            // Profil güncellemesi - Rol ve OkulId değiştirilemez
            existingKullanici.KullaniciAdi = dto.KullaniciAdi;
            existingKullanici.Email = dto.Email;
            existingKullanici.Ad = dto.Ad;
            existingKullanici.Soyad = dto.Soyad;

            // Şifre değiştirilmişse güncelle
            // Eğer şifre boşsa ama şifre tekrar doluysa, şifre tekrarı temizle (kullanıcı şifre değiştirmek istemiyor)
            if (string.IsNullOrEmpty(dto.Sifre) && !string.IsNullOrEmpty(dto.SifreTekrar))
            {
                dto.SifreTekrar = null;
            }
            
            // Şifre alanlarındaki validation hatalarını temizle (şifre değiştirilmeyecekse)
            if (string.IsNullOrEmpty(dto.Sifre))
            {
                ModelState.Remove("Sifre");
                ModelState.Remove("SifreTekrar");
            }
            
            if (!string.IsNullOrEmpty(dto.Sifre))
            {
                // Şifre tekrar kontrolü
                if (dto.Sifre != dto.SifreTekrar)
                {
                    ModelState.AddModelError("SifreTekrar", "Şifreler eşleşmiyor.");
                    ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                    return View(dto);
                }

                // Şifre politikası kontrolü
                if (!SifrePolitikasiHelper.SifreGecerliMi(dto.Sifre, out string hataMesaji))
                {
                    ModelState.AddModelError("Sifre", hataMesaji);
                    ViewBag.SifreGereksinimleri = SifrePolitikasiHelper.SifreGereksinimleri();
                    ViewBag.Okullar = _okulService.GetAll().OrderBy(o => o.OkulAdi).ToList();
                    return View(dto);
                }
                existingKullanici.SifreHash = dto.Sifre; // Manager'da hashlenecek
            }

            _kullaniciService.Update(existingKullanici);

            // Session'ı güncelle (kullanıcı adı değişmiş olabilir)
            HttpContext.Session.SetString(SessionKeys.KullaniciId, existingKullanici.KullaniciId.ToString());
            HttpContext.Session.SetString(SessionKeys.KullaniciAdi, existingKullanici.KullaniciAdi);
            HttpContext.Session.SetString(SessionKeys.Ad, existingKullanici.Ad ?? "");
            HttpContext.Session.SetString(SessionKeys.Soyad, existingKullanici.Soyad ?? "");
            HttpContext.Session.SetString(SessionKeys.Email, existingKullanici.Email ?? "");

            TempData["SuccessMessage"] = "Profil bilgileriniz başarıyla güncellendi.";
            return RedirectToAction(nameof(Profil));
        }

        /// <summary>
        /// İç Tetkik Görevlisi profil güncelleme (POST)
        /// </summary>
        [HttpPost]
        public IActionResult IcTetkikGorevlisiProfil()
        {
            var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            if (string.IsNullOrEmpty(icTetkikGorevlisiIdStr) || !int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            // Form verilerini al
            var ad = Request.Form["Ad"].ToString();
            var soyad = Request.Form["Soyad"].ToString();
            var email = Request.Form["Email"].ToString();
            var telefon = Request.Form["Telefon"].ToString();
            var unvan = Request.Form["Unvan"].ToString();
            var adres = Request.Form["Adres"].ToString();
            var notlar = Request.Form["Notlar"].ToString();
            var sifre = Request.Form["Sifre"].ToString();
            var sifreTekrar = Request.Form["SifreTekrar"].ToString();
            var formIcTetkikGorevlisiId = Request.Form["IcTetkikGorevlisiId"].ToString();

            // ID kontrolü
            if (!int.TryParse(formIcTetkikGorevlisiId, out int formId) || formId != icTetkikGorevlisiId)
            {
                TempData["ErrorMessage"] = "Yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            // Validasyon
            if (string.IsNullOrWhiteSpace(ad))
            {
                TempData["ErrorMessage"] = "Ad alanı zorunludur.";
                var gorevlisi = _icTetkikGorevlisiService.GetById(icTetkikGorevlisiId);
                ViewBag.Gorevlisi = gorevlisi;
                return View("IcTetkikGorevlisiProfil");
            }

            if (string.IsNullOrWhiteSpace(soyad))
            {
                TempData["ErrorMessage"] = "Soyad alanı zorunludur.";
                var gorevlisi = _icTetkikGorevlisiService.GetById(icTetkikGorevlisiId);
                ViewBag.Gorevlisi = gorevlisi;
                return View("IcTetkikGorevlisiProfil");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["ErrorMessage"] = "Email alanı zorunludur.";
                var gorevlisi = _icTetkikGorevlisiService.GetById(icTetkikGorevlisiId);
                ViewBag.Gorevlisi = gorevlisi;
                return View("IcTetkikGorevlisiProfil");
            }

            // Email kontrolü (kendisi hariç)
            var existingGorevlisi = _icTetkikGorevlisiService.GetByEmail(email);
            if (existingGorevlisi != null && existingGorevlisi.IcTetkikGorevlisiId != icTetkikGorevlisiId)
            {
                TempData["ErrorMessage"] = "Bu email adresi zaten kullanılıyor.";
                var gorevlisi = _icTetkikGorevlisiService.GetById(icTetkikGorevlisiId);
                ViewBag.Gorevlisi = gorevlisi;
                return View("IcTetkikGorevlisiProfil");
            }

            // Şifre kontrolü
            if (!string.IsNullOrWhiteSpace(sifre))
            {
                if (sifre.Length < 6)
                {
                    TempData["ErrorMessage"] = "Şifre en az 6 karakter olmalıdır.";
                    var gorevlisi = _icTetkikGorevlisiService.GetById(icTetkikGorevlisiId);
                    ViewBag.Gorevlisi = gorevlisi;
                    return View("IcTetkikGorevlisiProfil");
                }

                if (sifre != sifreTekrar)
                {
                    TempData["ErrorMessage"] = "Şifreler eşleşmiyor.";
                    var gorevlisi = _icTetkikGorevlisiService.GetById(icTetkikGorevlisiId);
                    ViewBag.Gorevlisi = gorevlisi;
                    return View("IcTetkikGorevlisiProfil");
                }
            }

            // Görevliyi güncelle
            var gorevlisiToUpdate = _icTetkikGorevlisiService.GetById(icTetkikGorevlisiId);
            if (gorevlisiToUpdate == null)
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            gorevlisiToUpdate.Ad = ad;
            gorevlisiToUpdate.Soyad = soyad;
            gorevlisiToUpdate.Email = email;
            gorevlisiToUpdate.Telefon = string.IsNullOrWhiteSpace(telefon) ? null : telefon;
            gorevlisiToUpdate.Unvan = string.IsNullOrWhiteSpace(unvan) ? null : unvan;
            gorevlisiToUpdate.Adres = string.IsNullOrWhiteSpace(adres) ? null : adres;
            gorevlisiToUpdate.Notlar = string.IsNullOrWhiteSpace(notlar) ? null : notlar;

            // Şifre güncelleme (sadece yeni şifre girildiyse)
            if (!string.IsNullOrWhiteSpace(sifre))
            {
                gorevlisiToUpdate.Sifre = sifre;
            }

            _icTetkikGorevlisiService.Update(gorevlisiToUpdate);

            // Session'ı güncelle
            HttpContext.Session.SetString(SessionKeys.Ad, gorevlisiToUpdate.Ad);
            HttpContext.Session.SetString(SessionKeys.Soyad, gorevlisiToUpdate.Soyad);
            HttpContext.Session.SetString(SessionKeys.Email, gorevlisiToUpdate.Email);

            TempData["SuccessMessage"] = "Profil başarıyla güncellendi.";
            return RedirectToAction(nameof(Profil));
        }

        /// <summary>
        /// Kullanıcı aktivite raporu
        /// </summary>
        [HttpGet]
        public IActionResult AktiviteRaporu(int? kullaniciId = null, DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            int mevcutKullaniciId = 0;
            int.TryParse(kullaniciIdStr, out mevcutKullaniciId);

            // Okul Yetkilisi sadece kendi raporunu görebilir
            if (rol == Roles.OkulYetkilisi)
            {
                kullaniciId = mevcutKullaniciId;
            }
            // Sadece Admin herhangi bir kullanıcının raporunu görebilir
            else if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            // Eğer kullanıcı ID belirtilmemişse, mevcut kullanıcının ID'sini kullan
            if (!kullaniciId.HasValue || kullaniciId.Value == 0)
            {
                kullaniciId = mevcutKullaniciId;
            }

            var kullanici = _kullaniciService.GetById(kullaniciId.Value);
            if (kullanici == null)
            {
                TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            // Kullanıcının loglarını getir
            var loglar = _sistemLogService.GetAll()
                .Where(l => l.KullaniciId == kullaniciId.Value)
                .ToList();

            // Tarih filtresi
            if (baslangicTarihi.HasValue)
            {
                loglar = loglar.Where(l => l.IslemTarihi >= baslangicTarihi.Value).ToList();
            }

            if (bitisTarihi.HasValue)
            {
                loglar = loglar.Where(l => l.IslemTarihi <= bitisTarihi.Value.AddDays(1).AddSeconds(-1)).ToList();
            }

            // Son 1000 kaydı göster
            loglar = loglar.OrderByDescending(l => l.IslemTarihi).Take(1000).ToList();

            // İstatistikler
            var toplamIslem = loglar.Count;
            var basariliIslem = loglar.Count(l => l.Durum == "Basarili");
            var hataliIslem = loglar.Count(l => l.Durum == "Hata");
            var modulDagilimi = loglar
                .GroupBy(l => l.Modul ?? "Diğer")
                .Select(g => new { Modul = g.Key, Sayi = g.Count() })
                .OrderByDescending(x => x.Sayi)
                .ToList();
            var islemTipiDagilimi = loglar
                .GroupBy(l => l.IslemTipi ?? "Diğer")
                .Select(g => new { IslemTipi = g.Key, Sayi = g.Count() })
                .OrderByDescending(x => x.Sayi)
                .ToList();

            ViewBag.Kullanici = kullanici;
            ViewBag.ToplamIslem = toplamIslem;
            ViewBag.BasariliIslem = basariliIslem;
            ViewBag.HataliIslem = hataliIslem;
            ViewBag.ModulDagilimi = modulDagilimi;
            ViewBag.IslemTipiDagilimi = islemTipiDagilimi;
            ViewBag.BaslangicTarihi = baslangicTarihi;
            ViewBag.BitisTarihi = bitisTarihi;

            // Kullanıcı listesi (Sadece Admin için)
            if (rol == Roles.Admin)
            {
                ViewBag.Kullanicilar = _kullaniciService.GetAll().OrderBy(k => k.Ad).ThenBy(k => k.Soyad).ToList();
            }

            var dtoList = loglar.Select(l => new KYSYonetim.DtoLayer.Dtos.SistemLog.SistemLogGetDto
            {
                LogId = l.LogId,
                KullaniciId = l.KullaniciId,
                IslemTipi = l.IslemTipi,
                IslemAdi = l.IslemAdi,
                Aciklama = l.Aciklama,
                Modul = l.Modul,
                EntityTipi = l.EntityTipi,
                EntityId = l.EntityId,
                IpAdresi = l.IpAdresi,
                IslemTarihi = l.IslemTarihi,
                Durum = l.Durum,
                HataMesaji = l.HataMesaji
            }).ToList();
            return View(dtoList);
        }
    }
}

