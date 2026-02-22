using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class OkulBilgileriController : BaseController
    {
        private readonly IOkulService _okulService;
        private readonly IOkulFizikiYapiService _fizikiYapiService;
        private readonly IOkulPersonelBilgisiService _personelBilgisiService;
        private readonly IOkulIcPaydasService _icPaydasService;
        private readonly IOkulDisPaydasService _disPaydasService;
        private readonly IOkulİSGAlanService _isgAlanService;
        private readonly IOkulYasalSartlarService _yasalSartlarService;
        private readonly IOkulIcDisHususIzlemeService _icDisHususIzlemeService;
        private readonly IOkulIcDisHususDegerlendirmeService _icDisHususDegerlendirmeService;
        private readonly IOkulIcPaydasAnketService _icPaydasAnketService;
        private readonly IOkulDisPaydasAnketService _disPaydasAnketService;
        private readonly IOkulIlgiliTarafAnaliziService _ilgiliTarafAnaliziService;
        private readonly IOkulRiskDegerlendirmeService _riskDegerlendirmeService;
        private readonly IOkulDegisiklikDegerlendirmeService _degisiklikDegerlendirmeService;
        private readonly IOkulKaynakPlanlamaService _kaynakPlanlamaService;
        private readonly IOkulEkipmanEnvanteriService _ekipmanEnvanteriService;
        private readonly IOkulEgitimIhtiyacService _egitimIhtiyacService;
        private readonly IOkulIletisimService _iletisimService;
        private readonly IOkulDokumanKayitListesiService _dokumanKayitListesiService;
        private readonly IOkulTatbikatService _tatbikatService;
        private readonly IOkulUygunsuzlukService _uygunsuzlukService;

        public OkulBilgileriController(
            IOkulService okulService,
            IOkulFizikiYapiService fizikiYapiService,
            IOkulPersonelBilgisiService personelBilgisiService,
            IOkulIcPaydasService icPaydasService,
            IOkulDisPaydasService disPaydasService,
            IOkulİSGAlanService isgAlanService,
            IOkulYasalSartlarService yasalSartlarService,
            IOkulIcDisHususIzlemeService icDisHususIzlemeService,
            IOkulIcDisHususDegerlendirmeService icDisHususDegerlendirmeService,
            IOkulIcPaydasAnketService icPaydasAnketService,
            IOkulDisPaydasAnketService disPaydasAnketService,
            IOkulIlgiliTarafAnaliziService ilgiliTarafAnaliziService,
            IOkulRiskDegerlendirmeService riskDegerlendirmeService,
            IOkulDegisiklikDegerlendirmeService degisiklikDegerlendirmeService,
            IOkulKaynakPlanlamaService kaynakPlanlamaService,
            IOkulEkipmanEnvanteriService ekipmanEnvanteriService,
            IOkulEgitimIhtiyacService egitimIhtiyacService,
            IOkulIletisimService iletisimService,
            IOkulDokumanKayitListesiService dokumanKayitListesiService,
            IOkulTatbikatService tatbikatService,
            IOkulUygunsuzlukService uygunsuzlukService)
        {
            _okulService = okulService;
            _fizikiYapiService = fizikiYapiService;
            _personelBilgisiService = personelBilgisiService;
            _icPaydasService = icPaydasService;
            _disPaydasService = disPaydasService;
            _isgAlanService = isgAlanService;
            _yasalSartlarService = yasalSartlarService;
            _icDisHususIzlemeService = icDisHususIzlemeService;
            _icDisHususDegerlendirmeService = icDisHususDegerlendirmeService;
            _icPaydasAnketService = icPaydasAnketService;
            _disPaydasAnketService = disPaydasAnketService;
            _ilgiliTarafAnaliziService = ilgiliTarafAnaliziService;
            _riskDegerlendirmeService = riskDegerlendirmeService;
            _degisiklikDegerlendirmeService = degisiklikDegerlendirmeService;
            _kaynakPlanlamaService = kaynakPlanlamaService;
            _ekipmanEnvanteriService = ekipmanEnvanteriService;
            _egitimIhtiyacService = egitimIhtiyacService;
            _iletisimService = iletisimService;
            _dokumanKayitListesiService = dokumanKayitListesiService;
            _tatbikatService = tatbikatService;
            _uygunsuzlukService = uygunsuzlukService;
        }

        /// <summary>
        /// Okul Bilgileri Ana Sayfa (Tüm bölümler tek sayfada)
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            // Okul Yetkilisi için sadece kendi okulunun bilgilerini getir
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                // Admin için okul seçimi gerekebilir, şimdilik hata döndür
                TempData["ErrorMessage"] = "Bu sayfa sadece okul yetkilileri için erişilebilir.";
                return RedirectToAction("Index", "Home");
            }

            var okul = _okulService.GetByIdWithIlce(okulId);
            if (okul == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            // Tüm bilgileri getir
            var fizikiYapi = _fizikiYapiService.GetByOkulId(okulId);
            var personelBilgisi = _personelBilgisiService.GetByOkulId(okulId);
            var icPaydas = _icPaydasService.GetByOkulIdWithDetaylar(okulId);
            var disPaydas = _disPaydasService.GetByOkulIdWithDetaylar(okulId);
            var isgAlan = _isgAlanService.GetByOkulIdWithDetaylar(okulId);
            var yasalSartlar = _yasalSartlarService.GetByOkulIdWithDetaylar(okulId);

            ViewBag.Okul = okul;
            ViewBag.FizikiYapi = fizikiYapi ?? new OkulFizikiYapi { OkulId = okulId };
            ViewBag.PersonelBilgisi = personelBilgisi ?? new OkulPersonelBilgisi { OkulId = okulId };
            ViewBag.IcPaydas = icPaydas ?? new OkulIcPaydas { OkulId = okulId };
            ViewBag.DisPaydas = disPaydas ?? new OkulDisPaydas { OkulId = okulId };
            ViewBag.İSGAlan = isgAlan ?? new OkulİSGAlan { OkulId = okulId };
            ViewBag.YasalSartlar = yasalSartlar ?? new OkulYasalSartlar { OkulId = okulId };

            return View();
        }

        /// <summary>
        /// Fiziki Yapı Bilgilerini Kaydet
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KaydetFizikiYapi([FromBody] OkulFizikiYapi fizikiYapi)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    return Json(new { success = false, message = "Okul bilgisi bulunamadı." });
                }
            }
            else
            {
                return Json(new { success = false, message = "Yetkiniz yok." });
            }

            fizikiYapi.OkulId = okulId;
            _fizikiYapiService.AddOrUpdate(fizikiYapi);

            return Json(new { success = true, message = "Fiziki yapı bilgileri başarıyla kaydedildi." });
        }

        /// <summary>
        /// Personel Bilgilerini Kaydet
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KaydetPersonelBilgisi([FromBody] OkulPersonelBilgisi personelBilgisi)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    return Json(new { success = false, message = "Okul bilgisi bulunamadı." });
                }
            }
            else
            {
                return Json(new { success = false, message = "Yetkiniz yok." });
            }

            personelBilgisi.OkulId = okulId;
            _personelBilgisiService.AddOrUpdate(personelBilgisi);

            return Json(new { success = true, message = "Personel bilgileri başarıyla kaydedildi." });
        }

        /// <summary>
        /// İç Paydaş Bilgilerini Kaydet
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KaydetIcPaydas([FromBody] OkulIcPaydasRequest request)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    return Json(new { success = false, message = "Okul bilgisi bulunamadı." });
                }
            }
            else
            {
                return Json(new { success = false, message = "Yetkiniz yok." });
            }

            request.icPaydas.OkulId = okulId;
            _icPaydasService.AddOrUpdate(request.icPaydas, request.detaylar ?? new List<OkulIcPaydasDetay>());

            return Json(new { success = true, message = "İç paydaş bilgileri başarıyla kaydedildi." });
        }

        /// <summary>
        /// Dış Paydaş Bilgilerini Kaydet
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KaydetDisPaydas([FromBody] OkulDisPaydasRequest request)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    return Json(new { success = false, message = "Okul bilgisi bulunamadı." });
                }
            }
            else
            {
                return Json(new { success = false, message = "Yetkiniz yok." });
            }

            request.disPaydas.OkulId = okulId;
            _disPaydasService.AddOrUpdate(request.disPaydas, request.detaylar ?? new List<OkulDisPaydasDetay>());

            return Json(new { success = true, message = "Dış paydaş bilgileri başarıyla kaydedildi." });
        }

        /// <summary>
        /// İSG Alan Bilgilerini Kaydet
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KaydetİSGAlan([FromBody] OkulİSGAlanRequest request)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    return Json(new { success = false, message = "Okul bilgisi bulunamadı." });
                }
            }
            else
            {
                return Json(new { success = false, message = "Yetkiniz yok." });
            }

            request.isgAlan.OkulId = okulId;
            _isgAlanService.AddOrUpdate(request.isgAlan, 
                request.riskliAlanlar ?? new List<OkulİSGAlanRiskliAlan>(),
                request.acilDurumlar ?? new List<OkulİSGAlanAcilDurum>(),
                request.ilkyardimcilar ?? new List<OkulİSGAlanIlkyardimci>());

            return Json(new { success = true, message = "İSG alan bilgileri başarıyla kaydedildi." });
        }

        /// <summary>
        /// Yasal Şartlar Bilgilerini Kaydet
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KaydetYasalSartlar([FromBody] OkulYasalSartlarRequest request)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    return Json(new { success = false, message = "Okul bilgisi bulunamadı." });
                }
            }
            else
            {
                return Json(new { success = false, message = "Yetkiniz yok." });
            }

            request.yasalSartlar.OkulId = okulId;
            _yasalSartlarService.AddOrUpdate(request.yasalSartlar, request.detaylar ?? new List<OkulYasalSartlarDetay>());

            return Json(new { success = true, message = "Yasal şartlar bilgileri başarıyla kaydedildi." });
        }

        #region Helper Methods
        private int GetOkulId()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.OkulYetkilisi)
            {
                return 0;
            }

            var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
            if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int okulId))
            {
                return 0;
            }

            return okulId;
        }

        private IActionResult CheckOkulYetkilisi()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.OkulYetkilisi)
            {
                TempData["ErrorMessage"] = "Bu sayfa sadece okul yetkilileri için erişilebilir.";
                return RedirectToAction("Index", "Home");
            }

            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            var okul = _okulService.GetByIdWithIlce(okulId);
            if (okul == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Okul = okul;
            return null;
        }
        #endregion

        #region Fiziki Yapı
        [HttpGet]
        public IActionResult FizikiYapi()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var fizikiYapi = _fizikiYapiService.GetByOkulId(okulId);

            ViewBag.FizikiYapi = fizikiYapi;
            return View();
        }

        [HttpGet]
        public IActionResult FizikiYapiCreate()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var fizikiYapi = _fizikiYapiService.GetByOkulId(okulId);

            if (fizikiYapi != null)
            {
                return RedirectToAction("FizikiYapiEdit", new { id = fizikiYapi.OkulFizikiYapiId });
            }

            ViewBag.FizikiYapi = new OkulFizikiYapi { OkulId = okulId };
            return View();
        }

        [HttpGet]
        public IActionResult FizikiYapiEdit(int id)
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var fizikiYapi = _fizikiYapiService.GetByOkulId(okulId);

            if (fizikiYapi == null || fizikiYapi.OkulFizikiYapiId != id)
            {
                TempData["ErrorMessage"] = "Kayıt bulunamadı.";
                return RedirectToAction("FizikiYapi");
            }

            ViewBag.FizikiYapi = fizikiYapi;
            return View("FizikiYapiCreate");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FizikiYapiSave(OkulFizikiYapi fizikiYapi)
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("FizikiYapi");
            }

            fizikiYapi.OkulId = okulId;
            _fizikiYapiService.AddOrUpdate(fizikiYapi);

            TempData["SuccessMessage"] = "Fiziki yapı bilgileri başarıyla kaydedildi.";
            return RedirectToAction("FizikiYapi");
        }
        #endregion

        #region Personel Bilgisi
        [HttpGet]
        public IActionResult PersonelBilgisi()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var personelBilgisi = _personelBilgisiService.GetByOkulId(okulId);

            ViewBag.PersonelBilgisi = personelBilgisi;
            return View();
        }

        [HttpGet]
        public IActionResult PersonelBilgisiCreate()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var personelBilgisi = _personelBilgisiService.GetByOkulId(okulId);

            if (personelBilgisi != null)
            {
                return RedirectToAction("PersonelBilgisiEdit", new { id = personelBilgisi.OkulPersonelBilgisiId });
            }

            ViewBag.PersonelBilgisi = new OkulPersonelBilgisi { OkulId = okulId };
            return View();
        }

        [HttpGet]
        public IActionResult PersonelBilgisiEdit(int id)
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var personelBilgisi = _personelBilgisiService.GetByOkulId(okulId);

            if (personelBilgisi == null || personelBilgisi.OkulPersonelBilgisiId != id)
            {
                TempData["ErrorMessage"] = "Kayıt bulunamadı.";
                return RedirectToAction("PersonelBilgisi");
            }

            ViewBag.PersonelBilgisi = personelBilgisi;
            return View("PersonelBilgisiCreate");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PersonelBilgisiSave(OkulPersonelBilgisi personelBilgisi)
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("PersonelBilgisi");
            }

            personelBilgisi.OkulId = okulId;
            _personelBilgisiService.AddOrUpdate(personelBilgisi);

            TempData["SuccessMessage"] = "Personel bilgileri başarıyla kaydedildi.";
            return RedirectToAction("PersonelBilgisi");
        }
        #endregion

        #region İç Paydaş
        [HttpGet]
        public IActionResult IcPaydas()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var icPaydas = _icPaydasService.GetByOkulIdWithDetaylar(okulId);

            ViewBag.IcPaydas = icPaydas;
            return View();
        }

        [HttpGet]
        public IActionResult IcPaydasCreate()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var icPaydas = _icPaydasService.GetByOkulIdWithDetaylar(okulId);

            if (icPaydas != null)
            {
                return RedirectToAction("IcPaydasEdit", new { id = icPaydas.OkulIcPaydasId });
            }

            ViewBag.IcPaydas = new OkulIcPaydas { OkulId = okulId };
            ViewBag.Detaylar = new List<OkulIcPaydasDetay>();
            return View();
        }

        [HttpGet]
        public IActionResult IcPaydasEdit(int id)
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var icPaydas = _icPaydasService.GetByOkulIdWithDetaylar(okulId);

            if (icPaydas == null || icPaydas.OkulIcPaydasId != id)
            {
                TempData["ErrorMessage"] = "Kayıt bulunamadı.";
                return RedirectToAction("IcPaydas");
            }

            ViewBag.IcPaydas = icPaydas;
            ViewBag.Detaylar = icPaydas.OkulIcPaydasDetaylar ?? new List<OkulIcPaydasDetay>();
            return View("IcPaydasCreate");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IcPaydasSave(OkulIcPaydasRequest request)
        {
            try
            {
                var okulId = GetOkulId();
                if (okulId == 0)
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("IcPaydas");
                }

                // Model binding kontrolü
                if (request == null)
                {
                    request = new OkulIcPaydasRequest();
                }

                if (request.icPaydas == null)
                {
                    request.icPaydas = new OkulIcPaydas();
                }

                if (request.detaylar == null)
                {
                    request.detaylar = new List<OkulIcPaydasDetay>();
                }

                // Form'dan gelen detayları kontrol et
                var formDetaylar = new List<OkulIcPaydasDetay>();
                var form = HttpContext.Request.Form;
                
                // Form'dan detayları oku
                var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k => 
                {
                    var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                    return match.Success ? int.Parse(match.Groups[1].Value) : -1;
                }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

                foreach (var index in detayKeys)
                {
                    var paydasAdiKey = $"detaylar[{index}].PaydasAdi";
                    var paydasAdi = form[paydasAdiKey].ToString();
                    if (!string.IsNullOrWhiteSpace(paydasAdi))
                    {
                        // Form'dan değerleri güvenli şekilde al
                        var paydasTipiKey = $"detaylar[{index}].PaydasTipi";
                        var aciklamaKey = $"detaylar[{index}].Aciklama";
                        var etkisiKey = $"detaylar[{index}].Etkisi";
                        var ilgiliStandartKey = $"detaylar[{index}].IlgiliStandart";
                        var siraNoKey = $"detaylar[{index}].SiraNo";
                        
                        var paydasTipiValue = form.ContainsKey(paydasTipiKey) ? form[paydasTipiKey].ToString() : null;
                        var aciklamaValue = form.ContainsKey(aciklamaKey) ? form[aciklamaKey].ToString() : null;
                        var etkisiValue = form.ContainsKey(etkisiKey) ? form[etkisiKey].ToString() : null;
                        var ilgiliStandartValue = form.ContainsKey(ilgiliStandartKey) ? form[ilgiliStandartKey].ToString() : null;
                        var siraNoValue = form.ContainsKey(siraNoKey) ? form[siraNoKey].ToString() : index.ToString();
                        
                        var detay = new OkulIcPaydasDetay
                        {
                            PaydasAdi = paydasAdi,
                            PaydasTipi = !string.IsNullOrWhiteSpace(paydasTipiValue) ? paydasTipiValue : null,
                            Aciklama = !string.IsNullOrWhiteSpace(aciklamaValue) ? aciklamaValue : null,
                            Etkisi = !string.IsNullOrWhiteSpace(etkisiValue) ? etkisiValue : null,
                            IlgiliStandart = !string.IsNullOrWhiteSpace(ilgiliStandartValue) ? ilgiliStandartValue : null,
                            SiraNo = int.TryParse(siraNoValue, out int sira) ? sira : index
                        };
                        formDetaylar.Add(detay);
                    }
                }

                request.icPaydas.OkulId = okulId;
                _icPaydasService.AddOrUpdate(request.icPaydas, formDetaylar);

                // Kayıt sonrası listeleme sayfasına yönlendir
                TempData["SuccessMessage"] = "İç paydaş bilgileri başarıyla kaydedildi.";
                return RedirectToAction("IcPaydas");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
                return RedirectToAction("IcPaydas");
            }
        }
        #endregion

        #region Dış Paydaş
        [HttpGet]
        public IActionResult DisPaydas()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var disPaydas = _disPaydasService.GetByOkulIdWithDetaylar(okulId);

            ViewBag.DisPaydas = disPaydas;
            return View();
        }

        [HttpGet]
        public IActionResult DisPaydasCreate()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var disPaydas = _disPaydasService.GetByOkulIdWithDetaylar(okulId);

            if (disPaydas != null)
            {
                return RedirectToAction("DisPaydasEdit", new { id = disPaydas.OkulDisPaydasId });
            }

            ViewBag.DisPaydas = new OkulDisPaydas { OkulId = okulId };
            ViewBag.Detaylar = new List<OkulDisPaydasDetay>();
            return View();
        }

        [HttpGet]
        public IActionResult DisPaydasEdit(int id)
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var disPaydas = _disPaydasService.GetByOkulIdWithDetaylar(okulId);

            if (disPaydas == null || disPaydas.OkulDisPaydasId != id)
            {
                TempData["ErrorMessage"] = "Kayıt bulunamadı.";
                return RedirectToAction("DisPaydas");
            }

            ViewBag.DisPaydas = disPaydas;
            ViewBag.Detaylar = disPaydas.OkulDisPaydasDetaylar ?? new List<OkulDisPaydasDetay>();
            return View("DisPaydasCreate");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DisPaydasSave(OkulDisPaydasRequest request)
        {
            try
            {
                var okulId = GetOkulId();
                if (okulId == 0)
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("DisPaydas");
                }

                // Model binding kontrolü
                if (request == null)
                {
                    request = new OkulDisPaydasRequest();
                }

                if (request.disPaydas == null)
                {
                    request.disPaydas = new OkulDisPaydas();
                }

                // Form'dan gelen detayları kontrol et
                var formDetaylar = new List<OkulDisPaydasDetay>();
                var form = HttpContext.Request.Form;
                
                // Form'dan detayları oku
                var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k => 
                {
                    var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                    return match.Success ? int.Parse(match.Groups[1].Value) : -1;
                }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

                foreach (var index in detayKeys)
                {
                    var paydasAdiKey = $"detaylar[{index}].PaydasAdi";
                    var paydasAdi = form[paydasAdiKey].ToString();
                    if (!string.IsNullOrWhiteSpace(paydasAdi))
                    {
                        // Form'dan değerleri güvenli şekilde al
                        var paydasTipiKey = $"detaylar[{index}].PaydasTipi";
                        var aciklamaKey = $"detaylar[{index}].Aciklama";
                        var iletisimBilgisiKey = $"detaylar[{index}].IletisimBilgisi";
                        var etkisiKey = $"detaylar[{index}].Etkisi";
                        var ilgiliStandartKey = $"detaylar[{index}].IlgiliStandart";
                        var siraNoKey = $"detaylar[{index}].SiraNo";
                        
                        var paydasTipiValue = form.ContainsKey(paydasTipiKey) ? form[paydasTipiKey].ToString() : null;
                        var aciklamaValue = form.ContainsKey(aciklamaKey) ? form[aciklamaKey].ToString() : null;
                        var iletisimBilgisiValue = form.ContainsKey(iletisimBilgisiKey) ? form[iletisimBilgisiKey].ToString() : null;
                        var etkisiValue = form.ContainsKey(etkisiKey) ? form[etkisiKey].ToString() : null;
                        var ilgiliStandartValue = form.ContainsKey(ilgiliStandartKey) ? form[ilgiliStandartKey].ToString() : null;
                        var siraNoValue = form.ContainsKey(siraNoKey) ? form[siraNoKey].ToString() : index.ToString();
                        
                        var detay = new OkulDisPaydasDetay
                        {
                            PaydasAdi = paydasAdi,
                            PaydasTipi = !string.IsNullOrWhiteSpace(paydasTipiValue) ? paydasTipiValue : null,
                            Aciklama = !string.IsNullOrWhiteSpace(aciklamaValue) ? aciklamaValue : null,
                            IletisimBilgisi = !string.IsNullOrWhiteSpace(iletisimBilgisiValue) ? iletisimBilgisiValue : null,
                            Etkisi = !string.IsNullOrWhiteSpace(etkisiValue) ? etkisiValue : null,
                            IlgiliStandart = !string.IsNullOrWhiteSpace(ilgiliStandartValue) ? ilgiliStandartValue : null,
                            SiraNo = int.TryParse(siraNoValue, out int sira) ? sira : index
                        };
                        formDetaylar.Add(detay);
                    }
                }

                request.disPaydas.OkulId = okulId;
                _disPaydasService.AddOrUpdate(request.disPaydas, formDetaylar);

                // Kayıt sonrası listeleme sayfasına yönlendir
                TempData["SuccessMessage"] = "Dış paydaş bilgileri başarıyla kaydedildi.";
                return RedirectToAction("DisPaydas");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
                return RedirectToAction("DisPaydas");
            }
        }
        #endregion

        #region İSG Alan
        [HttpGet]
        public IActionResult İSGAlan()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var isgAlan = _isgAlanService.GetByOkulIdWithDetaylar(okulId);

            ViewBag.İSGAlan = isgAlan;
            return View();
        }

        [HttpGet]
        public IActionResult İSGAlanCreate()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var isgAlan = _isgAlanService.GetByOkulIdWithDetaylar(okulId);

            if (isgAlan != null)
            {
                return RedirectToAction("İSGAlanEdit", new { id = isgAlan.OkulİSGAlanId });
            }

            ViewBag.İSGAlan = new OkulİSGAlan { OkulId = okulId };
            ViewBag.RiskliAlanlar = new List<OkulİSGAlanRiskliAlan>();
            ViewBag.AcilDurumlar = new List<OkulİSGAlanAcilDurum>();
            ViewBag.Ilkyardimcilar = new List<OkulİSGAlanIlkyardimci>();
            return View();
        }

        [HttpGet]
        public IActionResult İSGAlanEdit(int id)
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var isgAlan = _isgAlanService.GetByOkulIdWithDetaylar(okulId);

            if (isgAlan == null || isgAlan.OkulİSGAlanId != id)
            {
                TempData["ErrorMessage"] = "Kayıt bulunamadı.";
                return RedirectToAction("İSGAlan");
            }

            ViewBag.İSGAlan = isgAlan;
            ViewBag.RiskliAlanlar = isgAlan.RiskliAlanlar ?? new List<OkulİSGAlanRiskliAlan>();
            ViewBag.AcilDurumlar = isgAlan.AcilDurumlar ?? new List<OkulİSGAlanAcilDurum>();
            ViewBag.Ilkyardimcilar = isgAlan.Ilkyardimcilar ?? new List<OkulİSGAlanIlkyardimci>();
            return View("İSGAlanCreate");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult İSGAlanSave(OkulİSGAlanRequest request)
        {
            try
            {
                var okulId = GetOkulId();
                if (okulId == 0)
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("İSGAlan");
                }

                // Model binding kontrolü
                if (request == null)
                {
                    request = new OkulİSGAlanRequest();
                }

                if (request.isgAlan == null)
                {
                    request.isgAlan = new OkulİSGAlan();
                }

                var form = HttpContext.Request.Form;
                
                // Riskli Alanları oku
                var formRiskliAlanlar = new List<OkulİSGAlanRiskliAlan>();
                var riskliAlanKeys = form.Keys.Where(k => k.StartsWith("riskliAlanlar[")).Select(k => 
                {
                    var match = System.Text.RegularExpressions.Regex.Match(k, @"riskliAlanlar\[(\d+)\]");
                    return match.Success ? int.Parse(match.Groups[1].Value) : -1;
                }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

                foreach (var index in riskliAlanKeys)
                {
                    var alanAdi = form[$"riskliAlanlar[{index}].AlanAdi"].ToString();
                    if (!string.IsNullOrWhiteSpace(alanAdi))
                    {
                        var riskliAlan = new OkulİSGAlanRiskliAlan
                        {
                            AlanAdi = alanAdi,
                            RiskSeviyesi = form[$"riskliAlanlar[{index}].RiskSeviyesi"].ToString(),
                            Aciklama = form[$"riskliAlanlar[{index}].Aciklama"].ToString(),
                            AlinacakOnlemler = form[$"riskliAlanlar[{index}].AlinacakOnlemler"].ToString(),
                            SiraNo = int.TryParse(form[$"riskliAlanlar[{index}].SiraNo"].ToString(), out int sira) ? sira : index
                        };
                        formRiskliAlanlar.Add(riskliAlan);
                    }
                }

                // Acil Durumları oku
                var formAcilDurumlar = new List<OkulİSGAlanAcilDurum>();
                var acilDurumKeys = form.Keys.Where(k => k.StartsWith("acilDurumlar[")).Select(k => 
                {
                    var match = System.Text.RegularExpressions.Regex.Match(k, @"acilDurumlar\[(\d+)\]");
                    return match.Success ? int.Parse(match.Groups[1].Value) : -1;
                }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

                foreach (var index in acilDurumKeys)
                {
                    var acilDurumAdi = form[$"acilDurumlar[{index}].AcilDurumAdi"].ToString();
                    if (!string.IsNullOrWhiteSpace(acilDurumAdi))
                    {
                        var acilDurum = new OkulİSGAlanAcilDurum
                        {
                            AcilDurumAdi = acilDurumAdi,
                            Aciklama = form[$"acilDurumlar[{index}].Aciklama"].ToString(),
                            YapilacakIslemler = form[$"acilDurumlar[{index}].YapilacakIslemler"].ToString(),
                            IletisimBilgisi = form[$"acilDurumlar[{index}].IletisimBilgisi"].ToString(),
                            SiraNo = int.TryParse(form[$"acilDurumlar[{index}].SiraNo"].ToString(), out int sira) ? sira : index
                        };
                        formAcilDurumlar.Add(acilDurum);
                    }
                }

                // İlk Yardımcıları oku
                var formIlkyardimcilar = new List<OkulİSGAlanIlkyardimci>();
                var ilkyardimciKeys = form.Keys.Where(k => k.StartsWith("ilkyardimcilar[")).Select(k => 
                {
                    var match = System.Text.RegularExpressions.Regex.Match(k, @"ilkyardimcilar\[(\d+)\]");
                    return match.Success ? int.Parse(match.Groups[1].Value) : -1;
                }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

                foreach (var index in ilkyardimciKeys)
                {
                    var adi = form[$"ilkyardimcilar[{index}].Adi"].ToString();
                    var soyadi = form[$"ilkyardimcilar[{index}].Soyadi"].ToString();
                    if (!string.IsNullOrWhiteSpace(adi) && !string.IsNullOrWhiteSpace(soyadi))
                    {
                        var ilkyardimci = new OkulİSGAlanIlkyardimci
                        {
                            Adi = adi,
                            Soyadi = soyadi,
                            Unvani = form[$"ilkyardimcilar[{index}].Unvani"].ToString(),
                            Telefon = form[$"ilkyardimcilar[{index}].Telefon"].ToString(),
                            Email = form[$"ilkyardimcilar[{index}].Email"].ToString(),
                            SertifikaNo = form[$"ilkyardimcilar[{index}].SertifikaNo"].ToString(),
                            SertifikaGecerlilikTarihi = DateTime.TryParse(form[$"ilkyardimcilar[{index}].SertifikaGecerlilikTarihi"].ToString(), out DateTime tarih) ? tarih : null,
                            SiraNo = int.TryParse(form[$"ilkyardimcilar[{index}].SiraNo"].ToString(), out int sira) ? sira : index
                        };
                        formIlkyardimcilar.Add(ilkyardimci);
                    }
                }

                request.isgAlan.OkulId = okulId;
                _isgAlanService.AddOrUpdate(request.isgAlan, formRiskliAlanlar, formAcilDurumlar, formIlkyardimcilar);

                TempData["SuccessMessage"] = "İSG alan bilgileri başarıyla kaydedildi.";
                return RedirectToAction("İSGAlan");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
                return RedirectToAction("İSGAlan");
            }
        }
        #endregion

        #region Yasal Şartlar
        [HttpGet]
        public IActionResult YasalSartlar()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var yasalSartlar = _yasalSartlarService.GetByOkulIdWithDetaylar(okulId);

            ViewBag.YasalSartlar = yasalSartlar;
            return View();
        }

        [HttpGet]
        public IActionResult YasalSartlarCreate()
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var yasalSartlar = _yasalSartlarService.GetByOkulIdWithDetaylar(okulId);

            if (yasalSartlar != null)
            {
                return RedirectToAction("YasalSartlarEdit", new { id = yasalSartlar.OkulYasalSartlarId });
            }

            ViewBag.YasalSartlar = new OkulYasalSartlar { OkulId = okulId };
            ViewBag.Detaylar = new List<OkulYasalSartlarDetay>();
            return View();
        }

        [HttpGet]
        public IActionResult YasalSartlarEdit(int id)
        {
            var check = CheckOkulYetkilisi();
            if (check != null) return check;

            var okulId = GetOkulId();
            var yasalSartlar = _yasalSartlarService.GetByOkulIdWithDetaylar(okulId);

            if (yasalSartlar == null || yasalSartlar.OkulYasalSartlarId != id)
            {
                TempData["ErrorMessage"] = "Kayıt bulunamadı.";
                return RedirectToAction("YasalSartlar");
            }

            ViewBag.YasalSartlar = yasalSartlar;
            ViewBag.Detaylar = yasalSartlar.OkulYasalSartlarDetaylar ?? new List<OkulYasalSartlarDetay>();
            return View("YasalSartlarCreate");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult YasalSartlarSave(OkulYasalSartlarRequest request)
        {
            try
            {
                var okulId = GetOkulId();
                if (okulId == 0)
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("YasalSartlar");
                }

                // Model binding kontrolü
                if (request == null)
                {
                    request = new OkulYasalSartlarRequest();
                }

                if (request.yasalSartlar == null)
                {
                    request.yasalSartlar = new OkulYasalSartlar();
                }

                // Form'dan gelen detayları kontrol et
                var formDetaylar = new List<OkulYasalSartlarDetay>();
                var form = HttpContext.Request.Form;
                
                // Form'dan detayları oku
                var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k => 
                {
                    var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                    return match.Success ? int.Parse(match.Groups[1].Value) : -1;
                }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

                foreach (var index in detayKeys)
                {
                    var mevzuatAdi = form[$"detaylar[{index}].MevzuatAdi"].ToString();
                    if (!string.IsNullOrWhiteSpace(mevzuatAdi))
                    {
                        var detay = new OkulYasalSartlarDetay
                        {
                            MevzuatAdi = mevzuatAdi,
                            MevzuatNo = form[$"detaylar[{index}].MevzuatNo"].ToString(),
                            MevzuatTipi = form[$"detaylar[{index}].MevzuatTipi"].ToString(),
                            Aciklama = form[$"detaylar[{index}].Aciklama"].ToString(),
                            GecerlilikTarihi = DateTime.TryParse(form[$"detaylar[{index}].GecerlilikTarihi"].ToString(), out DateTime tarih) ? tarih : null,
                            SiraNo = int.TryParse(form[$"detaylar[{index}].SiraNo"].ToString(), out int sira) ? sira : index
                        };
                        formDetaylar.Add(detay);
                    }
                }

                request.yasalSartlar.OkulId = okulId;
                _yasalSartlarService.AddOrUpdate(request.yasalSartlar, formDetaylar);

                TempData["SuccessMessage"] = "Yasal şartlar bilgileri başarıyla kaydedildi.";
                return RedirectToAction("YasalSartlar");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
                return RedirectToAction("YasalSartlar");
            }
        }
        #endregion

        #region İç ve Dış Hususlar İzleme
    [HttpGet]
    public IActionResult IcDisHususIzleme()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        var izleme = _icDisHususIzlemeService.GetByOkulIdWithDetaylar(okulId);

        ViewBag.Okul = okul;
        ViewBag.Izleme = izleme;
        return View();
    }

    [HttpGet]
    public IActionResult IcDisHususIzlemeCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        var izleme = _icDisHususIzlemeService.GetByOkulIdWithDetaylar(okulId);

        if (izleme != null)
        {
            return RedirectToAction("IcDisHususIzlemeEdit", new { id = izleme.OkulIcDisHususIzlemeId });
        }

        ViewBag.Okul = okul;
        ViewBag.Izleme = new OkulIcDisHususIzleme { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulIcDisHususIzlemeDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult IcDisHususIzlemeEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        var izleme = _icDisHususIzlemeService.GetByOkulIdWithDetaylar(okulId);

        if (izleme == null || izleme.OkulIcDisHususIzlemeId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("IcDisHususIzleme");
        }

        ViewBag.Okul = okul;
        ViewBag.Izleme = izleme;
        ViewBag.Detaylar = izleme.OkulIcDisHususIzlemeDetaylar ?? new List<OkulIcDisHususIzlemeDetay>();
        return View("IcDisHususIzlemeCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult IcDisHususIzlemeSave(OkulIcDisHususIzlemeRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("IcDisHususIzleme");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulIcDisHususIzlemeRequest();
            }

            if (request.izleme == null)
            {
                request.izleme = new OkulIcDisHususIzleme();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulIcDisHususIzlemeDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulIcDisHususIzlemeDetay>();
            var form = HttpContext.Request.Form;
            
            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k => 
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var paydasAdiKey = $"detaylar[{index}].PaydasAdi";
                var paydasAdi = form[paydasAdiKey].ToString();
                if (!string.IsNullOrWhiteSpace(paydasAdi))
                {
                    // Form'dan değerleri güvenli şekilde al
                    var paydasTipiKey = $"detaylar[{index}].PaydasTipi";
                    var izlemeYontemiKey = $"detaylar[{index}].IzlemeYontemi";
                    var gozdenGecirmeSikligiKey = $"detaylar[{index}].GozdenGecirmeSikligi";
                    var sorumluKey = $"detaylar[{index}].Sorumlu";
                    var ilgiliStandartlarKey = $"detaylar[{index}].IlgiliStandartlar";
                    var siraNoKey = $"detaylar[{index}].SiraNo";
                    
                    var paydasTipiValue = form.ContainsKey(paydasTipiKey) ? form[paydasTipiKey].ToString() : null;
                    var izlemeYontemiValue = form.ContainsKey(izlemeYontemiKey) ? form[izlemeYontemiKey].ToString() : null;
                    var gozdenGecirmeSikligiValue = form.ContainsKey(gozdenGecirmeSikligiKey) ? form[gozdenGecirmeSikligiKey].ToString() : null;
                    var sorumluValue = form.ContainsKey(sorumluKey) ? form[sorumluKey].ToString() : null;
                    var ilgiliStandartlarValue = form.ContainsKey(ilgiliStandartlarKey) ? form[ilgiliStandartlarKey].ToString() : null;
                    var siraNoValue = form.ContainsKey(siraNoKey) ? form[siraNoKey].ToString() : index.ToString();
                    
                    var detay = new OkulIcDisHususIzlemeDetay
                    {
                        PaydasAdi = paydasAdi,
                        PaydasTipi = !string.IsNullOrWhiteSpace(paydasTipiValue) ? paydasTipiValue : null,
                        IzlemeYontemi = !string.IsNullOrWhiteSpace(izlemeYontemiValue) ? izlemeYontemiValue : null,
                        GozdenGecirmeSikligi = !string.IsNullOrWhiteSpace(gozdenGecirmeSikligiValue) ? gozdenGecirmeSikligiValue : null,
                        Sorumlu = !string.IsNullOrWhiteSpace(sorumluValue) ? sorumluValue : null,
                        IlgiliStandartlar = !string.IsNullOrWhiteSpace(ilgiliStandartlarValue) ? ilgiliStandartlarValue : null,
                        SiraNo = int.TryParse(siraNoValue, out int sira) ? sira : index
                    };
                    formDetaylar.Add(detay);
                }
            }

            request.izleme.OkulId = okulId;
            _icDisHususIzlemeService.AddOrUpdate(request.izleme, formDetaylar);

            // Kayıt sonrası listeleme sayfasına yönlendir
            TempData["SuccessMessage"] = "İç ve Dış Hususlar İzleme bilgileri başarıyla kaydedildi.";
            return RedirectToAction("IcDisHususIzleme");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
            return RedirectToAction("IcDisHususIzleme");
        }
    }
    #endregion

    #region İç ve Dış Hususlar Değerlendirme
    [HttpGet]
    public IActionResult IcDisHususDegerlendirme()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        var degerlendirme = _icDisHususDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);

        ViewBag.Okul = okul;
        ViewBag.Degerlendirme = degerlendirme;
        return View();
    }

    [HttpGet]
    public IActionResult IcDisHususDegerlendirmeCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        var degerlendirme = _icDisHususDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);

        if (degerlendirme != null)
        {
            return RedirectToAction("IcDisHususDegerlendirmeEdit", new { id = degerlendirme.OkulIcDisHususDegerlendirmeId });
        }

        ViewBag.Okul = okul;
        ViewBag.Degerlendirme = new OkulIcDisHususDegerlendirme { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulIcDisHususDegerlendirmeDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult IcDisHususDegerlendirmeEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        var degerlendirme = _icDisHususDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);

        if (degerlendirme == null || degerlendirme.OkulIcDisHususDegerlendirmeId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("IcDisHususDegerlendirme");
        }

        ViewBag.Okul = okul;
        ViewBag.Degerlendirme = degerlendirme;
        ViewBag.Detaylar = degerlendirme.OkulIcDisHususDegerlendirmeDetaylar ?? new List<OkulIcDisHususDegerlendirmeDetay>();
        return View("IcDisHususDegerlendirmeCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult IcDisHususDegerlendirmeSave(OkulIcDisHususDegerlendirmeRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("IcDisHususDegerlendirme");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulIcDisHususDegerlendirmeRequest();
            }

            if (request.degerlendirme == null)
            {
                request.degerlendirme = new OkulIcDisHususDegerlendirme();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulIcDisHususDegerlendirmeDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulIcDisHususDegerlendirmeDetay>();
            var form = HttpContext.Request.Form;
            
            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k => 
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var paydasAdiKey = $"detaylar[{index}].PaydasAdi";
                var paydasAdi = form[paydasAdiKey].ToString();
                if (!string.IsNullOrWhiteSpace(paydasAdi))
                {
                    // Form'dan değerleri güvenli şekilde al
                    var paydasTipiKey = $"detaylar[{index}].PaydasTipi";
                    var etkisiKey = $"detaylar[{index}].Etkisi";
                    var onemDerecesiKey = $"detaylar[{index}].OnemDerecesi";
                    var riskFirsatKey = $"detaylar[{index}].RiskFirsat";
                    var alinacakAksiyonKey = $"detaylar[{index}].AlinacakAksiyon";
                    var sorumluKey = $"detaylar[{index}].Sorumlu";
                    var ilgiliStandartKey = $"detaylar[{index}].IlgiliStandart";
                    var siraNoKey = $"detaylar[{index}].SiraNo";
                    
                    var paydasTipiValue = form.ContainsKey(paydasTipiKey) ? form[paydasTipiKey].ToString() : null;
                    var etkisiValue = form.ContainsKey(etkisiKey) ? form[etkisiKey].ToString() : null;
                    var onemDerecesiValue = form.ContainsKey(onemDerecesiKey) ? form[onemDerecesiKey].ToString() : null;
                    var riskFirsatValue = form.ContainsKey(riskFirsatKey) ? form[riskFirsatKey].ToString() : null;
                    var alinacakAksiyonValue = form.ContainsKey(alinacakAksiyonKey) ? form[alinacakAksiyonKey].ToString() : null;
                    var sorumluValue = form.ContainsKey(sorumluKey) ? form[sorumluKey].ToString() : null;
                    var ilgiliStandartValue = form.ContainsKey(ilgiliStandartKey) ? form[ilgiliStandartKey].ToString() : null;
                    var siraNoValue = form.ContainsKey(siraNoKey) ? form[siraNoKey].ToString() : index.ToString();
                    
                    var detay = new OkulIcDisHususDegerlendirmeDetay
                    {
                        PaydasAdi = paydasAdi,
                        PaydasTipi = !string.IsNullOrWhiteSpace(paydasTipiValue) ? paydasTipiValue : null,
                        Etkisi = !string.IsNullOrWhiteSpace(etkisiValue) ? etkisiValue : null,
                        OnemDerecesi = int.TryParse(onemDerecesiValue, out int onem) && onem >= 1 && onem <= 5 ? onem : null,
                        RiskFirsat = !string.IsNullOrWhiteSpace(riskFirsatValue) ? riskFirsatValue : null,
                        AlinacakAksiyon = !string.IsNullOrWhiteSpace(alinacakAksiyonValue) ? alinacakAksiyonValue : null,
                        Sorumlu = !string.IsNullOrWhiteSpace(sorumluValue) ? sorumluValue : null,
                        IlgiliStandart = !string.IsNullOrWhiteSpace(ilgiliStandartValue) ? ilgiliStandartValue : null,
                        SiraNo = int.TryParse(siraNoValue, out int sira) ? sira : index
                    };
                    formDetaylar.Add(detay);
                }
            }

            request.degerlendirme.OkulId = okulId;
            _icDisHususDegerlendirmeService.AddOrUpdate(request.degerlendirme, formDetaylar);

            // Kayıt sonrası listeleme sayfasına yönlendir
            TempData["SuccessMessage"] = "İç ve Dış Hususlar Değerlendirme bilgileri başarıyla kaydedildi.";
            return RedirectToAction("IcDisHususDegerlendirme");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
            return RedirectToAction("IcDisHususDegerlendirme");
        }
    }
    #endregion

    #region İç Paydaş Anketi
    [HttpGet]
    public IActionResult IcPaydasAnket()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var anket = _icPaydasAnketService.GetByOkulIdWithSorular(okulId);

        ViewBag.Anket = anket;
        return View();
    }

    [HttpGet]
    public IActionResult IcPaydasAnketCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var anket = _icPaydasAnketService.GetByOkulIdWithSorular(okulId);

        if (anket != null)
        {
            return RedirectToAction("IcPaydasAnketEdit", new { id = anket.OkulIcPaydasAnketId });
        }

        ViewBag.Anket = new OkulIcPaydasAnket { OkulId = okulId };
        ViewBag.Sorular = new List<OkulIcPaydasAnketSoru>();
        return View();
    }

    [HttpGet]
    public IActionResult IcPaydasAnketEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var anket = _icPaydasAnketService.GetByOkulIdWithSorular(okulId);

        if (anket == null || anket.OkulIcPaydasAnketId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("IcPaydasAnket");
        }

        ViewBag.Anket = anket;
        ViewBag.Sorular = anket.OkulIcPaydasAnketSorular ?? new List<OkulIcPaydasAnketSoru>();
        return View("IcPaydasAnketCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult IcPaydasAnketSave(OkulIcPaydasAnketRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("IcPaydasAnket");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulIcPaydasAnketRequest();
            }

            if (request.anket == null)
            {
                request.anket = new OkulIcPaydasAnket();
            }

            if (request.sorular == null)
            {
                request.sorular = new List<OkulIcPaydasAnketSoru>();
            }

            // Form'dan gelen soruları kontrol et
            var formSorular = new List<OkulIcPaydasAnketSoru>();
            var form = HttpContext.Request.Form;

            // Form'dan soruları oku
            var soruKeys = form.Keys.Where(k => k.StartsWith("sorular[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"sorular\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in soruKeys)
            {
                var soruMetniKey = $"sorular[{index}].SoruMetni";
                var soruMetni = form[soruMetniKey].ToString();
                if (!string.IsNullOrWhiteSpace(soruMetni))
                {
                    var siraNoKey = $"sorular[{index}].SiraNo";
                    var siraNoValue = form.ContainsKey(siraNoKey) ? form[siraNoKey].ToString() : index.ToString();

                    var soru = new OkulIcPaydasAnketSoru
                    {
                        SoruMetni = soruMetni,
                        SiraNo = int.TryParse(siraNoValue, out int sira) ? sira : index
                    };
                    formSorular.Add(soru);
                }
            }

            request.anket.OkulId = okulId;
            _icPaydasAnketService.AddOrUpdate(request.anket, formSorular);

            // Kayıt sonrası listeleme sayfasına yönlendir
            TempData["SuccessMessage"] = "Anket soruları başarıyla kaydedildi.";
            return RedirectToAction("IcPaydasAnket");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
            return RedirectToAction("IcPaydasAnket");
        }
    }
    #endregion

    #region Dış Paydaş Anketi
    [HttpGet]
    public IActionResult DisPaydasAnket()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var anket = _disPaydasAnketService.GetByOkulIdWithSorular(okulId);

        ViewBag.Anket = anket;
        return View();
    }

    [HttpGet]
    public IActionResult DisPaydasAnketCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var anket = _disPaydasAnketService.GetByOkulIdWithSorular(okulId);

        if (anket != null)
        {
            return RedirectToAction("DisPaydasAnketEdit", new { id = anket.OkulDisPaydasAnketId });
        }

        ViewBag.Anket = new OkulDisPaydasAnket { OkulId = okulId };
        ViewBag.Sorular = new List<OkulDisPaydasAnketSoru>();
        return View();
    }

    [HttpGet]
    public IActionResult DisPaydasAnketEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var anket = _disPaydasAnketService.GetByOkulIdWithSorular(okulId);

        if (anket == null || anket.OkulDisPaydasAnketId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("DisPaydasAnket");
        }

        ViewBag.Anket = anket;
        ViewBag.Sorular = anket.OkulDisPaydasAnketSorular ?? new List<OkulDisPaydasAnketSoru>();
        return View("DisPaydasAnketCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DisPaydasAnketSave(OkulDisPaydasAnketRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("DisPaydasAnket");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulDisPaydasAnketRequest();
            }

            if (request.anket == null)
            {
                request.anket = new OkulDisPaydasAnket();
            }

            if (request.sorular == null)
            {
                request.sorular = new List<OkulDisPaydasAnketSoru>();
            }

            // Form'dan gelen soruları kontrol et
            var formSorular = new List<OkulDisPaydasAnketSoru>();
            var form = HttpContext.Request.Form;

            // Form'dan soruları oku
            var soruKeys = form.Keys.Where(k => k.StartsWith("sorular[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"sorular\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in soruKeys)
            {
                var soruMetniKey = $"sorular[{index}].SoruMetni";
                var soruMetni = form[soruMetniKey].ToString();
                if (!string.IsNullOrWhiteSpace(soruMetni))
                {
                    var siraNoKey = $"sorular[{index}].SiraNo";
                    var siraNoValue = form.ContainsKey(siraNoKey) ? form[siraNoKey].ToString() : index.ToString();

                    var soru = new OkulDisPaydasAnketSoru
                    {
                        SoruMetni = soruMetni,
                        SiraNo = int.TryParse(siraNoValue, out int sira) ? sira : index
                    };
                    formSorular.Add(soru);
                }
            }

            request.anket.OkulId = okulId;
            _disPaydasAnketService.AddOrUpdate(request.anket, formSorular);

            // Kayıt sonrası listeleme sayfasına yönlendir
            TempData["SuccessMessage"] = "Anket soruları başarıyla kaydedildi.";
            return RedirectToAction("DisPaydasAnket");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
            return RedirectToAction("DisPaydasAnket");
        }
    }
    #endregion

    #region İlgili Taraf Analizi
    [HttpGet]
    public IActionResult IlgiliTarafAnalizi()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var analiz = _ilgiliTarafAnaliziService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.Analiz = analiz;
        return View();
    }

    [HttpGet]
    public IActionResult IlgiliTarafAnaliziCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var analiz = _ilgiliTarafAnaliziService.GetByOkulIdWithDetaylar(okulId);

        if (analiz != null)
        {
            return RedirectToAction("IlgiliTarafAnaliziEdit", new { id = analiz.OkulIlgiliTarafAnaliziId });
        }

        ViewBag.Analiz = new OkulIlgiliTarafAnalizi { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulIlgiliTarafAnaliziDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult IlgiliTarafAnaliziEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var analiz = _ilgiliTarafAnaliziService.GetByOkulIdWithDetaylar(okulId);

        if (analiz == null || analiz.OkulIlgiliTarafAnaliziId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("IlgiliTarafAnalizi");
        }

        ViewBag.Analiz = analiz;
        ViewBag.Detaylar = analiz.OkulIlgiliTarafAnaliziDetaylar ?? new List<OkulIlgiliTarafAnaliziDetay>();
        return View("IlgiliTarafAnaliziCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult IlgiliTarafAnaliziSave(OkulIlgiliTarafAnaliziRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("IlgiliTarafAnalizi");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulIlgiliTarafAnaliziRequest();
            }

            if (request.analiz == null)
            {
                request.analiz = new OkulIlgiliTarafAnalizi();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulIlgiliTarafAnaliziDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulIlgiliTarafAnaliziDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var ilgiliTarafKey = $"detaylar[{index}].IlgiliTaraf";
                var ilgiliTaraf = form[ilgiliTarafKey].ToString();
                if (!string.IsNullOrWhiteSpace(ilgiliTaraf))
                {
                    var beklentilerKey = $"detaylar[{index}].Beklentiler";
                    var etkisiKey = $"detaylar[{index}].Etkisi";
                    var izlemeYontemiKey = $"detaylar[{index}].IzlemeYontemi";
                    var siklikKey = $"detaylar[{index}].Siklik";
                    var sorumluKey = $"detaylar[{index}].Sorumlu";
                    var ilgiliStandartlarKey = $"detaylar[{index}].IlgiliStandartlar";
                    var siraNoKey = $"detaylar[{index}].SiraNo";

                    var beklentilerValue = form.ContainsKey(beklentilerKey) ? form[beklentilerKey].ToString() : null;
                    var etkisiValue = form.ContainsKey(etkisiKey) ? form[etkisiKey].ToString() : null;
                    var izlemeYontemiValue = form.ContainsKey(izlemeYontemiKey) ? form[izlemeYontemiKey].ToString() : null;
                    var siklikValue = form.ContainsKey(siklikKey) ? form[siklikKey].ToString() : null;
                    var sorumluValue = form.ContainsKey(sorumluKey) ? form[sorumluKey].ToString() : null;
                    var ilgiliStandartlarValue = form.ContainsKey(ilgiliStandartlarKey) ? form[ilgiliStandartlarKey].ToString() : null;
                    var siraNoValue = form.ContainsKey(siraNoKey) ? form[siraNoKey].ToString() : index.ToString();

                    var detay = new OkulIlgiliTarafAnaliziDetay
                    {
                        IlgiliTaraf = ilgiliTaraf,
                        Beklentiler = !string.IsNullOrWhiteSpace(beklentilerValue) ? beklentilerValue : null,
                        Etkisi = !string.IsNullOrWhiteSpace(etkisiValue) ? etkisiValue : null,
                        IzlemeYontemi = !string.IsNullOrWhiteSpace(izlemeYontemiValue) ? izlemeYontemiValue : null,
                        Siklik = !string.IsNullOrWhiteSpace(siklikValue) ? siklikValue : null,
                        Sorumlu = !string.IsNullOrWhiteSpace(sorumluValue) ? sorumluValue : null,
                        IlgiliStandartlar = !string.IsNullOrWhiteSpace(ilgiliStandartlarValue) ? ilgiliStandartlarValue : null,
                        SiraNo = int.TryParse(siraNoValue, out int sira) ? sira : index
                    };
                    formDetaylar.Add(detay);
                }
            }

            request.analiz.OkulId = okulId;
            _ilgiliTarafAnaliziService.AddOrUpdate(request.analiz, formDetaylar);

            // Kayıt sonrası listeleme sayfasına yönlendir
            TempData["SuccessMessage"] = "İlgili Taraf Analizi bilgileri başarıyla kaydedildi.";
            return RedirectToAction("IlgiliTarafAnalizi");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
            return RedirectToAction("IlgiliTarafAnalizi");
        }
    }
    #endregion

    #region Risk Değerlendirme
    [HttpGet]
    public IActionResult RiskDegerlendirme()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var degerlendirme = _riskDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.Degerlendirme = degerlendirme;
        return View();
    }

    [HttpGet]
    public IActionResult RiskDegerlendirmeCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var degerlendirme = _riskDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);

        if (degerlendirme != null)
        {
            return RedirectToAction("RiskDegerlendirmeEdit", new { id = degerlendirme.OkulRiskDegerlendirmeId });
        }

        ViewBag.Degerlendirme = new OkulRiskDegerlendirme { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulRiskDegerlendirmeDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult RiskDegerlendirmeEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var degerlendirme = _riskDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);

        if (degerlendirme == null || degerlendirme.OkulRiskDegerlendirmeId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("RiskDegerlendirme");
        }

        ViewBag.Degerlendirme = degerlendirme;
        ViewBag.Detaylar = degerlendirme.OkulRiskDegerlendirmeDetaylar ?? new List<OkulRiskDegerlendirmeDetay>();
        return View("RiskDegerlendirmeCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RiskDegerlendirmeSave(OkulRiskDegerlendirmeRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("RiskDegerlendirme");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulRiskDegerlendirmeRequest();
            }

            if (request.degerlendirme == null)
            {
                request.degerlendirme = new OkulRiskDegerlendirme();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulRiskDegerlendirmeDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulRiskDegerlendirmeDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var bolumBirimKey = $"detaylar[{index}].BolumBirim";
                var bolumBirim = form[bolumBirimKey].ToString();
                if (!string.IsNullOrWhiteSpace(bolumBirim))
                {
                    var tehlikeKaynagiKey = $"detaylar[{index}].TehlikeKaynagi";
                    var tehlikeKey = $"detaylar[{index}].Tehlike";
                    var tespitEdilenRiskKey = $"detaylar[{index}].TespitEdilenRisk";
                    var olasilikKey = $"detaylar[{index}].Olasilik";
                    var siddetKey = $"detaylar[{index}].Siddet";
                    var alinacakOnlemlerKey = $"detaylar[{index}].AlinacakOnlemler";
                    var riskNoKey = $"detaylar[{index}].RiskNo";

                    var tehlikeKaynagiValue = form.ContainsKey(tehlikeKaynagiKey) ? form[tehlikeKaynagiKey].ToString() : null;
                    var tehlikeValue = form.ContainsKey(tehlikeKey) ? form[tehlikeKey].ToString() : null;
                    var tespitEdilenRiskValue = form.ContainsKey(tespitEdilenRiskKey) ? form[tespitEdilenRiskKey].ToString() : null;
                    var olasilikValue = form.ContainsKey(olasilikKey) ? form[olasilikKey].ToString() : "1";
                    var siddetValue = form.ContainsKey(siddetKey) ? form[siddetKey].ToString() : "1";
                    var alinacakOnlemlerValue = form.ContainsKey(alinacakOnlemlerKey) ? form[alinacakOnlemlerKey].ToString() : null;
                    var riskNoValue = form.ContainsKey(riskNoKey) ? form[riskNoKey].ToString() : index.ToString();

                    int olasilik = int.TryParse(olasilikValue, out int o) ? o : 1;
                    int siddet = int.TryParse(siddetValue, out int s) ? s : 1;
                    int riskPuani = olasilik * siddet;

                    var detay = new OkulRiskDegerlendirmeDetay
                    {
                        BolumBirim = bolumBirim,
                        TehlikeKaynagi = !string.IsNullOrWhiteSpace(tehlikeKaynagiValue) ? tehlikeKaynagiValue : null,
                        Tehlike = !string.IsNullOrWhiteSpace(tehlikeValue) ? tehlikeValue : null,
                        TespitEdilenRisk = !string.IsNullOrWhiteSpace(tespitEdilenRiskValue) ? tespitEdilenRiskValue : null,
                        Olasilik = olasilik,
                        Siddet = siddet,
                        RiskPuani = riskPuani,
                        AlinacakOnlemler = !string.IsNullOrWhiteSpace(alinacakOnlemlerValue) ? alinacakOnlemlerValue : null,
                        RiskNo = int.TryParse(riskNoValue, out int rn) ? rn : index
                    };
                    formDetaylar.Add(detay);
                }
            }

            request.degerlendirme.OkulId = okulId;
            _riskDegerlendirmeService.AddOrUpdate(request.degerlendirme, formDetaylar);

            // Kayıt sonrası listeleme sayfasına yönlendir
            TempData["SuccessMessage"] = "Risk Değerlendirme bilgileri başarıyla kaydedildi.";
            return RedirectToAction("RiskDegerlendirme");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
            return RedirectToAction("RiskDegerlendirme");
        }
    }
    #endregion

    #region Değişiklik Değerlendirme
    [HttpGet]
    public IActionResult DegisiklikDegerlendirme()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var degerlendirme = _degisiklikDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.Degerlendirme = degerlendirme;
        return View();
    }

    [HttpGet]
    public IActionResult DegisiklikDegerlendirmeCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var degerlendirme = _degisiklikDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);

        if (degerlendirme != null)
        {
            return RedirectToAction("DegisiklikDegerlendirmeEdit", new { id = degerlendirme.OkulDegisiklikDegerlendirmeId });
        }

        ViewBag.Degerlendirme = new OkulDegisiklikDegerlendirme { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulDegisiklikDegerlendirmeDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult DegisiklikDegerlendirmeEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var degerlendirme = _degisiklikDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);

        if (degerlendirme == null || degerlendirme.OkulDegisiklikDegerlendirmeId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("DegisiklikDegerlendirme");
        }

        ViewBag.Degerlendirme = degerlendirme;
        ViewBag.Detaylar = degerlendirme.OkulDegisiklikDegerlendirmeDetaylar ?? new List<OkulDegisiklikDegerlendirmeDetay>();
        return View("DegisiklikDegerlendirmeCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DegisiklikDegerlendirmeSave(OkulDegisiklikDegerlendirmeRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("DegisiklikDegerlendirme");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulDegisiklikDegerlendirmeRequest();
            }

            if (request.degerlendirme == null)
            {
                request.degerlendirme = new OkulDegisiklikDegerlendirme();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulDegisiklikDegerlendirmeDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulDegisiklikDegerlendirmeDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var talepTarihiKey = $"detaylar[{index}].TalepTarihi";
                var talepTarihi = form[talepTarihiKey].ToString();
                if (!string.IsNullOrWhiteSpace(talepTarihi))
                {
                    var degerlendirmeKriterleriKey = $"detaylar[{index}].DegerlendirmeKriterleri";
                    var riskFirsatAnaliziKey = $"detaylar[{index}].RiskFirsatAnalizi";
                    var onayDurumuKey = $"detaylar[{index}].OnayDurumu";
                    var sorumluKisiKey = $"detaylar[{index}].SorumluKisi";
                    var uygulamaTarihiKey = $"detaylar[{index}].UygulamaTarihi";
                    var izlemeSonucuKey = $"detaylar[{index}].IzlemeSonucu";

                    var degerlendirmeKriterleriValue = form.ContainsKey(degerlendirmeKriterleriKey) ? form[degerlendirmeKriterleriKey].ToString() : null;
                    var riskFirsatAnaliziValue = form.ContainsKey(riskFirsatAnaliziKey) ? form[riskFirsatAnaliziKey].ToString() : "Risk";
                    var onayDurumuValue = form.ContainsKey(onayDurumuKey) ? form[onayDurumuKey].ToString() : "Onaylandı";
                    var sorumluKisiValue = form.ContainsKey(sorumluKisiKey) ? form[sorumluKisiKey].ToString() : null;
                    var uygulamaTarihiValue = form.ContainsKey(uygulamaTarihiKey) ? form[uygulamaTarihiKey].ToString() : null;
                    var izlemeSonucuValue = form.ContainsKey(izlemeSonucuKey) ? form[izlemeSonucuKey].ToString() : null;

                    DateTime talepTarihiDate = DateTime.TryParse(talepTarihi, out DateTime tt) ? tt : DateTime.Now;
                    DateTime? uygulamaTarihiDate = !string.IsNullOrWhiteSpace(uygulamaTarihiValue) && DateTime.TryParse(uygulamaTarihiValue, out DateTime ut) ? ut : null;

                    var detay = new OkulDegisiklikDegerlendirmeDetay
                    {
                        TalepTarihi = talepTarihiDate,
                        DegerlendirmeKriterleri = !string.IsNullOrWhiteSpace(degerlendirmeKriterleriValue) ? degerlendirmeKriterleriValue : null,
                        RiskFirsatAnalizi = riskFirsatAnaliziValue,
                        OnayDurumu = onayDurumuValue,
                        SorumluKisi = !string.IsNullOrWhiteSpace(sorumluKisiValue) ? sorumluKisiValue : null,
                        UygulamaTarihi = uygulamaTarihiDate,
                        IzlemeSonucu = !string.IsNullOrWhiteSpace(izlemeSonucuValue) ? izlemeSonucuValue : null
                    };
                    formDetaylar.Add(detay);
                }
            }

            request.degerlendirme.OkulId = okulId;
            _degisiklikDegerlendirmeService.AddOrUpdate(request.degerlendirme, formDetaylar);

            // Kayıt sonrası listeleme sayfasına yönlendir
            TempData["SuccessMessage"] = "Değişiklik Değerlendirme bilgileri başarıyla kaydedildi.";
            return RedirectToAction("DegisiklikDegerlendirme");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
            return RedirectToAction("DegisiklikDegerlendirme");
        }
    }
    #endregion

    #region Kaynak Planlama
    [HttpGet]
    public IActionResult KaynakPlanlama()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var planlama = _kaynakPlanlamaService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.Planlama = planlama;
        return View();
    }

    [HttpGet]
    public IActionResult KaynakPlanlamaCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var planlama = _kaynakPlanlamaService.GetByOkulIdWithDetaylar(okulId);

        if (planlama != null)
        {
            return RedirectToAction("KaynakPlanlamaEdit", new { id = planlama.OkulKaynakPlanlamaId });
        }

        ViewBag.Planlama = new OkulKaynakPlanlama { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulKaynakPlanlamaDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult KaynakPlanlamaEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var planlama = _kaynakPlanlamaService.GetByOkulIdWithDetaylar(okulId);

        if (planlama == null || planlama.OkulKaynakPlanlamaId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("KaynakPlanlama");
        }

        ViewBag.Planlama = planlama;
        ViewBag.Detaylar = planlama.OkulKaynakPlanlamaDetaylar ?? new List<OkulKaynakPlanlamaDetay>();
        return View("KaynakPlanlamaCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult KaynakPlanlamaSave(OkulKaynakPlanlamaRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("KaynakPlanlama");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulKaynakPlanlamaRequest();
            }

            if (request.planlama == null)
            {
                request.planlama = new OkulKaynakPlanlama();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulKaynakPlanlamaDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulKaynakPlanlamaDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var kaynakTuruKey = $"detaylar[{index}].KaynakTuru";
                var kaynakTuru = form[kaynakTuruKey].ToString();
                if (!string.IsNullOrWhiteSpace(kaynakTuru))
                {
                    var ihtiyacTanimiKey = $"detaylar[{index}].IhtiyacTanimi";
                    var sorumluKey = $"detaylar[{index}].Sorumlu";
                    var baslangicTarihiKey = $"detaylar[{index}].BaslangicTarihi";
                    var bitisTarihiKey = $"detaylar[{index}].BitisTarihi";
                    var izlemeYontemiKey = $"detaylar[{index}].IzlemeYontemi";
                    var durumKey = $"detaylar[{index}].Durum";

                    var detay = new OkulKaynakPlanlamaDetay
                    {
                        KaynakTuru = kaynakTuru,
                        IhtiyacTanimi = form[ihtiyacTanimiKey].ToString(),
                        Sorumlu = form[sorumluKey].ToString(),
                        IzlemeYontemi = form[izlemeYontemiKey].ToString(),
                        Durum = form[durumKey].ToString()
                    };

                    // Tarih alanlarını parse et
                    if (DateTime.TryParse(form[baslangicTarihiKey].ToString(), out DateTime baslangicTarihi))
                    {
                        detay.BaslangicTarihi = baslangicTarihi;
                    }

                    if (DateTime.TryParse(form[bitisTarihiKey].ToString(), out DateTime bitisTarihi))
                    {
                        detay.BitisTarihi = bitisTarihi;
                    }

                    formDetaylar.Add(detay);
                }
            }

            request.planlama.OkulId = okulId;
            request.detaylar = formDetaylar;

            _kaynakPlanlamaService.AddOrUpdate(request.planlama, request.detaylar);

            TempData["SuccessMessage"] = "Kaynak planlama başarıyla kaydedildi.";
            return RedirectToAction("KaynakPlanlama");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Hata: {ex.Message}";
            return RedirectToAction("KaynakPlanlama");
        }
    }
    #endregion

    #region Ekipman Envanteri
    [HttpGet]
    public IActionResult EkipmanEnvanteri()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var envanter = _ekipmanEnvanteriService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.Envanter = envanter;
        return View();
    }

    [HttpGet]
    public IActionResult EkipmanEnvanteriCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var envanter = _ekipmanEnvanteriService.GetByOkulIdWithDetaylar(okulId);

        if (envanter != null)
        {
            return RedirectToAction("EkipmanEnvanteriEdit", new { id = envanter.OkulEkipmanEnvanteriId });
        }

        ViewBag.Envanter = new OkulEkipmanEnvanteri { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulEkipmanEnvanteriDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult EkipmanEnvanteriEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var envanter = _ekipmanEnvanteriService.GetByOkulIdWithDetaylar(okulId);

        if (envanter == null || envanter.OkulEkipmanEnvanteriId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("EkipmanEnvanteri");
        }

        ViewBag.Envanter = envanter;
        ViewBag.Detaylar = envanter.OkulEkipmanEnvanteriDetaylar ?? new List<OkulEkipmanEnvanteriDetay>();
        return View("EkipmanEnvanteriCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EkipmanEnvanteriSave(OkulEkipmanEnvanteriRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("EkipmanEnvanteri");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulEkipmanEnvanteriRequest();
            }

            if (request.envanter == null)
            {
                request.envanter = new OkulEkipmanEnvanteri();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulEkipmanEnvanteriDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulEkipmanEnvanteriDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var envanterNoKey = $"detaylar[{index}].EnvanterNo";
                var envanterNo = form[envanterNoKey].ToString();
                if (!string.IsNullOrWhiteSpace(envanterNo))
                {
                    var ekipmanDonanimAdiKey = $"detaylar[{index}].EkipmanDonanimAdi";
                    var markaModelKey = $"detaylar[{index}].MarkaModel";
                    var adetKey = $"detaylar[{index}].Adet";
                    var kullanimYeriKey = $"detaylar[{index}].KullanimYeri";
                    var sorumluBirimKisiKey = $"detaylar[{index}].SorumluBirimKisi";
                    var bakimPeriyoduKey = $"detaylar[{index}].BakimPeriyodu";
                    var sonBakimTarihiKey = $"detaylar[{index}].SonBakimTarihi";
                    var durumKey = $"detaylar[{index}].Durum";

                    var detay = new OkulEkipmanEnvanteriDetay
                    {
                        EnvanterNo = envanterNo,
                        EkipmanDonanimAdi = form[ekipmanDonanimAdiKey].ToString(),
                        MarkaModel = form[markaModelKey].ToString(),
                        KullanimYeri = form[kullanimYeriKey].ToString(),
                        SorumluBirimKisi = form[sorumluBirimKisiKey].ToString(),
                        BakimPeriyodu = form[bakimPeriyoduKey].ToString(),
                        Durum = form[durumKey].ToString()
                    };

                    // Adet alanını parse et
                    if (int.TryParse(form[adetKey].ToString(), out int adet))
                    {
                        detay.Adet = adet;
                    }

                    // Son Bakım Tarihi alanını parse et
                    if (DateTime.TryParse(form[sonBakimTarihiKey].ToString(), out DateTime sonBakimTarihi))
                    {
                        detay.SonBakimTarihi = sonBakimTarihi;
                    }

                    formDetaylar.Add(detay);
                }
            }

            request.envanter.OkulId = okulId;
            request.detaylar = formDetaylar;

            _ekipmanEnvanteriService.AddOrUpdate(request.envanter, request.detaylar);

            TempData["SuccessMessage"] = "Ekipman envanteri başarıyla kaydedildi.";
            return RedirectToAction("EkipmanEnvanteri");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Hata: {ex.Message}";
            return RedirectToAction("EkipmanEnvanteri");
        }
    }
    #endregion

    #region Eğitim İhtiyaç
    [HttpGet]
    public IActionResult EgitimIhtiyac()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var egitimIhtiyac = _egitimIhtiyacService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.EgitimIhtiyac = egitimIhtiyac;
        return View();
    }

    [HttpGet]
    public IActionResult EgitimIhtiyacCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var egitimIhtiyac = _egitimIhtiyacService.GetByOkulIdWithDetaylar(okulId);

        if (egitimIhtiyac != null)
        {
            return RedirectToAction("EgitimIhtiyacEdit", new { id = egitimIhtiyac.OkulEgitimIhtiyacId });
        }

        ViewBag.EgitimIhtiyac = new OkulEgitimIhtiyac { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulEgitimIhtiyacDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult EgitimIhtiyacEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var egitimIhtiyac = _egitimIhtiyacService.GetByOkulIdWithDetaylar(okulId);

        if (egitimIhtiyac == null || egitimIhtiyac.OkulEgitimIhtiyacId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("EgitimIhtiyac");
        }

        ViewBag.EgitimIhtiyac = egitimIhtiyac;
        ViewBag.Detaylar = egitimIhtiyac.OkulEgitimIhtiyacDetaylar ?? new List<OkulEgitimIhtiyacDetay>();
        return View("EgitimIhtiyacCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EgitimIhtiyacSave(OkulEgitimIhtiyacRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("EgitimIhtiyac");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulEgitimIhtiyacRequest();
            }

            if (request.egitimIhtiyac == null)
            {
                request.egitimIhtiyac = new OkulEgitimIhtiyac();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulEgitimIhtiyacDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulEgitimIhtiyacDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var egitimKitlesiKey = $"detaylar[{index}].EgitimKitlesi";
                var egitimKitlesi = form[egitimKitlesiKey].ToString();
                if (!string.IsNullOrWhiteSpace(egitimKitlesi))
                {
                    var gorevTanimiKey = $"detaylar[{index}].GorevTanimi";
                    var alinacakEgitimKey = $"detaylar[{index}].AlinacakEgitim";
                    var egitimTuruKey = $"detaylar[{index}].EgitimTuru";
                    var oncelikKey = $"detaylar[{index}].Oncelik";
                    var tarihKey = $"detaylar[{index}].Tarih";
                    var sorumluKisiKey = $"detaylar[{index}].SorumluKisi";
                    var durumKey = $"detaylar[{index}].Durum";

                    var detay = new OkulEgitimIhtiyacDetay
                    {
                        EgitimKitlesi = egitimKitlesi,
                        GorevTanimi = form[gorevTanimiKey].ToString(),
                        AlinacakEgitim = form[alinacakEgitimKey].ToString(),
                        EgitimTuru = form[egitimTuruKey].ToString(),
                        Oncelik = form[oncelikKey].ToString(),
                        SorumluKisi = form[sorumluKisiKey].ToString(),
                        Durum = form[durumKey].ToString()
                    };

                    // Tarih alanını parse et
                    if (DateTime.TryParse(form[tarihKey].ToString(), out DateTime tarih))
                    {
                        detay.Tarih = tarih;
                    }

                    formDetaylar.Add(detay);
                }
            }

            request.egitimIhtiyac.OkulId = okulId;
            request.detaylar = formDetaylar;

            _egitimIhtiyacService.AddOrUpdate(request.egitimIhtiyac, request.detaylar);

            TempData["SuccessMessage"] = "Eğitim ihtiyaç başarıyla kaydedildi.";
            return RedirectToAction("EgitimIhtiyac");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Hata: {ex.Message}";
            return RedirectToAction("EgitimIhtiyac");
        }
    }
    #endregion

    #region İletişim
    [HttpGet]
    public IActionResult Iletisim()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var iletisim = _iletisimService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.Iletisim = iletisim;
        return View();
    }

    [HttpGet]
    public IActionResult IletisimCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var iletisim = _iletisimService.GetByOkulIdWithDetaylar(okulId);

        if (iletisim != null)
        {
            return RedirectToAction("IletisimEdit", new { id = iletisim.OkulIletisimId });
        }

        ViewBag.Iletisim = new OkulIletisim { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulIletisimDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult IletisimEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var iletisim = _iletisimService.GetByOkulIdWithDetaylar(okulId);

        if (iletisim == null || iletisim.OkulIletisimId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("Iletisim");
        }

        ViewBag.Iletisim = iletisim;
        ViewBag.Detaylar = iletisim.OkulIletisimDetaylar ?? new List<OkulIletisimDetay>();
        return View("IletisimCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult IletisimSave(OkulIletisimRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("Iletisim");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulIletisimRequest();
            }

            if (request.iletisim == null)
            {
                request.iletisim = new OkulIletisim();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulIletisimDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulIletisimDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var kayitNoKey = $"detaylar[{index}].KayitNo";
                var kayitNo = form[kayitNoKey].ToString();
                if (!string.IsNullOrWhiteSpace(kayitNo))
                {
                    var iletisimTuruKey = $"detaylar[{index}].IletisimTuru";
                    var konuIcerikKey = $"detaylar[{index}].KonuIcerik";
                    var tarihKey = $"detaylar[{index}].Tarih";
                    var gondericiAliciKey = $"detaylar[{index}].GondericiAlici";
                    var iletisimKanaliKey = $"detaylar[{index}].IletisimKanali";
                    var sorumluBirimKisiKey = $"detaylar[{index}].SorumluBirimKisi";
                    var izlemeYontemiKey = $"detaylar[{index}].IzlemeYontemi";
                    var durumKey = $"detaylar[{index}].Durum";

                    var detay = new OkulIletisimDetay
                    {
                        KayitNo = kayitNo,
                        IletisimTuru = form[iletisimTuruKey].ToString(),
                        KonuIcerik = form[konuIcerikKey].ToString(),
                        GondericiAlici = form[gondericiAliciKey].ToString(),
                        IletisimKanali = form[iletisimKanaliKey].ToString(),
                        SorumluBirimKisi = form[sorumluBirimKisiKey].ToString(),
                        IzlemeYontemi = form[izlemeYontemiKey].ToString(),
                        Durum = form[durumKey].ToString()
                    };

                    // Tarih alanını parse et
                    if (DateTime.TryParse(form[tarihKey].ToString(), out DateTime tarih))
                    {
                        detay.Tarih = tarih;
                    }

                    formDetaylar.Add(detay);
                }
            }

            request.iletisim.OkulId = okulId;
            request.detaylar = formDetaylar;

            _iletisimService.AddOrUpdate(request.iletisim, request.detaylar);

            TempData["SuccessMessage"] = "İletişim bilgileri başarıyla kaydedildi.";
            return RedirectToAction("Iletisim");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Hata: {ex.Message}";
            return RedirectToAction("Iletisim");
        }
    }
    #endregion

    #region Doküman ve Kayıt Listesi
    [HttpGet]
    public IActionResult DokumanKayitListesi()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var liste = _dokumanKayitListesiService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.Liste = liste;
        return View();
    }

    [HttpGet]
    public IActionResult DokumanKayitListesiCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var liste = _dokumanKayitListesiService.GetByOkulIdWithDetaylar(okulId);

        if (liste != null)
        {
            return RedirectToAction("DokumanKayitListesiEdit", new { id = liste.OkulDokumanKayitListesiId });
        }

        ViewBag.Liste = new OkulDokumanKayitListesi { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulDokumanKayitListesiDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult DokumanKayitListesiEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var liste = _dokumanKayitListesiService.GetByOkulIdWithDetaylar(okulId);

        if (liste == null || liste.OkulDokumanKayitListesiId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("DokumanKayitListesi");
        }

        ViewBag.Liste = liste;
        ViewBag.Detaylar = liste.OkulDokumanKayitListesiDetaylar ?? new List<OkulDokumanKayitListesiDetay>();
        return View("DokumanKayitListesiCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DokumanKayitListesiSave(OkulDokumanKayitListesiRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("DokumanKayitListesi");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulDokumanKayitListesiRequest();
            }

            if (request.liste == null)
            {
                request.liste = new OkulDokumanKayitListesi();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulDokumanKayitListesiDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulDokumanKayitListesiDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var noKey = $"detaylar[{index}].No";
                var no = form[noKey].ToString();
                if (!string.IsNullOrWhiteSpace(no))
                {
                    var dokumanKayitAdiKey = $"detaylar[{index}].DokumanKayitAdi";
                    var dokumanKoduKey = $"detaylar[{index}].DokumanKodu";
                    var revizyonNoKey = $"detaylar[{index}].RevizyonNo";
                    var yayinTarihiKey = $"detaylar[{index}].YayinTarihi";
                    var sorumluBirimKisiKey = $"detaylar[{index}].SorumluBirimKisi";
                    var saklamaSuresiKey = $"detaylar[{index}].SaklamaSuresi";
                    var saklamaYeriKey = $"detaylar[{index}].SaklamaYeri";
                    var durumKey = $"detaylar[{index}].Durum";

                    var detay = new OkulDokumanKayitListesiDetay
                    {
                        No = no,
                        DokumanKayitAdi = form[dokumanKayitAdiKey].ToString(),
                        DokumanKodu = form[dokumanKoduKey].ToString(),
                        RevizyonNo = form[revizyonNoKey].ToString(),
                        SorumluBirimKisi = form[sorumluBirimKisiKey].ToString(),
                        SaklamaSuresi = form[saklamaSuresiKey].ToString(),
                        SaklamaYeri = form[saklamaYeriKey].ToString(),
                        Durum = form[durumKey].ToString()
                    };

                    // Yayın Tarihi alanını parse et
                    if (DateTime.TryParse(form[yayinTarihiKey].ToString(), out DateTime yayinTarihi))
                    {
                        detay.YayinTarihi = yayinTarihi;
                    }

                    formDetaylar.Add(detay);
                }
            }

            request.liste.OkulId = okulId;
            request.detaylar = formDetaylar;

            _dokumanKayitListesiService.AddOrUpdate(request.liste, request.detaylar);

            TempData["SuccessMessage"] = "Doküman ve kayıt listesi başarıyla kaydedildi.";
            return RedirectToAction("DokumanKayitListesi");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Hata: {ex.Message}";
            return RedirectToAction("DokumanKayitListesi");
        }
    }
    #endregion

    #region Tatbikat
    [HttpGet]
    public IActionResult Tatbikat()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var tatbikat = _tatbikatService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.Tatbikat = tatbikat;
        return View();
    }

    [HttpGet]
    public IActionResult TatbikatCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var tatbikat = _tatbikatService.GetByOkulIdWithDetaylar(okulId);

        if (tatbikat != null)
        {
            return RedirectToAction("TatbikatEdit", new { id = tatbikat.OkulTatbikatId });
        }

        ViewBag.Tatbikat = new OkulTatbikat { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulTatbikatDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult TatbikatEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var tatbikat = _tatbikatService.GetByOkulIdWithDetaylar(okulId);

        if (tatbikat == null || tatbikat.OkulTatbikatId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("Tatbikat");
        }

        ViewBag.Tatbikat = tatbikat;
        ViewBag.Detaylar = tatbikat.OkulTatbikatDetaylar ?? new List<OkulTatbikatDetay>();
        return View("TatbikatCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult TatbikatSave(OkulTatbikatRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("Tatbikat");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulTatbikatRequest();
            }

            if (request.tatbikat == null)
            {
                request.tatbikat = new OkulTatbikat();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulTatbikatDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulTatbikatDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var tatbikatNoKey = $"detaylar[{index}].TatbikatNo";
                var tatbikatNo = form[tatbikatNoKey].ToString();
                if (!string.IsNullOrWhiteSpace(tatbikatNo))
                {
                    var tatbikatTuruKey = $"detaylar[{index}].TatbikatTuru";
                    var tarihKey = $"detaylar[{index}].Tarih";
                    var katilanOgretmenSayisiKey = $"detaylar[{index}].KatilanOgretmenSayisi";
                    var katilanOgrenciSayisiKey = $"detaylar[{index}].KatilanOgrenciSayisi";
                    var birimGorevKey = $"detaylar[{index}].BirimGorev";
                    var katilimDurumuKey = $"detaylar[{index}].KatilimDurumu";
                    var tatbikatSonucuKey = $"detaylar[{index}].TatbikatSonucu";
                    var sorumluBirimKisiKey = $"detaylar[{index}].SorumluBirimKisi";
                    var tatbikatNotlariKey = $"detaylar[{index}].TatbikatNotlari";

                    var detay = new OkulTatbikatDetay
                    {
                        TatbikatNo = tatbikatNo,
                        TatbikatTuru = form[tatbikatTuruKey].ToString(),
                        BirimGorev = form[birimGorevKey].ToString(),
                        KatilimDurumu = form[katilimDurumuKey].ToString(),
                        TatbikatSonucu = form[tatbikatSonucuKey].ToString(),
                        SorumluBirimKisi = form[sorumluBirimKisiKey].ToString(),
                        TatbikatNotlari = form[tatbikatNotlariKey].ToString()
                    };

                    // Tarih alanını parse et
                    if (DateTime.TryParse(form[tarihKey].ToString(), out DateTime tarih))
                    {
                        detay.Tarih = tarih;
                    }

                    // Sayısal alanları parse et
                    if (int.TryParse(form[katilanOgretmenSayisiKey].ToString(), out int katilanOgretmenSayisi))
                    {
                        detay.KatilanOgretmenSayisi = katilanOgretmenSayisi;
                    }

                    if (int.TryParse(form[katilanOgrenciSayisiKey].ToString(), out int katilanOgrenciSayisi))
                    {
                        detay.KatilanOgrenciSayisi = katilanOgrenciSayisi;
                    }

                    formDetaylar.Add(detay);
                }
            }

            request.tatbikat.OkulId = okulId;
            request.detaylar = formDetaylar;

            _tatbikatService.AddOrUpdate(request.tatbikat, request.detaylar);

            TempData["SuccessMessage"] = "Tatbikat bilgileri başarıyla kaydedildi.";
            return RedirectToAction("Tatbikat");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Hata: {ex.Message}";
            return RedirectToAction("Tatbikat");
        }
    }
    #endregion

    #region Uygunsuzluk
    [HttpGet]
    public IActionResult Uygunsuzluk()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var uygunsuzluk = _uygunsuzlukService.GetByOkulIdWithDetaylar(okulId);
        ViewBag.Uygunsuzluk = uygunsuzluk;
        return View();
    }

    [HttpGet]
    public IActionResult UygunsuzlukCreate()
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var uygunsuzluk = _uygunsuzlukService.GetByOkulIdWithDetaylar(okulId);

        if (uygunsuzluk != null)
        {
            return RedirectToAction("UygunsuzlukEdit", new { id = uygunsuzluk.OkulUygunsuzlukId });
        }

        ViewBag.Uygunsuzluk = new OkulUygunsuzluk { OkulId = okulId };
        ViewBag.Detaylar = new List<OkulUygunsuzlukDetay>();
        return View();
    }

    [HttpGet]
    public IActionResult UygunsuzlukEdit(int id)
    {
        var check = CheckOkulYetkilisi();
        if (check != null) return check;

        var okulId = GetOkulId();
        var okul = _okulService.GetById(okulId);
        ViewBag.Okul = okul;

        var uygunsuzluk = _uygunsuzlukService.GetByOkulIdWithDetaylar(okulId);

        if (uygunsuzluk == null || uygunsuzluk.OkulUygunsuzlukId != id)
        {
            TempData["ErrorMessage"] = "Kayıt bulunamadı.";
            return RedirectToAction("Uygunsuzluk");
        }

        ViewBag.Uygunsuzluk = uygunsuzluk;
        ViewBag.Detaylar = uygunsuzluk.OkulUygunsuzlukDetaylar ?? new List<OkulUygunsuzlukDetay>();
        return View("UygunsuzlukCreate");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UygunsuzlukSave(OkulUygunsuzlukRequest request)
    {
        try
        {
            var okulId = GetOkulId();
            if (okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("Uygunsuzluk");
            }

            // Model binding kontrolü
            if (request == null)
            {
                request = new OkulUygunsuzlukRequest();
            }

            if (request.uygunsuzluk == null)
            {
                request.uygunsuzluk = new OkulUygunsuzluk();
            }

            if (request.detaylar == null)
            {
                request.detaylar = new List<OkulUygunsuzlukDetay>();
            }

            // Form'dan gelen detayları kontrol et
            var formDetaylar = new List<OkulUygunsuzlukDetay>();
            var form = HttpContext.Request.Form;

            // Form'dan detayları oku
            var detayKeys = form.Keys.Where(k => k.StartsWith("detaylar[")).Select(k =>
            {
                var match = System.Text.RegularExpressions.Regex.Match(k, @"detaylar\[(\d+)\]");
                return match.Success ? int.Parse(match.Groups[1].Value) : -1;
            }).Where(i => i >= 0).Distinct().OrderBy(i => i).ToList();

            foreach (var index in detayKeys)
            {
                var formNoKey = $"detaylar[{index}].FormNo";
                var formNo = form[formNoKey].ToString();
                if (!string.IsNullOrWhiteSpace(formNo))
                {
                    var uygunsuzlukTanimiKey = $"detaylar[{index}].UygunsuzlukTanimi";
                    var tespitTarihiKey = $"detaylar[{index}].TespitTarihi";
                    var tespitEdenKey = $"detaylar[{index}].TespitEden";
                    var kokNedenAnaliziKey = $"detaylar[{index}].KokNedenAnalizi";
                    var duzelticiFaaliyetlerKey = $"detaylar[{index}].DuzelticiFaaliyetler";
                    var sorumluBirimKisiKey = $"detaylar[{index}].SorumluBirimKisi";
                    var tamamlanmaTarihiKey = $"detaylar[{index}].TamamlanmaTarihi";
                    var etkinlikKontroluKey = $"detaylar[{index}].EtkinlikKontrolu";
                    var durumKey = $"detaylar[{index}].Durum";

                    var detay = new OkulUygunsuzlukDetay
                    {
                        FormNo = formNo,
                        UygunsuzlukTanimi = form[uygunsuzlukTanimiKey].ToString(),
                        TespitEden = form[tespitEdenKey].ToString(),
                        KokNedenAnalizi = form[kokNedenAnaliziKey].ToString(),
                        DuzelticiFaaliyetler = form[duzelticiFaaliyetlerKey].ToString(),
                        SorumluBirimKisi = form[sorumluBirimKisiKey].ToString(),
                        EtkinlikKontrolu = form[etkinlikKontroluKey].ToString(),
                        Durum = form[durumKey].ToString()
                    };

                    // Tarih alanlarını parse et
                    if (DateTime.TryParse(form[tespitTarihiKey].ToString(), out DateTime tespitTarihi))
                    {
                        detay.TespitTarihi = tespitTarihi;
                    }

                    if (DateTime.TryParse(form[tamamlanmaTarihiKey].ToString(), out DateTime tamamlanmaTarihi))
                    {
                        detay.TamamlanmaTarihi = tamamlanmaTarihi;
                    }

                    formDetaylar.Add(detay);
                }
            }

            request.uygunsuzluk.OkulId = okulId;
            request.detaylar = formDetaylar;

            _uygunsuzlukService.AddOrUpdate(request.uygunsuzluk, request.detaylar);

            TempData["SuccessMessage"] = "Uygunsuzluk bilgileri başarıyla kaydedildi.";
            return RedirectToAction("Uygunsuzluk");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Hata: {ex.Message}";
            return RedirectToAction("Uygunsuzluk");
        }
    }
    #endregion
    }

    // Request DTO'ları
    public class OkulIcPaydasRequest
    {
        public OkulIcPaydas icPaydas { get; set; } = new OkulIcPaydas();
        public List<OkulIcPaydasDetay> detaylar { get; set; } = new List<OkulIcPaydasDetay>();
    }

    public class OkulDisPaydasRequest
    {
        public OkulDisPaydas disPaydas { get; set; } = new OkulDisPaydas();
        public List<OkulDisPaydasDetay> detaylar { get; set; } = new List<OkulDisPaydasDetay>();
    }

    public class OkulİSGAlanRequest
    {
        public OkulİSGAlan isgAlan { get; set; } = new OkulİSGAlan();
        public List<OkulİSGAlanRiskliAlan> riskliAlanlar { get; set; } = new List<OkulİSGAlanRiskliAlan>();
        public List<OkulİSGAlanAcilDurum> acilDurumlar { get; set; } = new List<OkulİSGAlanAcilDurum>();
        public List<OkulİSGAlanIlkyardimci> ilkyardimcilar { get; set; } = new List<OkulİSGAlanIlkyardimci>();
    }

    public class OkulYasalSartlarRequest
    {
        public OkulYasalSartlar yasalSartlar { get; set; } = new OkulYasalSartlar();
        public List<OkulYasalSartlarDetay> detaylar { get; set; } = new List<OkulYasalSartlarDetay>();
    }

    public class OkulIcDisHususIzlemeRequest
    {
        public OkulIcDisHususIzleme izleme { get; set; } = new OkulIcDisHususIzleme();
        public List<OkulIcDisHususIzlemeDetay> detaylar { get; set; } = new List<OkulIcDisHususIzlemeDetay>();
    }

    public class OkulIcDisHususDegerlendirmeRequest
    {
        public OkulIcDisHususDegerlendirme degerlendirme { get; set; } = new OkulIcDisHususDegerlendirme();
        public List<OkulIcDisHususDegerlendirmeDetay> detaylar { get; set; } = new List<OkulIcDisHususDegerlendirmeDetay>();
    }

    public class OkulIcPaydasAnketRequest
    {
        public OkulIcPaydasAnket anket { get; set; } = new OkulIcPaydasAnket();
        public List<OkulIcPaydasAnketSoru> sorular { get; set; } = new List<OkulIcPaydasAnketSoru>();
    }

    public class OkulDisPaydasAnketRequest
    {
        public OkulDisPaydasAnket anket { get; set; } = new OkulDisPaydasAnket();
        public List<OkulDisPaydasAnketSoru> sorular { get; set; } = new List<OkulDisPaydasAnketSoru>();
    }

    public class OkulIlgiliTarafAnaliziRequest
    {
        public OkulIlgiliTarafAnalizi analiz { get; set; } = new OkulIlgiliTarafAnalizi();
        public List<OkulIlgiliTarafAnaliziDetay> detaylar { get; set; } = new List<OkulIlgiliTarafAnaliziDetay>();
    }

    public class OkulRiskDegerlendirmeRequest
    {
        public OkulRiskDegerlendirme degerlendirme { get; set; } = new OkulRiskDegerlendirme();
        public List<OkulRiskDegerlendirmeDetay> detaylar { get; set; } = new List<OkulRiskDegerlendirmeDetay>();
    }

    public class OkulDegisiklikDegerlendirmeRequest
    {
        public OkulDegisiklikDegerlendirme degerlendirme { get; set; } = new OkulDegisiklikDegerlendirme();
        public List<OkulDegisiklikDegerlendirmeDetay> detaylar { get; set; } = new List<OkulDegisiklikDegerlendirmeDetay>();
    }

    public class OkulKaynakPlanlamaRequest
    {
        public OkulKaynakPlanlama planlama { get; set; } = new OkulKaynakPlanlama();
        public List<OkulKaynakPlanlamaDetay> detaylar { get; set; } = new List<OkulKaynakPlanlamaDetay>();
    }

    public class OkulEkipmanEnvanteriRequest
    {
        public OkulEkipmanEnvanteri envanter { get; set; } = new OkulEkipmanEnvanteri();
        public List<OkulEkipmanEnvanteriDetay> detaylar { get; set; } = new List<OkulEkipmanEnvanteriDetay>();
    }

    public class OkulEgitimIhtiyacRequest
    {
        public OkulEgitimIhtiyac egitimIhtiyac { get; set; } = new OkulEgitimIhtiyac();
        public List<OkulEgitimIhtiyacDetay> detaylar { get; set; } = new List<OkulEgitimIhtiyacDetay>();
    }

    public class OkulIletisimRequest
    {
        public OkulIletisim iletisim { get; set; } = new OkulIletisim();
        public List<OkulIletisimDetay> detaylar { get; set; } = new List<OkulIletisimDetay>();
    }

    public class OkulDokumanKayitListesiRequest
    {
        public OkulDokumanKayitListesi liste { get; set; } = new OkulDokumanKayitListesi();
        public List<OkulDokumanKayitListesiDetay> detaylar { get; set; } = new List<OkulDokumanKayitListesiDetay>();
    }

    public class OkulTatbikatRequest
    {
        public OkulTatbikat tatbikat { get; set; } = new OkulTatbikat();
        public List<OkulTatbikatDetay> detaylar { get; set; } = new List<OkulTatbikatDetay>();
    }

    public class OkulUygunsuzlukRequest
    {
        public OkulUygunsuzluk uygunsuzluk { get; set; } = new OkulUygunsuzluk();
        public List<OkulUygunsuzlukDetay> detaylar { get; set; } = new List<OkulUygunsuzlukDetay>();
    }
}

