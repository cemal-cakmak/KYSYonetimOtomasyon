using KYSYonetim.EntityLayer.Constants;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using KYSYonetimOtomasyonWebUI.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class OtomatikAlanController : BaseController
    {
        private readonly IOtomatikAlanService _otomatikAlanService;
        private readonly IOkulService _okulService;

        public OtomatikAlanController(IOtomatikAlanService otomatikAlanService, IOkulService okulService)
        {
            _otomatikAlanService = otomatikAlanService;
            _okulService = okulService;
        }

        /// <summary>
        /// Tüm okulların otomatik alanlarını listeler
        /// </summary>
        [HttpGet]
        public IActionResult Listele()
        {
            var otomatikAlanlar = _otomatikAlanService.GetAllWithOkul();
            var tumOkullar = _okulService.GetAllWithIlce();
            ViewBag.TumOkullar = tumOkullar;
            ViewBag.OkulIdleri = otomatikAlanlar.Select(o => o.OkulId).ToList();
            var model = otomatikAlanlar.Select(o => new OtomatikAlanViewModel
            {
                Id = o.Id,
                OkulId = o.OkulId,
                OkulAdi = o.Okul?.OkulAdi,
                MudurAdi = o.MudurAdi,
                MudurSoyadi = o.MudurSoyadi,
                IlceAdi = o.IlceAdi,
                Kaymakamlik = o.Kaymakamlik,
                KurumKodu = o.KurumKodu,
                OkulAdres = o.OkulAdres,
                Telefon = o.Telefon,
                Email = o.Email,
                DokumanAdi = o.DokumanAdi,
                KYSTemsilcisi = o.KYSTemsilcisi,
                LogoYolu = o.LogoYolu,
                Tarih = o.Tarih,
                OlusturmaTarihi = o.OlusturmaTarihi,
                GuncellemeTarihi = o.GuncellemeTarihi
            }).ToList();
            return View(model);
        }

        /// <summary>
        /// Okul için otomatik alan düzenleme formu (yoksa oluşturur)
        /// </summary>
        [HttpGet]
        public IActionResult Duzenle(int? okulId = null)
        {
            // Eğer okulId verilmemişse, session'dan al (okul yetkilisi için)
            if (!okulId.HasValue)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int sessionOkulId))
                {
                    okulId = sessionOkulId;
                }
                else
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }
            }

            var otomatikAlan = _otomatikAlanService.GetByOkulId(okulId.Value);
            if (otomatikAlan == null)
                otomatikAlan = _otomatikAlanService.GetOrCreateForOkul(okulId.Value);

            if (otomatikAlan == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction(nameof(Listele));
            }

            var model = new OtomatikAlanViewModel
            {
                Id = otomatikAlan.Id,
                OkulId = otomatikAlan.OkulId,
                OkulAdi = otomatikAlan.Okul?.OkulAdi,
                MudurAdi = otomatikAlan.MudurAdi,
                MudurSoyadi = otomatikAlan.MudurSoyadi,
                IlceAdi = otomatikAlan.IlceAdi,
                Kaymakamlik = otomatikAlan.Kaymakamlik,
                KurumKodu = otomatikAlan.KurumKodu,
                OkulAdres = otomatikAlan.OkulAdres,
                Telefon = otomatikAlan.Telefon,
                Email = otomatikAlan.Email,
                DokumanAdi = otomatikAlan.DokumanAdi,
                KYSTemsilcisi = otomatikAlan.KYSTemsilcisi,
                LogoYolu = otomatikAlan.LogoYolu,
                Tarih = otomatikAlan.Tarih,
                OlusturmaTarihi = otomatikAlan.OlusturmaTarihi,
                GuncellemeTarihi = otomatikAlan.GuncellemeTarihi
            };
            ViewBag.Okullar = _okulService.GetAllWithIlce();
            return View(model);
        }

        /// <summary>
        /// Otomatik alan kaydını günceller
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(OtomatikAlanViewModel model, IFormFile? logoFile)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Okullar = _okulService.GetAllWithIlce();
                return View(model);
            }

            var otomatikAlan = model.Id == 0 ? _otomatikAlanService.GetByOkulId(model.OkulId) : _otomatikAlanService.GetById(model.Id);
            if (otomatikAlan == null && model.Id > 0)
            {
                TempData["ErrorMessage"] = "Kayıt bulunamadı.";
                return RedirectToAction(nameof(Listele));
            }
            if (otomatikAlan == null)
                otomatikAlan = _otomatikAlanService.GetOrCreateForOkul(model.OkulId) ?? new OtomatikAlan { OkulId = model.OkulId };

            otomatikAlan.MudurAdi = model.MudurAdi;
            otomatikAlan.MudurSoyadi = model.MudurSoyadi;
            otomatikAlan.IlceAdi = model.IlceAdi;
            otomatikAlan.Kaymakamlik = model.Kaymakamlik;
            otomatikAlan.KurumKodu = model.KurumKodu;
            otomatikAlan.OkulAdres = model.OkulAdres;
            otomatikAlan.Telefon = model.Telefon;
            otomatikAlan.Email = model.Email;
            otomatikAlan.DokumanAdi = model.DokumanAdi;
            otomatikAlan.KYSTemsilcisi = model.KYSTemsilcisi;
            otomatikAlan.Tarih = model.Tarih;

            if (logoFile != null && logoFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(logoFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("", "Sadece JPG, JPEG, PNG veya GIF formatında dosya yükleyebilirsiniz.");
                    ViewBag.Okullar = _okulService.GetAllWithIlce();
                    return View(model);
                }
                if (logoFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("", "Dosya boyutu maksimum 2MB olabilir.");
                    ViewBag.Okullar = _okulService.GetAllWithIlce();
                    return View(model);
                }
                if (!string.IsNullOrEmpty(otomatikAlan.LogoYolu))
                {
                    var oldLogoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", otomatikAlan.LogoYolu.TrimStart('/'));
                    if (System.IO.File.Exists(oldLogoPath))
                    {
                        try { System.IO.File.Delete(oldLogoPath); }
                        catch { }
                    }
                }
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logolar");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);
                var uniqueFileName = $"{otomatikAlan.OkulId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    logoFile.CopyTo(stream);
                otomatikAlan.LogoYolu = $"/uploads/logolar/{uniqueFileName}";
            }

            if (string.IsNullOrEmpty(otomatikAlan.Tarih))
                otomatikAlan.Tarih = DateTime.Now.ToString("dd.MM.yyyy");
            if (string.IsNullOrEmpty(otomatikAlan.Kaymakamlik) && !string.IsNullOrEmpty(otomatikAlan.IlceAdi))
                otomatikAlan.Kaymakamlik = $"{otomatikAlan.IlceAdi} KAYMAKAMLIĞI";

            if (otomatikAlan.Id == 0)
            {
                _otomatikAlanService.Add(otomatikAlan);
                TempData["SuccessMessage"] = "Otomatik alanlar başarıyla oluşturuldu.";
            }
            else
            {
                _otomatikAlanService.Update(otomatikAlan);
                TempData["SuccessMessage"] = "Otomatik alanlar başarıyla güncellendi.";
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol == Roles.OkulYetkilisi)
            {
                return RedirectToAction("Index", "Home");
            }

            return RedirectToAction(nameof(Listele));
        }

        /// <summary>
        /// Kaydı siler
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var otomatikAlan = _otomatikAlanService.GetById(id);
            if (otomatikAlan == null)
            {
                TempData["ErrorMessage"] = "Kayıt bulunamadı.";
                return RedirectToAction(nameof(Listele));
            }

            _otomatikAlanService.Delete(otomatikAlan);
            TempData["SuccessMessage"] = "Kayıt başarıyla silindi.";
            return RedirectToAction(nameof(Listele));
        }
    }
}
