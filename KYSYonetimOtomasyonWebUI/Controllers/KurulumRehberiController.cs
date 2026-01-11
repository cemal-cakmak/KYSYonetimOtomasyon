using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class KurulumRehberiController : BaseController
    {
        private readonly IKurulumRehberiService _kurulumRehberiService;
        private readonly IOkulService _okulService;
        private readonly IOkulFizikiYapiService _fizikiYapiService;
        private readonly IOkulPersonelBilgisiService _personelBilgisiService;
        private readonly IOkulIcPaydasService _icPaydasService;
        private readonly IOkulDisPaydasService _disPaydasService;
        private readonly IOkulİSGAlanService _isgAlanService;
        private readonly KYSYonetim.DataAccessLayer.Concrete.Context _context;

        public KurulumRehberiController(
            IKurulumRehberiService kurulumRehberiService,
            IOkulService okulService,
            IOkulFizikiYapiService fizikiYapiService,
            IOkulPersonelBilgisiService personelBilgisiService,
            IOkulIcPaydasService icPaydasService,
            IOkulDisPaydasService disPaydasService,
            IOkulİSGAlanService isgAlanService,
            KYSYonetim.DataAccessLayer.Concrete.Context context)
        {
            _kurulumRehberiService = kurulumRehberiService;
            _okulService = okulService;
            _fizikiYapiService = fizikiYapiService;
            _personelBilgisiService = personelBilgisiService;
            _icPaydasService = icPaydasService;
            _disPaydasService = disPaydasService;
            _isgAlanService = isgAlanService;
            _context = context;
        }

        #region Okul Yetkilisi - Görüntüleme

        /// <summary>
        /// Okul Yetkilisi için kurulum rehberi görüntüleme sayfası
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var check = OkulYetkilisiOnly();
            if (check != null) return check;

            var okulId = GetOkulId();
            if (okulId == null || okulId == 0)
            {
                TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            var okul = _okulService.GetById(okulId.Value);
            if (okul == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            var rehber = _kurulumRehberiService.GetActiveWithAdimlar();
            if (rehber == null)
            {
                TempData["ErrorMessage"] = "Kurulum rehberi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }

            // Her adımın durumunu hesapla
            var adimDurumlari = CalculateAdimDurumlari(okulId.Value);

            ViewBag.Okul = okul;
            ViewBag.Rehber = rehber;
            ViewBag.AdimDurumlari = adimDurumlari;

            return View();
        }

        /// <summary>
        /// Her adımın durumunu hesaplar
        /// </summary>
        private Dictionary<int, AdimDurumModel> CalculateAdimDurumlari(int? okulId)
        {
            var durumlar = new Dictionary<int, AdimDurumModel>();

            if (okulId == null || okulId == 0)
                return new Dictionary<int, AdimDurumModel>();

            // Adım 1: Okulu Tanıyalım
            var fizikiYapi = _fizikiYapiService.GetByOkulId(okulId.Value);
            var personelBilgisi = _personelBilgisiService.GetByOkulId(okulId.Value);
            var okul = _okulService.GetById(okulId.Value);

            bool adim1Tamam = fizikiYapi != null && personelBilgisi != null && okul != null;
            durumlar[1] = new AdimDurumModel
            {
                Durum = adim1Tamam ? "Tamamlandı" : (fizikiYapi != null || personelBilgisi != null ? "Devam Ediyor" : "Başlanmadı"),
                TamamlanmaYuzdesi = adim1Tamam ? 100 : ((fizikiYapi != null ? 33 : 0) + (personelBilgisi != null ? 33 : 0) + (okul != null ? 34 : 0))
            };

            // Adım 2: Paydaşlar ve İletişim
            var icPaydas = _icPaydasService.GetByOkulIdWithDetaylar(okulId.Value);
            var disPaydas = _disPaydasService.GetByOkulIdWithDetaylar(okulId.Value);
            bool adim2Tamam = icPaydas != null && icPaydas.OkulIcPaydasDetaylar != null && icPaydas.OkulIcPaydasDetaylar.Any() &&
                              disPaydas != null && disPaydas.OkulDisPaydasDetaylar != null && disPaydas.OkulDisPaydasDetaylar.Any();
            durumlar[2] = new AdimDurumModel
            {
                Durum = adim2Tamam ? "Tamamlandı" : ((icPaydas != null || disPaydas != null) ? "Devam Ediyor" : "Başlanmadı"),
                TamamlanmaYuzdesi = adim2Tamam ? 100 : ((icPaydas != null && icPaydas.OkulIcPaydasDetaylar != null && icPaydas.OkulIcPaydasDetaylar.Any() ? 50 : 0) +
                                                         (disPaydas != null && disPaydas.OkulDisPaydasDetaylar != null && disPaydas.OkulDisPaydasDetaylar.Any() ? 50 : 0))
            };

            // Adım 3: Riskler ve Fırsatlar
            var isgAlan = _isgAlanService.GetByOkulIdWithDetaylar(okulId.Value);
            bool adim3Tamam = isgAlan != null && isgAlan.RiskliAlanlar != null && isgAlan.RiskliAlanlar.Any(r => !string.IsNullOrWhiteSpace(r.AlinacakOnlemler));
            durumlar[3] = new AdimDurumModel
            {
                Durum = adim3Tamam ? "Tamamlandı" : (isgAlan != null ? "Devam Ediyor" : "Başlanmadı"),
                TamamlanmaYuzdesi = adim3Tamam ? 100 : (isgAlan != null ? 50 : 0)
            };

            // Adım 4: Politika & Kapsam (Şimdilik manuel kontrol)
            durumlar[4] = new AdimDurumModel
            {
                Durum = "Başlanmadı",
                TamamlanmaYuzdesi = 0
            };

            // Adım 5: Prosesler (Şimdilik manuel kontrol)
            durumlar[5] = new AdimDurumModel
            {
                Durum = "Başlanmadı",
                TamamlanmaYuzdesi = 0
            };

            // Adım 6: Doküman Üretimi (Şimdilik manuel kontrol)
            durumlar[6] = new AdimDurumModel
            {
                Durum = "Başlanmadı",
                TamamlanmaYuzdesi = 0
            };

            return durumlar;
        }

        #endregion

        #region Admin - CRUD İşlemleri

        /// <summary>
        /// Admin için kurulum rehberi listesi
        /// </summary>
        [HttpGet]
        public IActionResult AdminIndex()
        {
            var check = AdminOnly();
            if (check != null) return check;

            var rehberler = _kurulumRehberiService.GetAll();
            return View(rehberler);
        }

        /// <summary>
        /// Admin için kurulum rehberi oluşturma/düzenleme
        /// </summary>
        [HttpGet]
        public IActionResult AdminCreate(int? id)
        {
            var check = AdminOnly();
            if (check != null) return check;

            KurulumRehberi rehber;
            if (id.HasValue && id.Value > 0)
            {
                rehber = _kurulumRehberiService.GetByIdWithAdimlar(id.Value);
                if (rehber == null)
                {
                    TempData["ErrorMessage"] = "Kurulum rehberi bulunamadı.";
                    return RedirectToAction("AdminIndex");
                }
            }
            else
            {
                rehber = new KurulumRehberi
                {
                    Baslik = "Entegre Yönetim Sistemi Kurulum Yolculuğu",
                    AltAciklama = "Sistemi adım adım tamamlayın. Her adım otomatik olarak bir sonraki aşamayı hazırlar.",
                    Adimlar = new List<KurulumRehberiAdim>()
                };
            }

            return View(rehber);
        }

        /// <summary>
        /// Admin için kurulum rehberi kaydetme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminSave(KurulumRehberi rehber, List<KurulumRehberiAdim> adimlar)
        {
            var check = AdminOnly();
            if (check != null) return check;

            try
            {
                var kullaniciId = GetKullaniciId();
                if (kullaniciId == null)
                {
                    TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                    return RedirectToAction("AdminIndex");
                }

                if (rehber.KurulumRehberiId > 0)
                {
                    var mevcut = _kurulumRehberiService.GetByIdWithAdimlar(rehber.KurulumRehberiId);
                    if (mevcut == null)
                    {
                        TempData["ErrorMessage"] = "Kurulum rehberi bulunamadı.";
                        return RedirectToAction("AdminIndex");
                    }

                    mevcut.Baslik = rehber.Baslik;
                    mevcut.AltAciklama = rehber.AltAciklama;
                    mevcut.HeroIcerik = rehber.HeroIcerik;
                    mevcut.Aktif = rehber.Aktif;

                    // Mevcut adımları sil
                    if (mevcut.Adimlar != null && mevcut.Adimlar.Any())
                    {
                        _context.KurulumRehberiAdimlar.RemoveRange(mevcut.Adimlar);
                        _context.SaveChanges();
                    }

                    // Yeni adımları ekle
                    if (adimlar != null && adimlar.Any())
                    {
                        foreach (var adim in adimlar)
                        {
                            adim.KurulumRehberiId = mevcut.KurulumRehberiId;
                            _context.KurulumRehberiAdimlar.Add(adim);
                        }
                    }

                    _kurulumRehberiService.Update(mevcut);
                }
                else
                {
                    rehber.OlusturanKullaniciId = kullaniciId.Value;
                    _kurulumRehberiService.Add(rehber);
                    _kurulumRehberiService.SaveChanges();

                    // Yeni adımları ekle
                    if (adimlar != null && adimlar.Any())
                    {
                        foreach (var adim in adimlar)
                        {
                            adim.KurulumRehberiId = rehber.KurulumRehberiId;
                            _context.KurulumRehberiAdimlar.Add(adim);
                        }
                    }
                }

                _context.SaveChanges();
                TempData["SuccessMessage"] = "Kurulum rehberi başarıyla kaydedildi.";
                return RedirectToAction("AdminIndex");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + ex.Message;
                return View("AdminCreate", rehber);
            }
        }

        #endregion
    }

    public class AdimDurumModel
    {
        public string Durum { get; set; } = "Başlanmadı";
        public int TamamlanmaYuzdesi { get; set; } = 0;
    }
}

