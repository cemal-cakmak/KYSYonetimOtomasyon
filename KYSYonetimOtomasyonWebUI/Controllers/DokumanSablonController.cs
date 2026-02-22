using KYSYonetim.DtoLayer.Dtos.DokumanSablon;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class DokumanSablonController : BaseController
    {
        private readonly IDokumanSablonService _sablonService;
        private readonly IDokumanTipiService _dokumanTipiService;
        private readonly IOkulService _okulService;
        private readonly IOkulIcPaydasService _icPaydasService;
        private readonly IOkulDisPaydasService _disPaydasService;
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

        public DokumanSablonController(
            IDokumanSablonService sablonService,
            IDokumanTipiService dokumanTipiService,
            IOkulService okulService,
            IOkulIcPaydasService icPaydasService,
            IOkulDisPaydasService disPaydasService,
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
            _sablonService = sablonService;
            _dokumanTipiService = dokumanTipiService;
            _okulService = okulService;
            _icPaydasService = icPaydasService;
            _disPaydasService = disPaydasService;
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
        /// Tüm placeholder'ları içeren liste oluşturur (Alfabetik sıralı)
        /// </summary>
        private List<KeyValuePair<string, string>> GetOkulBilgileriPlaceholderListesi()
        {
            var liste = new List<KeyValuePair<string, string>>
            {
                // Temel Okul Bilgileri (OtomatikAlan tablosundan)
                new KeyValuePair<string, string>("OkulAdi", "Okul Adı"),
                new KeyValuePair<string, string>("MudurAdi", "Müdür Adı"),
                new KeyValuePair<string, string>("MudurSoyadi", "Müdür Soyadı"),
                new KeyValuePair<string, string>("MudurAdiSoyadi", "Müdür Adı Soyadı"),
                new KeyValuePair<string, string>("KurumKodu", "Kurum Kodu"),
                new KeyValuePair<string, string>("OkulAdres", "Okul Adresi"),
                new KeyValuePair<string, string>("Telefon", "Telefon"),
                new KeyValuePair<string, string>("Email", "E-posta"),
                new KeyValuePair<string, string>("CalisanSayisi", "Çalışan Sayısı"),
                new KeyValuePair<string, string>("OgrenciSayisi", "Öğrenci Sayısı"),
                new KeyValuePair<string, string>("KYSTemsilcisi", "KYS Temsilcisi"),
                new KeyValuePair<string, string>("IlceAdi", "İlçe Adı"),
                new KeyValuePair<string, string>("Kaymakamlik", "Kaymakamlık"),
                new KeyValuePair<string, string>("DokumanAdi", "Doküman Adı"),
                new KeyValuePair<string, string>("Tarih", "Tarih"),
                
                // Fiziki Yapı Bilgileri
                new KeyValuePair<string, string>("BinaSayisi", "Bina Sayısı"),
                new KeyValuePair<string, string>("KatSayisi", "Kat Sayısı"),
                new KeyValuePair<string, string>("SinifSayisi", "Sınıf Sayısı"),
                new KeyValuePair<string, string>("YemekhaneVarMi", "Yemekhane Var mı"),
                new KeyValuePair<string, string>("KantinVarMi", "Kantin Var mı"),
                new KeyValuePair<string, string>("SporSalonuVarMi", "Spor Salonu Var mı"),
                new KeyValuePair<string, string>("OtoparkKapasitesi", "Otopark Kapasitesi"),
                new KeyValuePair<string, string>("BahceAlani", "Bahçe Alanı (m²)"),
                new KeyValuePair<string, string>("LaboratuvarSayisi", "Laboratuvar Sayısı"),
                new KeyValuePair<string, string>("KutuphaneSayisi", "Kütüphane Sayısı"),
                
                // Personel Bilgileri
                new KeyValuePair<string, string>("OgretmenSayisi", "Öğretmen Sayısı"),
                new KeyValuePair<string, string>("IdareciSayisi", "İdareci Sayısı"),
                new KeyValuePair<string, string>("HizmetliSayisi", "Hizmetli Sayısı"),
                new KeyValuePair<string, string>("MemurSayisi", "Memur Sayısı"),
                new KeyValuePair<string, string>("GuvenlikGorevlisiSayisi", "Güvenlik Görevlisi Sayısı"),
                new KeyValuePair<string, string>("PsikologSayisi", "Psikolog Sayısı"),
                new KeyValuePair<string, string>("RehberOgretmenSayisi", "Rehber Öğretmen Sayısı"),
                
                // Liste Alanları (Detay tablolarından)
                new KeyValuePair<string, string>("IcPaydaslar", "İç Paydaşlar Listesi"),
                new KeyValuePair<string, string>("DisPaydaslar", "Dış Paydaşlar Listesi"),
                new KeyValuePair<string, string>("IcDisHususIzleme", "İç ve Dış Hususlar İzleme Listesi"),
                new KeyValuePair<string, string>("IcDisHususDegerlendirme", "İç ve Dış Hususlar Değerlendirme Listesi"),
                new KeyValuePair<string, string>("IcPaydasAnket", "İç Paydaş Anketi"),
                new KeyValuePair<string, string>("DisPaydasAnket", "Dış Paydaş Anketi"),
                new KeyValuePair<string, string>("IlgiliTarafAnalizi", "İlgili Taraf Analizi"),
                new KeyValuePair<string, string>("RiskDegerlendirme", "Risk Değerlendirme"),
                new KeyValuePair<string, string>("DegisiklikDegerlendirme", "Değişiklik Değerlendirme"),
                new KeyValuePair<string, string>("KaynakPlanlama", "Kaynak Planlama"),
                new KeyValuePair<string, string>("EkipmanEnvanteri", "Ekipman Envanteri"),
                new KeyValuePair<string, string>("EgitimIhtiyac", "Eğitim İhtiyaç"),
                new KeyValuePair<string, string>("Iletisim", "İletişim"),
                new KeyValuePair<string, string>("DokumanKayitListesi", "Doküman ve Kayıt Listesi"),
                new KeyValuePair<string, string>("Tatbikat", "Tatbikat"),
                new KeyValuePair<string, string>("Uygunsuzluk", "Uygunsuzluk"),
                new KeyValuePair<string, string>("RiskliAlanlar", "İSG Riskli Alanlar Listesi"),
                new KeyValuePair<string, string>("AcilDurumlar", "İSG Acil Durumlar Listesi"),
                new KeyValuePair<string, string>("Ilkyardimcilar", "İlk Yardımcılar Listesi"),
                new KeyValuePair<string, string>("YasalSartlar", "Yasal Şartlar Listesi")
            };
            
            // Alfabetik sıralama (Türkçe karakterleri dikkate alarak)
            var culture = new CultureInfo("tr-TR");
            return liste.OrderBy(x => x.Value, StringComparer.Create(culture, false)).ToList();
        }

        /// <summary>
        /// Şablonları listele
        /// </summary>
        [HttpGet]
        public IActionResult Index(int? dokumanTipiId = null)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            List<DokumanSablon> sablonlar;
            int okulId = 0;

            // Okul Yetkilisi için sadece kendi okulunun görebileceği şablonları getir
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out okulId))
                {
                    if (dokumanTipiId.HasValue && dokumanTipiId.Value > 0)
                    {
                        sablonlar = _sablonService.GetByOkulIdAndDokumanTipiId(okulId, dokumanTipiId.Value);
                    }
                    else
                    {
                        sablonlar = _sablonService.GetByOkulIdWithRelations(okulId);
                    }
                }
                else
                {
                    sablonlar = new List<DokumanSablon>();
                }
            }
            else
            {
                // Admin için tüm şablonları getir
                if (dokumanTipiId.HasValue && dokumanTipiId.Value > 0)
                {
                    sablonlar = _sablonService.GetByDokumanTipiId(dokumanTipiId.Value);
                }
                else
                {
                    sablonlar = _sablonService.GetAllWithRelations();
                }
            }

            var dokumanTipleri = _dokumanTipiService.GetAllActive();
            ViewBag.DokumanTipleri = dokumanTipleri;
            ViewBag.SeciliDokumanTipiId = dokumanTipiId;

            // Şablonları madde numarasına göre kategorize et
            var kategorizeEdilmisSablonlar = new Dictionary<int, List<DokumanSablon>>();
            var digerSablonlar = new List<DokumanSablon>();

            foreach (var sablon in sablonlar)
            {
                int? maddeNo = null;
                
                if (sablon.DokumanTipi != null && !string.IsNullOrEmpty(sablon.DokumanTipi.TipAdi))
                {
                    var tipAdi = sablon.DokumanTipi.TipAdi;
                    
                    // Pattern'leri kontrol et: "-04-", "-05-", "04-", "05-" gibi
                    var match = System.Text.RegularExpressions.Regex.Match(tipAdi, @"-(\d{2})-");
                    if (match.Success && int.TryParse(match.Groups[1].Value, out int madde))
                    {
                        maddeNo = madde;
                    }
                    else
                    {
                        // Başında madde numarası var mı? (örn: "04-", "05-")
                        var baslangicMatch = System.Text.RegularExpressions.Regex.Match(tipAdi, @"^(\d{2})-");
                        if (baslangicMatch.Success && int.TryParse(baslangicMatch.Groups[1].Value, out int maddeBaslangic))
                        {
                            maddeNo = maddeBaslangic;
                        }
                    }
                }

                if (maddeNo.HasValue)
                {
                    if (!kategorizeEdilmisSablonlar.ContainsKey(maddeNo.Value))
                    {
                        kategorizeEdilmisSablonlar[maddeNo.Value] = new List<DokumanSablon>();
                    }
                    kategorizeEdilmisSablonlar[maddeNo.Value].Add(sablon);
                }
                else
                {
                    digerSablonlar.Add(sablon);
                }
            }

            var dtoList = sablonlar.Select(MapToDokumanSablonGetDto).ToList();
            var kategorizeDto = kategorizeEdilmisSablonlar.ToDictionary(k => k.Key, v => v.Value.Select(MapToDokumanSablonGetDto).ToList());
            var digerDto = digerSablonlar.Select(MapToDokumanSablonGetDto).ToList();
            ViewBag.KategorizeEdilmisSablonlar = kategorizeDto;
            ViewBag.DigerSablonlar = digerDto;

            return View(dtoList);
        }

        private static DokumanSablonGetDto MapToDokumanSablonGetDto(DokumanSablon s)
        {
            return new DokumanSablonGetDto
            {
                SablonId = s.SablonId,
                SablonAdi = s.SablonAdi ?? string.Empty,
                Aciklama = s.Aciklama,
                DokumanTipiId = s.DokumanTipiId,
                Icerik = s.Icerik,
                VarsayilanDokumanNo = s.VarsayilanDokumanNo,
                VarsayilanYayinNo = s.VarsayilanYayinNo,
                VarsayilanKurumKodu = s.VarsayilanKurumKodu,
                OlusturanKullaniciId = s.OlusturanKullaniciId,
                OlusturmaTarihi = s.OlusturmaTarihi,
                GuncellemeTarihi = s.GuncellemeTarihi,
                AktifMi = s.AktifMi,
                DokumanTipiAdi = s.DokumanTipi?.TipAdi
            };
        }

        /// <summary>
        /// Şablon oluşturma formu
        /// </summary>
        [HttpGet]
        public IActionResult Create(int? dokumanTipiId = null)
        {
            var dokumanTipleri = _dokumanTipiService.GetAllActive()
                .OrderBy(dt => dt.TipAdi)
                .ToList();
            ViewBag.DokumanTipleri = dokumanTipleri;
            
            // Tüm aktif okulları getir (Durum == true)
            var okullar = _okulService.GetAllWithIlce().Where(o => o.Durum).ToList();
            ViewBag.Okullar = okullar;

            // Okul bilgileri placeholder listesi (Summernote Editor dropdown için)
            ViewBag.OkulBilgileri = GetOkulBilgileriPlaceholderListesi();

            // Admin için seçili okulun iç/dış paydaşlarını al (placeholder seçildiğinde şablona eklenecek)
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int seciliOkulId = 0;
            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (!string.IsNullOrEmpty(seciliOkulIdStr) && int.TryParse(seciliOkulIdStr, out seciliOkulId) && seciliOkulId > 0)
                {
                    // İç Paydaşlar - Tablo formatında
                    var icPaydas = _icPaydasService.GetByOkulIdWithDetaylar(seciliOkulId);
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
                        ViewBag.SeciliOkulIcPaydaslar = icPaydasTablo;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIcPaydaslar = "";
                    }

                    // Dış Paydaşlar - Tablo formatında
                    var disPaydas = _disPaydasService.GetByOkulIdWithDetaylar(seciliOkulId);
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
                        ViewBag.SeciliOkulDisPaydaslar = disPaydasTablo;
                    }
                    else
                    {
                        ViewBag.SeciliOkulDisPaydaslar = "";
                    }

                    // İç ve Dış Hususlar İzleme - Tablo formatında
                    var izleme = _icDisHususIzlemeService.GetByOkulIdWithDetaylar(seciliOkulId);
                    if (izleme != null && izleme.OkulIcDisHususIzlemeDetaylar != null && izleme.OkulIcDisHususIzlemeDetaylar.Any())
                    {
                        var izlemeTablo = "<table class='table table-bordered table-striped'><thead><tr><th>Sıra</th><th>Paydaş Adı</th><th>Paydaş Tipi</th><th>İzleme Yöntemi</th><th>Gözden Geçirme Sıklığı</th><th>Sorumlu</th><th>İlgili Standartlar</th></tr></thead><tbody>";
                        var sira = 1;
                        foreach (var d in izleme.OkulIcDisHususIzlemeDetaylar.OrderBy(x => x.SiraNo))
                        {
                            izlemeTablo += $"<tr><td>{sira}</td><td>{d.PaydasAdi}</td><td>{d.PaydasTipi ?? "-"}</td><td>{d.IzlemeYontemi ?? "-"}</td><td>{d.GozdenGecirmeSikligi ?? "-"}</td><td>{d.Sorumlu ?? "-"}</td><td>{d.IlgiliStandartlar ?? "-"}</td></tr>";
                            sira++;
                        }
                        izlemeTablo += "</tbody></table>";
                        ViewBag.SeciliOkulIcDisHususIzleme = izlemeTablo;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIcDisHususIzleme = "";
                    }

                    // İç ve Dış Hususlar Değerlendirme - Tablo formatında
                    var degerlendirme = _icDisHususDegerlendirmeService.GetByOkulIdWithDetaylar(seciliOkulId);
                    if (degerlendirme != null && degerlendirme.OkulIcDisHususDegerlendirmeDetaylar != null && degerlendirme.OkulIcDisHususDegerlendirmeDetaylar.Any())
                    {
                        var degerlendirmeTablo = "<table class='table table-bordered table-striped'><thead><tr><th>Sıra</th><th>Paydaş Adı</th><th>Paydaş Tipi</th><th>Etkisi</th><th>Önem Derecesi</th><th>Risk/Fırsat</th><th>Alınacak Aksiyon</th><th>Sorumlu</th><th>İlgili Standart</th></tr></thead><tbody>";
                        var sira = 1;
                        foreach (var d in degerlendirme.OkulIcDisHususDegerlendirmeDetaylar.OrderBy(x => x.SiraNo))
                        {
                            degerlendirmeTablo += $"<tr><td>{sira}</td><td>{d.PaydasAdi}</td><td>{d.PaydasTipi ?? "-"}</td><td>{d.Etkisi ?? "-"}</td><td>{(d.OnemDerecesi.HasValue ? d.OnemDerecesi.Value.ToString() : "-")}</td><td>{d.RiskFirsat ?? "-"}</td><td>{d.AlinacakAksiyon ?? "-"}</td><td>{d.Sorumlu ?? "-"}</td><td>{d.IlgiliStandart ?? "-"}</td></tr>";
                            sira++;
                        }
                        degerlendirmeTablo += "</tbody></table>";
                        ViewBag.SeciliOkulIcDisHususDegerlendirme = degerlendirmeTablo;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIcDisHususDegerlendirme = "";
                    }

                    // İç Paydaş Anketi - Tablo formatında
                    var anketCreate = _icPaydasAnketService.GetByOkulIdWithSorular(seciliOkulId);
                    if (anketCreate != null && anketCreate.OkulIcPaydasAnketSorular != null && anketCreate.OkulIcPaydasAnketSorular.Any())
                    {
                        var anketTabloCreate = "<table class='table table-bordered table-striped' style='width:100%; border-collapse:collapse;'>" +
                            "<thead><tr style='background-color:#f8f9fa;'>" +
                            "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px;'>Soru Metni</th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>1<br/><small>Kesinlikle Katılmıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>2<br/><small>Katılmıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>3<br/><small>Kararsızım</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>4<br/><small>Katılıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>5<br/><small>Kesinlikle Katılıyorum</small></th>" +
                            "</tr></thead><tbody>";
                        
                        var siraCreate = 1;
                        foreach (var soru in anketCreate.OkulIcPaydasAnketSorular.OrderBy(x => x.SiraNo))
                        {
                            anketTabloCreate += "<tr>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{siraCreate}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(soru.SoruMetni ?? "")}</td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "</tr>";
                            siraCreate++;
                        }
                        anketTabloCreate += "</tbody></table>";
                        ViewBag.SeciliOkulIcPaydasAnket = anketTabloCreate;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIcPaydasAnket = "";
                    }

                    // Dış Paydaş Anketi - Tablo formatında
                    var disPaydasAnketCreate = _disPaydasAnketService.GetByOkulIdWithSorular(seciliOkulId);
                    if (disPaydasAnketCreate != null && disPaydasAnketCreate.OkulDisPaydasAnketSorular != null && disPaydasAnketCreate.OkulDisPaydasAnketSorular.Any())
                    {
                        var disPaydasAnketTabloCreate = "<table class='table table-bordered table-striped' style='width:100%; border-collapse:collapse;'>" +
                            "<thead><tr style='background-color:#f8f9fa;'>" +
                            "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px;'>Soru Metni</th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>1<br/><small>Kesinlikle Katılmıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>2<br/><small>Katılmıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>3<br/><small>Kararsızım</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>4<br/><small>Katılıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>5<br/><small>Kesinlikle Katılıyorum</small></th>" +
                            "</tr></thead><tbody>";
                        
                        var siraDisCreate = 1;
                        foreach (var soru in disPaydasAnketCreate.OkulDisPaydasAnketSorular.OrderBy(x => x.SiraNo))
                        {
                            disPaydasAnketTabloCreate += "<tr>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{siraDisCreate}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(soru.SoruMetni ?? "")}</td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "</tr>";
                            siraDisCreate++;
                        }
                        disPaydasAnketTabloCreate += "</tbody></table>";
                        ViewBag.SeciliOkulDisPaydasAnket = disPaydasAnketTabloCreate;
                    }
                    else
                    {
                        ViewBag.SeciliOkulDisPaydasAnket = "";
                    }

                    // İlgili Taraf Analizi - Tablo formatında
                    var ilgiliTarafAnaliziCreate = _ilgiliTarafAnaliziService.GetByOkulIdWithDetaylar(seciliOkulId);
                    if (ilgiliTarafAnaliziCreate != null && ilgiliTarafAnaliziCreate.OkulIlgiliTarafAnaliziDetaylar != null && ilgiliTarafAnaliziCreate.OkulIlgiliTarafAnaliziDetaylar.Any())
                    {
                        var ilgiliTarafAnaliziTabloCreate = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                        
                        var siraIlgiliCreate = 1;
                        foreach (var d in ilgiliTarafAnaliziCreate.OkulIlgiliTarafAnaliziDetaylar.OrderBy(x => x.SiraNo))
                        {
                            ilgiliTarafAnaliziTabloCreate += "<tr>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{siraIlgiliCreate}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IlgiliTaraf ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Beklentiler ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Etkisi ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeYontemi ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Siklik ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Sorumlu ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IlgiliStandartlar ?? "")}</td>" +
                                "</tr>";
                            siraIlgiliCreate++;
                        }
                        ilgiliTarafAnaliziTabloCreate += "</tbody></table>";
                        ViewBag.SeciliOkulIlgiliTarafAnalizi = ilgiliTarafAnaliziTabloCreate;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIlgiliTarafAnalizi = "";
                    }
                }

                // Risk Değerlendirme
                var riskDegerlendirmeCreate = _riskDegerlendirmeService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (riskDegerlendirmeCreate != null && riskDegerlendirmeCreate.OkulRiskDegerlendirmeDetaylar != null && riskDegerlendirmeCreate.OkulRiskDegerlendirmeDetaylar.Any())
                {
                    var riskDegerlendirmeTabloCreate = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in riskDegerlendirmeCreate.OkulRiskDegerlendirmeDetaylar.OrderBy(x => x.RiskNo))
                    {
                        string rowStyle = "";
                        if (d.RiskPuani > 15)
                            rowStyle = "background-color:#ffcccc;"; // Kırmızı
                        else if (d.RiskPuani >= 6)
                            rowStyle = "background-color:#fff4cc;"; // Sarı
                        else
                            rowStyle = "background-color:#ccffcc;"; // Yeşil

                        riskDegerlendirmeTabloCreate += $"<tr style='{rowStyle}'>" +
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
                    riskDegerlendirmeTabloCreate += "</tbody></table>";
                    ViewBag.SeciliOkulRiskDegerlendirme = riskDegerlendirmeTabloCreate;
                }
                else
                {
                    ViewBag.SeciliOkulRiskDegerlendirme = "";
                }

                // Değişiklik Değerlendirme
                var degisiklikDegerlendirmeCreate = _degisiklikDegerlendirmeService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (degisiklikDegerlendirmeCreate != null && degisiklikDegerlendirmeCreate.OkulDegisiklikDegerlendirmeDetaylar != null && degisiklikDegerlendirmeCreate.OkulDegisiklikDegerlendirmeDetaylar.Any())
                {
                    var degisiklikDegerlendirmeTabloCreate = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Talep Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Değerlendirme Kriterleri</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Risk/Fırsat Analizi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Onay Durumu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu Kişi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Uygulama Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İzleme Sonucu</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in degisiklikDegerlendirmeCreate.OkulDegisiklikDegerlendirmeDetaylar.OrderBy(x => x.TalepTarihi))
                    {
                        degisiklikDegerlendirmeTabloCreate += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{d.TalepTarihi:dd.MM.yyyy}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.DegerlendirmeKriterleri ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.RiskFirsatAnalizi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.OnayDurumu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SorumluKisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.UygulamaTarihi.HasValue ? d.UygulamaTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeSonucu ?? "")}</td>" +
                            "</tr>";
                    }
                    degisiklikDegerlendirmeTabloCreate += "</tbody></table>";
                    ViewBag.SeciliOkulDegisiklikDegerlendirme = degisiklikDegerlendirmeTabloCreate;
                }
                else
                {
                    ViewBag.SeciliOkulDegisiklikDegerlendirme = "";
                }

                // Kaynak Planlama
                var kaynakPlanlamaCreate = _kaynakPlanlamaService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (kaynakPlanlamaCreate != null && kaynakPlanlamaCreate.OkulKaynakPlanlamaDetaylar != null && kaynakPlanlamaCreate.OkulKaynakPlanlamaDetaylar.Any())
                {
                    var kaynakPlanlamaTabloCreate = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Kaynak Türü</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İhtiyaç Tanımı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Başlangıç Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Bitiş Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İzleme Yöntemi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Durum</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in kaynakPlanlamaCreate.OkulKaynakPlanlamaDetaylar.OrderBy(x => x.OkulKaynakPlanlamaDetayId))
                    {
                        kaynakPlanlamaTabloCreate += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.KaynakTuru ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IhtiyacTanimi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Sorumlu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.BaslangicTarihi.HasValue ? d.BaslangicTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.BitisTarihi.HasValue ? d.BitisTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeYontemi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Durum ?? "")}</td>" +
                            "</tr>";
                    }
                    kaynakPlanlamaTabloCreate += "</tbody></table>";
                    ViewBag.SeciliOkulKaynakPlanlama = kaynakPlanlamaTabloCreate;
                }
                else
                {
                    ViewBag.SeciliOkulKaynakPlanlama = "";
                }

                // Ekipman Envanteri
                var ekipmanEnvanteriCreate = _ekipmanEnvanteriService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (ekipmanEnvanteriCreate != null && ekipmanEnvanteriCreate.OkulEkipmanEnvanteriDetaylar != null && ekipmanEnvanteriCreate.OkulEkipmanEnvanteriDetaylar.Any())
                {
                    var ekipmanEnvanteriTabloCreate = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in ekipmanEnvanteriCreate.OkulEkipmanEnvanteriDetaylar.OrderBy(x => x.OkulEkipmanEnvanteriDetayId))
                    {
                        ekipmanEnvanteriTabloCreate += "<tr>" +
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
                    ekipmanEnvanteriTabloCreate += "</tbody></table>";
                    ViewBag.SeciliOkulEkipmanEnvanteri = ekipmanEnvanteriTabloCreate;
                }
                else
                {
                    ViewBag.SeciliOkulEkipmanEnvanteri = "";
                }
            }

            // Eğitim İhtiyaç
            try
            {
                var egitimIhtiyacCreate = _egitimIhtiyacService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (egitimIhtiyacCreate != null && egitimIhtiyacCreate.OkulEgitimIhtiyacDetaylar != null && egitimIhtiyacCreate.OkulEgitimIhtiyacDetaylar.Any())
                {
                    var egitimIhtiyacTabloCreate = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in egitimIhtiyacCreate.OkulEgitimIhtiyacDetaylar.OrderBy(x => x.OkulEgitimIhtiyacDetayId))
                    {
                        egitimIhtiyacTabloCreate += "<tr>" +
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
                    egitimIhtiyacTabloCreate += "</tbody></table>";
                    ViewBag.SeciliOkulEgitimIhtiyac = egitimIhtiyacTabloCreate;
                }
                else
                {
                    ViewBag.SeciliOkulEgitimIhtiyac = "";
                }
            }
            catch (Exception)
            {
                ViewBag.SeciliOkulEgitimIhtiyac = "";
            }

            // Doküman ve Kayıt Listesi
            try
            {
                var dokumanKayitListesiCreate = _dokumanKayitListesiService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (dokumanKayitListesiCreate != null && dokumanKayitListesiCreate.OkulDokumanKayitListesiDetaylar != null && dokumanKayitListesiCreate.OkulDokumanKayitListesiDetaylar.Any())
                {
                    var dokumanKayitListesiTabloCreate = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in dokumanKayitListesiCreate.OkulDokumanKayitListesiDetaylar.OrderBy(x => x.OkulDokumanKayitListesiDetayId))
                    {
                        dokumanKayitListesiTabloCreate += "<tr>" +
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
                    dokumanKayitListesiTabloCreate += "</tbody></table>";
                    ViewBag.SeciliOkulDokumanKayitListesi = dokumanKayitListesiTabloCreate;
                }
                else
                {
                    ViewBag.SeciliOkulDokumanKayitListesi = "";
                }
            }
            catch (Exception)
            {
                ViewBag.SeciliOkulDokumanKayitListesi = "";
            }

            // Uygunsuzluk
            try
            {
                var uygunsuzlukCreate = _uygunsuzlukService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (uygunsuzlukCreate != null && uygunsuzlukCreate.OkulUygunsuzlukDetaylar != null && uygunsuzlukCreate.OkulUygunsuzlukDetaylar.Any())
                {
                    var uygunsuzlukTabloCreate = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in uygunsuzlukCreate.OkulUygunsuzlukDetaylar.OrderBy(x => x.OkulUygunsuzlukDetayId))
                    {
                        uygunsuzlukTabloCreate += "<tr>" +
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
                    uygunsuzlukTabloCreate += "</tbody></table>";
                    ViewBag.SeciliOkulUygunsuzluk = uygunsuzlukTabloCreate;
                }
                else
                {
                    ViewBag.SeciliOkulUygunsuzluk = "";
                }
            }
            catch (Exception)
            {
                ViewBag.SeciliOkulUygunsuzluk = "";
            }

            var model = new DokumanSablon
            {
                DokumanTipiId = dokumanTipiId ?? 0,
                AktifMi = true
            };

            return View(model);
        }

        /// <summary>
        /// Şablon kaydetme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DokumanSablon sablon, List<int>? seciliOkulIds)
        {
            if (!ModelState.IsValid)
            {
                var dokumanTipleri = _dokumanTipiService.GetAllActive()
                    .OrderBy(dt => dt.TipAdi)
                    .ToList();
                ViewBag.DokumanTipleri = dokumanTipleri;
                var okullar = _okulService.GetAllWithIlce().Where(o => o.Durum).ToList();
                ViewBag.Okullar = okullar;
                return View(sablon);
            }

            // Kullanıcı ID'sini session'dan al
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                sablon.OlusturanKullaniciId = kullaniciId;
            }

            // Şablonu kaydet
            _sablonService.Add(sablon);
            
            // Okul ilişkilerini ayarla
            // Eğer seciliOkulIds null, boş veya 0 içeriyorsa global şablon (boş liste gönder)
            var finalOkulIds = new List<int>();
            if (seciliOkulIds != null && seciliOkulIds.Any() && !seciliOkulIds.Contains(0))
            {
                finalOkulIds = seciliOkulIds.Where(id => id > 0).ToList();
            }
            _sablonService.SetSablonOkullar(sablon.SablonId, finalOkulIds);
            
            TempData["SuccessMessage"] = "Şablon başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Şablon detayı ve düzenleme formu
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var sablon = _sablonService.GetByIdWithRelations(id);
            if (sablon == null)
            {
                TempData["ErrorMessage"] = "Şablon bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var dokumanTipleri = _dokumanTipiService.GetAllActive()
                .OrderBy(dt => dt.TipAdi)
                .ToList();
            ViewBag.DokumanTipleri = dokumanTipleri;
            
            // Tüm aktif okulları getir (Durum == true)
            var okullar = _okulService.GetAllWithIlce().Where(o => o.Durum).ToList();
            ViewBag.Okullar = okullar;
            
            // Şablonun atandığı okul ID'lerini getir
            var seciliOkulIds = _sablonService.GetSablonOkulIds(id);
            ViewBag.SeciliOkulIds = seciliOkulIds;

            // Okul bilgileri placeholder listesi (Summernote Editor dropdown için)
            ViewBag.OkulBilgileri = GetOkulBilgileriPlaceholderListesi();

            // Admin için seçili okulun iç/dış paydaşlarını al (placeholder seçildiğinde şablona eklenecek)
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int seciliOkulId = 0;
            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (!string.IsNullOrEmpty(seciliOkulIdStr) && int.TryParse(seciliOkulIdStr, out seciliOkulId) && seciliOkulId > 0)
                {
                    // İç Paydaşlar - Tablo formatında
                    var icPaydas = _icPaydasService.GetByOkulIdWithDetaylar(seciliOkulId);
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
                        ViewBag.SeciliOkulIcPaydaslar = icPaydasTablo;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIcPaydaslar = "";
                    }

                    // Dış Paydaşlar - Tablo formatında
                    var disPaydas = _disPaydasService.GetByOkulIdWithDetaylar(seciliOkulId);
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
                        ViewBag.SeciliOkulDisPaydaslar = disPaydasTablo;
                    }
                    else
                    {
                        ViewBag.SeciliOkulDisPaydaslar = "";
                    }

                    // İç ve Dış Hususlar İzleme - Tablo formatında
                    var izleme = _icDisHususIzlemeService.GetByOkulIdWithDetaylar(seciliOkulId);
                    if (izleme != null && izleme.OkulIcDisHususIzlemeDetaylar != null && izleme.OkulIcDisHususIzlemeDetaylar.Any())
                    {
                        var izlemeTablo = "<table class='table table-bordered table-striped'><thead><tr><th>Sıra</th><th>Paydaş Adı</th><th>Paydaş Tipi</th><th>İzleme Yöntemi</th><th>Gözden Geçirme Sıklığı</th><th>Sorumlu</th><th>İlgili Standartlar</th></tr></thead><tbody>";
                        var sira = 1;
                        foreach (var d in izleme.OkulIcDisHususIzlemeDetaylar.OrderBy(x => x.SiraNo))
                        {
                            izlemeTablo += $"<tr><td>{sira}</td><td>{d.PaydasAdi}</td><td>{d.PaydasTipi ?? "-"}</td><td>{d.IzlemeYontemi ?? "-"}</td><td>{d.GozdenGecirmeSikligi ?? "-"}</td><td>{d.Sorumlu ?? "-"}</td><td>{d.IlgiliStandartlar ?? "-"}</td></tr>";
                            sira++;
                        }
                        izlemeTablo += "</tbody></table>";
                        ViewBag.SeciliOkulIcDisHususIzleme = izlemeTablo;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIcDisHususIzleme = "";
                    }

                    // İç ve Dış Hususlar Değerlendirme - Tablo formatında
                    var degerlendirme = _icDisHususDegerlendirmeService.GetByOkulIdWithDetaylar(seciliOkulId);
                    if (degerlendirme != null && degerlendirme.OkulIcDisHususDegerlendirmeDetaylar != null && degerlendirme.OkulIcDisHususDegerlendirmeDetaylar.Any())
                    {
                        var degerlendirmeTablo = "<table class='table table-bordered table-striped'><thead><tr><th>Sıra</th><th>Paydaş Adı</th><th>Paydaş Tipi</th><th>Etkisi</th><th>Önem Derecesi</th><th>Risk/Fırsat</th><th>Alınacak Aksiyon</th><th>Sorumlu</th><th>İlgili Standart</th></tr></thead><tbody>";
                        var sira = 1;
                        foreach (var d in degerlendirme.OkulIcDisHususDegerlendirmeDetaylar.OrderBy(x => x.SiraNo))
                        {
                            degerlendirmeTablo += $"<tr><td>{sira}</td><td>{d.PaydasAdi}</td><td>{d.PaydasTipi ?? "-"}</td><td>{d.Etkisi ?? "-"}</td><td>{(d.OnemDerecesi.HasValue ? d.OnemDerecesi.Value.ToString() : "-")}</td><td>{d.RiskFirsat ?? "-"}</td><td>{d.AlinacakAksiyon ?? "-"}</td><td>{d.Sorumlu ?? "-"}</td><td>{d.IlgiliStandart ?? "-"}</td></tr>";
                            sira++;
                        }
                        degerlendirmeTablo += "</tbody></table>";
                        ViewBag.SeciliOkulIcDisHususDegerlendirme = degerlendirmeTablo;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIcDisHususDegerlendirme = "";
                    }

                    // İç Paydaş Anketi - Tablo formatında
                    var anketEdit = _icPaydasAnketService.GetByOkulIdWithSorular(seciliOkulId);
                    if (anketEdit != null && anketEdit.OkulIcPaydasAnketSorular != null && anketEdit.OkulIcPaydasAnketSorular.Any())
                    {
                        var anketTabloEdit = "<table class='table table-bordered table-striped' style='width:100%; border-collapse:collapse;'>" +
                            "<thead><tr style='background-color:#f8f9fa;'>" +
                            "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px;'>Soru Metni</th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>1<br/><small>Kesinlikle Katılmıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>2<br/><small>Katılmıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>3<br/><small>Kararsızım</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>4<br/><small>Katılıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>5<br/><small>Kesinlikle Katılıyorum</small></th>" +
                            "</tr></thead><tbody>";
                        
                        var siraEdit = 1;
                        foreach (var soru in anketEdit.OkulIcPaydasAnketSorular.OrderBy(x => x.SiraNo))
                        {
                            anketTabloEdit += "<tr>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{siraEdit}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(soru.SoruMetni ?? "")}</td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "</tr>";
                            siraEdit++;
                        }
                        anketTabloEdit += "</tbody></table>";
                        ViewBag.SeciliOkulIcPaydasAnket = anketTabloEdit;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIcPaydasAnket = "";
                    }

                    // Dış Paydaş Anketi - Tablo formatında
                    var disPaydasAnketEdit = _disPaydasAnketService.GetByOkulIdWithSorular(seciliOkulId);
                    if (disPaydasAnketEdit != null && disPaydasAnketEdit.OkulDisPaydasAnketSorular != null && disPaydasAnketEdit.OkulDisPaydasAnketSorular.Any())
                    {
                        var disPaydasAnketTabloEdit = "<table class='table table-bordered table-striped' style='width:100%; border-collapse:collapse;'>" +
                            "<thead><tr style='background-color:#f8f9fa;'>" +
                            "<th style='border:1px solid #dee2e6; padding:8px;'>Sıra</th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px;'>Soru Metni</th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>1<br/><small>Kesinlikle Katılmıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>2<br/><small>Katılmıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>3<br/><small>Kararsızım</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>4<br/><small>Katılıyorum</small></th>" +
                            "<th style='border:1px solid #dee2e6; padding:8px; text-align:center;'>5<br/><small>Kesinlikle Katılıyorum</small></th>" +
                            "</tr></thead><tbody>";
                        
                        var siraDisEdit = 1;
                        foreach (var soru in disPaydasAnketEdit.OkulDisPaydasAnketSorular.OrderBy(x => x.SiraNo))
                        {
                            disPaydasAnketTabloEdit += "<tr>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{siraDisEdit}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(soru.SoruMetni ?? "")}</td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "<td style='border:1px solid #dee2e6; padding:8px; text-align:center; vertical-align:middle;'><div style='font-size:20px; line-height:1;'>○</div></td>" +
                                "</tr>";
                            siraDisEdit++;
                        }
                        disPaydasAnketTabloEdit += "</tbody></table>";
                        ViewBag.SeciliOkulDisPaydasAnket = disPaydasAnketTabloEdit;
                    }
                    else
                    {
                        ViewBag.SeciliOkulDisPaydasAnket = "";
                    }

                    // İlgili Taraf Analizi - Tablo formatında
                    var ilgiliTarafAnaliziEdit = _ilgiliTarafAnaliziService.GetByOkulIdWithDetaylar(seciliOkulId);
                    if (ilgiliTarafAnaliziEdit != null && ilgiliTarafAnaliziEdit.OkulIlgiliTarafAnaliziDetaylar != null && ilgiliTarafAnaliziEdit.OkulIlgiliTarafAnaliziDetaylar.Any())
                    {
                        var ilgiliTarafAnaliziTabloEdit = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                        
                        var siraIlgiliEdit = 1;
                        foreach (var d in ilgiliTarafAnaliziEdit.OkulIlgiliTarafAnaliziDetaylar.OrderBy(x => x.SiraNo))
                        {
                            ilgiliTarafAnaliziTabloEdit += "<tr>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{siraIlgiliEdit}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IlgiliTaraf ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Beklentiler ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Etkisi ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeYontemi ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Siklik ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Sorumlu ?? "")}</td>" +
                                $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IlgiliStandartlar ?? "")}</td>" +
                                "</tr>";
                            siraIlgiliEdit++;
                        }
                        ilgiliTarafAnaliziTabloEdit += "</tbody></table>";
                        ViewBag.SeciliOkulIlgiliTarafAnalizi = ilgiliTarafAnaliziTabloEdit;
                    }
                    else
                    {
                        ViewBag.SeciliOkulIlgiliTarafAnalizi = "";
                    }
                }

                // Risk Değerlendirme
                var riskDegerlendirmeEdit = _riskDegerlendirmeService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (riskDegerlendirmeEdit != null && riskDegerlendirmeEdit.OkulRiskDegerlendirmeDetaylar != null && riskDegerlendirmeEdit.OkulRiskDegerlendirmeDetaylar.Any())
                {
                    var riskDegerlendirmeTabloEdit = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in riskDegerlendirmeEdit.OkulRiskDegerlendirmeDetaylar.OrderBy(x => x.RiskNo))
                    {
                        string rowStyle = "";
                        if (d.RiskPuani > 15)
                            rowStyle = "background-color:#ffcccc;"; // Kırmızı
                        else if (d.RiskPuani >= 6)
                            rowStyle = "background-color:#fff4cc;"; // Sarı
                        else
                            rowStyle = "background-color:#ccffcc;"; // Yeşil

                        riskDegerlendirmeTabloEdit += $"<tr style='{rowStyle}'>" +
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
                    riskDegerlendirmeTabloEdit += "</tbody></table>";
                    ViewBag.SeciliOkulRiskDegerlendirme = riskDegerlendirmeTabloEdit;
                }
                else
                {
                    ViewBag.SeciliOkulRiskDegerlendirme = "";
                }

                // Değişiklik Değerlendirme
                var degisiklikDegerlendirmeEdit = _degisiklikDegerlendirmeService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (degisiklikDegerlendirmeEdit != null && degisiklikDegerlendirmeEdit.OkulDegisiklikDegerlendirmeDetaylar != null && degisiklikDegerlendirmeEdit.OkulDegisiklikDegerlendirmeDetaylar.Any())
                {
                    var degisiklikDegerlendirmeTabloEdit = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Talep Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Değerlendirme Kriterleri</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Risk/Fırsat Analizi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Onay Durumu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu Kişi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Uygulama Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İzleme Sonucu</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in degisiklikDegerlendirmeEdit.OkulDegisiklikDegerlendirmeDetaylar.OrderBy(x => x.TalepTarihi))
                    {
                        degisiklikDegerlendirmeTabloEdit += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{d.TalepTarihi:dd.MM.yyyy}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.DegerlendirmeKriterleri ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.RiskFirsatAnalizi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.OnayDurumu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.SorumluKisi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.UygulamaTarihi.HasValue ? d.UygulamaTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeSonucu ?? "")}</td>" +
                            "</tr>";
                    }
                    degisiklikDegerlendirmeTabloEdit += "</tbody></table>";
                    ViewBag.SeciliOkulDegisiklikDegerlendirme = degisiklikDegerlendirmeTabloEdit;
                }
                else
                {
                    ViewBag.SeciliOkulDegisiklikDegerlendirme = "";
                }

                // Kaynak Planlama
                var kaynakPlanlamaEdit = _kaynakPlanlamaService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (kaynakPlanlamaEdit != null && kaynakPlanlamaEdit.OkulKaynakPlanlamaDetaylar != null && kaynakPlanlamaEdit.OkulKaynakPlanlamaDetaylar.Any())
                {
                    var kaynakPlanlamaTabloEdit = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
                        "<thead><tr style='background-color:#f8f9fa;'>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Kaynak Türü</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İhtiyaç Tanımı</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Sorumlu</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Başlangıç Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Bitiş Tarihi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>İzleme Yöntemi</th>" +
                        "<th style='border:1px solid #dee2e6; padding:8px;'>Durum</th>" +
                        "</tr></thead><tbody>";
                    
                    foreach (var d in kaynakPlanlamaEdit.OkulKaynakPlanlamaDetaylar.OrderBy(x => x.OkulKaynakPlanlamaDetayId))
                    {
                        kaynakPlanlamaTabloEdit += "<tr>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.KaynakTuru ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IhtiyacTanimi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Sorumlu ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.BaslangicTarihi.HasValue ? d.BaslangicTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{(d.BitisTarihi.HasValue ? d.BitisTarihi.Value.ToString("dd.MM.yyyy") : "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.IzlemeYontemi ?? "")}</td>" +
                            $"<td style='border:1px solid #dee2e6; padding:8px;'>{System.Net.WebUtility.HtmlEncode(d.Durum ?? "")}</td>" +
                            "</tr>";
                    }
                    kaynakPlanlamaTabloEdit += "</tbody></table>";
                    ViewBag.SeciliOkulKaynakPlanlama = kaynakPlanlamaTabloEdit;
                }
                else
                {
                    ViewBag.SeciliOkulKaynakPlanlama = "";
                }

                // Ekipman Envanteri
                var ekipmanEnvanteriEdit = _ekipmanEnvanteriService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (ekipmanEnvanteriEdit != null && ekipmanEnvanteriEdit.OkulEkipmanEnvanteriDetaylar != null && ekipmanEnvanteriEdit.OkulEkipmanEnvanteriDetaylar.Any())
                {
                    var ekipmanEnvanteriTabloEdit = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in ekipmanEnvanteriEdit.OkulEkipmanEnvanteriDetaylar.OrderBy(x => x.OkulEkipmanEnvanteriDetayId))
                    {
                        ekipmanEnvanteriTabloEdit += "<tr>" +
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
                    ekipmanEnvanteriTabloEdit += "</tbody></table>";
                    ViewBag.SeciliOkulEkipmanEnvanteri = ekipmanEnvanteriTabloEdit;
                }
                else
                {
                    ViewBag.SeciliOkulEkipmanEnvanteri = "";
                }
            }

            // Eğitim İhtiyaç
            try
            {
                var egitimIhtiyacEdit = _egitimIhtiyacService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (egitimIhtiyacEdit != null && egitimIhtiyacEdit.OkulEgitimIhtiyacDetaylar != null && egitimIhtiyacEdit.OkulEgitimIhtiyacDetaylar.Any())
                {
                    var egitimIhtiyacTabloEdit = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in egitimIhtiyacEdit.OkulEgitimIhtiyacDetaylar.OrderBy(x => x.OkulEgitimIhtiyacDetayId))
                    {
                        egitimIhtiyacTabloEdit += "<tr>" +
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
                    egitimIhtiyacTabloEdit += "</tbody></table>";
                    ViewBag.SeciliOkulEgitimIhtiyac = egitimIhtiyacTabloEdit;
                }
                else
                {
                    ViewBag.SeciliOkulEgitimIhtiyac = "";
                }
            }
            catch (Exception)
            {
                ViewBag.SeciliOkulEgitimIhtiyac = "";
            }

            // Doküman ve Kayıt Listesi
            try
            {
                var dokumanKayitListesiEdit = _dokumanKayitListesiService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (dokumanKayitListesiEdit != null && dokumanKayitListesiEdit.OkulDokumanKayitListesiDetaylar != null && dokumanKayitListesiEdit.OkulDokumanKayitListesiDetaylar.Any())
                {
                    var dokumanKayitListesiTabloEdit = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in dokumanKayitListesiEdit.OkulDokumanKayitListesiDetaylar.OrderBy(x => x.OkulDokumanKayitListesiDetayId))
                    {
                        dokumanKayitListesiTabloEdit += "<tr>" +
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
                    dokumanKayitListesiTabloEdit += "</tbody></table>";
                    ViewBag.SeciliOkulDokumanKayitListesi = dokumanKayitListesiTabloEdit;
                }
                else
                {
                    ViewBag.SeciliOkulDokumanKayitListesi = "";
                }
            }
            catch (Exception)
            {
                ViewBag.SeciliOkulDokumanKayitListesi = "";
            }

            // Uygunsuzluk
            try
            {
                var uygunsuzlukEdit = _uygunsuzlukService?.GetByOkulIdWithDetaylar(seciliOkulId);
                if (uygunsuzlukEdit != null && uygunsuzlukEdit.OkulUygunsuzlukDetaylar != null && uygunsuzlukEdit.OkulUygunsuzlukDetaylar.Any())
                {
                    var uygunsuzlukTabloEdit = "<table class='table table-bordered table-sm' style='width:100%; border-collapse:collapse;'>" +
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
                    
                    foreach (var d in uygunsuzlukEdit.OkulUygunsuzlukDetaylar.OrderBy(x => x.OkulUygunsuzlukDetayId))
                    {
                        uygunsuzlukTabloEdit += "<tr>" +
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
                    uygunsuzlukTabloEdit += "</tbody></table>";
                    ViewBag.SeciliOkulUygunsuzluk = uygunsuzlukTabloEdit;
                }
                else
                {
                    ViewBag.SeciliOkulUygunsuzluk = "";
                }
            }
            catch (Exception)
            {
                ViewBag.SeciliOkulUygunsuzluk = "";
            }

            return View(sablon);
        }

        /// <summary>
        /// Şablon güncelleme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DokumanSablon sablon, List<int>? seciliOkulIds)
        {
            var mevcutSablon = _sablonService.GetById(sablon.SablonId);
            if (mevcutSablon == null)
            {
                TempData["ErrorMessage"] = "Şablon bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                var dokumanTipleri = _dokumanTipiService.GetAllActive()
                    .OrderBy(dt => dt.TipAdi)
                    .ToList();
                ViewBag.DokumanTipleri = dokumanTipleri;
                var okullar = _okulService.GetAllWithIlce().Where(o => o.Durum).ToList();
                ViewBag.Okullar = okullar;
                var seciliOkulIdsView = _sablonService.GetSablonOkulIds(sablon.SablonId);
                ViewBag.SeciliOkulIds = seciliOkulIdsView;
                return View(sablon);
            }

            // Mevcut track edilmiş entity'yi güncelle
            mevcutSablon.SablonAdi = sablon.SablonAdi;
            mevcutSablon.Aciklama = sablon.Aciklama;
            mevcutSablon.DokumanTipiId = sablon.DokumanTipiId;
            mevcutSablon.Icerik = sablon.Icerik;
            mevcutSablon.VarsayilanDokumanNo = sablon.VarsayilanDokumanNo;
            mevcutSablon.VarsayilanYayinNo = sablon.VarsayilanYayinNo;
            mevcutSablon.VarsayilanKurumKodu = sablon.VarsayilanKurumKodu;
            mevcutSablon.AktifMi = sablon.AktifMi;

            _sablonService.Update(mevcutSablon);
            
            // Okul ilişkilerini güncelle
            // Eğer seciliOkulIds null, boş veya 0 içeriyorsa global şablon (boş liste gönder)
            var finalOkulIds = new List<int>();
            if (seciliOkulIds != null && seciliOkulIds.Any() && !seciliOkulIds.Contains(0))
            {
                finalOkulIds = seciliOkulIds.Where(id => id > 0).ToList();
            }
            _sablonService.SetSablonOkullar(sablon.SablonId, finalOkulIds);
            
            TempData["SuccessMessage"] = "Şablon başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Şablon silme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var sablon = _sablonService.GetById(id);
            if (sablon == null)
            {
                TempData["ErrorMessage"] = "Şablon bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            _sablonService.Delete(sablon);
            TempData["SuccessMessage"] = "Şablon başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}

