using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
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
            return View(otomatikAlanlar);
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
                var okulIdStr = HttpContext.Session.GetString("OkulId");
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
            
            // Eğer kayıt yoksa, okul bilgilerinden otomatik oluştur
            if (otomatikAlan == null)
            {
                otomatikAlan = _otomatikAlanService.GetOrCreateForOkul(okulId.Value);
            }

            if (otomatikAlan == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction(nameof(Listele));
            }

            ViewBag.Okullar = _okulService.GetAllWithIlce();
            return View(otomatikAlan);
        }

        /// <summary>
        /// Otomatik alan kaydını günceller
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(OtomatikAlan otomatikAlan, IFormFile? logoFile)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Okullar = _okulService.GetAllWithIlce();
                return View(otomatikAlan);
            }

            // Logo yükleme işlemi
            if (logoFile != null && logoFile.Length > 0)
            {
                // Dosya uzantısı kontrolü
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(logoFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("", "Sadece JPG, JPEG, PNG veya GIF formatında dosya yükleyebilirsiniz.");
                    ViewBag.Okullar = _okulService.GetAllWithIlce();
                    return View(otomatikAlan);
                }

                // Dosya boyutu kontrolü (2MB)
                if (logoFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("", "Dosya boyutu maksimum 2MB olabilir.");
                    ViewBag.Okullar = _okulService.GetAllWithIlce();
                    return View(otomatikAlan);
                }

                // Eski logoyu sil (varsa)
                if (!string.IsNullOrEmpty(otomatikAlan.LogoYolu))
                {
                    var oldLogoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", otomatikAlan.LogoYolu.TrimStart('/'));
                    if (System.IO.File.Exists(oldLogoPath))
                    {
                        try
                        {
                            System.IO.File.Delete(oldLogoPath);
                        }
                        catch { }
                    }
                }

                // Yeni logo kaydet
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logolar");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = $"{otomatikAlan.OkulId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    logoFile.CopyTo(stream);
                }

                otomatikAlan.LogoYolu = $"/uploads/logolar/{uniqueFileName}";
            }

            // Tarih alanını güncelle (bugünün tarihi)
            if (string.IsNullOrEmpty(otomatikAlan.Tarih))
            {
                otomatikAlan.Tarih = DateTime.Now.ToString("dd.MM.yyyy");
            }

            // Kaymakamlik alanını otomatik oluştur (eğer boşsa)
            if (string.IsNullOrEmpty(otomatikAlan.Kaymakamlik) && !string.IsNullOrEmpty(otomatikAlan.IlceAdi))
            {
                otomatikAlan.Kaymakamlik = $"{otomatikAlan.IlceAdi} KAYMAKAMLIĞI";
            }

            if (otomatikAlan.Id == 0)
            {
                // Yeni kayıt
                _otomatikAlanService.Add(otomatikAlan);
                TempData["SuccessMessage"] = "Otomatik alanlar başarıyla oluşturuldu.";
            }
            else
            {
                // Güncelleme
                _otomatikAlanService.Update(otomatikAlan);
                TempData["SuccessMessage"] = "Otomatik alanlar başarıyla güncellendi.";
            }

            var rol = HttpContext.Session.GetString("Rol");
            if (rol == "OkulYetkilisi")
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
