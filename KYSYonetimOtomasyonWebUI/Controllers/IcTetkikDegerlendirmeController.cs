using KYSYonetim.DtoLayer.Dtos.Dokuman;
using KYSYonetim.DtoLayer.Dtos.DokumanDegerlendirme;
using KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisiAtama;
using KYSYonetim.DtoLayer.Dtos.Okul;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class IcTetkikDegerlendirmeController : BaseController
    {
        private readonly IIcTetkikGorevlisiService _gorevlisiService;
        private readonly IIcTetkikGorevlisiAtamaService _atamaService;
        private readonly IOkulService _okulService;
        private readonly IBasvuruService _basvuruService;
        private readonly IDokumanService _dokumanService;
        private readonly IDokumanDegerlendirmeService _degerlendirmeService;

        public IcTetkikDegerlendirmeController(
            IIcTetkikGorevlisiService gorevlisiService,
            IIcTetkikGorevlisiAtamaService atamaService,
            IOkulService okulService,
            IBasvuruService basvuruService,
            IDokumanService dokumanService,
            IDokumanDegerlendirmeService degerlendirmeService)
        {
            _gorevlisiService = gorevlisiService;
            _atamaService = atamaService;
            _okulService = okulService;
            _basvuruService = basvuruService;
            _dokumanService = dokumanService;
            _degerlendirmeService = degerlendirmeService;
        }

        public IActionResult Index()
        {
            // Sadece İç Tetkik Görevlisi erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.IcTetkikGorevlisi)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            if (string.IsNullOrEmpty(icTetkikGorevlisiIdStr) || !int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bilgisi bulunamadı.";
                return RedirectToAction("Login", "Auth");
            }

            // Aktif atamaları getir
            var atamalar = _atamaService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .Where(a => a.Durum == "Aktif")
                .OrderByDescending(a => a.AtamaTarihi)
                .ToList();

            // Her okul için doküman istatistiklerini hesapla
            var okulIstatistikleri = new Dictionary<int, (int toplamDokuman, int degerlendirilenDokuman, int bekleyenDokuman, bool yeniAtama)>();
            
            foreach (var atama in atamalar)
            {
                // Okulun tüm dokümanlarını getir (Taslak hariç - sadece gönderilmiş olanlar)
                var tumDokumanlar = _dokumanService.GetAll()
                    .Where(d => d.OkulId == atama.OkulId && !d.SilindiMi)
                    .ToList();

                // İç Tetkik Görevlisi'ne gönderilmiş veya değerlendirilmiş dokümanlar
                var degerlendirilebilirDokumanlar = new List<Dokuman>();
                foreach (var dokuman in tumDokumanlar)
                {
                    var degerlendirme = _degerlendirmeService.GetByDokumanIdAndGorevlisiId(dokuman.DokumanId, icTetkikGorevlisiId);
                    if (dokuman.Durum == "IcTetkikBekliyor" || degerlendirme != null)
                    {
                        degerlendirilebilirDokumanlar.Add(dokuman);
                    }
                }

                var toplamDokuman = degerlendirilebilirDokumanlar.Count;
                var degerlendirilenDokuman = degerlendirilebilirDokumanlar.Count(d => 
                {
                    var degerlendirme = _degerlendirmeService.GetByDokumanIdAndGorevlisiId(d.DokumanId, icTetkikGorevlisiId);
                    return degerlendirme != null && (degerlendirme.Durum == "Onaylandi" || degerlendirme.Durum == "Reddedildi" || degerlendirme.Durum == "DuzeltmeGerekli");
                });
                var bekleyenDokuman = degerlendirilebilirDokumanlar.Count(d => 
                {
                    var degerlendirme = _degerlendirmeService.GetByDokumanIdAndGorevlisiId(d.DokumanId, icTetkikGorevlisiId);
                    return degerlendirme == null || degerlendirme.Durum == "Beklemede" || degerlendirme.Durum == "İncelendi";
                });
                
                // Yeni atama kontrolü (son 7 gün içinde atanmışsa)
                var yeniAtama = (DateTime.Now - atama.AtamaTarihi).TotalDays <= 7;

                okulIstatistikleri[atama.OkulId] = (toplamDokuman, degerlendirilenDokuman, bekleyenDokuman, yeniAtama);
            }

            ViewBag.OkulIstatistikleri = okulIstatistikleri;

            // Dashboard İstatistikleri
            var toplamOkul = atamalar.Count;
            var toplamBekleyenDokuman = okulIstatistikleri.Values.Sum(s => s.bekleyenDokuman);
            var toplamTamamlananDokuman = okulIstatistikleri.Values.Sum(s => s.degerlendirilenDokuman);
            
            // Bu ay yapılan değerlendirmeler
            var buAyBaslangic = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var buAyDegerlendirmeler = _degerlendirmeService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .Where(d => d.GuncellemeTarihi.HasValue && 
                           d.GuncellemeTarihi.Value >= buAyBaslangic)
                .Count();

            ViewBag.ToplamOkul = toplamOkul;
            ViewBag.BekleyenDegerlendirme = toplamBekleyenDokuman;
            ViewBag.TamamlananDegerlendirme = toplamTamamlananDokuman;
            ViewBag.BuAyDegerlendirme = buAyDegerlendirmeler;

            var atamaDtos = atamalar.Select(a => new IcTetkikGorevlisiAtamaGetDto
            {
                AtamaId = a.AtamaId,
                OkulId = a.OkulId,
                OkulAdi = a.Okul?.OkulAdi,
                KurumKodu = a.Okul?.KurumKodu,
                IlceAdi = a.Okul?.Ilce?.IlceAdi,
                IcTetkikGorevlisiId = a.IcTetkikGorevlisiId,
                GorevlisiAdi = a.IcTetkikGorevlisi?.Ad,
                GorevlisiSoyadi = a.IcTetkikGorevlisi?.Soyad,
                AtamaTarihi = a.AtamaTarihi,
                BitisTarihi = a.BitisTarihi,
                Durum = a.Durum ?? string.Empty,
                Aciklama = a.Aciklama,
                AtayanKullaniciId = a.AtayanKullaniciId,
                OlusturmaTarihi = a.OlusturmaTarihi,
                GuncellemeTarihi = a.GuncellemeTarihi
            }).ToList();
            return View(atamaDtos);
        }

        [HttpGet]
        public IActionResult OkulDetay(int okulId)
        {
            // Sadece İç Tetkik Görevlisi erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.IcTetkikGorevlisi)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            if (string.IsNullOrEmpty(icTetkikGorevlisiIdStr) || !int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bilgisi bulunamadı.";
                return RedirectToAction("Login", "Auth");
            }

            // Atama kontrolü - Bu görevli bu okula atanmış mı?
            var atama = _atamaService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .FirstOrDefault(a => a.OkulId == okulId && a.Durum == "Aktif");

            if (atama == null)
            {
                TempData["ErrorMessage"] = "Bu okula atamanız bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            var okul = _okulService.GetById(okulId);
            if (okul == null)
            {
                TempData["ErrorMessage"] = "Okul bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Okulun başvurusunu getir
            var basvuru = _basvuruService.GetAll()
                .FirstOrDefault(b => b.OkulId == okulId);

            ViewBag.Basvuru = basvuru;
            ViewBag.Atama = atama;

            var okulDto = new OkulGetDto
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
            };
            return View(okulDto);
        }

        [HttpGet]
        public IActionResult DokumanListesi(int okulId, string? durum = null, int? madde = null, string? arama = null, string? siralama = null)
        {
            // Sadece İç Tetkik Görevlisi erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.IcTetkikGorevlisi)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            if (string.IsNullOrEmpty(icTetkikGorevlisiIdStr) || !int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bilgisi bulunamadı.";
                return RedirectToAction("Login", "Auth");
            }

            // Atama kontrolü
            var atama = _atamaService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .FirstOrDefault(a => a.OkulId == okulId && a.Durum == "Aktif");

            if (atama == null)
            {
                TempData["ErrorMessage"] = "Bu okula atamanız bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            // Okulun dokümanlarını getir
            // İç Tetkik Görevlisi sadece kendisine gönderilmiş veya daha önce değerlendirilmiş dokümanları görmeli
            // Taslak durumundaki dokümanlar sadece okul yetkilisinde görünmeli
            var tumDokumanlar = _dokumanService.GetAll()
                .Where(d => d.OkulId == okulId && !d.SilindiMi)
                .ToList();

            // Filtreleme: Sadece IcTetkikBekliyor durumundaki veya daha önce değerlendirilmiş dokümanlar
            var dokumanlar = new List<Dokuman>();
            foreach (var dokuman in tumDokumanlar)
            {
                // Değerlendirme kaydını kontrol et
                var degerlendirme = _degerlendirmeService.GetByDokumanIdAndGorevlisiId(dokuman.DokumanId, icTetkikGorevlisiId);
                
                // Eğer doküman IcTetkikBekliyor durumundaysa VEYA daha önce değerlendirilmişse göster
                // Taslak durumundaki dokümanlar filtrelenir (sadece okul yetkilisinde görünür)
                if (dokuman.Durum == "IcTetkikBekliyor" || degerlendirme != null)
                {
                    dokumanlar.Add(dokuman);
                    ViewData[$"Degerlendirme_{dokuman.DokumanId}"] = degerlendirme;
                }
            }

            // Filtreleme: Arama
            if (!string.IsNullOrWhiteSpace(arama))
            {
                dokumanlar = dokumanlar.Where(d =>
                    (d.DokumanAdi != null && d.DokumanAdi.Contains(arama, StringComparison.OrdinalIgnoreCase)) ||
                    (d.DokumanNo != null && d.DokumanNo.Contains(arama, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            // Filtreleme: Değerlendirme Durumu
            if (!string.IsNullOrWhiteSpace(durum))
            {
                var filtrelenmisDokumanlar = new List<Dokuman>();
                foreach (var dokuman in dokumanlar)
                {
                    var degerlendirme = _degerlendirmeService.GetByDokumanIdAndGorevlisiId(dokuman.DokumanId, icTetkikGorevlisiId);
                    if (durum == "Beklemede" && (degerlendirme == null || degerlendirme.Durum == "Beklemede"))
                    {
                        filtrelenmisDokumanlar.Add(dokuman);
                    }
                    else if (durum == "Onaylandi" && degerlendirme != null && degerlendirme.Durum == "Onaylandi")
                    {
                        filtrelenmisDokumanlar.Add(dokuman);
                    }
                    else if (durum == "Reddedildi" && degerlendirme != null && degerlendirme.Durum == "Reddedildi")
                    {
                        filtrelenmisDokumanlar.Add(dokuman);
                    }
                    else if (durum == "DuzeltmeGerekli" && degerlendirme != null && degerlendirme.Durum == "DuzeltmeGerekli")
                    {
                        filtrelenmisDokumanlar.Add(dokuman);
                    }
                    else if (durum == "Incelendi" && degerlendirme != null && degerlendirme.Durum == "İncelendi")
                    {
                        filtrelenmisDokumanlar.Add(dokuman);
                    }
                }
                dokumanlar = filtrelenmisDokumanlar;
            }

            // Sıralama
            if (!string.IsNullOrWhiteSpace(siralama))
            {
                switch (siralama)
                {
                    case "tarih_azalan":
                        dokumanlar = dokumanlar.OrderByDescending(d => d.OlusturmaTarihi).ToList();
                        break;
                    case "tarih_artan":
                        dokumanlar = dokumanlar.OrderBy(d => d.OlusturmaTarihi).ToList();
                        break;
                    case "ad_artan":
                        dokumanlar = dokumanlar.OrderBy(d => d.DokumanAdi).ToList();
                        break;
                    case "ad_azalan":
                        dokumanlar = dokumanlar.OrderByDescending(d => d.DokumanAdi).ToList();
                        break;
                    default:
                        dokumanlar = dokumanlar.OrderBy(d => d.DokumanTipiId).ThenBy(d => d.DokumanAdi).ToList();
                        break;
                }
            }

            // Madde numarasına göre gruplandırma
            var dokumanlarGrup = new Dictionary<int, List<Dokuman>>();
            var digerDokumanlar = new List<Dokuman>();

            foreach (var dokuman in dokumanlar)
            {
                int? maddeNo = null;
                
                // Doküman tipi adından madde numarasını çıkar
                if (dokuman.DokumanTipi != null && !string.IsNullOrEmpty(dokuman.DokumanTipi.TipAdi))
                {
                    var tipAdi = dokuman.DokumanTipi.TipAdi;
                    
                    // Pattern 1: "-XX-" formatı (örn: "P-04-07")
                    var match = System.Text.RegularExpressions.Regex.Match(tipAdi, @"-(\d{2})-");
                    if (match.Success && int.TryParse(match.Groups[1].Value, out int parsedMadde))
                    {
                        maddeNo = parsedMadde;
                    }
                    else
                    {
                        // Pattern 2: "^XX-" formatı (örn: "04-...")
                        var baslangicMatch = System.Text.RegularExpressions.Regex.Match(tipAdi, @"^(\d{2})-");
                        if (baslangicMatch.Success && int.TryParse(baslangicMatch.Groups[1].Value, out int parsedMadde2))
                        {
                            maddeNo = parsedMadde2;
                        }
                    }
                }

                // Madde filtresi
                if (madde.HasValue)
                {
                    if (maddeNo.HasValue && maddeNo.Value == madde.Value)
                    {
                        if (!dokumanlarGrup.ContainsKey(maddeNo.Value))
                        {
                            dokumanlarGrup[maddeNo.Value] = new List<Dokuman>();
                        }
                        dokumanlarGrup[maddeNo.Value].Add(dokuman);
                    }
                }
                else
                {
                    if (maddeNo.HasValue)
                    {
                        if (!dokumanlarGrup.ContainsKey(maddeNo.Value))
                        {
                            dokumanlarGrup[maddeNo.Value] = new List<Dokuman>();
                        }
                        dokumanlarGrup[maddeNo.Value].Add(dokuman);
                    }
                    else
                    {
                        digerDokumanlar.Add(dokuman);
                    }
                }
            }

            // Her grup içinde sıralama
            foreach (var grup in dokumanlarGrup.Values)
            {
                grup.Sort((a, b) => 
                {
                    int tipCompare = a.DokumanTipiId.CompareTo(b.DokumanTipiId);
                    return tipCompare != 0 ? tipCompare : string.Compare(a.DokumanAdi, b.DokumanAdi);
                });
            }
            digerDokumanlar.Sort((a, b) => 
            {
                int tipCompare = a.DokumanTipiId.CompareTo(b.DokumanTipiId);
                return tipCompare != 0 ? tipCompare : string.Compare(a.DokumanAdi, b.DokumanAdi);
            });

            var dokumanlarGrupDto = dokumanlarGrup.ToDictionary(kv => kv.Key, kv => kv.Value.Select(MapToDokumanGetDto).ToList());
            var digerDokumanlarDto = digerDokumanlar.Select(MapToDokumanGetDto).ToList();
            var dokumanDtoList = dokumanlar.Select(MapToDokumanGetDto).ToList();

            ViewBag.DokumanlarGrup = dokumanlarGrupDto;
            ViewBag.DigerDokumanlar = digerDokumanlarDto;
            ViewBag.OkulId = okulId;
            ViewBag.Okul = _okulService.GetById(okulId);
            ViewBag.Durum = durum;
            ViewBag.Madde = madde;
            ViewBag.Arama = arama;
            ViewBag.Siralama = siralama;

            return View(dokumanDtoList);
        }

        [HttpGet]
        public IActionResult DokumanDegerlendir(int dokumanId)
        {
            // Sadece İç Tetkik Görevlisi erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.IcTetkikGorevlisi)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            if (string.IsNullOrEmpty(icTetkikGorevlisiIdStr) || !int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bilgisi bulunamadı.";
                return RedirectToAction("Login", "Auth");
            }

            var dokuman = _dokumanService.GetById(dokumanId);
            if (dokuman == null)
            {
                TempData["ErrorMessage"] = "Doküman bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Atama kontrolü
            var atama = _atamaService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .FirstOrDefault(a => a.OkulId == dokuman.OkulId && a.Durum == "Aktif");

            if (atama == null)
            {
                TempData["ErrorMessage"] = "Bu okula atamanız bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            // Mevcut değerlendirmeyi getir veya yeni oluştur
            var degerlendirme = _degerlendirmeService.GetByDokumanIdAndGorevlisiId(dokumanId, icTetkikGorevlisiId);
            if (degerlendirme == null)
            {
                degerlendirme = new DokumanDegerlendirme
                {
                    DokumanId = dokumanId,
                    IcTetkikGorevlisiId = icTetkikGorevlisiId,
                    Durum = "Beklemede"
                };
            }

            ViewBag.Dokuman = dokuman;
            ViewBag.Okul = _okulService.GetById(dokuman.OkulId);

            var degerlendirmeDto = new DokumanDegerlendirmeGetDto
            {
                DegerlendirmeId = degerlendirme.DegerlendirmeId,
                DokumanId = degerlendirme.DokumanId,
                DokumanAdi = dokuman.DokumanAdi,
                IcTetkikGorevlisiId = degerlendirme.IcTetkikGorevlisiId,
                GorevlisiAdi = degerlendirme.IcTetkikGorevlisi?.Ad,
                GorevlisiSoyadi = degerlendirme.IcTetkikGorevlisi?.Soyad,
                Durum = degerlendirme.Durum ?? "Beklemede",
                Notlar = degerlendirme.Notlar,
                DuzeltmeNotlari = degerlendirme.DuzeltmeNotlari,
                IncelemeTarihi = degerlendirme.IncelemeTarihi,
                OnayTarihi = degerlendirme.OnayTarihi,
                RedTarihi = degerlendirme.RedTarihi,
                OlusturmaTarihi = degerlendirme.OlusturmaTarihi,
                GuncellemeTarihi = degerlendirme.GuncellemeTarihi
            };
            return View(degerlendirmeDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DokumanDegerlendir(DokumanDegerlendirme degerlendirme)
        {
            // Sadece İç Tetkik Görevlisi erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.IcTetkikGorevlisi)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            if (string.IsNullOrEmpty(icTetkikGorevlisiIdStr) || !int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bilgisi bulunamadı.";
                return RedirectToAction("Login", "Auth");
            }

            var dokuman = _dokumanService.GetById(degerlendirme.DokumanId);
            if (dokuman == null)
            {
                TempData["ErrorMessage"] = "Doküman bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Atama kontrolü
            var atama = _atamaService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .FirstOrDefault(a => a.OkulId == dokuman.OkulId && a.Durum == "Aktif");

            if (atama == null)
            {
                TempData["ErrorMessage"] = "Bu okula atamanız bulunmamaktadır.";
                return RedirectToAction(nameof(Index));
            }

            // Mevcut değerlendirmeyi kontrol et
            var mevcutDegerlendirme = _degerlendirmeService.GetByDokumanIdAndGorevlisiId(degerlendirme.DokumanId, icTetkikGorevlisiId);

            if (mevcutDegerlendirme == null)
            {
                // Yeni değerlendirme
                degerlendirme.IcTetkikGorevlisiId = icTetkikGorevlisiId;
                
                // Durum'a göre tarihleri set et
                if (degerlendirme.Durum == "İncelendi")
                {
                    degerlendirme.IncelemeTarihi = DateTime.Now;
                }
                else if (degerlendirme.Durum == "Onaylandi")
                {
                    degerlendirme.OnayTarihi = DateTime.Now;
                    degerlendirme.IncelemeTarihi = DateTime.Now;
                    
                    // HİBRİT SİSTEM: İç Tetkik Görevlisi onayladığında direkt "Onaylandi" durumuna geçir (Admin bypass)
                    // NOT: Bu sistem geri alınabilir. Eğer sorun olursa bu bölümü kaldırabiliriz.
                    if (dokuman.Durum == "IcTetkikBekliyor" || dokuman.Durum == "Taslak")
                    {
                        dokuman.Durum = "Onaylandi";
                        dokuman.OnayTarihi = DateTime.Now;
                        _dokumanService.Update(dokuman);
                    }
                }
                else if (degerlendirme.Durum == "Reddedildi" || degerlendirme.Durum == "DuzeltmeGerekiyor")
                {
                    degerlendirme.RedTarihi = DateTime.Now;
                    degerlendirme.IncelemeTarihi = DateTime.Now;
                    // İç Tetkik Görevlisi ret etti veya düzeltme gerekiyor dedi → Doküman durumunu "Taslak"a çevir
                    dokuman.Durum = "Taslak";
                    _dokumanService.Update(dokuman);
                }

                _degerlendirmeService.Add(degerlendirme);
                TempData["SuccessMessage"] = "Değerlendirme başarıyla kaydedildi.";
            }
            else
            {
                // Mevcut değerlendirmeyi güncelle
                var eskiDurum = mevcutDegerlendirme.Durum;
                mevcutDegerlendirme.Durum = degerlendirme.Durum;
                mevcutDegerlendirme.Notlar = degerlendirme.Notlar;
                mevcutDegerlendirme.DuzeltmeNotlari = degerlendirme.DuzeltmeNotlari;

                // Durum'a göre tarihleri set et
                if (degerlendirme.Durum == "İncelendi" && !mevcutDegerlendirme.IncelemeTarihi.HasValue)
                {
                    mevcutDegerlendirme.IncelemeTarihi = DateTime.Now;
                }
                else if (degerlendirme.Durum == "Onaylandi")
                {
                    if (!mevcutDegerlendirme.OnayTarihi.HasValue)
                    {
                        mevcutDegerlendirme.OnayTarihi = DateTime.Now;
                    }
                    if (!mevcutDegerlendirme.IncelemeTarihi.HasValue)
                    {
                        mevcutDegerlendirme.IncelemeTarihi = DateTime.Now;
                    }
                    mevcutDegerlendirme.RedTarihi = null; // Onaylandıysa red tarihini temizle
                    
                    // HİBRİT SİSTEM: İç Tetkik Görevlisi onayladığında direkt "Onaylandi" durumuna geçir (Admin bypass)
                    // NOT: Bu sistem geri alınabilir. Eğer sorun olursa bu bölümü kaldırabiliriz.
                    if (dokuman.Durum == "IcTetkikBekliyor" || dokuman.Durum == "Taslak")
                    {
                        dokuman.Durum = "Onaylandi";
                        dokuman.OnayTarihi = DateTime.Now;
                        _dokumanService.Update(dokuman);
                    }
                }
                else if (degerlendirme.Durum == "Reddedildi" || degerlendirme.Durum == "DuzeltmeGerekiyor")
                {
                    if (!mevcutDegerlendirme.RedTarihi.HasValue)
                    {
                        mevcutDegerlendirme.RedTarihi = DateTime.Now;
                    }
                    if (!mevcutDegerlendirme.IncelemeTarihi.HasValue)
                    {
                        mevcutDegerlendirme.IncelemeTarihi = DateTime.Now;
                    }
                    mevcutDegerlendirme.OnayTarihi = null; // Reddedildiyse onay tarihini temizle
                    
                    // İç Tetkik Görevlisi ret etti veya düzeltme gerekiyor dedi → Doküman durumunu "Taslak"a çevir
                    // Sadece durum değiştiyse güncelle (eski durum "Reddedildi" veya "DuzeltmeGerekiyor" değilse)
                    if (eskiDurum != "Reddedildi" && eskiDurum != "DuzeltmeGerekiyor")
                    {
                        dokuman.Durum = "Taslak";
                        _dokumanService.Update(dokuman);
                    }
                }

                mevcutDegerlendirme.GuncellemeTarihi = DateTime.Now;
                _degerlendirmeService.Update(mevcutDegerlendirme);
                TempData["SuccessMessage"] = "Değerlendirme başarıyla güncellendi.";
            }

            return RedirectToAction(nameof(DokumanListesi), new { okulId = dokuman.OkulId });
        }

        /// <summary>
        /// Değerlendirme Geçmişi
        /// </summary>
        [HttpGet]
        public IActionResult DegerlendirmeGecmisi(int? okulId = null, string? durum = null, DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null, int page = 1, int pageSize = 20)
        {
            // Sadece İç Tetkik Görevlisi erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.IcTetkikGorevlisi)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            if (string.IsNullOrEmpty(icTetkikGorevlisiIdStr) || !int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bilgisi bulunamadı.";
                return RedirectToAction("Login", "Auth");
            }

            // Tüm değerlendirmeleri getir
            var tumDegerlendirmeler = _degerlendirmeService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .OrderByDescending(d => d.GuncellemeTarihi ?? d.OlusturmaTarihi)
                .ToList();

            // Okul filtresi
            if (okulId.HasValue)
            {
                tumDegerlendirmeler = tumDegerlendirmeler
                    .Where(d => d.Dokuman != null && d.Dokuman.OkulId == okulId.Value)
                    .ToList();
            }

            // Durum filtresi
            if (!string.IsNullOrWhiteSpace(durum))
            {
                tumDegerlendirmeler = tumDegerlendirmeler
                    .Where(d => d.Durum == durum)
                    .ToList();
            }

            // Tarih filtresi
            if (baslangicTarihi.HasValue)
            {
                tumDegerlendirmeler = tumDegerlendirmeler
                    .Where(d => (d.GuncellemeTarihi ?? d.OlusturmaTarihi) >= baslangicTarihi.Value)
                    .ToList();
            }

            if (bitisTarihi.HasValue)
            {
                tumDegerlendirmeler = tumDegerlendirmeler
                    .Where(d => (d.GuncellemeTarihi ?? d.OlusturmaTarihi) <= bitisTarihi.Value.AddDays(1).AddSeconds(-1))
                    .ToList();
            }

            // Pagination
            var totalCount = tumDegerlendirmeler.Count;
            var pagedItems = tumDegerlendirmeler
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagedItemsDto = pagedItems.Select(d => new DokumanDegerlendirmeGetDto
            {
                DegerlendirmeId = d.DegerlendirmeId,
                DokumanId = d.DokumanId,
                DokumanAdi = d.Dokuman?.DokumanAdi,
                DokumanTipiAdi = d.Dokuman?.DokumanTipi?.TipAdi,
                OkulAdi = d.Dokuman?.Okul?.OkulAdi,
                IcTetkikGorevlisiId = d.IcTetkikGorevlisiId,
                GorevlisiAdi = d.IcTetkikGorevlisi?.Ad,
                GorevlisiSoyadi = d.IcTetkikGorevlisi?.Soyad,
                Durum = d.Durum ?? string.Empty,
                Notlar = d.Notlar,
                DuzeltmeNotlari = d.DuzeltmeNotlari,
                IncelemeTarihi = d.IncelemeTarihi,
                OnayTarihi = d.OnayTarihi,
                RedTarihi = d.RedTarihi,
                OlusturmaTarihi = d.OlusturmaTarihi,
                GuncellemeTarihi = d.GuncellemeTarihi
            }).ToList();

            var pagedResultDto = new Models.PagedResult<DokumanDegerlendirmeGetDto>
            {
                Items = pagedItemsDto,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            // Atanan okullar (filtre için)
            var atamalar = _atamaService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .Where(a => a.Durum == "Aktif")
                .ToList();
            var atamaDtos = atamalar.Select(a => new IcTetkikGorevlisiAtamaGetDto
            {
                AtamaId = a.AtamaId,
                OkulId = a.OkulId,
                OkulAdi = a.Okul?.OkulAdi,
                KurumKodu = a.Okul?.KurumKodu,
                IlceAdi = a.Okul?.Ilce?.IlceAdi,
                IcTetkikGorevlisiId = a.IcTetkikGorevlisiId,
                AtamaTarihi = a.AtamaTarihi,
                BitisTarihi = a.BitisTarihi,
                Durum = a.Durum ?? string.Empty
            }).ToList();
            ViewBag.Atamalar = atamaDtos;
            ViewBag.SecilenOkulId = okulId;
            ViewBag.SecilenDurum = durum;
            ViewBag.BaslangicTarihi = baslangicTarihi;
            ViewBag.BitisTarihi = bitisTarihi;
            ViewBag.PageSize = pageSize;

            return View(pagedResultDto);
        }

        /// <summary>
        /// Raporlar ve İstatistikler
        /// </summary>
        [HttpGet]
        public IActionResult Raporlar(DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null, int? okulId = null)
        {
            // Sadece İç Tetkik Görevlisi erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol != Roles.IcTetkikGorevlisi)
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }

            var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            if (string.IsNullOrEmpty(icTetkikGorevlisiIdStr) || !int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
            {
                TempData["ErrorMessage"] = "İç tetkik görevlisi bilgisi bulunamadı.";
                return RedirectToAction("Login", "Auth");
            }

            // Tarih aralığı belirlenmemişse son 30 günü göster
            if (!baslangicTarihi.HasValue)
            {
                baslangicTarihi = DateTime.Now.AddDays(-30);
            }
            if (!bitisTarihi.HasValue)
            {
                bitisTarihi = DateTime.Now;
            }

            // Tüm değerlendirmeleri getir
            var tumDegerlendirmeler = _degerlendirmeService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .Where(d => (d.GuncellemeTarihi ?? d.OlusturmaTarihi) >= baslangicTarihi.Value &&
                           (d.GuncellemeTarihi ?? d.OlusturmaTarihi) <= bitisTarihi.Value.AddDays(1).AddSeconds(-1))
                .ToList();

            // Okul filtresi
            if (okulId.HasValue)
            {
                tumDegerlendirmeler = tumDegerlendirmeler
                    .Where(d => d.Dokuman != null && d.Dokuman.OkulId == okulId.Value)
                    .ToList();
            }

            // İstatistikler
            var toplamDegerlendirme = tumDegerlendirmeler.Count;
            var onaylanan = tumDegerlendirmeler.Count(d => d.Durum == "Onaylandi");
            var reddedilen = tumDegerlendirmeler.Count(d => d.Durum == "Reddedildi");
            var duzeltmeGerekli = tumDegerlendirmeler.Count(d => d.Durum == "DuzeltmeGerekli");
            var incelendi = tumDegerlendirmeler.Count(d => d.Durum == "İncelendi" || d.Durum == "Beklemede");

            // Okul bazlı istatistikler
            var okulBazliIstatistikler = tumDegerlendirmeler
                .Where(d => d.Dokuman != null && d.Dokuman.Okul != null)
                .GroupBy(d => new { d.Dokuman.OkulId, OkulAdi = d.Dokuman.Okul.OkulAdi })
                .Select(g => new
                {
                    OkulId = g.Key.OkulId,
                    OkulAdi = g.Key.OkulAdi,
                    Toplam = g.Count(),
                    Onaylanan = g.Count(d => d.Durum == "Onaylandi"),
                    Reddedilen = g.Count(d => d.Durum == "Reddedildi"),
                    DuzeltmeGerekli = g.Count(d => d.Durum == "DuzeltmeGerekli")
                })
                .OrderByDescending(x => x.Toplam)
                .ToList();

            // Aylık dağılım
            var aylikDagilim = tumDegerlendirmeler
                .GroupBy(d => new
                {
                    Yil = (d.GuncellemeTarihi ?? d.OlusturmaTarihi).Year,
                    Ay = (d.GuncellemeTarihi ?? d.OlusturmaTarihi).Month
                })
                .Select(g => new
                {
                    Tarih = new DateTime(g.Key.Yil, g.Key.Ay, 1),
                    Toplam = g.Count(),
                    Onaylanan = g.Count(d => d.Durum == "Onaylandi"),
                    Reddedilen = g.Count(d => d.Durum == "Reddedildi")
                })
                .OrderBy(x => x.Tarih)
                .ToList();

            ViewBag.ToplamDegerlendirme = toplamDegerlendirme;
            ViewBag.Onaylanan = onaylanan;
            ViewBag.Reddedilen = reddedilen;
            ViewBag.DuzeltmeGerekli = duzeltmeGerekli;
            ViewBag.Incelendi = incelendi;
            ViewBag.OkulBazliIstatistikler = okulBazliIstatistikler;
            ViewBag.AylikDagilim = aylikDagilim;
            ViewBag.BaslangicTarihi = baslangicTarihi;
            ViewBag.BitisTarihi = bitisTarihi;
            ViewBag.SecilenOkulId = okulId;

            // Atanan okullar (filtre için)
            var atamalar = _atamaService.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId)
                .Where(a => a.Durum == "Aktif")
                .ToList();
            ViewBag.Atamalar = atamalar;

            return View();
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
    }
}

