using KYSYonetim.DtoLayer.Dtos.Dokuman;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System.Text.RegularExpressions;
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.SignalR;
using KYSYonetimOtomasyonWebUI.Hubs;
using HtmlAgilityPack;
using SelectPdf;
using KYSYonetimOtomasyonWebUI.Helpers;
using Microsoft.AspNetCore.Hosting;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class DokumanController : BaseController
    {
        private readonly IDokumanService _dokumanService;
        private readonly IDokumanTipiService _dokumanTipiService;
        private readonly IOtomatikAlanService _otomatikAlanService;
        private readonly IOkulService _okulService;
        private readonly IDokumanOnayGecmisiService _onayGecmisiService;
        private readonly IBildirimService _bildirimService;
        private readonly IKullaniciService _kullaniciService;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IDokumanSablonService _sablonService;
        private readonly ISistemLogService _sistemLogService;
        private readonly ILogger<DokumanController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDokumanDegerlendirmeService _degerlendirmeService;
        private readonly IIcTetkikGorevlisiAtamaService _icTetkikGorevlisiAtamaService;
        private readonly IIcTetkikGorevlisiService _icTetkikGorevlisiService;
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

        public DokumanController(
            IDokumanService dokumanService,
            IDokumanTipiService dokumanTipiService,
            IOtomatikAlanService otomatikAlanService,
            IOkulService okulService,
            IDokumanOnayGecmisiService onayGecmisiService,
            IBildirimService bildirimService,
            IKullaniciService kullaniciService,
            IHubContext<NotificationHub> hubContext,
            IDokumanSablonService sablonService,
            ISistemLogService sistemLogService,
            ILogger<DokumanController> logger,
            IWebHostEnvironment webHostEnvironment,
            IDokumanDegerlendirmeService degerlendirmeService,
            IIcTetkikGorevlisiAtamaService icTetkikGorevlisiAtamaService,
            IIcTetkikGorevlisiService icTetkikGorevlisiService,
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
            _dokumanService = dokumanService;
            _dokumanTipiService = dokumanTipiService;
            _otomatikAlanService = otomatikAlanService;
            _okulService = okulService;
            _onayGecmisiService = onayGecmisiService;
            _bildirimService = bildirimService;
            _kullaniciService = kullaniciService;
            _hubContext = hubContext;
            _sablonService = sablonService;
            _sistemLogService = sistemLogService;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _degerlendirmeService = degerlendirmeService;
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
            _icTetkikGorevlisiAtamaService = icTetkikGorevlisiAtamaService;
            _icTetkikGorevlisiService = icTetkikGorevlisiService;
        }

        /// <summary>
        /// Dokümanları listele
        /// </summary>
        [HttpGet]
        public IActionResult Index(int? dokumanTipiId = null, string? arama = null, string? durum = null, int? tipId = null, DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null, int page = 1, int pageSize = 10)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            
            // Okul Yetkilisi için Index sayfasına erişimi engelle, Dokumanlarim sayfasına yönlendir
            if (rol == Roles.OkulYetkilisi)
            {
                return RedirectToAction("Dokumanlarim", new { madde = 4 });
            }
            
            int okulId = 0;

            // 🔒 BAŞVURU EVRAKLARI OKUL KONTROLÜ - Admin okul seçmeden erişemez
            // Admin için seçili okul ID'sini al
            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    TempData["WarningMessage"] = "Dokümanlara erişmek için lütfen okul seçiniz.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                // Okul Yetkilisi için kendi okul ID'sini al
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }
            }

            var dokumanlar = _dokumanService.GetByOkulId(okulId);
            bool isProsedurler = false;
            bool isProsesler = false;
            bool isFormlar = false;
            bool isTalimatlar = false;
            bool isSemalar = false;
            bool isGorevTanimlari = false;
            bool isPlanlar = false;
            bool isRaporlar = false;
            bool isTutanaklar = false;
            bool isZumreler = false;
            bool isListeler = false;
            bool isGorevTeblig = false;
            bool isDuyurular = false;
            bool isOkulGenelToplantilar = false;
            bool isBelgeler = false;
            bool isDilekceler = false;
            bool isCizelgeler = false;
            bool isAnketler = false;
            bool isEgitimler = false;
            
            // Eğer dokumanTipiId belirtilmişse, kategoriye göre filtrele
            if (dokumanTipiId.HasValue)
            {
                if (dokumanTipiId.Value == 0)
                {
                    // Prosedürler için: TipAdi "Prosedürü" içerenleri filtrele
                    isProsedurler = true;
                    dokumanlar = dokumanlar.Where(d => d.DokumanTipi != null && d.DokumanTipi.TipAdi.Contains("Prosedürü")).ToList();
                }
                else if (dokumanTipiId.Value == -1)
                {
                    // Prosesler için: TipAdi "Prosesi" içerenleri filtrele
                    isProsesler = true;
                    dokumanlar = dokumanlar.Where(d => d.DokumanTipi != null && d.DokumanTipi.TipAdi.Contains("Prosesi")).ToList();
                }
                else if (dokumanTipiId.Value == -2)
                {
                    // Formlar için: TipAdi "Formu" içerenleri filtrele
                    isFormlar = true;
                    dokumanlar = dokumanlar.Where(d => d.DokumanTipi != null && d.DokumanTipi.TipAdi.Contains("Formu")).ToList();
                }
                else if (dokumanTipiId.Value == -3)
                {
                    // Talimatlar için: TipAdi "Talimatı" içerenleri filtrele
                    isTalimatlar = true;
                    dokumanlar = dokumanlar.Where(d => d.DokumanTipi != null && d.DokumanTipi.TipAdi.Contains("Talimatı")).ToList();
                }
                else if (dokumanTipiId.Value == -4)
                {
                    // Şemalar için: TipAdi "Şeması" içerenleri filtrele
                    isSemalar = true;
                    dokumanlar = dokumanlar.Where(d => d.DokumanTipi != null && d.DokumanTipi.TipAdi.Contains("Şeması")).ToList();
                }
                else if (dokumanTipiId.Value == -5)
                {
                    // Görev Tanımları için: TipAdi "Görev Tanımı" içerenleri filtrele
                    isGorevTanimlari = true;
                    dokumanlar = dokumanlar.Where(d => d.DokumanTipi != null && d.DokumanTipi.TipAdi.Contains("Görev Tanımı")).ToList();
                }
                else if (dokumanTipiId.Value == -6)
                {
                    // Planlar için: TipAdi "Planı" içerenleri filtrele
                    isPlanlar = true;
                    dokumanlar = dokumanlar.Where(d => d.DokumanTipi != null && d.DokumanTipi.TipAdi.Contains("Planı")).ToList();
                }
                else if (dokumanTipiId.Value == -7)
                {
                    // Raporlar için: TipAdi "Raporu" içerenleri filtrele
                    isRaporlar = true;
                    dokumanlar = dokumanlar.Where(d => d.DokumanTipi != null && d.DokumanTipi.TipAdi.Contains("Raporu")).ToList();
                }
                else if (dokumanTipiId.Value == -8)
                {
                    // Tutanaklar için: TipAdi "Tutanağı" veya "Tutanakları" içerenleri filtrele
                    isTutanaklar = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        (d.DokumanTipi.TipAdi.Contains("Tutanağı") || d.DokumanTipi.TipAdi.Contains("Tutanakları"))
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -9)
                {
                    // Zümreler için: TipAdi "Zümre Toplantısı" içerenleri filtrele
                    isZumreler = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        d.DokumanTipi.TipAdi.Contains("Zümre Toplantısı")
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -10)
                {
                    // Listeler için: TipAdi "Listesi" içerenleri filtrele
                    isListeler = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        d.DokumanTipi.TipAdi.Contains("Listesi")
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -11)
                {
                    // Görev Tebliğ için: TipAdi "Görev Tebliği" içerenleri filtrele
                    isGorevTeblig = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        d.DokumanTipi.TipAdi.Contains("Görev Tebliği")
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -12)
                {
                    // Duyurular için: TipAdi "Duyurusu" içerenleri filtrele
                    isDuyurular = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        d.DokumanTipi.TipAdi.Contains("Duyurusu")
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -13)
                {
                    // Okul Genel Toplantılar için: TipAdi "Toplantısı", "Toplantıları", "Kurulu" veya "Komisyonu" içerenleri filtrele
                    isOkulGenelToplantilar = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        (d.DokumanTipi.TipAdi.Contains("Toplantısı") ||
                         d.DokumanTipi.TipAdi.Contains("Toplantıları") ||
                         d.DokumanTipi.TipAdi.Contains("Kurulu") ||
                         d.DokumanTipi.TipAdi.Contains("Komisyonu"))
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -14)
                {
                    // Belgeler için: Spesifik belge tiplerini filtrele
                    isBelgeler = true;
                    var belgeTipleri = new[] { "Tebliğ-Tebellüğ", "Mebbis Şifre", "İçtetkik Gizlilik ve Tarafsızlık Sözleşmesi Belgesi", 
                        "Revizyon Tablosu", "Yüklenici ile Yapılan İSG Sözleşmesi", "Tutanak Belgesi", 
                        "Entegre Sorumluluk Belgesi", "Gelişim Gözlem Formu" };
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        belgeTipleri.Contains(d.DokumanTipi.TipAdi)
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -15)
                {
                    // Dilekçeler için: TipAdi "Dilekçe" veya "Dilekçesi" içerenleri filtrele
                    isDilekceler = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        (d.DokumanTipi.TipAdi.Contains("Dilekçe") || d.DokumanTipi.TipAdi.Contains("Dilekçesi"))
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -16)
                {
                    // Çizelgeler için: TipAdi "Çizelge", "Çizelgesi" veya "Çizelgeleri" içerenleri filtrele
                    isCizelgeler = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        (d.DokumanTipi.TipAdi.Contains("Çizelge") || d.DokumanTipi.TipAdi.Contains("Çizelgesi") || d.DokumanTipi.TipAdi.Contains("Çizelgeleri"))
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -17)
                {
                    // Anketler için: TipAdi "Anketi" veya "Anket" içerenleri filtrele
                    isAnketler = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        (d.DokumanTipi.TipAdi.Contains("Anketi") || d.DokumanTipi.TipAdi.Contains("Anket"))
                    ).ToList();
                }
                else if (dokumanTipiId.Value == -18)
                {
                    // Eğitimler için: TipAdi "Eğitimi" veya "Eğitim" içerenleri filtrele
                    isEgitimler = true;
                    dokumanlar = dokumanlar.Where(d =>
                        d.DokumanTipi != null &&
                        (d.DokumanTipi.TipAdi.Contains("Eğitimi") || d.DokumanTipi.TipAdi.Contains("Eğitim"))
                    ).ToList();
                }
                // Eğer spesifik bir dokumanTipiId belirtilmişse (pozitif değer)
                else if (dokumanTipiId.Value > 0)
                {
                    var dokumanTipi = _dokumanTipiService.GetById(dokumanTipiId.Value);
                    if (dokumanTipi != null)
                    {
                        if (dokumanTipi.TipAdi.Contains("Prosedürü"))
                        {
                            isProsedurler = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Prosesi"))
                        {
                            isProsesler = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Formu"))
                        {
                            isFormlar = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Talimatı"))
                        {
                            isTalimatlar = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Şeması"))
                        {
                            isSemalar = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Görev Tanımı"))
                        {
                            isGorevTanimlari = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Planı"))
                        {
                            isPlanlar = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Raporu"))
                        {
                            isRaporlar = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Tutanağı") || dokumanTipi.TipAdi.Contains("Tutanakları"))
                        {
                            isTutanaklar = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Zümre Toplantısı"))
                        {
                            isZumreler = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Listesi"))
                        {
                            isListeler = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Görev Tebliği"))
                        {
                            isGorevTeblig = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Duyurusu"))
                        {
                            isDuyurular = true;
                        }
                        else if (dokumanTipi.TipAdi.Contains("Toplantısı") ||
                                 dokumanTipi.TipAdi.Contains("Toplantıları") ||
                                 dokumanTipi.TipAdi.Contains("Kurulu") ||
                                 dokumanTipi.TipAdi.Contains("Komisyonu"))
                        {
                            isOkulGenelToplantilar = true;
                        }
                        else
                        {
                            // Belgeler için spesifik kontrol
                            var belgeTipleri = new[] { "Tebliğ-Tebellüğ", "Mebbis Şifre", "İçtetkik Gizlilik ve Tarafsızlık Sözleşmesi Belgesi", 
                                "Revizyon Tablosu", "Yüklenici ile Yapılan İSG Sözleşmesi", "Tutanak Belgesi", 
                                "Entegre Sorumluluk Belgesi", "Gelişim Gözlem Formu" };
                            if (belgeTipleri.Contains(dokumanTipi.TipAdi))
                            {
                                isBelgeler = true;
                            }
                            else if (dokumanTipi.TipAdi.Contains("Dilekçe") || dokumanTipi.TipAdi.Contains("Dilekçesi"))
                            {
                                isDilekceler = true;
                            }
                            else if (dokumanTipi.TipAdi.Contains("Çizelge") || dokumanTipi.TipAdi.Contains("Çizelgesi") || dokumanTipi.TipAdi.Contains("Çizelgeleri"))
                            {
                                isCizelgeler = true;
                            }
                            else if (dokumanTipi.TipAdi.Contains("Anketi") || dokumanTipi.TipAdi.Contains("Anket"))
                            {
                                isAnketler = true;
                            }
                            else if (dokumanTipi.TipAdi.Contains("Eğitimi") || dokumanTipi.TipAdi.Contains("Eğitim"))
                            {
                                isEgitimler = true;
                            }
                        }
                    }
                    dokumanlar = dokumanlar.Where(d => d.DokumanTipiId == dokumanTipiId.Value).ToList();
                }
            }
            // Eğer dokumanTipiId null ise (Dokümanlarım linki), sadece dokümanları göster (prosedür, proses, form, talimat, şema, görev tanımı, plan, rapor, tutanak, zümre, liste, görev tebliğ, duyuru, okul genel toplantılar, belgeler, dilekçeler, çizelgeler, anketler, eğitimler hariç)
            else
            {
                // Prosedür, proses, form, talimat, şema, görev tanımları, planlar, raporlar, tutanaklar, zümreler ve listeleri filtrele (sadece dokümanları göster)
                dokumanlar = dokumanlar.Where(d => 
                    d.DokumanTipi == null || 
                    (!d.DokumanTipi.TipAdi.Contains("Prosedürü") && 
                     !d.DokumanTipi.TipAdi.Contains("Prosesi") && 
                     !d.DokumanTipi.TipAdi.Contains("Formu") &&
                     !d.DokumanTipi.TipAdi.Contains("Talimatı") &&
                     !d.DokumanTipi.TipAdi.Contains("Şeması") &&
                     !d.DokumanTipi.TipAdi.Contains("Görev Tanımı") &&
                     !d.DokumanTipi.TipAdi.Contains("Planı") &&
                     !d.DokumanTipi.TipAdi.Contains("Raporu") &&
                     !d.DokumanTipi.TipAdi.Contains("Tutanağı") &&
                     !d.DokumanTipi.TipAdi.Contains("Tutanakları") &&
                     !d.DokumanTipi.TipAdi.Contains("Zümre Toplantısı") &&
                     !d.DokumanTipi.TipAdi.Contains("Listesi") &&
                     !d.DokumanTipi.TipAdi.Contains("Görev Tebliği") &&
                     !d.DokumanTipi.TipAdi.Contains("Duyurusu") &&
                     !d.DokumanTipi.TipAdi.Contains("Toplantısı") &&
                     !d.DokumanTipi.TipAdi.Contains("Toplantıları") &&
                     !d.DokumanTipi.TipAdi.Contains("Kurulu") &&
                     !d.DokumanTipi.TipAdi.Contains("Komisyonu") &&
                     d.DokumanTipi.TipAdi != "Tebliğ-Tebellüğ" &&
                     d.DokumanTipi.TipAdi != "Mebbis Şifre" &&
                     d.DokumanTipi.TipAdi != "İçtetkik Gizlilik ve Tarafsızlık Sözleşmesi Belgesi" &&
                     d.DokumanTipi.TipAdi != "Revizyon Tablosu" &&
                     d.DokumanTipi.TipAdi != "Yüklenici ile Yapılan İSG Sözleşmesi" &&
                     d.DokumanTipi.TipAdi != "Tutanak Belgesi" &&
                     d.DokumanTipi.TipAdi != "Entegre Sorumluluk Belgesi" &&
                     d.DokumanTipi.TipAdi != "Gelişim Gözlem Formu" &&
                     !d.DokumanTipi.TipAdi.Contains("Dilekçe") &&
                     !d.DokumanTipi.TipAdi.Contains("Dilekçesi") &&
                     !d.DokumanTipi.TipAdi.Contains("Çizelge") &&
                     !d.DokumanTipi.TipAdi.Contains("Çizelgesi") &&
                     !d.DokumanTipi.TipAdi.Contains("Çizelgeleri") &&
                     !d.DokumanTipi.TipAdi.Contains("Anketi") &&
                     !d.DokumanTipi.TipAdi.Contains("Anket") &&
                     !d.DokumanTipi.TipAdi.Contains("Eğitimi") &&
                     !d.DokumanTipi.TipAdi.Contains("Eğitim"))
                ).ToList();
            }

            // Gelişmiş Filtreleme
            // Arama (başlık, içerik, doküman no)
            if (!string.IsNullOrWhiteSpace(arama))
            {
                dokumanlar = dokumanlar.Where(d =>
                    (d.DokumanAdi != null && d.DokumanAdi.Contains(arama, StringComparison.OrdinalIgnoreCase)) ||
                    (d.DokumanNo != null && d.DokumanNo.Contains(arama, StringComparison.OrdinalIgnoreCase)) ||
                    (d.Icerik != null && d.Icerik.Contains(arama, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            // Durum filtresi
            if (!string.IsNullOrWhiteSpace(durum))
            {
                dokumanlar = dokumanlar.Where(d => d.Durum == durum).ToList();
            }

            // Admin için "Taslak" durumundaki dokümanları filtrele (sadece Okul Yetkilisi "Taslak" dokümanları görebilir)
            // HİBRİT SİSTEM: Admin "IcTetkikBekliyor" durumundaki dokümanları görebilir (müdahale edebilir)
            if (rol == Roles.Admin)
            {
                dokumanlar = dokumanlar.Where(d => d.Durum != "Taslak").ToList();
            }

            // Doküman tipi filtresi
            if (tipId.HasValue && tipId.Value > 0)
            {
                dokumanlar = dokumanlar.Where(d => d.DokumanTipiId == tipId.Value).ToList();
            }

            // Tarih aralığı filtresi
            if (baslangicTarihi.HasValue)
            {
                dokumanlar = dokumanlar.Where(d => d.OlusturmaTarihi >= baslangicTarihi.Value).ToList();
            }
            if (bitisTarihi.HasValue)
            {
                dokumanlar = dokumanlar.Where(d => d.OlusturmaTarihi <= bitisTarihi.Value.AddDays(1).AddSeconds(-1)).ToList();
            }

            // Doküman tiplerini ViewBag'e ekle (filtreleme için)
            var dokumanTipleri = _dokumanTipiService.GetAllActive();
            if (isProsedurler)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Prosedürü")).ToList();
            }
            else if (isProsesler)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Prosesi")).ToList();
            }
            else if (isFormlar)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Formu")).ToList();
            }
            else if (isTalimatlar)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Talimatı")).ToList();
            }
            else if (isSemalar)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Şeması")).ToList();
            }
            else if (isGorevTanimlari)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Görev Tanımı")).ToList();
            }
            else if (isPlanlar)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Planı")).ToList();
            }
            else if (isRaporlar)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Raporu")).ToList();
            }
            else if (isTutanaklar)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Tutanağı") || dt.TipAdi.Contains("Tutanakları")).ToList();
            }
            else if (isZumreler)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Zümre Toplantısı")).ToList();
            }
            else if (isListeler)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Listesi")).ToList();
            }
            else if (isGorevTeblig)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Görev Tebliği")).ToList();
            }
            else if (isDuyurular)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Duyurusu")).ToList();
            }
            else if (isOkulGenelToplantilar)
            {
                dokumanTipleri = dokumanTipleri.Where(dt =>
                    dt.TipAdi.Contains("Toplantısı") ||
                    dt.TipAdi.Contains("Toplantıları") ||
                    dt.TipAdi.Contains("Kurulu") ||
                    dt.TipAdi.Contains("Komisyonu")
                ).ToList();
            }
            else if (isBelgeler)
            {
                var belgeTipleri = new[] { "Tebliğ-Tebellüğ", "Mebbis Şifre", "İçtetkik Gizlilik ve Tarafsızlık Sözleşmesi Belgesi", 
                    "Revizyon Tablosu", "Yüklenici ile Yapılan İSG Sözleşmesi", "Tutanak Belgesi", 
                    "Entegre Sorumluluk Belgesi", "Gelişim Gözlem Formu" };
                dokumanTipleri = dokumanTipleri.Where(dt => belgeTipleri.Contains(dt.TipAdi)).ToList();
            }
            else if (isDilekceler)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Dilekçe") || dt.TipAdi.Contains("Dilekçesi")).ToList();
            }
            else if (isCizelgeler)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Çizelge") || dt.TipAdi.Contains("Çizelgesi") || dt.TipAdi.Contains("Çizelgeleri")).ToList();
            }
            else if (isAnketler)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Anketi") || dt.TipAdi.Contains("Anket")).ToList();
            }
            else if (isEgitimler)
            {
                dokumanTipleri = dokumanTipleri.Where(dt => dt.TipAdi.Contains("Eğitimi") || dt.TipAdi.Contains("Eğitim")).ToList();
            }
            else
            {
                var belgeTipleri = new[] { "Tebliğ-Tebellüğ", "Mebbis Şifre", "İçtetkik Gizlilik ve Tarafsızlık Sözleşmesi Belgesi", 
                    "Revizyon Tablosu", "Yüklenici ile Yapılan İSG Sözleşmesi", "Tutanak Belgesi", 
                    "Entegre Sorumluluk Belgesi", "Gelişim Gözlem Formu" };
                dokumanTipleri = dokumanTipleri.Where(dt =>
                    !dt.TipAdi.Contains("Prosedürü") &&
                    !dt.TipAdi.Contains("Prosesi") &&
                    !dt.TipAdi.Contains("Formu") &&
                    !dt.TipAdi.Contains("Talimatı") &&
                    !dt.TipAdi.Contains("Şeması") &&
                    !dt.TipAdi.Contains("Görev Tanımı") &&
                    !dt.TipAdi.Contains("Planı") &&
                    !dt.TipAdi.Contains("Raporu") &&
                    !dt.TipAdi.Contains("Tutanağı") &&
                    !dt.TipAdi.Contains("Tutanakları") &&
                    !dt.TipAdi.Contains("Zümre Toplantısı") &&
                    !dt.TipAdi.Contains("Listesi") &&
                    !dt.TipAdi.Contains("Görev Tebliği") &&
                    !dt.TipAdi.Contains("Duyurusu") &&
                    !dt.TipAdi.Contains("Toplantısı") &&
                    !dt.TipAdi.Contains("Toplantıları") &&
                    !dt.TipAdi.Contains("Kurulu") &&
                    !dt.TipAdi.Contains("Komisyonu") &&
                    !belgeTipleri.Contains(dt.TipAdi) &&
                    !dt.TipAdi.Contains("Dilekçe") &&
                    !dt.TipAdi.Contains("Dilekçesi") &&
                    !dt.TipAdi.Contains("Çizelge") &&
                    !dt.TipAdi.Contains("Çizelgesi") &&
                    !dt.TipAdi.Contains("Çizelgeleri") &&
                    !dt.TipAdi.Contains("Anketi") &&
                    !dt.TipAdi.Contains("Anket") &&
                    !dt.TipAdi.Contains("Eğitimi") &&
                    !dt.TipAdi.Contains("Eğitim")
                ).ToList();
            }
            ViewBag.DokumanTipleri = dokumanTipleri;
            ViewBag.DokumanTipiId = dokumanTipiId;
            ViewBag.IsProsedurler = isProsedurler;
            ViewBag.IsProsesler = isProsesler;
            ViewBag.IsFormlar = isFormlar;
            ViewBag.IsTalimatlar = isTalimatlar;
            ViewBag.IsSemalar = isSemalar;
            ViewBag.IsGorevTanimlari = isGorevTanimlari;
            ViewBag.IsPlanlar = isPlanlar;
            ViewBag.IsRaporlar = isRaporlar;
            ViewBag.IsTutanaklar = isTutanaklar;
            ViewBag.IsZumreler = isZumreler;
            ViewBag.IsListeler = isListeler;
            ViewBag.IsGorevTeblig = isGorevTeblig;
            ViewBag.IsDuyurular = isDuyurular;
            ViewBag.IsOkulGenelToplantilar = isOkulGenelToplantilar;
            ViewBag.IsBelgeler = isBelgeler;
            ViewBag.IsDilekceler = isDilekceler;
            ViewBag.IsCizelgeler = isCizelgeler;
            ViewBag.IsAnketler = isAnketler;
            ViewBag.IsEgitimler = isEgitimler;

            // Filtre değerlerini ViewBag'e ekle (formda gösterilmek için)
            ViewBag.Arama = arama;
            ViewBag.Durum = durum;
            ViewBag.TipId = tipId;
            ViewBag.BaslangicTarihi = baslangicTarihi;
            ViewBag.BitisTarihi = bitisTarihi;

            // Pagination
            var totalCount = dokumanlar.Count;
            var pagedItems = dokumanlar
                .OrderByDescending(d => d.OlusturmaTarihi)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Okul Yetkilisi için İç Tetkik Görevlisi değerlendirme durumlarını hazırla
            Dictionary<int, DokumanDegerlendirme> degerlendirmelerDict = new Dictionary<int, DokumanDegerlendirme>();
            if (rol == Roles.OkulYetkilisi)
            {
                var aktifAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(okulId);
                if (aktifAtama != null)
                {
                    foreach (var dokuman in pagedItems)
                    {
                        var degerlendirme = _degerlendirmeService.GetByDokumanId(dokuman.DokumanId)
                            .FirstOrDefault(d => d.IcTetkikGorevlisiId == aktifAtama.IcTetkikGorevlisiId);
                        if (degerlendirme != null)
                        {
                            degerlendirmelerDict[dokuman.DokumanId] = degerlendirme;
                        }
                    }
                }
            }
            ViewBag.Degerlendirmeler = degerlendirmelerDict;

            var dtoItems = pagedItems.Select(d => new DokumanGetDto
            {
                DokumanId = d.DokumanId,
                OkulId = d.OkulId,
                DokumanTipiId = d.DokumanTipiId,
                DokumanAdi = d.DokumanAdi ?? string.Empty,
                DokumanNo = d.DokumanNo,
                YayinNo = d.YayinNo,
                YayinTarihi = d.YayinTarihi,
                RevizyonTarihi = d.RevizyonTarihi,
                RevizyonSayisi = d.RevizyonSayisi,
                KurumKodu = d.KurumKodu,
                Icerik = d.Icerik,
                DosyaYolu = d.DosyaYolu,
                DosyaAdi = d.DosyaAdi,
                OlusturanKullaniciId = d.OlusturanKullaniciId,
                OlusturmaTarihi = d.OlusturmaTarihi,
                GuncellemeTarihi = d.GuncellemeTarihi,
                Durum = d.Durum ?? "Taslak",
                OnaylayanKullaniciId = d.OnaylayanKullaniciId,
                OnayTarihi = d.OnayTarihi,
                YayinaAlinmaTarihi = d.YayinaAlinmaTarihi,
                DokumanTipiAdi = d.DokumanTipi?.TipAdi
            }).ToList();

            var pagedResult = new Models.PagedResult<DokumanGetDto>
            {
                Items = dtoItems,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            ViewBag.IsProsedurler = isProsedurler;
            ViewBag.PageSize = pageSize;
            return View(pagedResult);
        }

        /// <summary>
        /// Admin ve Okul Yetkilisi için: Belirli bir madde ile ilgili dokümanları listele
        /// </summary>
        [HttpGet]
        public IActionResult Dokumanlarim(int madde = 4)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;
            
            // Admin veya Okul Yetkilisi erişebilir
            if (rol != Roles.Admin && rol != Roles.OkulYetkilisi)
            {
                TempData["ErrorMessage"] = "Bu sayfaya erişim yetkiniz yok.";
                return RedirectToAction("Index", "Home");
            }

            // 🔒 BAŞVURU EVRAKLARI OKUL KONTROLÜ - Admin okul seçmeden erişemez
            // Okul ID'sini al
            if (rol == Roles.Admin)
            {
                // Admin için seçili okul ID'sini al
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    TempData["WarningMessage"] = "Dokümanlara erişmek için lütfen okul seçiniz.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                // Okul Yetkilisi için kendi okul ID'sini al
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }
            }

            // Okul bilgilerini getir
            var okul = _okulService.GetByIdWithIlce(okulId);
            if (okul == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Okul = okul;

            // Tüm dokümanları getir
            var tumDokumanlar = _dokumanService.GetByOkulId(okulId);
            List<Dokuman> dokumanlar;
            
            // Madde numarasına göre filtreleme
            if (madde > 0)
            {
                // Madde numarasını string olarak hazırla (örn: "05", "04")
                var maddeStr = madde.ToString("00");
                
                // Regex ile başlangıç kontrolü: Sadece ortadaki madde numarasını kontrol et
                // Örnek: "P-06-07" → sadece "-06-" kısmı madde numarasıdır, "-07-" değil
                // Pattern: ^[A-Z]-\d{2}- ile başlayan ve ortadaki sayıyı kontrol eden
                var maddePattern = $"^[A-Z]-{maddeStr}-";
                
                tumDokumanlar = tumDokumanlar
                    .Where(d => d.DokumanTipi != null && 
                           System.Text.RegularExpressions.Regex.IsMatch(d.DokumanTipi.TipAdi, maddePattern))
                    .ToList();
            }
            else if (madde == 0)
            {
                // Madde = 0 ise "Diğer Dokümanlar" - madde numarası bulunamayan dokümanlar
                tumDokumanlar = tumDokumanlar
                    .Where(d => d.DokumanTipi != null && !string.IsNullOrEmpty(d.DokumanTipi.TipAdi))
                    .Where(d =>
                    {
                        var tipAdi = d.DokumanTipi.TipAdi;
                        // Madde numarası içermeyenleri bul
                        var match = System.Text.RegularExpressions.Regex.Match(tipAdi, @"-(\d{2})-");
                        var baslangicMatch = System.Text.RegularExpressions.Regex.Match(tipAdi, @"^(\d{2})-");
                        // Hem "-XX-" hem de "XX-" pattern'lerini kontrol et
                        return !match.Success && !baslangicMatch.Success;
                    })
                    .ToList();
            }
            
            if (rol == Roles.Admin)
            {
                // Admin: Taslak hariç (sadece Onay Bekliyor, Onaylandı, Reddedildi)
                dokumanlar = tumDokumanlar
                    .Where(d => d.Durum != "Taslak")
                    .OrderByDescending(d => d.OlusturmaTarihi)
                    .ToList();
            }
            else
            {
                // Okul Yetkilisi: Tüm durumlar (Taslak, Onay Bekliyor, Onaylandı, Reddedildi)
                dokumanlar = tumDokumanlar
                    .OrderByDescending(d => d.OlusturmaTarihi)
                    .ToList();
            }

            // Doküman tiplerini getir (view'da kullanmak için)
            var dokumanTipleri = _dokumanTipiService.GetAllActive();

            ViewBag.Madde = madde;
            ViewBag.Dokumanlar = dokumanlar;
            ViewBag.DokumanTipleri = dokumanTipleri;
            ViewBag.Rol = rol; // View'da rol kontrolü için

            return View();
        }

        /// <summary>
        /// Doküman detayını göster
        /// </summary>
        [HttpGet]
        public IActionResult Details(int id)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                TempData["ErrorMessage"] = "Doküman bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Okul kontrolü
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;
            
            if (rol == Roles.Admin)
            {
                // Admin için seçili okul ID'sini al
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    TempData["ErrorMessage"] = "Lütfen önce bir okul seçin.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                // Okul Yetkilisi için kendi okul ID'sini al
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out okulId))
                {
                    // Okul Yetkilisi kontrolü
                }
            }

            // Okul kontrolü
            if (okulId > 0 && dokuman.OkulId != okulId)
            {
                TempData["ErrorMessage"] = "Bu dokümana erişim yetkiniz yok.";
                return RedirectToAction(nameof(Index));
            }

            // ViewBag'e gerekli verileri ekle (güncelleme için)
            var dokumanTipleri = _dokumanTipiService.GetAllActive();
            ViewBag.DokumanTipleri = dokumanTipleri;
            
            if (okulId > 0)
            {
                var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
                ViewBag.OtomatikAlanlar = otomatikAlanlar;
                var otomatikAlan = _otomatikAlanService.GetByOkulId(okulId);
                ViewBag.OtomatikAlan = otomatikAlan;
                var okul = _okulService.GetByIdWithIlce(okulId);
                ViewBag.Okul = okul;
            }
            
            var dokumanTipi = _dokumanTipiService.GetById(dokuman.DokumanTipiId);
            ViewBag.DokumanTipi = dokumanTipi;

            // Onay geçmişini getir
            var onayGecmisi = _onayGecmisiService.GetByDokumanId(dokuman.DokumanId);
            ViewBag.OnayGecmisi = onayGecmisi;

            // İç Tetkik Görevlisi değerlendirme durumunu kontrol et (Okul Yetkilisi için)
            // NOT: İç Tetkik Görevlisi ret ettiğinde doküman durumu "Taslak"a çevriliyor, bu durumda da kontrol yapılmalı
            bool duzenlenebilirIcTetkikKontrolu = true;
            if (rol == Roles.OkulYetkilisi)
            {
                // Okula atanmış İç Tetkik Görevlisi var mı kontrol et
                var aktifAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(dokuman.OkulId);
                if (aktifAtama != null)
                {
                    // İç Tetkik Görevlisi değerlendirmesi var mı kontrol et
                    var degerlendirme = _degerlendirmeService.GetByDokumanId(dokuman.DokumanId)
                        .FirstOrDefault(d => d.IcTetkikGorevlisiId == aktifAtama.IcTetkikGorevlisiId);

                    if (degerlendirme != null)
                    {
                        // İç Tetkik Görevlisi onayladıysa → Düzenleme YASAK
                        if (degerlendirme.Durum == "Onaylandi")
                        {
                            duzenlenebilirIcTetkikKontrolu = false;
                        }
                        // İç Tetkik Görevlisi henüz değerlendirmemişse (Beklemede, İncelendi) → Düzenleme YASAK
                        else if (degerlendirme.Durum == "Beklemede" || degerlendirme.Durum == "İncelendi")
                        {
                            duzenlenebilirIcTetkikKontrolu = false;
                        }
                        // İç Tetkik Görevlisi reddetti veya düzeltme gerekli → Düzenleme İZİNLİ
                        // (Reddedildi veya DuzeltmeGerekli durumunda düzenleme yapılabilir - doküman durumu "Taslak"a çevrilmiş olacak)
                    }
                    else
                    {
                        // İç Tetkik Görevlisi henüz değerlendirme yapmamış ama atama var → Düzenleme kontrolü doküman durumuna göre
                        // Eğer doküman "Taslak" değilse (OnayBekliyor, Onaylandi, Yayinda) → Düzenleme YASAK
                        if (dokuman.Durum != "Taslak")
                        {
                            duzenlenebilirIcTetkikKontrolu = false;
                        }
                    }
                }
            }
            ViewBag.DuzenlenebilirIcTetkikKontrolu = duzenlenebilirIcTetkikKontrolu;
            
            // İç Tetkik Görevlisi değerlendirme bilgilerini hazırla
            DokumanDegerlendirme? icTetkikDegerlendirme = null;
            if (rol == Roles.OkulYetkilisi)
            {
                var aktifAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(dokuman.OkulId);
                if (aktifAtama != null)
                {
                    icTetkikDegerlendirme = _degerlendirmeService.GetByDokumanId(dokuman.DokumanId)
                        .FirstOrDefault(d => d.IcTetkikGorevlisiId == aktifAtama.IcTetkikGorevlisiId);
                }
            }
            ViewBag.IcTetkikDegerlendirme = icTetkikDegerlendirme;
            ViewBag.IcTetkikDegerlendirmeDurumu = icTetkikDegerlendirme?.Durum;
            
            // HİBRİT SİSTEM: Aktif İç Tetkik Görevlisi atamasını ViewBag'e ekle
            var aktifIcTetkikGorevlisiAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(dokuman.OkulId);
            ViewBag.AktifIcTetkikGorevlisiAtama = aktifIcTetkikGorevlisiAtama;

            var dto = MapToDokumanGetDto(dokuman);
            return View(dto);
        }

        private static DokumanGetDto MapToDokumanGetDto(Dokuman d)
        {
            return new DokumanGetDto
            {
                DokumanId = d.DokumanId,
                OkulId = d.OkulId,
                DokumanTipiId = d.DokumanTipiId,
                DokumanAdi = d.DokumanAdi ?? string.Empty,
                DokumanNo = d.DokumanNo,
                YayinNo = d.YayinNo,
                YayinTarihi = d.YayinTarihi,
                RevizyonTarihi = d.RevizyonTarihi,
                RevizyonSayisi = d.RevizyonSayisi,
                KurumKodu = d.KurumKodu,
                Icerik = d.Icerik,
                DosyaYolu = d.DosyaYolu,
                DosyaAdi = d.DosyaAdi,
                OlusturanKullaniciId = d.OlusturanKullaniciId,
                OlusturmaTarihi = d.OlusturmaTarihi,
                GuncellemeTarihi = d.GuncellemeTarihi,
                Durum = d.Durum ?? "Taslak",
                OnaylayanKullaniciId = d.OnaylayanKullaniciId,
                OnayTarihi = d.OnayTarihi,
                YayinaAlinmaTarihi = d.YayinaAlinmaTarihi,
                DokumanTipiAdi = d.DokumanTipi?.TipAdi
            };
        }

        /// <summary>
        /// Doküman güncelleme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Dokuman dokuman, IFormFile? dosyaYukle)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            int kullaniciId = 0;
            int.TryParse(kullaniciIdStr, out kullaniciId);
            int okulId = 0;

            // Mevcut dokümanı getir
            var mevcutDokuman = _dokumanService.GetByIdWithRelations(dokuman.DokumanId);
            if (mevcutDokuman == null)
            {
                TempData["ErrorMessage"] = "Doküman bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Okul Yetkilisi kontrolü: İç Tetkik Görevlisi değerlendirme durumuna göre düzenleme kontrolü
            if (rol == Roles.OkulYetkilisi)
            {
                // Kendi oluşturduğu doküman mı kontrol et
                if (mevcutDokuman.OlusturanKullaniciId != kullaniciId)
                {
                    TempData["ErrorMessage"] = "Bu dokümanı düzenleme yetkiniz yok.";
                    return RedirectToAction(nameof(Details), new { id = dokuman.DokumanId });
                }

                // Okula atanmış İç Tetkik Görevlisi var mı kontrol et
                var aktifAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(mevcutDokuman.OkulId);
                if (aktifAtama != null)
                {
                    // İç Tetkik Görevlisi değerlendirmesi var mı kontrol et
                    var degerlendirme = _degerlendirmeService.GetByDokumanId(mevcutDokuman.DokumanId)
                        .FirstOrDefault(d => d.IcTetkikGorevlisiId == aktifAtama.IcTetkikGorevlisiId);

                    if (degerlendirme != null)
                    {
                        // İç Tetkik Görevlisi onayladıysa → Düzenleme YASAK
                        if (degerlendirme.Durum == "Onaylandi")
                        {
                            TempData["ErrorMessage"] = "Bu doküman İç Tetkik Görevlisi tarafından onaylanmıştır. Onaylanmış dokümanlar düzenlenemez.";
                            return RedirectToAction(nameof(Details), new { id = dokuman.DokumanId });
                        }
                        // İç Tetkik Görevlisi henüz değerlendirmemişse (Beklemede, İncelendi) → Düzenleme YASAK
                        else if (degerlendirme.Durum == "Beklemede" || degerlendirme.Durum == "İncelendi")
                        {
                            TempData["ErrorMessage"] = "Bu doküman İç Tetkik Görevlisi tarafından değerlendirilmektedir. Değerlendirme tamamlanana kadar düzenleme yapılamaz.";
                            return RedirectToAction(nameof(Details), new { id = dokuman.DokumanId });
                        }
                        // İç Tetkik Görevlisi reddetti veya düzeltme gerekli → Düzenleme İZİNLİ
                        // (Reddedildi veya DuzeltmeGerekli durumunda düzenleme yapılabilir)
                    }
                    else
                    {
                        // İç Tetkik Görevlisi henüz değerlendirme yapmamış ama atama var → Düzenleme kontrolü doküman durumuna göre
                        // Eğer doküman "Taslak" değilse (OnayBekliyor, Onaylandi, Yayinda) → Düzenleme YASAK
                        if (mevcutDokuman.Durum != "Taslak")
                        {
                            TempData["ErrorMessage"] = "Bu doküman İç Tetkik Görevlisi değerlendirmesine gönderilmiştir. Değerlendirme tamamlanana kadar düzenleme yapılamaz.";
                            return RedirectToAction(nameof(Details), new { id = dokuman.DokumanId });
                        }
                    }
                }

                // Durum kontrolü: Sadece "Taslak" durumundaki dokümanlar düzenlenebilir (eğer İç Tetkik Görevlisi ataması yoksa)
                // NOT: İç Tetkik Görevlisi ret ettiğinde doküman durumu "Taslak"a çevriliyor, bu durumda düzenleme yapılabilir
                if (aktifAtama == null && mevcutDokuman.Durum != "Taslak")
                {
                    TempData["ErrorMessage"] = "Onay için gönderilmiş veya onaylanmış dokümanlar düzenlenemez. Doküman reddedilirse tekrar düzenleyebilirsiniz.";
                    return RedirectToAction(nameof(Details), new { id = dokuman.DokumanId });
                }
            }

            // Admin için seçili okul ID'sini al
            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    TempData["ErrorMessage"] = "Lütfen önce bir okul seçin.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else if (rol == Roles.OkulYetkilisi)
            {
                // Okul Yetkilisi için kendi okul ID'sini al
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }
            }

            // Okul kontrolü
            if (mevcutDokuman.OkulId != okulId)
            {
                TempData["ErrorMessage"] = "Bu dokümana erişim yetkiniz yok.";
                return RedirectToAction(nameof(Index));
            }

            // DokumanTipiId kontrolü ve doküman tipini al
            DokumanTipi? dokumanTipi = null;
            if (dokuman.DokumanTipiId == 0)
            {
                ModelState.AddModelError("DokumanTipiId", "Doküman tipi seçilmedi.");
            }
            else
            {
                dokumanTipi = _dokumanTipiService.GetById(dokuman.DokumanTipiId);
                if (dokumanTipi == null)
                {
                    ModelState.AddModelError("DokumanTipiId", "Seçilen doküman tipi bulunamadı.");
                }
            }

            if (!ModelState.IsValid)
            {
                var dokumanTipleri = _dokumanTipiService.GetAllActive();
                ViewBag.DokumanTipleri = dokumanTipleri;
                var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
                ViewBag.OtomatikAlanlar = otomatikAlanlar;
                var otomatikAlan = _otomatikAlanService.GetByOkulId(okulId);
                ViewBag.OtomatikAlan = otomatikAlan;
                var okul = _okulService.GetByIdWithIlce(okulId);
                ViewBag.Okul = okul;
                ViewBag.DokumanTipi = dokumanTipi;

                return View("Details", MapToDokumanGetDto(dokuman));
            }

            // Mevcut track edilmiş entity'yi güncelle (tracking conflict'i önlemek için)
            mevcutDokuman.DokumanAdi = dokuman.DokumanAdi;
            mevcutDokuman.DokumanNo = dokuman.DokumanNo;
            mevcutDokuman.YayinNo = dokuman.YayinNo;
            mevcutDokuman.YayinTarihi = dokuman.YayinTarihi;
            mevcutDokuman.RevizyonTarihi = dokuman.RevizyonTarihi;
            mevcutDokuman.RevizyonSayisi = dokuman.RevizyonSayisi;
            mevcutDokuman.KurumKodu = dokuman.KurumKodu;
            mevcutDokuman.DokumanTipiId = dokuman.DokumanTipiId;
            
            // El Kitabı ve Briffing Dosyası için dosya yükleme kontrolü
            if (dokumanTipi != null && (dokumanTipi.TipAdi == "El Kitabı" || dokumanTipi.TipAdi == "Briffing Dosyası"))
            {
                // Eğer yeni dosya yüklendiyse
                if (dosyaYukle != null && dosyaYukle.Length > 0)
                {
                    // Dosya boyutu kontrolü (50 MB)
                    if (dosyaYukle.Length > 50 * 1024 * 1024)
                    {
                        ModelState.AddModelError("dosyaYukle", "Dosya boyutu 50 MB'dan büyük olamaz.");
                        
                        var dokumanTipleri = _dokumanTipiService.GetAllActive();
                        ViewBag.DokumanTipleri = dokumanTipleri;
                        var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
                        ViewBag.OtomatikAlanlar = otomatikAlanlar;
                        var otomatikAlan = _otomatikAlanService.GetByOkulId(okulId);
                        ViewBag.OtomatikAlan = otomatikAlan;
                        var okul = _okulService.GetByIdWithIlce(okulId);
                        ViewBag.Okul = okul;
                        ViewBag.DokumanTipi = dokumanTipi;
                        
                        return View("Details", MapToDokumanGetDto(dokuman));
                    }

                    // Dosya uzantısı kontrolü
                    var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                    var fileExtension = Path.GetExtension(dosyaYukle.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("dosyaYukle", "Sadece PDF, DOC veya DOCX formatında dosya yükleyebilirsiniz.");
                        
                        var dokumanTipleri = _dokumanTipiService.GetAllActive();
                        ViewBag.DokumanTipleri = dokumanTipleri;
                        var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
                        ViewBag.OtomatikAlanlar = otomatikAlanlar;
                        var otomatikAlan = _otomatikAlanService.GetByOkulId(okulId);
                        ViewBag.OtomatikAlan = otomatikAlan;
                        var okul = _okulService.GetByIdWithIlce(okulId);
                        ViewBag.Okul = okul;
                        ViewBag.DokumanTipi = dokumanTipi;
                        
                        return View("Details", MapToDokumanGetDto(dokuman));
                    }

                    // Eski dosyayı sil (varsa)
                    if (!string.IsNullOrEmpty(mevcutDokuman.DosyaYolu))
                    {
                        var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, mevcutDokuman.DosyaYolu.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            try
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                            catch
                            {
                                // Dosya silinemediyse devam et
                            }
                        }
                    }

                    // Yeni dosyayı kaydet
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "dokumanlar");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = $"{Guid.NewGuid()}_{dosyaYukle.FileName}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        dosyaYukle.CopyTo(fileStream);
                    }

                    // Dosya bilgilerini dokümana kaydet
                    mevcutDokuman.DosyaAdi = dosyaYukle.FileName;
                    mevcutDokuman.DosyaYolu = $"/uploads/dokumanlar/{uniqueFileName}";
                    mevcutDokuman.Icerik = "[DOSYA_YUKLENDI]";
                }
                // Dosya yüklenmediyse ve içerik "[DOSYA_YUKLENDI]" ise, mevcut dosyayı koru
                else if (mevcutDokuman.Icerik == "[DOSYA_YUKLENDI]")
                {
                    // Mevcut dosya bilgilerini koru
                    // İçerik zaten "[DOSYA_YUKLENDI]" olarak kalacak
                }
            }
            else
            {
                // Diğer doküman tipleri için placeholder'ları değiştir
                if (!string.IsNullOrEmpty(dokuman.Icerik))
                {
                    var allPlaceholders = GetAllPlaceholdersForOkul(okulId);
                    mevcutDokuman.Icerik = ApplyPlaceholders(dokuman.Icerik, allPlaceholders);
                }
                else
                {
                    mevcutDokuman.Icerik = dokuman.Icerik;
                }
            }

            _dokumanService.Update(mevcutDokuman);
            TempData["SuccessMessage"] = "Doküman başarıyla güncellendi.";

            // Sistem loguna kaydet
            if (kullaniciId > 0)
            {
                _sistemLogService.AddLog(
                    kullaniciId,
                    "DokumanGuncelle",
                    $"Doküman güncellendi: {mevcutDokuman.DokumanAdi}",
                    $"Doküman No: {mevcutDokuman.DokumanNo}",
                    "Dokuman",
                    "Dokuman",
                    mevcutDokuman.DokumanId
                );
            }

            return RedirectToAction(nameof(Details), new { id = mevcutDokuman.DokumanId });
        }

        /// <summary>
        /// Yeni Doküman oluşturma formu (Madde seçimi + 3 parçalı doküman tipi ile)
        /// </summary>
        [HttpGet]
        public IActionResult CreateNew()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;
            
            // 🔒 BAŞVURU EVRAKLARI OKUL KONTROLÜ - Admin okul seçmeden erişemez
            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    TempData["WarningMessage"] = "Dokümanlara erişmek için lütfen okul seçiniz.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                // Okul Yetkilisi için kendi okul ID'sini al
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }
            }

            // Doküman tiplerini getir
            var tumDokumanTipleri = _dokumanTipiService.GetAllActive();
            ViewBag.DokumanTipleri = tumDokumanTipleri;
            ViewBag.TumDokumanTipleri = tumDokumanTipleri;

            // Otomatik alanları getir (placeholder değerleri için)
            var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
            ViewBag.OtomatikAlanlar = otomatikAlanlar;

            // Otomatik alan kaydını getir (antet bilgileri için)
            var otomatikAlan = _otomatikAlanService.GetByOkulId(okulId);
            if (otomatikAlan == null)
            {
                otomatikAlan = _otomatikAlanService.GetOrCreateForOkul(okulId);
            }
            ViewBag.OtomatikAlan = otomatikAlan;

            // Okul bilgilerini getir
            var okul = _okulService.GetByIdWithIlce(okulId);
            ViewBag.Okul = okul;

            var model = new Dokuman
            {
                OkulId = okulId,
                DokumanTipiId = 0 // Yeni doküman için başlangıçta 0
            };

            return View(model);
        }

        /// <summary>
        /// Doküman oluşturma formu (Şablondan oluşturma için - dokumanTipiId veya tipAdi zorunlu)
        /// </summary>
        [HttpGet]
        public IActionResult Create(int? dokumanTipiId = null, string? tipAdi = null, int? madde = null)
        {
            // Şablondan oluşturma için dokumanTipiId veya tipAdi zorunlu
            if (!dokumanTipiId.HasValue && string.IsNullOrEmpty(tipAdi))
            {
                TempData["ErrorMessage"] = "Şablondan doküman oluşturmak için lütfen menüden bir doküman tipi seçiniz. Yeni doküman oluşturmak için 'Yeni Doküman' butonunu kullanınız.";
                return RedirectToAction("Index", "Home");
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;
            
            // 🔒 BAŞVURU EVRAKLARI OKUL KONTROLÜ - Admin okul seçmeden erişemez
            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    TempData["WarningMessage"] = "Dokümanlara erişmek için lütfen okul seçiniz.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                // Okul Yetkilisi için kendi okul ID'sini al
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }
            }

            // Doküman tiplerini getir
            var tumDokumanTipleri = _dokumanTipiService.GetAllActive();
            ViewBag.DokumanTipleri = tumDokumanTipleri;
            ViewBag.TumDokumanTipleri = tumDokumanTipleri;

            // ===== DÜZELTME - Doküman Tipi Eşleştirme Mantığı =====
            // NOT: Kısmi eşleşme kaldırıldı. Sadece tam eşleşme kullanılıyor.
            // Menüdeki tipAdi ile veritabanındaki TipAdi TAM EŞLEŞMELİ.
            // Admin hangi doküman tipini seçtiyse, şablonun DokumanTipiId değeri o olmalı.
            // Okul yetkilisi tarafında da aynı ID ile çalışmalı.
            // ============================================================
            // Eğer tipAdi parametresi varsa, o tipe göre dokumanTipiId'yi bul (TAM EŞLEŞME)
            if (!string.IsNullOrEmpty(tipAdi))
            {
                // Sadece tam eşleşme ara (kısmi eşleşme kaldırıldı)
                var tipAdiDokumanTipi = tumDokumanTipleri.FirstOrDefault(dt => dt.TipAdi == tipAdi);
                if (tipAdiDokumanTipi != null)
                {
                    dokumanTipiId = tipAdiDokumanTipi.DokumanTipiId;
                    
                    // Madde parametresi yoksa, tipAdi'den madde numarasını çıkar (sadece bilgilendirme amaçlı)
                    if (!madde.HasValue)
                    {
                        var maddeMatch = System.Text.RegularExpressions.Regex.Match(tipAdi, @"^[A-Z]-(\d{2})-");
                        if (maddeMatch.Success && int.TryParse(maddeMatch.Groups[1].Value, out int cikarilanMadde))
                        {
                            madde = cikarilanMadde;
                            ViewBag.SeciliMadde = madde.Value;
                        }
                    }
                }
                else
                {
                    // Tam eşleşme bulunamazsa hata ver
                    TempData["ErrorMessage"] = $"'{tipAdi}' doküman tipi bulunamadı. Lütfen menüdeki adın veritabanındaki doküman tipi adı ile tam eşleştiğinden emin olun.";
                    return RedirectToAction("Index", "Home");
                }
            }

            // DokumanTipiId kontrolü - şablondan oluşturma için zorunlu
            DokumanTipi? dokumanTipi = null;
            if (!dokumanTipiId.HasValue || dokumanTipiId.Value == 0)
            {
                TempData["ErrorMessage"] = "Doküman tipi belirtilmedi. Lütfen menüden bir doküman tipi seçiniz.";
                return RedirectToAction("Index", "Home");
            }
            
            // DokumanTipi'yi bul ve ViewBag'e ekle
            dokumanTipi = _dokumanTipiService.GetById(dokumanTipiId.Value);
            if (dokumanTipi == null)
            {
                TempData["ErrorMessage"] = "Seçilen doküman tipi bulunamadı.";
                return RedirectToAction("Index", "Home");
            }
            ViewBag.DokumanTipi = dokumanTipi;

            // Prosedür kontrolü (TipAdi "Prosedürü" içeriyorsa)
            bool isProsedurler = dokumanTipi.TipAdi.Contains("Prosedürü");
            ViewBag.IsProsedurler = isProsedurler;

            // Otomatik alanları getir (placeholder değerleri için)
            var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
            ViewBag.OtomatikAlanlar = otomatikAlanlar;

            // Otomatik alan kaydını getir (antet bilgileri için)
            var otomatikAlan = _otomatikAlanService.GetByOkulId(okulId);
            if (otomatikAlan == null)
            {
                otomatikAlan = _otomatikAlanService.GetOrCreateForOkul(okulId);
            }
            ViewBag.OtomatikAlan = otomatikAlan;

            // Okul bilgilerini getir
            var okul = _okulService.GetByIdWithIlce(okulId);
            ViewBag.Okul = okul;

            // Şablon kontrolü (okul bazlı - otomatik yüklenmeyecek, sadece buton görünürlüğü için)
            var sablonlar = _sablonService.GetByOkulIdAndDokumanTipiId(okulId, dokumanTipiId.Value);
            var sablon = sablonlar?.FirstOrDefault();
            ViewBag.SablonVarMi = sablon != null && !string.IsNullOrEmpty(sablon.Icerik);
            ViewBag.DokumanTipiId = dokumanTipiId.Value; // AJAX için

            // Şablondan oluşturma için madde ve tip seçimi bölümü her zaman gizli
            ViewBag.ShowMaddeVeTipSecimi = false;

            var model = new Dokuman
            {
                OkulId = okulId,
                DokumanTipiId = dokumanTipiId.Value
            };

            return View(model);
        }

        /// <summary>
        /// Doküman kaydetme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Dokuman dokuman, IFormFile? dosyaYukle, int? madde = null, string? dokumanTipiAdi = null)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            // Admin için seçili okul ID'sini al
            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    TempData["ErrorMessage"] = "Lütfen önce bir okul seçin.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                // Okul Yetkilisi için kendi okul ID'sini al
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }
            }

            // Doküman tipi kontrolü - yeni sistem: dokumanTipiAdi parametresinden al
            DokumanTipi? dokumanTipi = null;
            
            if (!string.IsNullOrEmpty(dokumanTipiAdi))
            {
                // Doküman tipi adından ID'yi bul veya oluştur
                var mevcutTip = _dokumanTipiService.GetAllActive().FirstOrDefault(dt => dt.TipAdi == dokumanTipiAdi);
                
                if (mevcutTip != null)
                {
                    // Mevcut tip bulundu
                    dokumanTipi = mevcutTip;
                    dokuman.DokumanTipiId = mevcutTip.DokumanTipiId;
                }
                else
                {
                    // Yeni doküman tipi oluştur
                    var mevcutTipler = _dokumanTipiService.GetAll();
                    var maxSiraNo = mevcutTipler.Any() ? mevcutTipler.Max(t => t.SiraNo) : 0;
                    
                    var yeniTip = new DokumanTipi
                    {
                        TipAdi = dokumanTipiAdi,
                        AktifMi = true,
                        SiraNo = maxSiraNo + 1,
                        OlusturmaTarihi = DateTime.Now
                    };
                    
                    _dokumanTipiService.Add(yeniTip);
                    dokumanTipi = yeniTip;
                    dokuman.DokumanTipiId = yeniTip.DokumanTipiId;
                }
                
                // Madde ile uyum kontrolü
                if (madde.HasValue && madde.Value > 0)
                {
                    var maddeStr = madde.Value.ToString("00");
                    if (!dokumanTipiAdi.Contains($"-{maddeStr}-"))
                    {
                        ModelState.AddModelError("", $"Doküman tipi adı seçilen madde ({madde.Value}) ile uyumlu değil. Format: [İlk]-[Madde No]-[Son]");
                    }
                }
                
                // DokumanTipiId validation hatasını temizle (yeni sistemde dokumanTipiAdi kullanılıyor)
                ModelState.Remove("DokumanTipiId");
            }
            else if (dokuman.DokumanTipiId > 0)
            {
                // Şablondan oluşturma veya eski sistem: DokumanTipiId'den al
                dokumanTipi = _dokumanTipiService.GetById(dokuman.DokumanTipiId);
                if (dokumanTipi == null)
                {
                    ModelState.AddModelError("DokumanTipiId", "Seçilen doküman tipi bulunamadı.");
                }
                else
                {
                    // DokumanTipiId validation hatasını temizle (şablondan oluşturma durumunda)
                    ModelState.Remove("DokumanTipiId");
                }
            }
            else
            {
                // Sadece "Yeni Doküman" modunda ve dokumanTipiAdi de boşsa hata ver
                ModelState.AddModelError("", "Doküman tipi belirtilmedi. Lütfen doküman tipinin tüm bölümlerini doldurunuz.");
            }

            if (!ModelState.IsValid)
            {
                var dokumanTipleri = _dokumanTipiService.GetAllActive();
                ViewBag.DokumanTipleri = dokumanTipleri;

                var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
                ViewBag.OtomatikAlanlar = otomatikAlanlar;
                var okul = _okulService.GetByIdWithIlce(okulId);
                ViewBag.Okul = okul;
                
                // DokumanTipi'yi ViewBag'e ekle (zaten yukarıda kontrol edildi)
                ViewBag.DokumanTipi = dokumanTipi;

                return View(dokuman);
            }

            // OkulId'yi set et
            dokuman.OkulId = okulId;

            // Kullanıcı ID'sini session'dan al
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                dokuman.OlusturanKullaniciId = kullaniciId;
            }

            // Yeni dokümanlar varsayılan olarak "Taslak" durumunda olacak
            dokuman.Durum = "Taslak";

            // El Kitabı ve Briffing Dosyası için dosya yükleme kontrolü
            if (dokumanTipi != null && (dokumanTipi.TipAdi == "El Kitabı" || dokumanTipi.TipAdi == "Briffing Dosyası"))
            {
                if (dosyaYukle == null || dosyaYukle.Length == 0)
                {
                    var hataMesaji = dokumanTipi.TipAdi == "El Kitabı" ? "El Kitabı için dosya yüklenmesi zorunludur." : "Briffing Dosyası için dosya yüklenmesi zorunludur.";
                    ModelState.AddModelError("dosyaYukle", hataMesaji);
                    
                    var dokumanTipleri = _dokumanTipiService.GetAllActive();
                    ViewBag.DokumanTipleri = dokumanTipleri;
                    var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
                    ViewBag.OtomatikAlanlar = otomatikAlanlar;
                    var okul = _okulService.GetByIdWithIlce(okulId);
                    ViewBag.Okul = okul;
                    ViewBag.DokumanTipi = dokumanTipi;
                    
                    return View(dokuman);
                }

                // Dosya boyutu kontrolü (50 MB)
                if (dosyaYukle.Length > 50 * 1024 * 1024)
                {
                    ModelState.AddModelError("dosyaYukle", "Dosya boyutu 50 MB'dan büyük olamaz.");
                    
                    var dokumanTipleri = _dokumanTipiService.GetAllActive();
                    ViewBag.DokumanTipleri = dokumanTipleri;
                    var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
                    ViewBag.OtomatikAlanlar = otomatikAlanlar;
                    var okul = _okulService.GetByIdWithIlce(okulId);
                    ViewBag.Okul = okul;
                    ViewBag.DokumanTipi = dokumanTipi;
                    
                    return View(dokuman);
                }

                // Dosya uzantısı kontrolü
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                var fileExtension = Path.GetExtension(dosyaYukle.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("dosyaYukle", "Sadece PDF, DOC veya DOCX formatında dosya yükleyebilirsiniz.");
                    
                    var dokumanTipleri = _dokumanTipiService.GetAllActive();
                    ViewBag.DokumanTipleri = dokumanTipleri;
                    var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
                    ViewBag.OtomatikAlanlar = otomatikAlanlar;
                    var okul = _okulService.GetByIdWithIlce(okulId);
                    ViewBag.Okul = okul;
                    ViewBag.DokumanTipi = dokumanTipi;
                    
                    return View(dokuman);
                }

                // Dosyayı kaydet
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "dokumanlar");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = $"{Guid.NewGuid()}_{dosyaYukle.FileName}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    dosyaYukle.CopyTo(fileStream);
                }

                // Dosya bilgilerini dokümana kaydet
                dokuman.DosyaAdi = dosyaYukle.FileName;
                dokuman.DosyaYolu = $"/uploads/dokumanlar/{uniqueFileName}";
                dokuman.Icerik = "[DOSYA_YUKLENDI]"; // İçerik yerine dosya yüklendi işareti
            }
            else
            {
                // Diğer doküman tipleri için placeholder'ları değiştir
                if (!string.IsNullOrEmpty(dokuman.Icerik))
                {
                    var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
                    dokuman.Icerik = ApplyPlaceholders(dokuman.Icerik, otomatikAlanlar);
                }
            }

            _dokumanService.Add(dokuman);
            TempData["SuccessMessage"] = "Doküman başarıyla oluşturuldu.";

            // Sistem loguna kaydet
            if (dokuman.OlusturanKullaniciId.HasValue)
            {
                _sistemLogService.AddLog(
                    dokuman.OlusturanKullaniciId.Value,
                    "DokumanOlustur",
                    $"Doküman oluşturuldu: {dokuman.DokumanAdi}",
                    $"Doküman No: {dokuman.DokumanNo}, Tip: {dokumanTipi?.TipAdi}",
                    "Dokuman",
                    "Dokuman",
                    dokuman.DokumanId
                );
            }

            // Okul Yetkilisi için direkt Dokumanlarim sayfasına yönlendir
            // Form'dan gelen madde bilgisini kullan, yoksa doküman tipinden çıkar
            if (rol == Roles.OkulYetkilisi)
            {
                int maddeNo = 0; // Varsayılan olarak 0 (Diğer Dokümanlar)
                
                // Önce form'dan gelen madde bilgisini kullan
                if (madde.HasValue)
                {
                    maddeNo = madde.Value;
                }
                // Madde bilgisi yoksa, doküman tipinden çıkar
                else if (dokumanTipi != null && !string.IsNullOrEmpty(dokumanTipi.TipAdi))
                {
                    var tipAdi = dokumanTipi.TipAdi;
                    
                    // Regex ile başlangıç kontrolü: Sadece ortadaki madde numarasını al
                    // Pattern: ^[A-Z]-(\d{2})- ile başlayan ve ortadaki sayıyı yakalayan
                    // Örnek: "P-06-07" → sadece "06" madde numarasıdır
                    var match = System.Text.RegularExpressions.Regex.Match(tipAdi, @"^[A-Z]-(\d{2})-");
                    if (match.Success && int.TryParse(match.Groups[1].Value, out int cikarilanMadde))
                    {
                        maddeNo = cikarilanMadde;
                    }
                    // Madde numarası bulunamazsa 0 kalır (Diğer Dokümanlar)
                }
                
                return RedirectToAction("Dokumanlarim", new { madde = maddeNo });
            }

            // Admin için Index'e yönlendir
            // Prosedür ise prosedürler listesine yönlendir (dokumanTipi zaten yukarıda kontrol edildi)
            if (dokumanTipi != null && dokumanTipi.TipAdi.Contains("Prosedürü"))
            {
                return RedirectToAction(nameof(Index), new { dokumanTipiId = 0 });
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Şablondan doküman oluşturma formu (MEVCUT Create action'ına dokunulmadı - YENİ ÖZELLİK)
        /// </summary>
        [HttpGet]
        public IActionResult CreateFromSablon(int sablonId)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            // 🔒 BAŞVURU EVRAKLARI OKUL KONTROLÜ - Admin okul seçmeden erişemez
            // Admin için seçili okul ID'sini al
            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    TempData["WarningMessage"] = "Dokümanlara erişmek için lütfen okul seçiniz.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                // Okul Yetkilisi için kendi okul ID'sini al
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    TempData["ErrorMessage"] = "Okul bilgisi bulunamadı.";
                    return RedirectToAction("Index", "Home");
                }
            }

            // Şablonu getir
            var sablon = _sablonService.GetByIdWithRelations(sablonId);
            if (sablon == null || !sablon.AktifMi)
            {
                TempData["ErrorMessage"] = "Şablon bulunamadı veya aktif değil.";
                return RedirectToAction("Index", "DokumanSablon");
            }

            // Doküman tiplerini getir
            var dokumanTipleri = _dokumanTipiService.GetAllActive();
            ViewBag.DokumanTipleri = dokumanTipleri;

            // Otomatik alanları getir
            var otomatikAlanlar = _otomatikAlanService.GetDictionaryForOkul(okulId);
            ViewBag.OtomatikAlanlar = otomatikAlanlar;
            var otomatikAlan = _otomatikAlanService.GetByOkulId(okulId);
            ViewBag.OtomatikAlan = otomatikAlan;

            // Okul bilgilerini getir
            var okul = _okulService.GetByIdWithIlce(okulId);
            ViewBag.Okul = okul;

            // Şablon bilgilerini ViewBag'e ekle
            ViewBag.Sablon = sablon;
            ViewBag.DokumanTipi = sablon.DokumanTipi;
            ViewBag.DokumanTipiId = sablon.DokumanTipiId; // AJAX için
            ViewBag.ShowMaddeVeTipSecimi = false; // Şablondan oluştururken bölüm gizli

            // Şablondan doküman oluştur (varsayılan değerlerle)
            var model = new Dokuman
            {
                OkulId = okulId,
                DokumanTipiId = sablon.DokumanTipiId,
                DokumanNo = sablon.VarsayilanDokumanNo,
                YayinNo = sablon.VarsayilanYayinNo,
                KurumKodu = sablon.VarsayilanKurumKodu,
                Icerik = sablon.Icerik, // Şablon içeriği otomatik gelecek
                Durum = "Taslak"
            };

            return View("Create", model); // Mevcut Create view'ını kullan
        }

        /// <summary>
        /// AJAX endpoint - Şablon içeriğini getir (placeholder'ları doldurulmuş)
        /// </summary>
        [HttpGet]
        public IActionResult GetSablonIcerik(int dokumanTipiId)
        {
            try
            {
                var rol = HttpContext.Session.GetString(SessionKeys.Rol);
                int okulId = 0;

                // Okul ID'sini al
                if (rol == Roles.Admin)
                {
                    var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                    if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                    {
                        return Json(new { success = false, message = "Lütfen önce bir okul seçin." });
                    }
                }
                else
                {
                    var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                    if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                    {
                        return Json(new { success = false, message = "Okul bilgisi bulunamadı." });
                    }
                }

                // Şablonu getir (okul bazlı) - Global şablonlar + okula özel şablonlar
                DokumanSablon? sablon = null;
                var sablonlar = _sablonService.GetByOkulIdAndDokumanTipiId(okulId, dokumanTipiId);
                
                // GetByOkulIdAndDokumanTipiId zaten doğru doküman tipi için şablonları getiriyor
                if (sablonlar != null && sablonlar.Any())
                {
                    // En yeni şablonu al (zaten OrderByDescending ile sıralanmış)
                    sablon = sablonlar.FirstOrDefault();
                }
                
                if (sablon == null)
                {
                    return Json(new { success = false, message = $"Bu doküman tipi (ID: {dokumanTipiId}) için şablon bulunamadı. Lütfen admin panelinden bu doküman tipi için bir şablon oluşturun." });
                }

                if (string.IsNullOrEmpty(sablon.Icerik))
                {
                    return Json(new { success = false, message = $"Bu doküman tipi (ID: {dokumanTipiId}) için şablon bulundu ancak içerik boş. Lütfen admin panelinden şablon içeriğini kontrol edin." });
                }

                // Placeholder'ları doldur
                var allPlaceholders = GetAllPlaceholdersForOkul(okulId);
                var icerik = ApplyPlaceholders(sablon.Icerik, allPlaceholders);

                return Json(new { success = true, icerik = icerik });
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetSablonIcerik hatası - DokumanTipiId: {DokumanTipiId}", dokumanTipiId);
                return Json(new { success = false, message = $"Şablon yüklenirken bir hata oluştu: {ex.Message}" });
            }
        }

        /// <summary>
        /// AJAX endpoint - Doküman tipi adından şablon içeriğini getir (placeholder'ları doldurulmuş)
        /// </summary>
        [HttpGet]
        public IActionResult GetSablonIcerikByTipAdi(string tipAdi)
        {
            try
            {
                if (string.IsNullOrEmpty(tipAdi))
                {
                    return Json(new { success = false, message = "Doküman tipi adı belirtilmedi." });
                }

                var rol = HttpContext.Session.GetString(SessionKeys.Rol);
                int okulId = 0;

                // Okul ID'sini al
                if (rol == Roles.Admin)
                {
                    var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                    if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                    {
                        return Json(new { success = false, message = "Lütfen önce bir okul seçin." });
                    }
                }
                else
                {
                    var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                    if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                    {
                        return Json(new { success = false, message = "Okul bilgisi bulunamadı." });
                    }
                }

                // ===== DÜZELTME - Doküman Tipi Eşleştirme Mantığı (GetSablonIcerikByTipAdi) =====
                // NOT: Kısmi eşleşme kaldırıldı. Sadece tam eşleşme kullanılıyor.
                // Menüdeki tipAdi ile veritabanındaki TipAdi TAM EŞLEŞMELİ.
                // ===================================================================================
                // Doküman tipi adından ID bul (SADECE TAM EŞLEŞME)
                var dokumanTipleri = _dokumanTipiService.GetAllActive();
                var dokumanTipi = dokumanTipleri.FirstOrDefault(dt => dt.TipAdi == tipAdi);

                if (dokumanTipi == null)
                {
                    return Json(new { success = false, message = $"'{tipAdi}' doküman tipi bulunamadı. Lütfen menüdeki adın veritabanındaki doküman tipi adı ile tam eşleştiğinden emin olun." });
                }

                // Şablonu getir (okul bazlı) - Global şablonlar + okula özel şablonlar
                DokumanSablon? sablon = null;
                var sablonlar = _sablonService.GetByOkulIdAndDokumanTipiId(okulId, dokumanTipi.DokumanTipiId);
                
                // GetByOkulIdAndDokumanTipiId zaten doğru doküman tipi için şablonları getiriyor
                if (sablonlar != null && sablonlar.Any())
                {
                    // En yeni şablonu al (zaten OrderByDescending ile sıralanmış)
                    sablon = sablonlar.FirstOrDefault();
                }
                
                if (sablon == null)
                {
                    return Json(new { success = false, message = $"'{tipAdi}' doküman tipi için şablon bulunamadı. Lütfen admin panelinden bu doküman tipi için bir şablon oluşturun." });
                }

                if (string.IsNullOrEmpty(sablon.Icerik))
                {
                    return Json(new { success = false, message = $"'{tipAdi}' doküman tipi için şablon bulundu ancak içerik boş. Lütfen admin panelinden şablon içeriğini kontrol edin." });
                }

                // Placeholder'ları doldur
                var allPlaceholders = GetAllPlaceholdersForOkul(okulId);
                var icerik = ApplyPlaceholders(sablon.Icerik, allPlaceholders);

                return Json(new { success = true, icerik = icerik });
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetSablonIcerikByTipAdi hatası - TipAdi: {TipAdi}", tipAdi);
                return Json(new { success = false, message = $"Şablon yüklenirken bir hata oluştu: {ex.Message}" });
            }
        }

        /// <summary>
        /// Word template kullanarak Word formatında indir
        /// </summary>
        [HttpGet]
        public IActionResult DownloadWord(int id)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                TempData["ErrorMessage"] = "Doküman bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Okul kontrolü
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (!string.IsNullOrEmpty(seciliOkulIdStr) && int.TryParse(seciliOkulIdStr, out okulId) && okulId > 0)
                {
                    if (dokuman.OkulId != okulId)
                    {
                        TempData["ErrorMessage"] = "Bu dokümana erişim yetkiniz yok.";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            else
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out okulId))
                {
                    if (dokuman.OkulId != okulId)
                    {
                        TempData["ErrorMessage"] = "Bu dokümana erişim yetkiniz yok.";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            try
            {
                // Template dosya yolu
                var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "templates", "dokuman-template.docx");
                
                if (!System.IO.File.Exists(templatePath))
                {
                    TempData["ErrorMessage"] = "Word template dosyası bulunamadı.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                // Otomatik alan bilgilerini al
                var otomatikAlan = _otomatikAlanService.GetByOkulId(dokuman.OkulId);
                var okul = _okulService.GetByIdWithIlce(dokuman.OkulId);

                // Placeholder değerlerini hazırla
                var placeholders = new Dictionary<string, string>
                {
                    { "{{OKUL_ADI}}", otomatikAlan?.OkulAdi ?? okul?.OkulAdi ?? "Okul Adı" },
                    { "{{KAYMAKAMLIK}}", otomatikAlan?.Kaymakamlik ?? (okul?.Ilce != null ? $"{okul.Ilce.IlceAdi} KAYMAKAMLIĞI" : "KAYMAKAMLIĞI") },
                    { "{{DOKUMAN_ADI}}", dokuman.DokumanAdi ?? "" },
                    { "{{DOKUMAN_NO}}", dokuman.DokumanNo ?? "" },
                    { "{{YAYIN_NO}}", dokuman.YayinNo ?? "" },
                    { "{{YAYIN_TARIHI}}", dokuman.YayinTarihi?.ToString("dd.MM.yyyy") ?? "" },
                    { "{{REVIZYON_SAYISI}}", dokuman.RevizyonSayisi ?? "" },
                    { "{{REVIZYON_TARIHI}}", dokuman.RevizyonTarihi?.ToString("dd.MM.yyyy") ?? "" },
                    { "{{KURUM_KODU}}", dokuman.KurumKodu ?? "" },
                    { "{{ICERIK}}", StripHtmlTags(dokuman.Icerik ?? "") }
                };

                // Template'i kopyala ve placeholder'ları değiştir
                using (var stream = new MemoryStream())
                {
                    // Template dosyasını memory stream'e kopyala
                    using (var templateStream = new FileStream(templatePath, FileMode.Open, FileAccess.Read))
                    {
                        templateStream.CopyTo(stream);
                    }

                    stream.Position = 0;

                    // OpenXML ile aç ve placeholder'ları değiştir
                    using (var wordDoc = WordprocessingDocument.Open(stream, true))
                    {
                        var mainPart = wordDoc.MainDocumentPart;
                        if (mainPart != null)
                        {
                            var body = mainPart.Document.Body;
                            if (body != null)
                            {
                                ReplacePlaceholdersInElement(body, placeholders);
                            }
                        }
                    }

                    stream.Position = 0;
                    var fileBytes = stream.ToArray();

                    var fileName = $"{dokuman.DokumanAdi}_{DateTime.Now:yyyyMMdd}.docx";
                    fileName = SanitizeFileName(fileName);
                    return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Word dosyası oluşturulurken hata oluştu: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        /// <summary>
        /// OpenXML element'inde placeholder'ları değiştir
        /// </summary>
        private void ReplacePlaceholdersInElement(OpenXmlElement element, Dictionary<string, string> placeholders)
        {
            if (element == null) return;

            foreach (var child in element.Elements())
            {
                if (child is Text text)
                {
                    var originalText = text.Text;
                    var newText = originalText;

                    foreach (var placeholder in placeholders)
                    {
                        newText = newText.Replace(placeholder.Key, placeholder.Value);
                    }

                    if (newText != originalText)
                    {
                        text.Text = newText;
                    }
                }
                else
                {
                    ReplacePlaceholdersInElement(child, placeholders);
                }
            }
        }

        /// <summary>
        /// PDF formatında indir
        /// </summary>
        [HttpGet]
        public IActionResult DownloadPdf(int id)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                TempData["ErrorMessage"] = "Doküman bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Okul kontrolü
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (!string.IsNullOrEmpty(seciliOkulIdStr) && int.TryParse(seciliOkulIdStr, out okulId) && okulId > 0)
                {
                    if (dokuman.OkulId != okulId)
                    {
                        TempData["ErrorMessage"] = "Bu dokümana erişim yetkiniz yok.";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            else
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out okulId))
                {
                    if (dokuman.OkulId != okulId)
                    {
                        TempData["ErrorMessage"] = "Bu dokümana erişim yetkiniz yok.";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            try
            {
                // Otomatik alan bilgilerini al (logo için)
                var otomatikAlan = _otomatikAlanService.GetByOkulId(dokuman.OkulId);
                var okul = _okulService.GetByIdWithIlce(dokuman.OkulId);

                // Logo URL'sini hazırla
                string logoUrl = "";
                var request = HttpContext.Request;
                if (otomatikAlan != null && !string.IsNullOrEmpty(otomatikAlan.LogoYolu))
                {
                    var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", otomatikAlan.LogoYolu.TrimStart('/'));
                    if (System.IO.File.Exists(logoPath))
                    {
                        // Base64'e çevir veya tam URL kullan
                        logoUrl = $"{request.Scheme}://{request.Host}/{otomatikAlan.LogoYolu.TrimStart('/')}";
                    }
                }

                // HTML template oluştur
                var kaymakamlikText = otomatikAlan?.Kaymakamlik ?? (okul?.Ilce != null ? $"{okul.Ilce.IlceAdi.ToUpper()} KAYMAKAMLIĞI" : "KAYMAKAMLIĞI");
                
                // İlçe adını büyük harfe çevir (eğer "KAYMAKAMLIĞI" varsa önündeki kısmı büyük harfe çevir)
                if (kaymakamlikText.Contains("KAYMAKAMLIĞI"))
                {
                    var parts = kaymakamlikText.Split(new[] { " KAYMAKAMLIĞI" }, StringSplitOptions.None);
                    if (parts.Length > 0 && !string.IsNullOrEmpty(parts[0]))
                    {
                        kaymakamlikText = $"{parts[0].ToUpper()} KAYMAKAMLIĞI";
                    }
                }
                
                var okulAdi = otomatikAlan?.OkulAdi ?? okul?.OkulAdi ?? "Okul Adı";
                
                // KYS Temsilcisi ve Okul Müdür bilgilerini okul kaydından al
                var kysTemsilcisi = okul?.KysTemsilcisi ?? otomatikAlan?.KYSTemsilcisi ?? "KYS Temsilcisi";
                var okulMuduru = !string.IsNullOrEmpty(okul?.MudurAdi) && !string.IsNullOrEmpty(okul?.MudurSoyadi)
                    ? $"{okul.MudurAdi} {okul.MudurSoyadi}"
                    : (!string.IsNullOrEmpty(okul?.MudurAdi) 
                        ? okul.MudurAdi 
                        : (otomatikAlan?.MudurAdi ?? "Okul Müdürü"));
                
                // QR kod oluştur (PDF indirme linki için)
                var baseUrl = $"{request.Scheme}://{request.Host}";
                var pdfDownloadUrl = $"{baseUrl}/Dokuman/DownloadPdf/{id}";
                var qrCodeDataUri = QrCodeHelper.GenerateQrCodeDataUri(pdfDownloadUrl, 8); // 8 pixel per module, yaklaşık 120x120px QR kod
                
                var htmlContent = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{
            font-family: Arial, sans-serif;
            font-size: 11pt;
            margin: 0;
            padding: 20px;
        }}
        .header {{
            display: flex;
            align-items: center;
            margin-bottom: 20px;
            border: 2px solid #333;
            padding: 15px;
            border-radius: 5px;
        }}
        .header-logo {{
            width: 100px;
            margin-right: 20px;
        }}
        .header-center {{
            flex: 1;
            text-align: center;
        }}
        .header-center h1 {{
            margin: 5px 0;
            font-size: 14pt;
            font-weight: bold;
        }}
        .header-center h1:nth-child(2) {{
            margin-bottom: 10px;
        }}
        .header-right {{
            width: 180px;
            font-size: 10pt;
            text-align: left;
            line-height: 1.4;
        }}
        .header-right div {{
            margin-bottom: 3px;
            display: flex;
            white-space: nowrap;
        }}
        .header-right div strong {{
            margin-right: 5px;
            flex-shrink: 0;
        }}
        .content {{
            margin-top: 20px;
            margin-bottom: 30px;
            min-height: 500px;
        }}
        table {{
            border-collapse: collapse;
            width: 100%;
            margin: 10px 0;
        }}
        table th, table td {{
            border: 1px solid #333;
            padding: 8px;
            text-align: left;
        }}
        table th {{
            background-color: #f0f0f0;
            font-weight: bold;
        }}
        p {{
            margin: 10px 0;
        }}
        .footer {{
            display: flex;
            justify-content: space-between;
            align-items: flex-end;
            margin-top: 20px;
            border: 2px solid #333;
            padding: 15px;
            border-radius: 5px;
            font-size: 10pt;
        }}
        .footer-left, .footer-right {{
            text-align: center;
            width: 200px;
        }}
        .footer-left strong, .footer-right strong {{
            display: block;
            margin-bottom: 5px;
            font-size: 11pt;
        }}
        .footer-left div, .footer-right div {{
            margin-top: 30px;
            border-top: 1px solid #333;
            padding-top: 5px;
        }}
    </style>
</head>
<body>
    <div class='header'>
        {(string.IsNullOrEmpty(logoUrl) ? "<div class='header-logo'></div>" : $"<img src='{logoUrl}' class='header-logo' alt='Logo'>")}
        <div class='header-center'>
            <h1>{kaymakamlikText}</h1>
            <h1>{okulAdi}</h1>
            <h1>{dokuman.DokumanAdi}</h1>
        </div>
        <div class='header-right'>
            {(!string.IsNullOrEmpty(dokuman.DokumanNo) ? $"<div><strong>Doküman No:</strong> {dokuman.DokumanNo}</div>" : "")}
            {(!string.IsNullOrEmpty(dokuman.YayinNo) ? $"<div><strong>Yayın No:</strong> {dokuman.YayinNo}</div>" : "")}
            {(dokuman.YayinTarihi.HasValue ? $"<div><strong>Yayın Tarihi:</strong> {dokuman.YayinTarihi.Value:dd.MM.yyyy}</div>" : "")}
            {(!string.IsNullOrEmpty(dokuman.RevizyonSayisi) ? $"<div><strong>Revizyon Sayısı:</strong> {dokuman.RevizyonSayisi}</div>" : "")}
            {(dokuman.RevizyonTarihi.HasValue ? $"<div><strong>Revizyon Tarihi:</strong> {dokuman.RevizyonTarihi.Value:dd.MM.yyyy}</div>" : "")}
            {(!string.IsNullOrEmpty(dokuman.KurumKodu) ? $"<div><strong>Kurum Kodu:</strong> {dokuman.KurumKodu}</div>" : "")}
        </div>
    </div>
    <div class='content'>
        {(string.IsNullOrEmpty(dokuman.Icerik) ? "" : dokuman.Icerik)}
    </div>
</body>
</html>";

                // SelectPdf ile PDF oluştur
                HtmlToPdf converter = new HtmlToPdf();
                converter.Options.PdfPageSize = PdfPageSize.A4;
                converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
                converter.Options.MarginTop = 20;
                converter.Options.MarginBottom = 20;
                converter.Options.MarginLeft = 20;
                converter.Options.MarginRight = 20;
                
                // Header'ı kaldır (sayfa numarası gösterilmesin)
                converter.Options.DisplayHeader = false;
                
                // Footer ekle (her sayfada görünecek)
                converter.Options.DisplayFooter = true;
                converter.Footer.DisplayOnFirstPage = true;
                converter.Footer.DisplayOnOddPages = true;
                converter.Footer.DisplayOnEvenPages = true;
                converter.Footer.Height = 80;
                
                // Footer HTML'i oluştur (CSS stilleri dahil)
                string footerHtml = $@"
<style>
    .footer {{
        display: flex;
        justify-content: space-between;
        align-items: center;
        border: 2px solid #333;
        padding: 15px;
        border-radius: 5px;
        font-size: 10pt;
        width: 100%;
        box-sizing: border-box;
    }}
    .footer-left, .footer-right {{
        text-align: center;
        width: 200px;
        flex-shrink: 0;
    }}
    .footer-center {{
        flex: 1;
        display: flex;
        justify-content: center;
        align-items: center;
        padding: 0 20px;
    }}
    .footer-left strong, .footer-right strong {{
        display: block;
        margin-bottom: 5px;
        font-size: 11pt;
        font-weight: bold;
    }}
    .footer-left div, .footer-right div {{
        margin-top: 30px;
        border-top: 1px solid #333;
        padding-top: 5px;
    }}
    .qr-code {{
        width: 80px;
        height: 80px;
    }}
    .qr-code img {{
        width: 100%;
        height: 100%;
        border: 1px solid #333;
        border-radius: 2px;
        background: white;
        padding: 2px;
        box-sizing: border-box;
        display: block;
    }}
</style>
<div class='footer'>
    <div class='footer-left'>
        <strong>KYS Temsilcisi</strong>
        <div>{kysTemsilcisi}</div>
    </div>
    <div class='footer-center'>
        <div class='qr-code'>
            <img src='{qrCodeDataUri}' alt='QR Kod' />
        </div>
    </div>
    <div class='footer-right'>
        <strong>Okul Müdürü</strong>
        <div>{okulMuduru}</div>
    </div>
</div>";
                
                converter.Footer.Add(new PdfHtmlSection(footerHtml, ""));
                
                PdfDocument doc = converter.ConvertHtmlString(htmlContent);
                byte[] pdfBytes = doc.Save();
                doc.Close();

                var fileName = $"{dokuman.DokumanAdi}_{DateTime.Now:yyyyMMdd}.pdf";
                fileName = SanitizeFileName(fileName);
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"PDF dosyası oluşturulurken hata oluştu: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // Word export metodları kaldırıldı

        /// <summary>
        /// HTML etiketlerini temizle
        /// </summary>
        private string StripHtmlTags(string html)
        {
            if (string.IsNullOrEmpty(html))
                return string.Empty;

            // HTML etiketlerini kaldır
            var stripped = Regex.Replace(html, "<.*?>", string.Empty);
            // HTML entity'lerini decode et
            stripped = System.Net.WebUtility.HtmlDecode(stripped);
            // Fazla boşlukları temizle
            stripped = Regex.Replace(stripped, @"\s+", " ");
            return stripped.Trim();
        }

        /// <summary>
        /// HTML içeriğini QuestPDF'e render et (tablolar dahil)
        /// </summary>
        private void RenderHtmlContent(ColumnDescriptor column, string htmlContent)
        {
            if (string.IsNullOrEmpty(htmlContent))
                return;

            var doc = new HtmlDocument();
            doc.LoadHtml(htmlContent);

            // Body veya root element'i al
            var root = doc.DocumentNode.SelectSingleNode("//body") ?? doc.DocumentNode;

            foreach (var node in root.ChildNodes)
            {
                if (node.NodeType == HtmlNodeType.Element)
                {
                    if (node.Name == "table")
                    {
                        // Tablo render et
                        RenderTable(column, node);
                    }
                    else if (node.Name == "p" || node.Name == "div" || node.Name == "h1" || node.Name == "h2" || node.Name == "h3" || node.Name == "h4" || node.Name == "h5" || node.Name == "h6")
                    {
                        // Paragraf veya başlık render et
                        var text = GetTextFromNode(node);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            var fontSize = node.Name.StartsWith("h") ? 
                                (node.Name == "h1" ? 18 : node.Name == "h2" ? 16 : node.Name == "h3" ? 14 : 12) : 11;
                            
                            column.Item().PaddingBottom(5).Text(text.Trim()).FontSize(fontSize).AlignLeft();
                        }
                    }
                    else if (node.Name == "ul" || node.Name == "ol")
                    {
                        // Liste render et
                        RenderList(column, node);
                    }
                    else if (node.Name == "br")
                    {
                        // Satır sonu
                        column.Item().Height(10);
                    }
                    else
                    {
                        // Diğer elementler için metin çıkar
                        var text = GetTextFromNode(node);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            column.Item().PaddingBottom(5).Text(text.Trim()).FontSize(11).AlignLeft();
                        }
                    }
                }
                else if (node.NodeType == HtmlNodeType.Text)
                {
                    var text = node.InnerText?.Trim();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        column.Item().PaddingBottom(5).Text(text).FontSize(11).AlignLeft();
                    }
                }
            }
        }

        /// <summary>
        /// HTML tablosunu QuestPDF'e render et (Excel gibi bitişik tablo)
        /// </summary>
        private void RenderTable(ColumnDescriptor column, HtmlNode tableNode)
        {
            // Tüm satırları topla
            var allRows = new List<HtmlNode>();
            
            // Başlık satırları
            var headerRows = tableNode.SelectNodes(".//thead//tr") ?? tableNode.SelectNodes(".//tr[th]");
            if (headerRows != null)
            {
                allRows.AddRange(headerRows.Cast<HtmlNode>());
            }
            
            // Veri satırları
            var dataRows = tableNode.SelectNodes(".//tbody//tr | .//tr[td]");
            if (dataRows != null)
            {
                foreach (var row in dataRows)
                {
                    // Eğer başlık satırı değilse ekle (th içermiyorsa)
                    var hasTh = row.SelectNodes(".//th");
                    if (hasTh == null || hasTh.Count == 0)
                    {
                        allRows.Add(row);
                    }
                }
            }

            if (allRows.Count == 0)
                return;

            // Sütun sayısını belirle (en uzun satırdan)
            int columnCount = 0;
            foreach (var row in allRows)
            {
                var cells = row.SelectNodes(".//th | .//td");
                if (cells != null && cells.Count > columnCount)
                {
                    columnCount = cells.Count;
                }
            }

            if (columnCount == 0) columnCount = 3; // Varsayılan

            // QuestPDF Table API kullanarak bitişik tablo oluştur
            column.Item().PaddingVertical(10).Table(table =>
            {
                // Sütun tanımlamaları
                table.ColumnsDefinition(columns =>
                {
                    for (int i = 0; i < columnCount; i++)
                    {
                        columns.RelativeColumn();
                    }
                });

                // Tüm satırları ekle
                foreach (var row in allRows)
                {
                    var cells = row.SelectNodes(".//th | .//td");
                    if (cells == null || cells.Count == 0)
                        continue;

                    bool isHeaderRow = row.SelectNodes(".//th") != null && row.SelectNodes(".//th").Count > 0;

                    // Her hücreyi ekle
                    for (int i = 0; i < columnCount; i++)
                    {
                        var cellText = i < cells.Count ? GetTextFromNode(cells[i]) : "";
                        
                        table.Cell().Element(cell =>
                        {
                            var cellBuilder = cell
                                .Padding(5)
                                .Border(0.5f)
                                .BorderColor(Colors.Grey.Darken1);
                            
                            if (isHeaderRow)
                            {
                                cellBuilder
                                    .Background(Colors.Grey.Lighten3)
                                    .Text(cellText)
                                    .FontSize(10)
                                    .Bold();
                            }
                            else
                            {
                                cellBuilder
                                    .Text(cellText)
                                    .FontSize(10);
                            }
                        });
                    }
                }
            });
        }

        /// <summary>
        /// HTML listesini QuestPDF'e render et
        /// </summary>
        private void RenderList(ColumnDescriptor column, HtmlNode listNode)
        {
            var items = listNode.SelectNodes(".//li");
            if (items != null)
            {
                foreach (var item in items)
                {
                    var text = GetTextFromNode(item);
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        var prefix = listNode.Name == "ol" ? "• " : "• ";
                        column.Item().PaddingBottom(3).Text(prefix + text.Trim()).FontSize(11).AlignLeft();
                    }
                }
            }
        }

        /// <summary>
        /// HTML node'undan metin çıkar (iç içe elementler dahil)
        /// </summary>
        private string GetTextFromNode(HtmlNode node)
        {
            if (node == null)
                return string.Empty;

            // İç içe tabloları atla (zaten ayrı render edilecek)
            var clone = node.Clone();
            var tables = clone.SelectNodes(".//table");
            if (tables != null)
            {
                foreach (var table in tables)
                {
                    table.Remove();
                }
            }

            var text = clone.InnerText;
            text = System.Net.WebUtility.HtmlDecode(text);
            text = Regex.Replace(text, @"\s+", " ");
            return text.Trim();
        }

        /// <summary>
        /// Dosya adını temizle (geçersiz karakterleri kaldır)
        /// </summary>
        private string SanitizeFileName(string fileName)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            return string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>
        /// Tüm placeholder'ları içeren dictionary oluşturur (OtomatikAlan + Okul Bilgileri)
        /// </summary>
        private Dictionary<string, string> GetAllPlaceholdersForOkul(int okulId)
        {
            var placeholders = new Dictionary<string, string>();

            try
            {
                // Önce OtomatikAlan'dan gelen değerleri ekle
                // Not: GetDictionaryForOkul {OkulAdi} formatında döndürüyor, ama şablonlarda {{OkulAdi}} kullanılıyor
                // Bu yüzden key'leri {{}} formatına çeviriyoruz
                var otomatikAlanlar = _otomatikAlanService?.GetDictionaryForOkul(okulId);
                if (otomatikAlanlar != null)
                {
                    foreach (var item in otomatikAlanlar)
                    {
                        if (item.Key != null)
                        {
                            // {OkulAdi} -> {{OkulAdi}} formatına çevir
                            var formattedKey = item.Key.StartsWith("{") && item.Key.EndsWith("}") 
                                ? "{{" + item.Key.Trim('{', '}') + "}}" 
                                : "{{" + item.Key + "}}";
                            placeholders[formattedKey] = item.Value ?? "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - OtomatikAlan hatası - OkulId: {OkulId}", okulId);
            }

            // Fiziki Yapı Bilgileri
            var fizikiYapi = _fizikiYapiService.GetByOkulId(okulId);
            if (fizikiYapi != null)
            {
                placeholders["{{BinaSayisi}}"] = fizikiYapi.BinaSayisi?.ToString() ?? "";
                placeholders["{{KatSayisi}}"] = fizikiYapi.KatSayisi?.ToString() ?? "";
                placeholders["{{SinifSayisi}}"] = fizikiYapi.SinifSayisi?.ToString() ?? "";
                placeholders["{{YemekhaneVarMi}}"] = fizikiYapi.YemekhaneVarMi == true ? "Var" : "Yok";
                placeholders["{{KantinVarMi}}"] = fizikiYapi.KantinVarMi == true ? "Var" : "Yok";
                placeholders["{{SporSalonuVarMi}}"] = fizikiYapi.SporSalonuVarMi == true ? "Var" : "Yok";
                placeholders["{{OtoparkKapasitesi}}"] = fizikiYapi.OtoparkKapasitesi?.ToString() ?? "";
                placeholders["{{BahceAlani}}"] = fizikiYapi.BahceAlani ?? "";
                placeholders["{{LaboratuvarSayisi}}"] = fizikiYapi.LaboratuvarSayisi?.ToString() ?? "";
                placeholders["{{KutuphaneSayisi}}"] = fizikiYapi.KutuphaneSayisi?.ToString() ?? "";
            }

            // Personel Bilgileri
            var personelBilgisi = _personelBilgisiService.GetByOkulId(okulId);
            if (personelBilgisi != null)
            {
                placeholders["{{OgretmenSayisi}}"] = personelBilgisi.OgretmenSayisi?.ToString() ?? "";
                placeholders["{{IdareciSayisi}}"] = personelBilgisi.IdareciSayisi?.ToString() ?? "";
                placeholders["{{HizmetliSayisi}}"] = personelBilgisi.HizmetliSayisi?.ToString() ?? "";
                placeholders["{{MemurSayisi}}"] = personelBilgisi.MemurSayisi?.ToString() ?? "";
                placeholders["{{GuvenlikGorevlisiSayisi}}"] = personelBilgisi.GuvenlikGorevlisiSayisi?.ToString() ?? "";
                placeholders["{{PsikologSayisi}}"] = personelBilgisi.PsikologSayisi?.ToString() ?? "";
                placeholders["{{RehberOgretmenSayisi}}"] = personelBilgisi.RehberOgretmenSayisi?.ToString() ?? "";
            }

            // İç Paydaşlar - Tablo formatında
            try
            {
                var icPaydas = _icPaydasService?.GetByOkulIdWithDetaylar(okulId);
                if (icPaydas != null && icPaydas.OkulIcPaydasDetaylar != null && icPaydas.OkulIcPaydasDetaylar.Any())
                {
                    var icPaydasTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Paydaş Adı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Paydaş Tipi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Etkisi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İlgili Standart</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Açıklama</th>" +
                        "</tr></thead><tbody>";
                    
                    var sira = 1;
                    foreach (var d in icPaydas.OkulIcPaydasDetaylar.OrderBy(x => x.SiraNo))
                    {
                        // Etkisi ve IlgiliStandart değerlerini güvenli şekilde al
                        string etkisi = "";
                        string ilgiliStandart = "";
                        try
                        {
                            etkisi = d.Etkisi ?? "";
                        }
                        catch
                        {
                            etkisi = "-";
                        }
                        try
                        {
                            ilgiliStandart = d.IlgiliStandart ?? "";
                        }
                        catch
                        {
                            ilgiliStandart = "-";
                        }
                        
                        icPaydasTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{sira}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.PaydasAdi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.PaydasTipi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(etkisi)}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(ilgiliStandart)}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Aciklama ?? "")}</td>" +
                            "</tr>";
                        sira++;
                    }
                    icPaydasTablo += "</tbody></table>";
                    placeholders["{{IcPaydaslar}}"] = icPaydasTablo;
                }
                else
                {
                    placeholders["{{IcPaydaslar}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - İç Paydaşlar hatası - OkulId: {OkulId}", okulId);
                placeholders["{{IcPaydaslar}}"] = "";
            }

            // Dış Paydaşlar - Tablo formatında
            try
            {
                var disPaydas = _disPaydasService?.GetByOkulIdWithDetaylar(okulId);
                if (disPaydas != null && disPaydas.OkulDisPaydasDetaylar != null && disPaydas.OkulDisPaydasDetaylar.Any())
                {
                    var disPaydasTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Paydaş Adı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Paydaş Tipi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Etkisi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İlgili Standart</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Açıklama</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İletişim Bilgisi</th>" +
                        "</tr></thead><tbody>";
                    
                    var sira = 1;
                    foreach (var d in disPaydas.OkulDisPaydasDetaylar.OrderBy(x => x.SiraNo))
                    {
                        // Etkisi ve IlgiliStandart değerlerini güvenli şekilde al
                        string etkisi = "";
                        string ilgiliStandart = "";
                        try
                        {
                            etkisi = d.Etkisi ?? "";
                        }
                        catch
                        {
                            etkisi = "-";
                        }
                        try
                        {
                            ilgiliStandart = d.IlgiliStandart ?? "";
                        }
                        catch
                        {
                            ilgiliStandart = "-";
                        }
                        
                        disPaydasTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{sira}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.PaydasAdi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.PaydasTipi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(etkisi)}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(ilgiliStandart)}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Aciklama ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IletisimBilgisi ?? "")}</td>" +
                            "</tr>";
                        sira++;
                    }
                    disPaydasTablo += "</tbody></table>";
                    placeholders["{{DisPaydaslar}}"] = disPaydasTablo;
                }
                else
                {
                    placeholders["{{DisPaydaslar}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Dış Paydaşlar hatası - OkulId: {OkulId}", okulId);
                placeholders["{{DisPaydaslar}}"] = "";
            }

            // İç ve Dış Hususlar İzleme - Tablo formatında
            try
            {
                var izleme = _icDisHususIzlemeService?.GetByOkulIdWithDetaylar(okulId);
                if (izleme != null && izleme.OkulIcDisHususIzlemeDetaylar != null && izleme.OkulIcDisHususIzlemeDetaylar.Any())
                {
                    var izlemeTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Paydaş Adı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Paydaş Tipi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İzleme Yöntemi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Gözden Geçirme Sıklığı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İlgili Standartlar</th>" +
                        "</tr></thead><tbody>";
                    
                    var sira = 1;
                    foreach (var d in izleme.OkulIcDisHususIzlemeDetaylar.OrderBy(x => x.SiraNo))
                    {
                        izlemeTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{sira}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.PaydasAdi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.PaydasTipi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeYontemi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.GozdenGecirmeSikligi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Sorumlu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IlgiliStandartlar ?? "")}</td>" +
                            "</tr>";
                        sira++;
                    }
                    izlemeTablo += "</tbody></table>";
                    placeholders["{{IcDisHususIzleme}}"] = izlemeTablo;
                }
                else
                {
                    placeholders["{{IcDisHususIzleme}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - İç ve Dış Hususlar İzleme hatası - OkulId: {OkulId}", okulId);
                placeholders["{{IcDisHususIzleme}}"] = "";
            }

            // İç ve Dış Hususlar Değerlendirme - Tablo formatında
            try
            {
                var degerlendirme = _icDisHususDegerlendirmeService?.GetByOkulIdWithDetaylar(okulId);
                if (degerlendirme != null && degerlendirme.OkulIcDisHususDegerlendirmeDetaylar != null && degerlendirme.OkulIcDisHususDegerlendirmeDetaylar.Any())
                {
                    var degerlendirmeTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Paydaş Adı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Paydaş Tipi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Etkisi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Önem Derecesi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Risk/Fırsat</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Alınacak Aksiyon</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İlgili Standart</th>" +
                        "</tr></thead><tbody>";
                    
                    var sira = 1;
                    foreach (var d in degerlendirme.OkulIcDisHususDegerlendirmeDetaylar.OrderBy(x => x.SiraNo))
                    {
                        degerlendirmeTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{sira}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.PaydasAdi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.PaydasTipi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Etkisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.OnemDerecesi.HasValue ? d.OnemDerecesi.Value.ToString() : "-")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.RiskFirsat ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.AlinacakAksiyon ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Sorumlu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IlgiliStandart ?? "")}</td>" +
                            "</tr>";
                        sira++;
                    }
                    degerlendirmeTablo += "</tbody></table>";
                    placeholders["{{IcDisHususDegerlendirme}}"] = degerlendirmeTablo;
                }
                else
                {
                    placeholders["{{IcDisHususDegerlendirme}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - İç ve Dış Hususlar Değerlendirme hatası - OkulId: {OkulId}", okulId);
                placeholders["{{IcDisHususDegerlendirme}}"] = "";
            }

            // İç Paydaş Anketi - Tablo formatında
            try
            {
                var anket = _icPaydasAnketService?.GetByOkulIdWithSorular(okulId);
                if (anket != null && anket.OkulIcPaydasAnketSorular != null && anket.OkulIcPaydasAnketSorular.Any())
                {
                    var anketTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Soru Metni</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>1<br/><small>Kesinlikle Katılmıyorum</small></th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>2<br/><small>Katılmıyorum</small></th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>3<br/><small>Kararsızım</small></th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>4<br/><small>Katılıyorum</small></th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>5<br/><small>Kesinlikle Katılıyorum</small></th>" +
                        "</tr></thead><tbody>";
                    
                    var sira = 1;
                    foreach (var soru in anket.OkulIcPaydasAnketSorular.OrderBy(x => x.SiraNo))
                    {
                        anketTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{sira}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(soru.SoruMetni ?? "")}</td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "</tr>";
                        sira++;
                    }
                    anketTablo += "</tbody></table>";
                    placeholders["{{IcPaydasAnket}}"] = anketTablo;
                }
                else
                {
                    placeholders["{{IcPaydasAnket}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - İç Paydaş Anketi hatası - OkulId: {OkulId}", okulId);
                placeholders["{{IcPaydasAnket}}"] = "";
            }

            // Dış Paydaş Anketi - Tablo formatında
            try
            {
                var disPaydasAnket = _disPaydasAnketService?.GetByOkulIdWithSorular(okulId);
                if (disPaydasAnket != null && disPaydasAnket.OkulDisPaydasAnketSorular != null && disPaydasAnket.OkulDisPaydasAnketSorular.Any())
                {
                    var disPaydasAnketTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Soru Metni</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>1<br/><small>Kesinlikle Katılmıyorum</small></th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>2<br/><small>Katılmıyorum</small></th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>3<br/><small>Kararsızım</small></th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>4<br/><small>Katılıyorum</small></th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>5<br/><small>Kesinlikle Katılıyorum</small></th>" +
                        "</tr></thead><tbody>";
                    
                    var siraDis = 1;
                    foreach (var soru in disPaydasAnket.OkulDisPaydasAnketSorular.OrderBy(x => x.SiraNo))
                    {
                        disPaydasAnketTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{siraDis}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(soru.SoruMetni ?? "")}</td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                            "</tr>";
                        siraDis++;
                    }
                    disPaydasAnketTablo += "</tbody></table>";
                    placeholders["{{DisPaydasAnket}}"] = disPaydasAnketTablo;
                }
                else
                {
                    placeholders["{{DisPaydasAnket}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Dış Paydaş Anketi hatası - OkulId: {OkulId}", okulId);
                placeholders["{{DisPaydasAnket}}"] = "";
            }

            // İlgili Taraf Analizi - Tablo formatında
            try
            {
                var ilgiliTarafAnalizi = _ilgiliTarafAnaliziService?.GetByOkulIdWithDetaylar(okulId);
                if (ilgiliTarafAnalizi != null && ilgiliTarafAnalizi.OkulIlgiliTarafAnaliziDetaylar != null && ilgiliTarafAnalizi.OkulIlgiliTarafAnaliziDetaylar.Any())
                {
                    var ilgiliTarafAnaliziTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İlgili Taraf</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Beklentiler</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Etkisi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İzleme Yöntemi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sıklık</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İlgili Standartlar</th>" +
                        "</tr></thead><tbody>";
                    
                    var siraIlgili = 1;
                    foreach (var d in ilgiliTarafAnalizi.OkulIlgiliTarafAnaliziDetaylar.OrderBy(x => x.SiraNo))
                    {
                        ilgiliTarafAnaliziTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{siraIlgili}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IlgiliTaraf ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Beklentiler ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Etkisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeYontemi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Siklik ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Sorumlu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IlgiliStandartlar ?? "")}</td>" +
                            "</tr>";
                        siraIlgili++;
                    }
                    ilgiliTarafAnaliziTablo += "</tbody></table>";
                    placeholders["{{IlgiliTarafAnalizi}}"] = ilgiliTarafAnaliziTablo;
                }
                else
                {
                    placeholders["{{IlgiliTarafAnalizi}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - İlgili Taraf Analizi hatası - OkulId: {OkulId}", okulId);
                placeholders["{{IlgiliTarafAnalizi}}"] = "";
            }

            // Risk Değerlendirme - Tablo formatında
            try
            {
                var riskDegerlendirme = _riskDegerlendirmeService?.GetByOkulIdWithDetaylar(okulId);
                if (riskDegerlendirme != null && riskDegerlendirme.OkulRiskDegerlendirmeDetaylar != null && riskDegerlendirme.OkulRiskDegerlendirmeDetaylar.Any())
                {
                    var riskDegerlendirmeTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Risk No</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Bölüm/Birim</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tehlike Kaynağı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tehlike</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tespit Edilen Risk</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Olasılık</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Şiddet</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Risk Puanı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Alınacak Önlemler</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in riskDegerlendirme.OkulRiskDegerlendirmeDetaylar.OrderBy(x => x.RiskNo))
                    {
                        string rowStyle = "";
                        if (d.RiskPuani > 15)
                            rowStyle = "background-color:#ffcccc;"; // Kırmızı
                        else if (d.RiskPuani >= 6)
                            rowStyle = "background-color:#fff4cc;"; // Sarı
                        else
                            rowStyle = "background-color:#ccffcc;"; // Yeşil

                        riskDegerlendirmeTablo += $"<tr style='{rowStyle}'>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{d.RiskNo}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.BolumBirim ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.TehlikeKaynagi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Tehlike ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.TespitEdilenRisk ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{d.Olasilik}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{d.Siddet}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px; font-weight:bold;'>{d.RiskPuani}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.AlinacakOnlemler ?? "")}</td>" +
                            "</tr>";
                    }
                    riskDegerlendirmeTablo += "</tbody></table>";
                    placeholders["{{RiskDegerlendirme}}"] = riskDegerlendirmeTablo;
                }
                else
                {
                    placeholders["{{RiskDegerlendirme}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Risk Değerlendirme hatası - OkulId: {OkulId}", okulId);
                placeholders["{{RiskDegerlendirme}}"] = "";
            }

            // Değişiklik Değerlendirme - Tablo formatında
            try
            {
                var degisiklikDegerlendirme = _degisiklikDegerlendirmeService?.GetByOkulIdWithDetaylar(okulId);
                if (degisiklikDegerlendirme != null && degisiklikDegerlendirme.OkulDegisiklikDegerlendirmeDetaylar != null && degisiklikDegerlendirme.OkulDegisiklikDegerlendirmeDetaylar.Any())
                {
                    var degisiklikDegerlendirmeTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Talep Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Değerlendirme Kriterleri</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Risk/Fırsat Analizi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Onay Durumu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu Kişi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Uygulama Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İzleme Sonucu</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in degisiklikDegerlendirme.OkulDegisiklikDegerlendirmeDetaylar.OrderBy(x => x.TalepTarihi))
                    {
                        degisiklikDegerlendirmeTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{d.TalepTarihi:dd.MM.yyyy}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.DegerlendirmeKriterleri ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.RiskFirsatAnalizi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.OnayDurumu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SorumluKisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.UygulamaTarihi.HasValue ? d.UygulamaTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeSonucu ?? "")}</td>" +
                            "</tr>";
                    }
                    degisiklikDegerlendirmeTablo += "</tbody></table>";
                    placeholders["{{DegisiklikDegerlendirme}}"] = degisiklikDegerlendirmeTablo;
                }
                else
                {
                    placeholders["{{DegisiklikDegerlendirme}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Değişiklik Değerlendirme hatası - OkulId: {OkulId}", okulId);
                placeholders["{{DegisiklikDegerlendirme}}"] = "";
            }

            // Kaynak Planlama - Tablo formatında
            try
            {
                var kaynakPlanlama = _kaynakPlanlamaService?.GetByOkulIdWithDetaylar(okulId);
                if (kaynakPlanlama != null && kaynakPlanlama.OkulKaynakPlanlamaDetaylar != null && kaynakPlanlama.OkulKaynakPlanlamaDetaylar.Any())
                {
                    var kaynakPlanlamaTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Kaynak Türü</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İhtiyaç Tanımı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Başlangıç Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Bitiş Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İzleme Yöntemi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Durum</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in kaynakPlanlama.OkulKaynakPlanlamaDetaylar.OrderBy(x => x.OkulKaynakPlanlamaDetayId))
                    {
                        kaynakPlanlamaTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.KaynakTuru ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IhtiyacTanimi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Sorumlu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.BaslangicTarihi.HasValue ? d.BaslangicTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.BitisTarihi.HasValue ? d.BitisTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeYontemi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Durum ?? "")}</td>" +
                            "</tr>";
                    }
                    kaynakPlanlamaTablo += "</tbody></table>";
                    placeholders["{{KaynakPlanlama}}"] = kaynakPlanlamaTablo;
                }
                else
                {
                    placeholders["{{KaynakPlanlama}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Kaynak Planlama hatası - OkulId: {OkulId}", okulId);
                placeholders["{{KaynakPlanlama}}"] = "";
            }

            // Ekipman Envanteri - Tablo formatında
            try
            {
                var ekipmanEnvanteri = _ekipmanEnvanteriService?.GetByOkulIdWithDetaylar(okulId);
                if (ekipmanEnvanteri != null && ekipmanEnvanteri.OkulEkipmanEnvanteriDetaylar != null && ekipmanEnvanteri.OkulEkipmanEnvanteriDetaylar.Any())
                {
                    var ekipmanEnvanteriTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Envanter No</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Ekipman / Donanım Adı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Marka / Model</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Adet</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Kullanım Yeri</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu Birim / Kişi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Bakım Periyodu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Son Bakım Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Durum</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in ekipmanEnvanteri.OkulEkipmanEnvanteriDetaylar.OrderBy(x => x.OkulEkipmanEnvanteriDetayId))
                    {
                        ekipmanEnvanteriTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.EnvanterNo ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.EkipmanDonanimAdi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.MarkaModel ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.Adet.HasValue ? d.Adet.Value.ToString() : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.KullanimYeri ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SorumluBirimKisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.BakimPeriyodu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.SonBakimTarihi.HasValue ? d.SonBakimTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Durum ?? "")}</td>" +
                            "</tr>";
                    }
                    ekipmanEnvanteriTablo += "</tbody></table>";
                    placeholders["{{EkipmanEnvanteri}}"] = ekipmanEnvanteriTablo;
                }
                else
                {
                    placeholders["{{EkipmanEnvanteri}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Ekipman Envanteri hatası - OkulId: {OkulId}", okulId);
                placeholders["{{EkipmanEnvanteri}}"] = "";
            }

            // Eğitim İhtiyaç - Tablo formatında
            try
            {
                var egitimIhtiyac = _egitimIhtiyacService?.GetByOkulIdWithDetaylar(okulId);
                if (egitimIhtiyac != null && egitimIhtiyac.OkulEgitimIhtiyacDetaylar != null && egitimIhtiyac.OkulEgitimIhtiyacDetaylar.Any())
                {
                    var egitimIhtiyacTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Eğitim Kitlesi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Görev Tanımı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Alınacak Eğitim</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Eğitim Türü</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Öncelik</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tarih</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu Kişi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Durum</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in egitimIhtiyac.OkulEgitimIhtiyacDetaylar.OrderBy(x => x.OkulEgitimIhtiyacDetayId))
                    {
                        egitimIhtiyacTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.EgitimKitlesi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.GorevTanimi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.AlinacakEgitim ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.EgitimTuru ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Oncelik ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.Tarih.HasValue ? d.Tarih.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SorumluKisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Durum ?? "")}</td>" +
                            "</tr>";
                    }
                    egitimIhtiyacTablo += "</tbody></table>";
                    placeholders["{{EgitimIhtiyac}}"] = egitimIhtiyacTablo;
                }
                else
                {
                    placeholders["{{EgitimIhtiyac}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Eğitim İhtiyaç hatası - OkulId: {OkulId}", okulId);
                placeholders["{{EgitimIhtiyac}}"] = "";
            }

            // İletişim - Tablo formatında
            try
            {
                var iletisim = _iletisimService?.GetByOkulIdWithDetaylar(okulId);
                if (iletisim != null && iletisim.OkulIletisimDetaylar != null && iletisim.OkulIletisimDetaylar.Any())
                {
                    var iletisimTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Kayıt No</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İletişim Türü</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Konu / İçerik</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tarih</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Gönderici / Alıcı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İletişim Kanalı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu Birim / Kişi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İzleme Yöntemi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Durum</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in iletisim.OkulIletisimDetaylar.OrderBy(x => x.OkulIletisimDetayId))
                    {
                        iletisimTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.KayitNo ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IletisimTuru ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.KonuIcerik ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.Tarih.HasValue ? d.Tarih.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.GondericiAlici ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IletisimKanali ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SorumluBirimKisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeYontemi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Durum ?? "")}</td>" +
                            "</tr>";
                    }
                    iletisimTablo += "</tbody></table>";
                    placeholders["{{Iletisim}}"] = iletisimTablo;
                }
                else
                {
                    placeholders["{{Iletisim}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - İletişim hatası - OkulId: {OkulId}", okulId);
                placeholders["{{Iletisim}}"] = "";
            }

            // Doküman ve Kayıt Listesi - Tablo formatında
            try
            {
                var dokumanKayitListesi = _dokumanKayitListesiService?.GetByOkulIdWithDetaylar(okulId);
                if (dokumanKayitListesi != null && dokumanKayitListesi.OkulDokumanKayitListesiDetaylar != null && dokumanKayitListesi.OkulDokumanKayitListesiDetaylar.Any())
                {
                    var dokumanKayitListesiTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>No</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Doküman / Kayıt Adı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Doküman Kodu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Revizyon No</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Yayın Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu Birim / Kişi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Saklama Süresi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Saklama Yeri</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Durum</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in dokumanKayitListesi.OkulDokumanKayitListesiDetaylar.OrderBy(x => x.OkulDokumanKayitListesiDetayId))
                    {
                        dokumanKayitListesiTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.No ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.DokumanKayitAdi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.DokumanKodu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.RevizyonNo ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.YayinTarihi.HasValue ? d.YayinTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SorumluBirimKisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SaklamaSuresi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SaklamaYeri ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Durum ?? "")}</td>" +
                            "</tr>";
                    }
                    dokumanKayitListesiTablo += "</tbody></table>";
                    placeholders["{{DokumanKayitListesi}}"] = dokumanKayitListesiTablo;
                }
                else
                {
                    placeholders["{{DokumanKayitListesi}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Doküman ve Kayıt Listesi hatası - OkulId: {OkulId}", okulId);
                placeholders["{{DokumanKayitListesi}}"] = "";
            }

            // Tatbikat - Tablo formatında
            try
            {
                var tatbikat = _tatbikatService?.GetByOkulIdWithDetaylar(okulId);
                if (tatbikat != null && tatbikat.OkulTatbikatDetaylar != null && tatbikat.OkulTatbikatDetaylar.Any())
                {
                    var tatbikatTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tatbikat No</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tatbikat Türü</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tarih</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Katılan Öğretmen Sayısı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Katılan Öğrenci Sayısı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Birim / Görev</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Katılım Durumu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tatbikat Sonucu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu Birim / Kişi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tatbikat Notları</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in tatbikat.OkulTatbikatDetaylar.OrderBy(x => x.OkulTatbikatDetayId))
                    {
                        tatbikatTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.TatbikatNo ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.TatbikatTuru ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.Tarih.HasValue ? d.Tarih.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.KatilanOgretmenSayisi?.ToString() ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.KatilanOgrenciSayisi?.ToString() ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.BirimGorev ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.KatilimDurumu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.TatbikatSonucu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SorumluBirimKisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.TatbikatNotlari ?? "")}</td>" +
                            "</tr>";
                    }
                    tatbikatTablo += "</tbody></table>";
                    placeholders["{{Tatbikat}}"] = tatbikatTablo;
                }
                else
                {
                    placeholders["{{Tatbikat}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Tatbikat hatası - OkulId: {OkulId}", okulId);
                placeholders["{{Tatbikat}}"] = "";
            }

            // Uygunsuzluk - Tablo formatında
            try
            {
                var uygunsuzluk = _uygunsuzlukService?.GetByOkulIdWithDetaylar(okulId);
                if (uygunsuzluk != null && uygunsuzluk.OkulUygunsuzlukDetaylar != null && uygunsuzluk.OkulUygunsuzlukDetaylar.Any())
                {
                    var uygunsuzlukTablo = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Form No</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Uygunsuzluk Tanımı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tespit Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tespit Eden</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Kök Neden Analizi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Düzeltici Faaliyetler</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu Birim / Kişi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Tamamlanma Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Etkinlik Kontrolü</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Durum</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in uygunsuzluk.OkulUygunsuzlukDetaylar.OrderBy(x => x.OkulUygunsuzlukDetayId))
                    {
                        uygunsuzlukTablo += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.FormNo ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.UygunsuzlukTanimi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.TespitTarihi.HasValue ? d.TespitTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.TespitEden ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.KokNedenAnalizi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.DuzelticiFaaliyetler ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SorumluBirimKisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.TamamlanmaTarihi.HasValue ? d.TamamlanmaTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.EtkinlikKontrolu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Durum ?? "")}</td>" +
                            "</tr>";
                    }
                    uygunsuzlukTablo += "</tbody></table>";
                    placeholders["{{Uygunsuzluk}}"] = uygunsuzlukTablo;
                }
                else
                {
                    placeholders["{{Uygunsuzluk}}"] = "";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GetAllPlaceholdersForOkul - Uygunsuzluk hatası - OkulId: {OkulId}", okulId);
                placeholders["{{Uygunsuzluk}}"] = "";
            }

            // İSG Alan Bilgileri
            var isgAlan = _isgAlanService.GetByOkulIdWithDetaylar(okulId);
            if (isgAlan != null)
            {
                // Riskli Alanlar
                if (isgAlan.RiskliAlanlar != null && isgAlan.RiskliAlanlar.Any())
                {
                    var riskliAlanlarListesi = string.Join("<br/>", isgAlan.RiskliAlanlar
                        .OrderBy(r => r.SiraNo)
                        .Select(r => $"{r.AlanAdi}" + (!string.IsNullOrEmpty(r.RiskSeviyesi) ? $" - Risk: {r.RiskSeviyesi}" : "")));
                    placeholders["{{RiskliAlanlar}}"] = riskliAlanlarListesi;
                }
                else
                {
                    placeholders["{{RiskliAlanlar}}"] = "";
                }

                // Acil Durumlar
                if (isgAlan.AcilDurumlar != null && isgAlan.AcilDurumlar.Any())
                {
                    var acilDurumlarListesi = string.Join("<br/>", isgAlan.AcilDurumlar
                        .OrderBy(a => a.SiraNo)
                        .Select(a => $"{a.AcilDurumAdi}"));
                    placeholders["{{AcilDurumlar}}"] = acilDurumlarListesi;
                }
                else
                {
                    placeholders["{{AcilDurumlar}}"] = "";
                }

                // İlk Yardımcılar
                if (isgAlan.Ilkyardimcilar != null && isgAlan.Ilkyardimcilar.Any())
                {
                    var ilkyardimcilarListesi = string.Join("<br/>", isgAlan.Ilkyardimcilar
                        .OrderBy(i => i.SiraNo)
                        .Select(i => $"{i.Adi} {i.Soyadi}" + (!string.IsNullOrEmpty(i.Unvani) ? $" - {i.Unvani}" : "")));
                    placeholders["{{Ilkyardimcilar}}"] = ilkyardimcilarListesi;
                }
                else
                {
                    placeholders["{{Ilkyardimcilar}}"] = "";
                }
            }
            else
            {
                placeholders["{{RiskliAlanlar}}"] = "";
                placeholders["{{AcilDurumlar}}"] = "";
                placeholders["{{Ilkyardimcilar}}"] = "";
            }

            // Yasal Şartlar
            var yasalSartlar = _yasalSartlarService.GetByOkulIdWithDetaylar(okulId);
            if (yasalSartlar != null && yasalSartlar.OkulYasalSartlarDetaylar != null && yasalSartlar.OkulYasalSartlarDetaylar.Any())
            {
                var yasalSartlarListesi = string.Join("<br/>", yasalSartlar.OkulYasalSartlarDetaylar
                    .OrderBy(d => d.SiraNo)
                    .Select(d => $"{d.MevzuatAdi}" + (!string.IsNullOrEmpty(d.MevzuatNo) ? $" ({d.MevzuatNo})" : "")));
                placeholders["{{YasalSartlar}}"] = yasalSartlarListesi;
            }
            else
            {
                placeholders["{{YasalSartlar}}"] = "";
            }

            return placeholders;
        }

        /// <summary>
        /// Placeholder'ları gerçek değerlerle değiştirir
        /// </summary>
        private string ApplyPlaceholders(string content, Dictionary<string, string> placeholders)
        {
            if (string.IsNullOrEmpty(content) || placeholders == null || !placeholders.Any())
                return content;

            foreach (var placeholder in placeholders)
            {
                content = content.Replace(placeholder.Key, placeholder.Value ?? "");
            }

            return content;
        }

        #region Onay Akışı Metodları

        /// <summary>
        /// Dokümanı onay için gönder (Taslak -> OnayBekliyor)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult OnayIcinGonder(int id)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                return NotFound();
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Sadece Okul Yetkilisi ve dokümanı oluşturan kullanıcı onay için gönderebilir
            if (rol != Roles.OkulYetkilisi || dokuman.OlusturanKullaniciId != kullaniciId)
            {
                TempData["ErrorMessage"] = "Bu işlemi yapma yetkiniz yok.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Durum kontrolü
            if (dokuman.Durum != "Taslak")
            {
                TempData["ErrorMessage"] = "Sadece taslak durumundaki dokümanlar onay için gönderilebilir.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var eskiDurum = dokuman.Durum;
            dokuman.Durum = "OnayBekliyor";
            _dokumanService.Update(dokuman);

            // Eğer İç Tetkik Görevlisi ataması varsa ve daha önce ret edilmişse, değerlendirme durumunu "Beklemede" yap
            var aktifAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(dokuman.OkulId);
            if (aktifAtama != null)
            {
                var mevcutDegerlendirme = _degerlendirmeService.GetByDokumanIdAndGorevlisiId(id, aktifAtama.IcTetkikGorevlisiId);
                if (mevcutDegerlendirme != null && (mevcutDegerlendirme.Durum == "Reddedildi" || mevcutDegerlendirme.Durum == "DuzeltmeGerekiyor"))
                {
                    // Okul yetkilisi düzeltip tekrar gönderdi → İç Tetkik Görevlisi değerlendirmesini "Beklemede" yap
                    mevcutDegerlendirme.Durum = "Beklemede";
                    mevcutDegerlendirme.RedTarihi = null; // Red tarihini temizle
                    mevcutDegerlendirme.OnayTarihi = null; // Onay tarihini temizle
                    mevcutDegerlendirme.IncelemeTarihi = null; // İnceleme tarihini temizle (yeni değerlendirme için)
                    mevcutDegerlendirme.GuncellemeTarihi = DateTime.Now;
                    _degerlendirmeService.Update(mevcutDegerlendirme);
                }
            }

            // Onay geçmişine kaydet
            var log = new DokumanOnayGecmisi
            {
                DokumanId = id,
                EskiDurum = eskiDurum,
                YeniDurum = "OnayBekliyor",
                KullaniciId = kullaniciId,
                IslemTipi = "Onay İçin Gönder",
                Aciklama = "Doküman onay için gönderildi.",
                DegisiklikTarihi = DateTime.Now
            };
            _onayGecmisiService.Add(log);

            // Admin'e bildirim gönder
            var adminler = _kullaniciService.GetAll()
                .Where(k => k.Rol == Roles.Admin && k.AktifMi)
                .ToList();

            foreach (var admin in adminler)
            {
                var bildirimMesaji = $"{dokuman.DokumanAdi} dokümanı onay için gönderildi.";
                _bildirimService.SendNotification(
                    admin.KullaniciId,
                    "Yeni Onay Talebi",
                    bildirimMesaji,
                    "Bilgi",
                    $"/Dokuman/Details/{id}"
                );

                // SignalR ile gerçek zamanlı bildirim
                _hubContext.Clients.Group($"user_{admin.KullaniciId}").SendAsync("ReceiveNotification", new
                {
                    baslik = "Yeni Onay Talebi",
                    mesaj = bildirimMesaji,
                    tip = "Bilgi",
                    link = $"/Dokuman/Details/{id}"
                });
                
                // Okunmamış bildirim sayısını güncelle
                var unreadCount = _bildirimService.GetUnreadCountByKullaniciId(admin.KullaniciId);
                _hubContext.Clients.Group($"user_{admin.KullaniciId}").SendAsync("UpdateNotificationCount", unreadCount);
            }

            TempData["SuccessMessage"] = "Doküman onay için başarıyla gönderildi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // ====================================================================
        // HİBRİT SİSTEM: İÇ TETKİK GÖREVLİSİ ONAY AKIŞI
        // NOT: Bu sistem geri alınabilir. Eğer sorun olursa bu bölümü kaldırabiliriz.
        // ====================================================================
        
        /// <summary>
        /// Dokümanı İç Tetkik Görevlisi onayına gönder (Taslak -> IcTetkikBekliyor)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IcTetkikGorevlisiOnayinaGonder(int id)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                return NotFound();
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Sadece Okul Yetkilisi ve dokümanı oluşturan kullanıcı gönderebilir
            if (rol != Roles.OkulYetkilisi || dokuman.OlusturanKullaniciId != kullaniciId)
            {
                TempData["ErrorMessage"] = "Bu işlemi yapma yetkiniz yok.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Durum kontrolü - Admin onayladıktan sonra (Onaylandi/Onaylandı) gönderilebilir
            if (dokuman.Durum != "Taslak" && dokuman.Durum != "Onaylandi" && dokuman.Durum != "Onaylandı")
            {
                TempData["ErrorMessage"] = "Sadece taslak veya admin tarafından onaylanmış dokümanlar İç Tetkik Görevlisi onayına gönderilebilir.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // İç Tetkik Görevlisi ataması kontrolü
            var aktifAtama = _icTetkikGorevlisiAtamaService.GetActiveByOkulId(dokuman.OkulId);
            if (aktifAtama == null)
            {
                TempData["ErrorMessage"] = "Bu okula atanmış aktif İç Tetkik Görevlisi bulunamadı.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var eskiDurum = dokuman.Durum;
            dokuman.Durum = "IcTetkikBekliyor"; // Yeni durum: İç Tetkik Görevlisi bekliyor
            _dokumanService.Update(dokuman);

            // İç Tetkik Görevlisi değerlendirmesi oluştur veya güncelle
            var mevcutDegerlendirme = _degerlendirmeService.GetByDokumanIdAndGorevlisiId(id, aktifAtama.IcTetkikGorevlisiId);
            if (mevcutDegerlendirme == null)
            {
                // Yeni değerlendirme oluştur
                var yeniDegerlendirme = new DokumanDegerlendirme
                {
                    DokumanId = id,
                    IcTetkikGorevlisiId = aktifAtama.IcTetkikGorevlisiId,
                    Durum = "Beklemede",
                    OlusturmaTarihi = DateTime.Now
                };
                _degerlendirmeService.Add(yeniDegerlendirme);
            }
            else
            {
                // Mevcut değerlendirmeyi güncelle (ret edilmişse tekrar beklemede yap)
                if (mevcutDegerlendirme.Durum == "Reddedildi" || mevcutDegerlendirme.Durum == "DuzeltmeGerekiyor")
                {
                    mevcutDegerlendirme.Durum = "Beklemede";
                    mevcutDegerlendirme.RedTarihi = null;
                    mevcutDegerlendirme.OnayTarihi = null;
                    mevcutDegerlendirme.IncelemeTarihi = null;
                    mevcutDegerlendirme.GuncellemeTarihi = DateTime.Now;
                    _degerlendirmeService.Update(mevcutDegerlendirme);
                }
            }

            // Onay geçmişine kaydet
            var log = new DokumanOnayGecmisi
            {
                DokumanId = id,
                EskiDurum = eskiDurum,
                YeniDurum = "IcTetkikBekliyor",
                KullaniciId = kullaniciId,
                IslemTipi = "İç Tetkik Görevlisi Onayına Gönder",
                Aciklama = "Doküman İç Tetkik Görevlisi onayına gönderildi.",
                DegisiklikTarihi = DateTime.Now
            };
            _onayGecmisiService.Add(log);

            // İç Tetkik Görevlisi'ne bildirim gönder
            var icTetkikGorevlisi = _icTetkikGorevlisiService.GetById(aktifAtama.IcTetkikGorevlisiId);
            if (icTetkikGorevlisi != null)
            {
                var bildirimMesaji = $"{dokuman.DokumanAdi} dokümanı değerlendirmeniz için gönderildi.";
                // İç Tetkik Görevlisi için bildirim sistemi varsa buraya eklenebilir
            }

            TempData["SuccessMessage"] = "Doküman İç Tetkik Görevlisi onayına başarıyla gönderildi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// HİBRİT SİSTEM: Admin müdahale - İç Tetkik Görevlisi'ni bypass ederek direkt Admin onayına al
        /// NOT: Bu sistem geri alınabilir. Eğer sorun olursa bu bölümü kaldırabiliriz.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminOnayinaAl(int id, string? aciklama)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                return NotFound();
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Sadece Admin bu işlemi yapabilir
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlemi yapma yetkiniz yok.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Sadece "IcTetkikBekliyor" durumundaki dokümanlar için geçerli
            if (dokuman.Durum != "IcTetkikBekliyor")
            {
                TempData["ErrorMessage"] = "Bu doküman İç Tetkik Görevlisi onayında değil.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var eskiDurum = dokuman.Durum;
            dokuman.Durum = "OnayBekliyor"; // Admin onayına al
            _dokumanService.Update(dokuman);

            // Onay geçmişine kaydet
            var log = new DokumanOnayGecmisi
            {
                DokumanId = id,
                EskiDurum = eskiDurum,
                YeniDurum = "OnayBekliyor",
                KullaniciId = kullaniciId,
                IslemTipi = "Admin Onayına Al",
                Aciklama = aciklama ?? "Doküman İç Tetkik Görevlisi'ni bypass ederek Admin onayına alındı.",
                DegisiklikTarihi = DateTime.Now
            };
            _onayGecmisiService.Add(log);

            TempData["SuccessMessage"] = "Doküman Admin onayına başarıyla alındı.";
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// Okul Yetkilisi: Dokümanı Admin onayına gönder (Taslak -> Onay Bekliyor)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminOnayinaGonder(int id)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                return NotFound();
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            
            // Sadece Okul Yetkilisi bu işlemi yapabilir
            if (rol != Roles.OkulYetkilisi)
            {
                TempData["ErrorMessage"] = "Bu işlemi yapmaya yetkiniz yok.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Sadece Taslak veya Reddedildi durumundaki dokümanlar onaya gönderilebilir
            if (dokuman.Durum != "Taslak" && dokuman.Durum != "Reddedildi")
            {
                TempData["ErrorMessage"] = "Sadece taslak veya reddedilmiş dokümanlar onaya gönderilebilir.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Okul Yetkilisi sadece kendi okulunun dokümanlarını gönderebilir
            var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
            if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int okulId) || dokuman.OkulId != okulId)
            {
                TempData["ErrorMessage"] = "Bu dokümana erişim yetkiniz yok.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Durumu "Onay Bekliyor" olarak güncelle
            var eskiDurum = dokuman.Durum;
            dokuman.Durum = "Onay Bekliyor";
            _dokumanService.Update(dokuman);

            // Onay geçmişine kaydet
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                var log = new DokumanOnayGecmisi
                {
                    DokumanId = id,
                    EskiDurum = eskiDurum,
                    YeniDurum = "Onay Bekliyor",
                    KullaniciId = kullaniciId,
                    IslemTipi = "Admin Onayına Gönderildi",
                    Aciklama = "Doküman admin onayına gönderildi.",
                    DegisiklikTarihi = DateTime.Now
                };
                _onayGecmisiService.Add(log);
            }

            TempData["SuccessMessage"] = "Doküman admin onayına başarıyla gönderildi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// Dokümanı onayla (OnayBekliyor -> Onaylandi)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Onayla(int id, string? aciklama)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                return NotFound();
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Onay akışı: Okul Yetkilisi -> Admin
            // Admin her durumda onay yapabilir (özel yetki ayrıcalığı)
            bool yetkiVar = false;
            string yeniDurum = "";

            if (rol == Roles.Admin)
            {
                yetkiVar = true; // Admin her durumda onay yapabilir
                
                // Durum geçiş mantığı
                if (dokuman.Durum == "Taslak" || dokuman.Durum == "Reddedildi")
                {
                    yeniDurum = "Onaylandi"; // Taslak veya Reddedildi -> Onaylandı
                }
                else if (dokuman.Durum == "Onay Bekliyor" || dokuman.Durum == "OnayBekliyor")
                {
                    yeniDurum = "Onaylandi"; // Onay Bekliyor -> Onaylandı
                }
                else if (dokuman.Durum == "Onaylandi" || dokuman.Durum == "Onaylandı")
                {
                    yeniDurum = "Yayinda"; // Onaylandı -> Yayında
                }
                else if (dokuman.Durum == "Yayinda")
                {
                    yeniDurum = "Yayinda"; // Zaten yayında, durum aynı kalır (yeniden onaylama)
                }
                else
                {
                    // Diğer durumlar için Onaylandı'ya geçir
                    yeniDurum = "Onaylandi";
                }
            }

            if (!yetkiVar)
            {
                TempData["ErrorMessage"] = "Bu işlemi yapma yetkiniz yok veya doküman durumu uygun değil.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var eskiDurum = dokuman.Durum;
            dokuman.Durum = yeniDurum;
            dokuman.OnaylayanKullaniciId = kullaniciId;
            dokuman.OnayTarihi = DateTime.Now;

            if (yeniDurum == "Yayinda")
            {
                dokuman.YayinaAlinmaTarihi = DateTime.Now;
            }

            _dokumanService.Update(dokuman);

            // Onay geçmişine kaydet
            var log = new DokumanOnayGecmisi
            {
                DokumanId = id,
                EskiDurum = eskiDurum,
                YeniDurum = yeniDurum,
                KullaniciId = kullaniciId,
                IslemTipi = yeniDurum == "Yayinda" ? "Yayınla" : "Onayla",
                Aciklama = aciklama ?? (yeniDurum == "Yayinda" ? "Doküman yayına alındı." : "Doküman onaylandı."),
                DegisiklikTarihi = DateTime.Now
            };
            _onayGecmisiService.Add(log);

            // Sistem loguna kaydet
            _sistemLogService.AddLog(
                kullaniciId,
                yeniDurum == "Yayinda" ? "DokumanYayinla" : "DokumanOnayla",
                $"Doküman {(yeniDurum == "Yayinda" ? "yayına alındı" : "onaylandı")}: {dokuman.DokumanAdi}",
                aciklama ?? (yeniDurum == "Yayinda" ? "Doküman yayına alındı." : "Doküman onaylandı."),
                "Dokuman",
                "Dokuman",
                id
            );

            // Okul Yetkilisine bildirim gönder
            if (dokuman.OlusturanKullaniciId.HasValue)
            {
                var bildirimMesaji = $"{dokuman.DokumanAdi} dokümanı {(yeniDurum == "Yayinda" ? "yayına alındı" : "onaylandı")}.";
                if (!string.IsNullOrEmpty(aciklama))
                {
                    bildirimMesaji += $" Açıklama: {aciklama}";
                }

                _bildirimService.SendNotification(
                    dokuman.OlusturanKullaniciId.Value,
                    yeniDurum == "Yayinda" ? "Doküman Yayında" : "Doküman Onaylandı",
                    bildirimMesaji,
                    "Başarı",
                    $"/Dokuman/Details/{id}"
                );

                // SignalR ile gerçek zamanlı bildirim
                _hubContext.Clients.Group($"user_{dokuman.OlusturanKullaniciId.Value}").SendAsync("ReceiveNotification", new
                {
                    baslik = yeniDurum == "Yayinda" ? "Doküman Yayında" : "Doküman Onaylandı",
                    mesaj = bildirimMesaji,
                    tip = "Başarı",
                    link = $"/Dokuman/Details/{id}"
                });
                
                // Okunmamış bildirim sayısını güncelle
                var unreadCount = _bildirimService.GetUnreadCountByKullaniciId(dokuman.OlusturanKullaniciId.Value);
                _hubContext.Clients.Group($"user_{dokuman.OlusturanKullaniciId.Value}").SendAsync("UpdateNotificationCount", unreadCount);
            }


            TempData["SuccessMessage"] = $"Doküman başarıyla {(yeniDurum == "Yayinda" ? "yayına alındı" : "onaylandı")}.";
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// Dokümanı reddet (OnayBekliyor -> Taslak)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reddet(int id, string? aciklama)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                return NotFound();
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Sadece Admin reddedebilir
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlemi yapma yetkiniz yok.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Admin her durumda ret edebilir (özel yetki ayrıcalığı) - Durum kontrolü kaldırıldı

            if (string.IsNullOrEmpty(aciklama))
            {
                TempData["ErrorMessage"] = "Red nedeni belirtilmelidir.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var eskiDurum = dokuman.Durum;
            dokuman.Durum = "Taslak";
            _dokumanService.Update(dokuman);

            // Onay geçmişine kaydet
            var log = new DokumanOnayGecmisi
            {
                DokumanId = id,
                EskiDurum = eskiDurum,
                YeniDurum = "Taslak",
                KullaniciId = kullaniciId,
                IslemTipi = "Reddet",
                Aciklama = aciklama,
                DegisiklikTarihi = DateTime.Now
            };
            _onayGecmisiService.Add(log);

            // Sistem loguna kaydet
            _sistemLogService.AddLog(
                kullaniciId,
                "DokumanReddet",
                $"Doküman reddedildi: {dokuman.DokumanAdi}",
                aciklama ?? "Doküman reddedildi.",
                "Dokuman",
                "Dokuman",
                id
            );

            // Okul Yetkilisine bildirim gönder
            if (dokuman.OlusturanKullaniciId.HasValue)
            {
                var bildirimMesaji = $"{dokuman.DokumanAdi} dokümanı reddedildi. Neden: {aciklama}";
                _bildirimService.SendNotification(
                    dokuman.OlusturanKullaniciId.Value,
                    "Doküman Reddedildi",
                    bildirimMesaji,
                    "Uyarı",
                    $"/Dokuman/Details/{id}"
                );

                // SignalR ile gerçek zamanlı bildirim
                _hubContext.Clients.Group($"user_{dokuman.OlusturanKullaniciId.Value}").SendAsync("ReceiveNotification", new
                {
                    baslik = "Doküman Reddedildi",
                    mesaj = bildirimMesaji,
                    tip = "Uyarı",
                    link = $"/Dokuman/Details/{id}"
                });
                
                // Okunmamış bildirim sayısını güncelle
                var unreadCount = _bildirimService.GetUnreadCountByKullaniciId(dokuman.OlusturanKullaniciId.Value);
                _hubContext.Clients.Group($"user_{dokuman.OlusturanKullaniciId.Value}").SendAsync("UpdateNotificationCount", unreadCount);
            }

            TempData["SuccessMessage"] = "Doküman başarıyla reddedildi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// Dokümanı arşivle (Yayinda -> Arşivlendi)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Arsivle(int id, string? aciklama)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                return NotFound();
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                TempData["ErrorMessage"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Sadece Admin arşivleyebilir
            if (rol != Roles.Admin)
            {
                TempData["ErrorMessage"] = "Bu işlemi yapma yetkiniz yok.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Durum kontrolü
            if (dokuman.Durum != "Yayinda")
            {
                TempData["ErrorMessage"] = "Sadece yayında olan dokümanlar arşivlenebilir.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var eskiDurum = dokuman.Durum;
            dokuman.Durum = "Arşivlendi";
            _dokumanService.Update(dokuman);

            // Onay geçmişine kaydet
            var log = new DokumanOnayGecmisi
            {
                DokumanId = id,
                EskiDurum = eskiDurum,
                YeniDurum = "Arşivlendi",
                KullaniciId = kullaniciId,
                IslemTipi = "Arşivle",
                Aciklama = aciklama ?? "Doküman arşivlendi.",
                DegisiklikTarihi = DateTime.Now
            };
            _onayGecmisiService.Add(log);

            // Sistem loguna kaydet
            _sistemLogService.AddLog(
                kullaniciId,
                "DokumanArsivle",
                $"Doküman arşivlendi: {dokuman.DokumanAdi}",
                aciklama ?? "Doküman arşivlendi.",
                "Dokuman",
                "Dokuman",
                id
            );

            TempData["SuccessMessage"] = "Doküman başarıyla arşivlendi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// Doküman silme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            int kullaniciId = 0;
            int.TryParse(kullaniciIdStr, out kullaniciId);
            int okulId = 0;

            // Dokümanı getir
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
            {
                TempData["ErrorMessage"] = "Doküman bulunamadı.";
                if (rol == Roles.OkulYetkilisi)
                {
                    return RedirectToAction("Dokumanlarim", new { madde = 4 });
                }
                return RedirectToAction(nameof(Index));
            }

            // Okul kontrolü
            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    TempData["ErrorMessage"] = "Lütfen önce bir okul seçin.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out okulId))
                {
                    // Okul Yetkilisi kontrolü
                }
            }

            // Okul kontrolü
            if (okulId > 0 && dokuman.OkulId != okulId)
            {
                TempData["ErrorMessage"] = "Bu dokümana erişim yetkiniz yok.";
                if (rol == Roles.OkulYetkilisi)
                {
                    return RedirectToAction("Dokumanlarim", new { madde = 4 });
                }
                return RedirectToAction(nameof(Index));
            }

            // Okul Yetkilisi kontrolü: Sadece kendi oluşturduğu ve "Taslak" veya "Reddedildi" durumundaki dokümanları silebilir
            if (rol == Roles.OkulYetkilisi)
            {
                if (dokuman.OlusturanKullaniciId != kullaniciId)
                {
                    TempData["ErrorMessage"] = "Bu dokümanı silme yetkiniz yok.";
                    return RedirectToAction("Dokumanlarim", new { madde = 4 });
                }

                if (dokuman.Durum != "Taslak" && dokuman.Durum != "Reddedildi")
                {
                    TempData["ErrorMessage"] = "Sadece taslak veya reddedilmiş durumundaki dokümanlar silinebilir.";
                    return RedirectToAction("Dokumanlarim", new { madde = 4 });
                }
            }

            // Dosya varsa sil
            if (!string.IsNullOrEmpty(dokuman.DosyaYolu))
            {
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, dokuman.DosyaYolu.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    try
                    {
                        System.IO.File.Delete(filePath);
                    }
                    catch
                    {
                        // Dosya silinemediyse devam et
                    }
                }
            }

            // Dokümanı sil (soft delete)
            _dokumanService.Delete(dokuman);

            // Sistem loguna kaydet
            if (kullaniciId > 0)
            {
                _sistemLogService.AddLog(
                    kullaniciId,
                    "DokumanSil",
                    $"Doküman silindi: {dokuman.DokumanAdi}",
                    $"Doküman No: {dokuman.DokumanNo}",
                    "Dokuman",
                    "Dokuman",
                    id
                );
            }

            TempData["SuccessMessage"] = "Doküman başarıyla silindi.";
            
            // Okul Yetkilisi için Dokumanlarim sayfasına yönlendir
            if (rol == Roles.OkulYetkilisi)
            {
                return RedirectToAction("Dokumanlarim", new { madde = 4 });
            }
            
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}

