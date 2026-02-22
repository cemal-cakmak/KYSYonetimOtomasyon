using KYSYonetim.DtoLayer.Dtos.Kullanici;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.Extensions.Logging;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    public class AuthController : BaseController
    {
        private readonly IKullaniciService _kullaniciService;
        private readonly IIcTetkikGorevlisiService _icTetkikGorevlisiService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IKullaniciService kullaniciService, 
            IIcTetkikGorevlisiService icTetkikGorevlisiService,
            ILogger<AuthController> logger)
        {
            _kullaniciService = kullaniciService;
            _icTetkikGorevlisiService = icTetkikGorevlisiService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Eğer zaten giriş yapılmışsa dashboard'a yönlendir
            var kullaniciId = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            var icTetkikGorevlisiId = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);

            if (!string.IsNullOrEmpty(kullaniciId))
            {
                return RedirectToAction("Index", "Home");
            }

            // İç Tetkik Görevlisi giriş yapmışsa değerlendirme sayfasına yönlendir
            if (!string.IsNullOrEmpty(icTetkikGorevlisiId) && rol == Roles.IcTetkikGorevlisi)
            {
                return RedirectToAction("Index", "IcTetkikDegerlendirme");
            }

            // Güvenlik kodu oluştur (6 haneli büyük harf ve sayı)
            var random = new Random();
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // I, O, 0, 1 karışıklığı olmaması için çıkarıldı
            var guvenlikKodu = new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            HttpContext.Session.SetString(SessionKeys.GuvenlikKodu, guvenlikKodu);
            ViewBag.GuvenlikKodu = guvenlikKodu;

            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginDto dto)
        {
            // Güvenlik kodu kontrolü
            var sessionKod = HttpContext.Session.GetString(SessionKeys.GuvenlikKodu);
            if (string.IsNullOrEmpty(sessionKod) || dto.GuvenlikKodu != sessionKod)
            {
                ModelState.AddModelError("GuvenlikKodu", "Güvenlik kodu hatalı!");
                
                // Yeni güvenlik kodu oluştur
                var random = new Random();
                const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
                var guvenlikKodu = new string(Enumerable.Repeat(chars, 6)
                    .Select(s => s[random.Next(s.Length)]).ToArray());
                HttpContext.Session.SetString(SessionKeys.GuvenlikKodu, guvenlikKodu);
                ViewBag.GuvenlikKodu = guvenlikKodu;
                
                return View(dto);
            }

            if (!ModelState.IsValid)
            {
                // Yeni güvenlik kodu oluştur
                var random = new Random();
                const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
                var guvenlikKodu = new string(Enumerable.Repeat(chars, 6)
                    .Select(s => s[random.Next(s.Length)]).ToArray());
                HttpContext.Session.SetString(SessionKeys.GuvenlikKodu, guvenlikKodu);
                ViewBag.GuvenlikKodu = guvenlikKodu;
                
                return View(dto);
            }

            try
            {
                // Debug: Şifre değerlerini logla
                _logger.LogInformation("Login denemesi - KullaniciAdi: {KullaniciAdi}, SifreUzunlugu: {SifreUzunlugu}", 
                    dto.KullaniciAdi, dto.Sifre?.Length ?? 0);
                
                // Önce normal kullanıcı login'i dene
                var kullanici = _kullaniciService.Login(dto.KullaniciAdi, dto.Sifre);
                
                // Eğer kullanıcı bulunamadıysa, İç Tetkik Görevlisi olarak email ile dene
                if (kullanici == null)
                {
                    try
                    {
                        _logger.LogInformation("Normal kullanıcı bulunamadı, İç Tetkik Görevlisi kontrolü yapılıyor. Email: {Email}", dto.KullaniciAdi);
                        
                        var icTetkikGorevlisi = _icTetkikGorevlisiService.Login(dto.KullaniciAdi, dto.Sifre); // KullaniciAdi alanı email olarak kullanılacak
                        
                        if (icTetkikGorevlisi != null)
                        {
                            // İç Tetkik Görevlisi login başarılı
                            HttpContext.Session.SetString(SessionKeys.IcTetkikGorevlisiId, icTetkikGorevlisi.IcTetkikGorevlisiId.ToString());
                            // Mesajlaşma sistemi için KullaniciId de set edilmeli
                            HttpContext.Session.SetString(SessionKeys.KullaniciId, icTetkikGorevlisi.IcTetkikGorevlisiId.ToString());
                            HttpContext.Session.SetString(SessionKeys.KullaniciAdi, icTetkikGorevlisi.Email);
                            HttpContext.Session.SetString(SessionKeys.Rol, Roles.IcTetkikGorevlisi);
                            HttpContext.Session.SetString(SessionKeys.Ad, icTetkikGorevlisi.Ad);
                            HttpContext.Session.SetString(SessionKeys.Soyad, icTetkikGorevlisi.Soyad);
                            HttpContext.Session.SetString(SessionKeys.Email, icTetkikGorevlisi.Email);

                            _logger.LogInformation("Başarılı İç Tetkik Görevlisi login. IcTetkikGorevlisiId: {Id}, Email: {Email}", 
                                icTetkikGorevlisi.IcTetkikGorevlisiId, icTetkikGorevlisi.Email);

                            return RedirectToAction("Index", "IcTetkikDegerlendirme");
                        }
                        else
                        {
                            _logger.LogWarning("İç Tetkik Görevlisi login başarısız. Email: {Email}", dto.KullaniciAdi);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "İç Tetkik Görevlisi login kontrolü sırasında hata. Email: {Email}, Hata: {Hata}", dto.KullaniciAdi, ex.Message);
                        // Hata olsa bile normal kullanıcı kontrolüne devam et
                    }
                }

                if (kullanici == null)
                {
                    // Kullanıcı adı kontrolü (daha detaylı hata mesajı için)
                    var kullaniciAdiKontrol = _kullaniciService.GetByKullaniciAdi(dto.KullaniciAdi);
                    if (kullaniciAdiKontrol == null)
                    {
                        // Email ile İç Tetkik Görevlisi kontrolü
                        var gorevlisiKontrol = _icTetkikGorevlisiService.GetByEmail(dto.KullaniciAdi);
                        if (gorevlisiKontrol == null)
                        {
                            _logger.LogWarning("Başarısız login denemesi - Kullanıcı bulunamadı. KullaniciAdi/Email: {KullaniciAdi}", dto.KullaniciAdi);
                            ModelState.AddModelError("", "Kullanıcı adı veya email bulunamadı!");
                        }
                        else if (!gorevlisiKontrol.AktifMi)
                        {
                            _logger.LogWarning("Başarısız login denemesi - İç Tetkik Görevlisi hesabı aktif değil. Email: {Email}", dto.KullaniciAdi);
                            ModelState.AddModelError("", "Hesabınız aktif değil! Lütfen yönetici ile iletişime geçin.");
                        }
                        else
                        {
                            _logger.LogWarning("Başarısız login denemesi - İç Tetkik Görevlisi şifre hatalı. Email: {Email}", dto.KullaniciAdi);
                            ModelState.AddModelError("", "Şifre hatalı!");
                        }
                    }
                    else if (!kullaniciAdiKontrol.AktifMi)
                    {
                        _logger.LogWarning("Başarısız login denemesi - Hesap aktif değil. KullaniciAdi: {KullaniciAdi}", dto.KullaniciAdi);
                        ModelState.AddModelError("", "Hesabınız aktif değil! Lütfen yönetici ile iletişime geçin.");
                    }
                    else
                    {
                        _logger.LogWarning("Başarısız login denemesi - Şifre hatalı. KullaniciAdi: {KullaniciAdi}", dto.KullaniciAdi);
                        ModelState.AddModelError("", "Şifre hatalı!");
                    }
                    
                    // Yeni güvenlik kodu oluştur
                    var random = new Random();
                    const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
                    var guvenlikKodu = new string(Enumerable.Repeat(chars, 6)
                        .Select(s => s[random.Next(s.Length)]).ToArray());
                    HttpContext.Session.SetString(SessionKeys.GuvenlikKodu, guvenlikKodu);
                    ViewBag.GuvenlikKodu = guvenlikKodu;
                    
                    return View(dto);
                }

                // Session'a kullanıcı bilgilerini kaydet
                HttpContext.Session.SetString(SessionKeys.KullaniciId, kullanici.KullaniciId.ToString());
                HttpContext.Session.SetString(SessionKeys.KullaniciAdi, kullanici.KullaniciAdi);
                HttpContext.Session.SetString(SessionKeys.Rol, kullanici.Rol);
                HttpContext.Session.SetString(SessionKeys.Ad, kullanici.Ad ?? "");
                HttpContext.Session.SetString(SessionKeys.Soyad, kullanici.Soyad ?? "");

                if (kullanici.OkulId.HasValue)
                {
                    HttpContext.Session.SetString(SessionKeys.OkulId, kullanici.OkulId.Value.ToString());
                }

                _logger.LogInformation("Başarılı login. KullaniciId: {KullaniciId}, KullaniciAdi: {KullaniciAdi}, Rol: {Rol}", 
                    kullanici.KullaniciId, kullanici.KullaniciAdi, kullanici.Rol);

                // OkulYetkilisi için ilk giriş kontrolü
                if (kullanici.Rol == Roles.OkulYetkilisi && kullanici.IlkGirisMi)
                {
                    return RedirectToAction("SifreDegistir", "Auth");
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login işlemi sırasında hata. KullaniciAdi: {KullaniciAdi}, Hata: {Hata}", dto.KullaniciAdi, ex.Message);
                _logger.LogError(ex, "Stack Trace: {StackTrace}", ex.StackTrace);
                
                // Daha detaylı hata mesajı (development için)
                var hataMesaji = "Giriş yapılırken bir hata oluştu. Lütfen tekrar deneyin.";
                if (ex.Message.Contains("Invalid column name") || ex.Message.Contains("SifreHash") || ex.Message.Contains("Sifre"))
                {
                    hataMesaji = "Veritabanı hatası: Şifre kolonu bulunamadı. Lütfen migration'ları kontrol edin.";
                }
                
                ModelState.AddModelError("", hataMesaji);
                
                // Yeni güvenlik kodu oluştur
                var random = new Random();
                const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
                var guvenlikKodu = new string(Enumerable.Repeat(chars, 6)
                    .Select(s => s[random.Next(s.Length)]).ToArray());
                HttpContext.Session.SetString(SessionKeys.GuvenlikKodu, guvenlikKodu);
                ViewBag.GuvenlikKodu = guvenlikKodu;
                
                return View(dto);
            }
        }

        // 🔵 ÇIKIŞ YAP İŞARET NOKTASI - Sorun olursa buraya dön
        [HttpGet]
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        public IActionResult SifreDegistir()
        {
            // Sadece giriş yapmış kullanıcılar erişebilir
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr))
            {
                return RedirectToAction("Login", "Auth");
            }

            var kullaniciId = int.Parse(kullaniciIdStr);
            var kullanici = _kullaniciService.GetById(kullaniciId);
            
            if (kullanici == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            // Sadece OkulYetkilisi ve ilk giriş yapanlar zorunlu şifre değiştirme sayfasına erişebilir
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            if (rol == Roles.OkulYetkilisi && kullanici.IlkGirisMi)
            {
                ViewBag.Zorunlu = true;
                ViewBag.Mesaj = "İlk girişinizde şifrenizi değiştirmeniz zorunludur.";
            }
            else
            {
                ViewBag.Zorunlu = false;
            }

            return View();
        }

        [HttpPost]
        public IActionResult SifreDegistir(string mevcutSifre, string yeniSifre, string yeniSifreTekrar)
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr))
            {
                return RedirectToAction("Login", "Auth");
            }

            var kullaniciId = int.Parse(kullaniciIdStr);
            var kullanici = _kullaniciService.GetById(kullaniciId);
            
            if (kullanici == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var zorunlu = rol == Roles.OkulYetkilisi && kullanici.IlkGirisMi;
            ViewBag.Zorunlu = zorunlu;

            // Mevcut şifre kontrolü (zorunlu değiştirme değilse)
            if (!zorunlu)
            {
                if (string.IsNullOrEmpty(mevcutSifre))
                {
                    ModelState.AddModelError("mevcutSifre", "Mevcut şifre gereklidir.");
                    return View();
                }

                // Şifre direkt karşılaştırılır (hashleme yok)
                if (kullanici.SifreHash != mevcutSifre)
                {
                    ModelState.AddModelError("mevcutSifre", "Mevcut şifre hatalı.");
                    return View();
                }
            }

            // Yeni şifre kontrolü
            if (string.IsNullOrEmpty(yeniSifre))
            {
                ModelState.AddModelError("yeniSifre", "Yeni şifre gereklidir.");
                return View();
            }

            if (yeniSifre != yeniSifreTekrar)
            {
                ModelState.AddModelError("yeniSifreTekrar", "Yeni şifreler eşleşmiyor.");
                return View();
            }

            // Şifre politikası kontrolü
            if (!SifrePolitikasiHelper.SifreGecerliMi(yeniSifre, out string hataMesaji))
            {
                ModelState.AddModelError("yeniSifre", hataMesaji);
                ViewBag.SifreGereksinimleri = SifrePolitikasiHelper.SifreGereksinimleri();
                return View();
            }

            // Şifreyi güncelle
            kullanici.SifreHash = yeniSifre; // Manager'da hash'lenecek
            kullanici.IlkGirisMi = false; // İlk giriş bayrağını kaldır
            _kullaniciService.Update(kullanici);

            TempData["SuccessMessage"] = "Şifreniz başarıyla değiştirildi.";
            
            if (zorunlu)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return RedirectToAction("Profil", "Kullanici");
            }
        }

        [HttpGet]
        public IActionResult SifreSifirla()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SifreSifirla(string kullaniciAdi, string email)
        {
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "Kullanıcı adı ve email gereklidir.");
                return View();
            }

            var kullanici = _kullaniciService.GetByKullaniciAdi(kullaniciAdi);
            if (kullanici == null || kullanici.Email != email)
            {
                // Güvenlik nedeniyle aynı mesajı göster
                TempData["InfoMessage"] = "Eğer girdiğiniz bilgiler doğruysa, şifre sıfırlama linki email adresinize gönderilecektir.";
                return View();
            }

            // Şifre sıfırlama token'ı oluştur (basit bir yaklaşım - production'da daha güvenli olmalı)
            var token = Guid.NewGuid().ToString();
            HttpContext.Session.SetString(SessionKeys.SifreSifirlaTokenPrefix + kullanici.KullaniciId, token);
            HttpContext.Session.SetString(SessionKeys.SifreSifirlaKullaniciId, kullanici.KullaniciId.ToString());

            // TODO: Email gönderimi burada yapılacak
            // Şimdilik token'ı session'da tutuyoruz

            TempData["InfoMessage"] = $"Şifre sıfırlama linki {email} adresine gönderildi. (Not: Email gönderimi henüz aktif değil, token: {token})";
            
            return RedirectToAction("SifreSifirlaOnay", "Auth", new { token = token });
        }

        [HttpGet]
        public IActionResult SifreSifirlaOnay(string token)
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.SifreSifirlaKullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr))
            {
                TempData["ErrorMessage"] = "Geçersiz veya süresi dolmuş token.";
                return RedirectToAction("SifreSifirla", "Auth");
            }

            var kullaniciId = int.Parse(kullaniciIdStr);
            var sessionToken = HttpContext.Session.GetString(SessionKeys.SifreSifirlaTokenPrefix + kullaniciId);
            
            if (sessionToken != token)
            {
                TempData["ErrorMessage"] = "Geçersiz veya süresi dolmuş token.";
                return RedirectToAction("SifreSifirla", "Auth");
            }

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        public IActionResult SifreSifirlaOnay(string token, string yeniSifre, string yeniSifreTekrar)
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.SifreSifirlaKullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr))
            {
                TempData["ErrorMessage"] = "Geçersiz veya süresi dolmuş token.";
                return RedirectToAction("SifreSifirla", "Auth");
            }

            var kullaniciId = int.Parse(kullaniciIdStr);
            var sessionToken = HttpContext.Session.GetString(SessionKeys.SifreSifirlaTokenPrefix + kullaniciId);
            
            if (sessionToken != token)
            {
                TempData["ErrorMessage"] = "Geçersiz veya süresi dolmuş token.";
                return RedirectToAction("SifreSifirla", "Auth");
            }

            if (string.IsNullOrEmpty(yeniSifre))
            {
                ModelState.AddModelError("yeniSifre", "Yeni şifre gereklidir.");
                ViewBag.Token = token;
                return View();
            }

            if (yeniSifre != yeniSifreTekrar)
            {
                ModelState.AddModelError("yeniSifreTekrar", "Yeni şifreler eşleşmiyor.");
                ViewBag.Token = token;
                return View();
            }

            // Şifre politikası kontrolü
            if (!SifrePolitikasiHelper.SifreGecerliMi(yeniSifre, out string hataMesaji))
            {
                ModelState.AddModelError("yeniSifre", hataMesaji);
                ViewBag.Token = token;
                ViewBag.SifreGereksinimleri = SifrePolitikasiHelper.SifreGereksinimleri();
                return View();
            }

            var kullanici = _kullaniciService.GetById(kullaniciId);
            if (kullanici == null)
            {
                TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
                return RedirectToAction("SifreSifirla", "Auth");
            }

            // Şifreyi güncelle
            kullanici.SifreHash = yeniSifre; // Manager'da hash'lenecek
            kullanici.IlkGirisMi = false;
            _kullaniciService.Update(kullanici);

            // Token'ları temizle
            HttpContext.Session.Remove(SessionKeys.SifreSifirlaTokenPrefix + kullaniciId);
            HttpContext.Session.Remove(SessionKeys.SifreSifirlaKullaniciId);

            TempData["SuccessMessage"] = "Şifreniz başarıyla sıfırlandı. Giriş yapabilirsiniz.";
            return RedirectToAction("Login", "Auth");
        }
    }
}

