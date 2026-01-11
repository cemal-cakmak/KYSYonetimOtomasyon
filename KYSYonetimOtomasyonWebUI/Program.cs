using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.EntityFrameWork;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyon.BusinessLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using Microsoft.Extensions.Logging;
using System.Linq;
using QuestPDF.Infrastructure;
using KYSYonetimOtomasyonWebUI.Hubs;
using KYSYonetimOtomasyonWebUI.Middleware;
using KYSYonetimOtomasyonWebUI.Mappings;

// QuestPDF Community License
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// Session Configuration
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=DESKTOP-5JOSTLD;initial catalog=KYSOtomasyonDb; integrated security=true; TrustServerCertificate=true";
builder.Services.AddDbContext<Context>(options =>
{
    options.UseSqlServer(connectionString);
});

// Repository'ler
builder.Services.AddScoped<IOkulDal, EFOkulDal>();
builder.Services.AddScoped<IBasvuruDal, EFBasvuruDal>();
builder.Services.AddScoped<ISablonDal, EFSablonDal>();
builder.Services.AddScoped<IDinamikAlanDal, EFDinamikAlanDal>();
builder.Services.AddScoped<IOlusturulanDokumanDal, EFOlusturulanDokumanDal>();
builder.Services.AddScoped<IKlasorYapisiDal, EFKlasorYapisiDal>();
builder.Services.AddScoped<IBasvuruDurumLogDal, EFBasvuruDurumLogDal>();
builder.Services.AddScoped<IKullaniciDal, EFKullaniciDal>();
builder.Services.AddScoped<IIlceDal, EFIlceDal>();
builder.Services.AddScoped<IBildirimDal, EFBildirimDal>();
builder.Services.AddScoped<IOtomatikAlanDal, EFOtomatikAlanDal>();
builder.Services.AddScoped<IDokumanTipiDal, EFDokumanTipiDal>();
builder.Services.AddScoped<IDokumanDal, EFDokumanDal>();
builder.Services.AddScoped<IDokumanOnayGecmisiDal, EFDokumanOnayGecmisiDal>();
builder.Services.AddScoped<IDokumanSablonDal, EFDokumanSablonDal>();
builder.Services.AddScoped<ISistemLogDal, EFSistemLogDal>();
builder.Services.AddScoped<IMesajDal, EFMesajDal>();
builder.Services.AddScoped<IIcTetkikBelgesiDal, EFIcTetkikBelgesiDal>();
builder.Services.AddScoped<IIcTetkikGorevlisiDal, EFIcTetkikGorevlisiDal>();
builder.Services.AddScoped<IIcTetkikGorevlisiAtamaDal, EFIcTetkikGorevlisiAtamaDal>();
builder.Services.AddScoped<IDokumanDegerlendirmeDal, EFDokumanDegerlendirmeDal>();
builder.Services.AddScoped<IOkulFizikiYapiDal, EFOkulFizikiYapiDal>();
builder.Services.AddScoped<IOkulPersonelBilgisiDal, EFOkulPersonelBilgisiDal>();
builder.Services.AddScoped<IOkulIcPaydasDal, EFOkulIcPaydasDal>();
builder.Services.AddScoped<IOkulIcPaydasAnketDal, EFOkulIcPaydasAnketDal>();
builder.Services.AddScoped<IOkulDisPaydasAnketDal, EFOkulDisPaydasAnketDal>();
builder.Services.AddScoped<IOkulIlgiliTarafAnaliziDal, EFOkulIlgiliTarafAnaliziDal>();
builder.Services.AddScoped<IOkulRiskDegerlendirmeDal, EFOkulRiskDegerlendirmeDal>();
builder.Services.AddScoped<IOkulDegisiklikDegerlendirmeDal, EFOkulDegisiklikDegerlendirmeDal>();
builder.Services.AddScoped<IOkulKaynakPlanlamaDal, EFOkulKaynakPlanlamaDal>();
builder.Services.AddScoped<IOkulEkipmanEnvanteriDal, EFOkulEkipmanEnvanteriDal>();
builder.Services.AddScoped<IOkulEgitimIhtiyacDal, EFOkulEgitimIhtiyacDal>();
builder.Services.AddScoped<IOkulIletisimDal, EFOkulIletisimDal>();
builder.Services.AddScoped<IOkulDokumanKayitListesiDal, EFOkulDokumanKayitListesiDal>();
builder.Services.AddScoped<IOkulTatbikatDal, EFOkulTatbikatDal>();
builder.Services.AddScoped<IOkulUygunsuzlukDal, EFOkulUygunsuzlukDal>();
builder.Services.AddScoped<IOkulDisPaydasDal, EFOkulDisPaydasDal>();
builder.Services.AddScoped<IOkulİSGAlanDal, EFOkulİSGAlanDal>();
builder.Services.AddScoped<IOkulYasalSartlarDal, EFOkulYasalSartlarDal>();
builder.Services.AddScoped<IOkulIcDisHususIzlemeDal, EFOkulIcDisHususIzlemeDal>();
builder.Services.AddScoped<IOkulIcDisHususDegerlendirmeDal, EFOkulIcDisHususDegerlendirmeDal>();
builder.Services.AddScoped<IKurulumRehberiDal, EFKurulumRehberiDal>();
builder.Services.AddScoped<IMenuAciklamaDal, EFMenuAciklamaDal>();

// Service'ler
builder.Services.AddScoped<IOkulService, OkulManager>();
builder.Services.AddScoped<IBasvuruService, BasvuruManager>();
builder.Services.AddScoped<ISablonService, SablonManager>();
builder.Services.AddScoped<IDinamikAlanService, DinamikAlanManager>();
builder.Services.AddScoped<IOlusturulanDokumanService, OlusturulanDokumanManager>();
builder.Services.AddScoped<IKlasorYapisiService, KlasorYapisiManager>();
builder.Services.AddScoped<IBasvuruDurumLogService, BasvuruDurumLogManager>();
builder.Services.AddScoped<IKullaniciService, KullaniciManager>();
builder.Services.AddScoped<IIlceService, IlceManager>();
builder.Services.AddScoped<IBildirimService, BildirimManager>();
builder.Services.AddScoped<IOtomatikAlanService, OtomatikAlanManager>();
builder.Services.AddScoped<IDokumanTipiService, DokumanTipiManager>();
builder.Services.AddScoped<IDokumanService, DokumanManager>();
builder.Services.AddScoped<IDokumanOnayGecmisiService, DokumanOnayGecmisiManager>();
builder.Services.AddScoped<IDokumanSablonService, DokumanSablonManager>();
builder.Services.AddScoped<ISistemLogService, SistemLogManager>();
builder.Services.AddScoped<IMesajService, MesajManager>();
builder.Services.AddScoped<IIcTetkikBelgesiService, IcTetkikBelgesiManager>();
builder.Services.AddScoped<IIcTetkikGorevlisiService, IcTetkikGorevlisiManager>();
builder.Services.AddScoped<IIcTetkikGorevlisiAtamaService, IcTetkikGorevlisiAtamaManager>();
builder.Services.AddScoped<IDokumanDegerlendirmeService, DokumanDegerlendirmeManager>();
builder.Services.AddScoped<IOkulFizikiYapiService, OkulFizikiYapiManager>();
builder.Services.AddScoped<IOkulPersonelBilgisiService, OkulPersonelBilgisiManager>();
builder.Services.AddScoped<IOkulIcPaydasService, OkulIcPaydasManager>();
builder.Services.AddScoped<IOkulIcPaydasAnketService, OkulIcPaydasAnketManager>();
builder.Services.AddScoped<IOkulDisPaydasAnketService, OkulDisPaydasAnketManager>();
builder.Services.AddScoped<IOkulIlgiliTarafAnaliziService, OkulIlgiliTarafAnaliziManager>();
builder.Services.AddScoped<IOkulRiskDegerlendirmeService, OkulRiskDegerlendirmeManager>();
builder.Services.AddScoped<IOkulDegisiklikDegerlendirmeService, OkulDegisiklikDegerlendirmeManager>();
builder.Services.AddScoped<IOkulKaynakPlanlamaService, OkulKaynakPlanlamaManager>();
builder.Services.AddScoped<IOkulEkipmanEnvanteriService, OkulEkipmanEnvanteriManager>();
builder.Services.AddScoped<IOkulEgitimIhtiyacService, OkulEgitimIhtiyacManager>();
builder.Services.AddScoped<IOkulIletisimService, OkulIletisimManager>();
builder.Services.AddScoped<IOkulDokumanKayitListesiService, OkulDokumanKayitListesiManager>();
builder.Services.AddScoped<IOkulTatbikatService, OkulTatbikatManager>();
builder.Services.AddScoped<IOkulUygunsuzlukService, OkulUygunsuzlukManager>();
builder.Services.AddScoped<IOkulDisPaydasService, OkulDisPaydasManager>();
builder.Services.AddScoped<IOkulİSGAlanService, OkulİSGAlanManager>();
builder.Services.AddScoped<IOkulYasalSartlarService, OkulYasalSartlarManager>();
builder.Services.AddScoped<IOkulIcDisHususIzlemeService, OkulIcDisHususIzlemeManager>();
builder.Services.AddScoped<IOkulIcDisHususDegerlendirmeService, OkulIcDisHususDegerlendirmeManager>();
builder.Services.AddScoped<IKurulumRehberiService, KurulumRehberiManager>();
builder.Services.AddScoped<IMenuAciklamaService, MenuAciklamaManager>();

// MemoryCache Configuration
builder.Services.AddMemoryCache(options =>
{
    options.SizeLimit = 1024; // Cache size limit
});

// SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

// Exception Handling Middleware (Session'dan sonra, Authorization'dan önce)
// Geçici olarak devre dışı - HTTPS sorunu test için
// app.UseExceptionHandling();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

// SignalR Hub
app.MapHub<KYSYonetimOtomasyonWebUI.Hubs.NotificationHub>("/notificationHub");

// İlk admin ve okul yetkilisi kullanıcılarını oluştur
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<Context>();
        var kullaniciService = services.GetRequiredService<IKullaniciService>();
        var okulService = services.GetRequiredService<IOkulService>();
        var ilceService = services.GetRequiredService<IIlceService>();
        var icTetkikBelgesiService = services.GetRequiredService<IIcTetkikBelgesiService>();

        // NOT: İç Tetkik Belgeleri artık veritabanından yönetiliyor (Admin panelinden)
        // Seed data kaldırıldı - İç Tetkik Belgeleri admin panelinden oluşturulabilir
        // Eğer ilk kurulum için seed data gerekiyorsa, bu bölümü tekrar aktif edebilirsiniz
        
        /* SEED DATA KALDIRILDI - Admin panelinden yönetiliyor
        // İç Tetkik Belgelerini seed et
        var mevcutBelgeler = icTetkikBelgesiService.GetAll();
        var gerekliBelgeler = new List<IcTetkikBelgesi>
        {
            new IcTetkikBelgesi { BelgeAdi = "TS EN ISO 9001 Kalite Yönetim Sistemi", Aciklama = "ISO 9001 Kalite Yönetim Sistemi İç Tetkik Eğitimi", SiraNo = 1, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new IcTetkikBelgesi { BelgeAdi = "TS EN ISO 9001 Kalite Yönetim Sistemi Tetkik-Baş Tetkik Eğitimi", Aciklama = "ISO 9001 Baş Tetkik Görevlisi Eğitimi", SiraNo = 2, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new IcTetkikBelgesi { BelgeAdi = "TS EN ISO 45001 İş Sağlığı ve Güvenliği Kalite Yönetim Sistemi İç Tetkik Eğitimi", Aciklama = "ISO 45001 İş Sağlığı ve Güvenliği İç Tetkik Eğitimi", SiraNo = 3, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new IcTetkikBelgesi { BelgeAdi = "TS EN ISO 45001 İş Sağlığı ve Güvenliği Kalite Yönetim Sistemi Eğitimi Tetkik-Baş Tetkik Görevlisi", Aciklama = "ISO 45001 Baş Tetkik Görevlisi Eğitimi", SiraNo = 4, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new IcTetkikBelgesi { BelgeAdi = "TS EN ISO 14001 Çevre Yönetim Sistemi İç Tetkik Görevlisi", Aciklama = "ISO 14001 Çevre Yönetim Sistemi İç Tetkik Eğitimi", SiraNo = 5, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new IcTetkikBelgesi { BelgeAdi = "TS EN ISO 14001 Çevre Yönetim Sistemi Tetkik-Baş Tetkik Görevlisi", Aciklama = "ISO 14001 Baş Tetkik Görevlisi Eğitimi", SiraNo = 6, AktifMi = true, OlusturmaTarihi = DateTime.Now }
        };

        foreach (var belge in gerekliBelgeler)
        {
            if (!mevcutBelgeler.Any(b => b.BelgeAdi == belge.BelgeAdi))
            {
                icTetkikBelgesiService.Add(belge);
            }
        }
        */

        // Eğer admin kullanıcısı yoksa oluştur
        var adminKullanici = kullaniciService.GetByKullaniciAdi("admin");
        if (adminKullanici == null)
        {
            var admin = new Kullanici
            {
                KullaniciAdi = "admin",
                Email = "admin@tse.gov.tr",
                SifreHash = "Admin123!", // Direkt kaydedilir
                Rol = Roles.Admin,
                Ad = "Sistem",
                Soyad = "Yöneticisi",
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now
            };
            kullaniciService.Add(admin);
        }
        else
        {
            // Mevcut admin kullanıcısının şifresini düzelt (hashleme yok, direkt kaydet)
            adminKullanici.SifreHash = "Admin123!";
            kullaniciService.Update(adminKullanici);
        }

        // SEED DATA KALDIRILDI - Test okulu ve okul yetkilisi artık manuel oluşturulmalı
        // Test okulu ve okul yetkilisi kullanıcısı seed data olarak eklenmeyecek
        // Bu kayıtlar admin panelinden manuel olarak oluşturulabilir
        
        /* SEED DATA KALDIRILDI
        // Test okulu oluştur (eğer yoksa)
        var testOkul = okulService.GetAll().FirstOrDefault(o => o.OkulAdi == "Test Okulu");
        if (testOkul == null)
        {
            testOkul = new Okul
            {
                OkulAdi = "Test Okulu",
                Adres = "Test Adresi",
                Telefon = "05551234567",
                Email = "test@okul.edu.tr",
                CalisanSayisi = 50,
                MudurAdi = "Test",
                MudurSoyadi = "Müdür",
                OlusturmaTarihi = DateTime.Now,
                Durum = true
            };
            okulService.Add(testOkul);
        }

        // Okul yetkilisi kullanıcısı oluştur (eğer yoksa)
        var okulYetkilisi = kullaniciService.GetByKullaniciAdi("okulyetkilisi");
        if (okulYetkilisi == null)
        {
            var yetkili = new Kullanici
            {
                KullaniciAdi = "okulyetkilisi",
                Email = "yetkili@testokul.edu.tr",
                SifreHash = "Okul123!", // Direkt kaydedilir
                Rol = Roles.OkulYetkilisi,
                Ad = "Okul",
                Soyad = "Yetkilisi",
                OkulId = testOkul.OkulId,
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now
            };
            kullaniciService.Add(yetkili);
        }
        else
        {
            // Mevcut okul yetkilisi kullanıcısının şifresini düzelt (hashleme yok, direkt kaydet)
            okulYetkilisi.SifreHash = "Okul123!";
            kullaniciService.Update(okulYetkilisi);
        }
        */

        // NOT: İlçeler artık veritabanından yönetiliyor (Admin panelinden)
        // Seed data kaldırıldı - İlçeler admin panelinden oluşturulabilir
        // Eğer ilk kurulum için seed data gerekiyorsa, bu bölümü tekrar aktif edebilirsiniz
        
        /* SEED DATA KALDIRILDI - Admin panelinden yönetiliyor
        // Ordu ilçelerini ekle (eğer yoksa)
        var ilceler = ilceService.GetAll();
        if (!ilceler.Any())
        {
            var orduIlceleri = new List<string>
            {
                "Altınordu",
                "Akkuş",
                "Aybastı",
                "Çamaş",
                "Çatalpınar",
                "Çaybaşı",
                "Fatsa",
                "Gölköy",
                "Gülyalı",
                "Gürgentepe",
                "İkizce",
                "Kabadüz",
                "Kabataş",
                "Korgan",
                "Kumru",
                "Mesudiye",
                "Perşembe",
                "Ulubey",
                "Ünye"
            };

            foreach (var ilceAdi in orduIlceleri)
            {
                var ilce = new Ilce
                {
                    IlceAdi = ilceAdi,
                    AktifMi = true
                };
                ilceService.Add(ilce);
            }
        }
        */

        // NOT: DokumanTipleri artık veritabanından yönetiliyor (Admin panelinden)
        // Seed data kaldırıldı - Doküman Tipleri admin panelinden oluşturulabilir
        // Eğer ilk kurulum için seed data gerekiyorsa, bu bölümü tekrar aktif edebilirsiniz
        
        /* SEED DATA KALDIRILDI - Admin panelinden yönetiliyor
        var dokumanTipiService = services.GetRequiredService<IDokumanTipiService>();
        var mevcutTipler = dokumanTipiService.GetAll();
        
        var gerekliTipler = new List<DokumanTipi>
        {
            // Dokümanlar (DKM)
            new DokumanTipi { TipAdi = "El Kitabı", Aciklama = "DKM.01 El Kitabı", SiraNo = 1, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Briffing Dosyası", Aciklama = "DKM.02 Briffing Dosyası", SiraNo = 2, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Entegre Politika", Aciklama = "DKM.03 Entegre Politika", SiraNo = 3, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Prosedürler (PR)
            new DokumanTipi { TipAdi = "Doküman ve Kayıtların Kontrolü Prosedürü", Aciklama = "PR.01 Doküman ve Kayıtların Kontrolü Prosedürü", SiraNo = 7, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Dış Kaynaklı Doküman Prosedürü", Aciklama = "PR.02 Dış Kaynaklı Doküman Prosedürü", SiraNo = 8, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Risk ve Fırsatlar Prosedürü", Aciklama = "PR.03 Risk ve Fırsatlar Prosedürü", SiraNo = 9, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İç Tetkik Prosedürü", Aciklama = "PR.04 İç Tetkik Prosedürü", SiraNo = 10, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İletişim Prosedürü", Aciklama = "PR.05 İletişim Prosedürü", SiraNo = 11, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Düzenleyici ve Önleyici Faaliyet Prosedürü", Aciklama = "PR.06 Düzenleyici ve Önleyici Faaliyet Prosedürü", SiraNo = 12, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yönetimin Gözden Geçirilmesi Prosedürü", Aciklama = "PR.07 Yönetimin Gözden Geçirilmesi Prosedürü", SiraNo = 13, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yasal Şartların Kontrolü Prosedürü", Aciklama = "PR.08 Yasal Şartların Kontrolü Prosedürü", SiraNo = 14, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Entegre Hedefleri ve Planlama Prosedürü", Aciklama = "PR.09 Entegre Hedefleri ve Planlama Prosedürü", SiraNo = 15, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Tehlike Tanımlaması ve Risk Değerlendirme Prosedürü", Aciklama = "PR.10 Tehlike Tanımlaması ve Risk Değerlendirme Prosedürü", SiraNo = 16, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Acil Durum Prosedürü", Aciklama = "PR.11 Acil Durum Prosedürü", SiraNo = 17, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Değişim Yönetimi Prosedürü", Aciklama = "PR.12 Değişim Yönetimi Prosedürü", SiraNo = 18, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Satın Alma Prosedürü", Aciklama = "PR.13 Satın Alma Prosedürü", SiraNo = 19, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Sürekli İyileştirme Prosedürü", Aciklama = "PR.14 Sürekli İyileştirme Prosedürü", SiraNo = 20, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Prosesler (PRSS)
            new DokumanTipi { TipAdi = "İdari ve Mali İşler Prosesi", Aciklama = "PRSS.01 İdari ve Mali İşler Prosesi", SiraNo = 21, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Entegre Yönetim Sistemi Güvence Prosesi", Aciklama = "PRSS.02 Entegre Yönetim Sistemi Güvence Prosesi", SiraNo = 22, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Entegre Yönetim Sistemi Kontrol Prosesi", Aciklama = "PRSS.03 Entegre Yönetim Sistemi Kontrol Prosesi", SiraNo = 23, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Satın Alma Prosesi", Aciklama = "PRSS.04 Satın Alma Prosesi", SiraNo = 24, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İş Sağlığı ve Çevre Prosesi", Aciklama = "PRSS.05 İş Sağlığı ve Çevre Prosesi", SiraNo = 25, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kalite Güvence Prosesi", Aciklama = "PRSS.06 Kalite Güvence Prosesi", SiraNo = 26, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Eğitim Prosesi", Aciklama = "PRSS.07 Eğitim Prosesi", SiraNo = 27, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Atık Yönetim Prosesi", Aciklama = "PRSS.08 Atık Yönetim Prosesi", SiraNo = 28, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Acil Durum Prosesi", Aciklama = "PRSS.09 Acil Durum Prosesi", SiraNo = 29, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İletişim Ağı Prosesi", Aciklama = "PRSS.10 İletişim Ağı Prosesi", SiraNo = 30, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Performans Değerlendirme Prosesi", Aciklama = "PRSS.11 Performans Değerlendirme Prosesi", SiraNo = 31, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Risk Yönetim Prosesi", Aciklama = "PRSS.12 Risk Yönetim Prosesi", SiraNo = 32, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Formlar (FRM)
            new DokumanTipi { TipAdi = "Entegre Sistem Hedefleri Formu", Aciklama = "FRM.01 Entegre Sistem Hedefleri Formu", SiraNo = 33, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İç Tetkik Denetim Formu", Aciklama = "FRM.02 İç Tetkik Denetim Formu", SiraNo = 34, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İç Tetkik Soru Formu", Aciklama = "FRM.03 İç Tetkik Soru Formu", SiraNo = 35, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Satın Alma ve Teknik Şartname", Aciklama = "FRM.04 Satın Alma ve Teknik Şartname", SiraNo = 36, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Teklif İsteme Formu", Aciklama = "FRM.05 Teklif İsteme Formu", SiraNo = 37, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Tedarikçi Değerlendirme Formu", Aciklama = "FRM.06 Tedarikçi Değerlendirme Formu", SiraNo = 38, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Personel Talep Formu", Aciklama = "FRM.07 Personel Talep Formu", SiraNo = 39, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Veli Şikayetleri ve Öneri Formu", Aciklama = "FRM.08 Veli Şikayetleri ve Öneri Formu", SiraNo = 40, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İç Tetkik Katılım Formu", Aciklama = "FRM.09 İç Tetkik Katılım Formu", SiraNo = 41, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kurum İçi Satın Alma Talep Formu", Aciklama = "FRM.10 Kurum İçi Satın Alma Talep Formu", SiraNo = 42, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Düzeltici ve Önleyici Faaliyet Formu", Aciklama = "FRM.11 Düzeltici ve Önleyici Faaliyet Formu", SiraNo = 43, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Düzeltici Faaliyet Takip Formu", Aciklama = "FRM.12 Düzeltici Faaliyet Takip Formu", SiraNo = 44, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yangın Tüpü Kontrol Formu", Aciklama = "FRM.13 Yangın Tüpü Kontrol Formu", SiraNo = 45, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Uygunsuzluk Formu", Aciklama = "FRM.14 Uygunsuzluk Formu", SiraNo = 46, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Ramak Kala Formu", Aciklama = "FRM.15 Ramak Kala Formu", SiraNo = 47, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İptal Edilen Dokümanlar Formu", Aciklama = "FRM.16 İptal Edilen Dokümanlar Formu", SiraNo = 48, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Girdi Kontrol Formu", Aciklama = "FRM.17 Girdi Kontrol Formu", SiraNo = 49, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yazışma Formu", Aciklama = "FRM.18 Yazışma Formu", SiraNo = 50, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Döküman Dağıtım Formu", Aciklama = "FRM.19 Döküman Dağıtım Formu", SiraNo = 51, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İç Yazışma Formu", Aciklama = "FRM.20 İç Yazışma Formu", SiraNo = 52, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Ramak Kala Takip Formu", Aciklama = "FRM.21 Ramak Kala Takip Formu", SiraNo = 53, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İş Kazası Meslek Hastalıkları Bildirim Formu", Aciklama = "FRM.22 İş Kazası Meslek Hastalıkları Bildirim Formu", SiraNo = 54, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Çalışan Temsilcisi Danışma ve Sonuç Formu", Aciklama = "FRM.23 Çalışan Temsilcisi Danışma ve Sonuç Formu", SiraNo = 55, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Tehlike Tanımlama ve Risk Değerlendirme Formu", Aciklama = "FRM.24 Tehlike Tanımlama ve Risk Değerlendirme Formu", SiraNo = 56, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kök Neden Analiz Formu", Aciklama = "FRM.25 Kök Neden Analiz Formu", SiraNo = 57, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Personel Yetkinlik Formu", Aciklama = "FRM.26 Personel Yetkinlik Formu", SiraNo = 58, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Sistem Tanımları Formu", Aciklama = "FRM.27 Sistem Tanımları Formu", SiraNo = 59, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Personel Eğitim İhtiyaç Talep Formu", Aciklama = "FRM.28 Personel Eğitim İhtiyaç Talep Formu", SiraNo = 60, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Personel Eğitim Katılım Talep Formu", Aciklama = "FRM.29 Personel Eğitim Katılım Talep Formu", SiraNo = 61, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Personel Eğitim Değerlendirme Formu", Aciklama = "FRM.30 Personel Eğitim Değerlendirme Formu", SiraNo = 62, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Çalışma Taahütnamesi", Aciklama = "FRM.31 Çalışma Taahütnamesi", SiraNo = 63, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Çalışanların Öneri ve Geribildirim Formu", Aciklama = "FRM.32 Çalışanların Öneri ve Geribildirim Formu", SiraNo = 64, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İSG Kurul Toplantı Çağrı Formu", Aciklama = "FRM.33 İSG Kurul Toplantı Çağrı Formu", SiraNo = 65, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İSG Kurul Toplantı Karar Formu", Aciklama = "FRM.34 İSG Kurul Toplantı Karar Formu", SiraNo = 66, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Talimatlar (TLM)
            new DokumanTipi { TipAdi = "Acil Durum Yangın Talimatı", Aciklama = "TLM.01 Acil Durum Yangın Talimatı", SiraNo = 67, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Bilgisayar Kullanım Talimatı", Aciklama = "TLM.02 Bilgisayar Kullanım Talimatı", SiraNo = 68, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "El Aletleri Kullanma Talimatı", Aciklama = "TLM.03 El Aletleri Kullanma Talimatı", SiraNo = 69, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Elektrikli Cihaz ve Makinelerin Kullanma Talimatı", Aciklama = "TLM.04 Elektrikli Cihaz ve Makinelerin Kullanma Talimatı", SiraNo = 70, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Etkileşimli Tahta Kullanım Talimatı", Aciklama = "TLM.05 Etkileşimli Tahta Kullanım Talimatı", SiraNo = 71, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Fotokopi Makinası Kullanım Talimatı", Aciklama = "TLM.06 Fotokopi Makinası Kullanım Talimatı", SiraNo = 72, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İlk Yardım Talimatı", Aciklama = "TLM.07 İlk Yardım Talimatı", SiraNo = 73, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kaza Önleme Talimatı", Aciklama = "TLM.08 Kaza Önleme Talimatı", SiraNo = 74, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Sınıf Kullanım Talimatı", Aciklama = "TLM.09 Sınıf Kullanım Talimatı", SiraNo = 75, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Tuvalet-Lavabo Temizlik Talimatı", Aciklama = "TLM.10 Tuvalet-Lavabo Temizlik Talimatı", SiraNo = 76, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yangın Dolabı Talimatı", Aciklama = "TLM.11 Yangın Dolabı Talimatı", SiraNo = 77, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Ziyaretçi Giriş-Çıkış Talimatı", Aciklama = "TLM.12 Ziyaretçi Giriş-Çıkış Talimatı", SiraNo = 78, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Güvenlik Görevlisi Talimatı", Aciklama = "TLM.13 Güvenlik Görevlisi Talimatı", SiraNo = 79, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Acil Durum Tahliye Talimatı", Aciklama = "TLM.14 Acil Durum Tahliye Talimatı", SiraNo = 80, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Güvenlik Kuralları ve İdari Kurallar Talimatı", Aciklama = "TLM.15 Güvenlik Kuralları ve İdari Kurallar Talimatı", SiraNo = 81, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Sınıf İçi Davranış Kuralları Talimatı", Aciklama = "TLM.16 Sınıf İçi Davranış Kuralları Talimatı", SiraNo = 82, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Genel Davranış Kuralları Talimatı", Aciklama = "TLM.17 Genel Davranış Kuralları Talimatı", SiraNo = 83, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kılık-Kıyafet Kuralları Talimatı", Aciklama = "TLM.18 Kılık-Kıyafet Kuralları Talimatı", SiraNo = 84, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Nöbetçi Öğrenci Görev Talimatı", Aciklama = "TLM.19 Nöbetçi Öğrenci Görev Talimatı", SiraNo = 85, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Sınav Kuralları Talimatı", Aciklama = "TLM.20 Sınav Kuralları Talimatı", SiraNo = 86, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kütüphane Kuralları Talimatı", Aciklama = "TLM.21 Kütüphane Kuralları Talimatı", SiraNo = 87, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Projeksiyon Cihazı Kullanım Talimatı", Aciklama = "TLM.22 Projeksiyon Cihazı Kullanım Talimatı", SiraNo = 88, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Bilgisayar Laboratuvarı Kullanım Talimatı", Aciklama = "TLM.23 Bilgisayar Laboratuvarı Kullanım Talimatı", SiraNo = 89, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Arşiv Kullanım Talimatı", Aciklama = "TLM.24 Arşiv Kullanım Talimatı", SiraNo = 90, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Bakım Onarım İşlerinde Çalışma Talimatı", Aciklama = "TLM.25 Bakım Onarım İşlerinde Çalışma Talimatı", SiraNo = 91, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Oksijen Tüpü Kullanım Talimatı", Aciklama = "TLM.26 Oksijen Tüpü Kullanım Talimatı", SiraNo = 92, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Atölye Çalışma Talimatı", Aciklama = "TLM.27 Atölye Çalışma Talimatı", SiraNo = 93, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Batikon Kullanım Talimatı", Aciklama = "TLM.28 Batikon Kullanım Talimatı", SiraNo = 94, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Hijyenik El Yıkama Talimatı", Aciklama = "TLM.29 Hijyenik El Yıkama Talimatı", SiraNo = 95, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Giyotin Kullanma Talimatı", Aciklama = "TLM.30 Giyotin Kullanma Talimatı", SiraNo = 96, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Elektrikli Aletlerin Kullanma Talimatı", Aciklama = "TLM.31 Elektrikli Aletlerin Kullanma Talimatı", SiraNo = 97, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yazıcı Kullanma Talimatı", Aciklama = "TLM.32 Yazıcı Kullanma Talimatı", SiraNo = 98, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Sabotaj Acil Durum Talimatı", Aciklama = "TLM.33 Sabotaj Acil Durum Talimatı", SiraNo = 99, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kazan Dairesi Kullanma Talimatı", Aciklama = "TLM.34 Kazan Dairesi Kullanma Talimatı", SiraNo = 100, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Matkap Makinası Kullanım Talimatı", Aciklama = "TLM.35 Matkap Makinası Kullanım Talimatı", SiraNo = 101, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kimyasal Maddeleri Depolama Kullanma Talimatı", Aciklama = "TLM.36 Kimyasal Maddeleri Depolama Kullanma Talimatı", SiraNo = 102, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yangın Cihazı Kullanma Talimatı", Aciklama = "TLM.37 Yangın Cihazı Kullanma Talimatı", SiraNo = 103, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Taşlama Tezgahı Kullanım Talimatı", Aciklama = "TLM.38 Taşlama Tezgahı Kullanım Talimatı", SiraNo = 104, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "El Testeresi ile Çalışma Talimatı", Aciklama = "TLM.39 El Testeresi ile Çalışma Talimatı", SiraNo = 105, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "El Breyzi Makinası Çalışma Talimatı", Aciklama = "TLM.40 El Breyzi Makinası Çalışma Talimatı", SiraNo = 106, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kompresör Çalıştırma Talimatı", Aciklama = "TLM.41 Kompresör Çalıştırma Talimatı", SiraNo = 107, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Daire Testere Makinası Kullanım Talimatı", Aciklama = "TLM.42 Daire Testere Makinası Kullanım Talimatı", SiraNo = 108, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Dikey Delik Makinası Kullanım Talimatı", Aciklama = "TLM.43 Dikey Delik Makinası Kullanım Talimatı", SiraNo = 109, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Nöbetçi Öğretmen Görev Talimatı", Aciklama = "TLM.44 Nöbetçi Öğretmen Görev Talimatı", SiraNo = 110, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kazan Daireleri Yangın Güvenlik Talimatı", Aciklama = "TLM.45 Kazan Daireleri Yangın Güvenlik Talimatı", SiraNo = 111, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Elektrik Panolarında Güvenli Kullanım Talimatı", Aciklama = "TLM.46 Elektrik Panolarında Güvenli Kullanım Talimatı", SiraNo = 112, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Şemalar (OŞM)
            new DokumanTipi { TipAdi = "Entegre Yönetim Sistemi Organizasyon Şeması", Aciklama = "OŞM.01 Entegre Yönetim Sistemi Organizasyon Şeması", SiraNo = 113, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Acil Durum Görevlilerinin Organizasyon Şeması", Aciklama = "OŞM.02 Acil Durum Görevlilerinin Organizasyon Şeması", SiraNo = 114, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Risk Değerlendirme Organizasyon Şeması", Aciklama = "OŞM.03 Risk Değerlendirme Organizasyon Şeması", SiraNo = 115, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Proses Organizasyon Şeması", Aciklama = "OŞM.04 Proses Organizasyon Şeması", SiraNo = 116, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Görev Tanımları (GRT)
            new DokumanTipi { TipAdi = "Entegre Sorumlusu Görev Tanımı", Aciklama = "GRT.01 Entegre Sorumlusu Görev Tanımı", SiraNo = 117, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Okul Müdürü Görev Tanımı", Aciklama = "GRT.02 Okul Müdürü Görev Tanımı", SiraNo = 118, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Müdür Yardımcısı Görev Tanımı", Aciklama = "GRT.03 Müdür Yardımcısı Görev Tanımı", SiraNo = 119, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Öğretmen Görev Tanımı", Aciklama = "GRT.04 Öğretmen Görev Tanımı", SiraNo = 120, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Nöbetçi Öğretmen Görev Tanımı", Aciklama = "GRT.05 Nöbetçi Öğretmen Görev Tanımı", SiraNo = 121, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Temizlik Görevlisi Görev Tanımı", Aciklama = "GRT.06 Temizlik Görevlisi Görev Tanımı", SiraNo = 122, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Risk Değerlendirme Ekibi Görev Tanımı", Aciklama = "GRT.07 Risk Değerlendirme Ekibi Görev Tanımı", SiraNo = 123, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İlk Yardım Ekibi Görev Tanımı", Aciklama = "GRT.08 İlk Yardım Ekibi Görev Tanımı", SiraNo = 124, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yangın ve Söndürme Ekibi Görev Tanımı", Aciklama = "GRT.09 Yangın ve Söndürme Ekibi Görev Tanımı", SiraNo = 125, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kurtarma Ekibi Görev Tanımı", Aciklama = "GRT.10 Kurtarma Ekibi Görev Tanımı", SiraNo = 126, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Koruma, Arama ve Tahliye Ekibi Görev Tanımı", Aciklama = "GRT.11 Koruma, Arama ve Tahliye Ekibi Görev Tanımı", SiraNo = 127, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Güvenlik Görevlisi Görev Tanımı", Aciklama = "GRT.12 Güvenlik Görevlisi Görev Tanımı", SiraNo = 128, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Planlar (PLN)
            new DokumanTipi { TipAdi = "Ana Sınıfı Aylık Planı", Aciklama = "PLN.01 Ana Sınıfı Aylık Planı", SiraNo = 129, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Acil Durum Tahliye Planı", Aciklama = "PLN.02 Acil Durum Tahliye Planı", SiraNo = 130, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İç Tetkik Planı", Aciklama = "PLN.03 İç Tetkik Planı", SiraNo = 131, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Eğitim Planı", Aciklama = "PLN.04 Eğitim Planı", SiraNo = 132, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Entegre Yıllık Çalışma Planı", Aciklama = "PLN.05 Entegre Yıllık Çalışma Planı", SiraNo = 133, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Çevre Boyut Değerlendirme Faaliyet Planı", Aciklama = "PLN.06 Çevre Boyut Değerlendirme Faaliyet Planı", SiraNo = 134, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Bireyselleştirilmiş Eğitim Programı (B.E.P.) Planı", Aciklama = "PLN.07 Bireyselleştirilmiş Eğitim Programı (B.E.P.) Planı", SiraNo = 135, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Stratejik Planı", Aciklama = "PLN.08 Stratejik Planı", SiraNo = 136, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yangın İç Düzenlemesi Planı", Aciklama = "PLN.09 Yangın İç Düzenlemesi Planı", SiraNo = 137, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Sivil Savunma Planı", Aciklama = "PLN.10 Sivil Savunma Planı", SiraNo = 138, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Sabotaj Planı", Aciklama = "PLN.11 Sabotaj Planı", SiraNo = 139, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Atık Yönetim Planı", Aciklama = "PLN.12 Atık Yönetim Planı", SiraNo = 140, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Raporlar (RPR)
            new DokumanTipi { TipAdi = "İç Tetkik Sonuç Raporu", Aciklama = "RPR.01 İç Tetkik Sonuç Raporu", SiraNo = 141, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yönetim Sistemi Performans Raporu", Aciklama = "RPR.02 Yönetim Sistemi Performans Raporu", SiraNo = 142, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kaza Analiz Raporu", Aciklama = "RPR.03 Kaza Analiz Raporu", SiraNo = 143, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Ders Kesim Raporu", Aciklama = "RPR.04 Ders Kesim Raporu", SiraNo = 144, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yıl Sonu Değerlendirme Raporu", Aciklama = "RPR.05 Yıl Sonu Değerlendirme Raporu", SiraNo = 145, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Gelişim Raporu", Aciklama = "RPR.06 Gelişim Raporu", SiraNo = 146, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Genel Performans Raporu", Aciklama = "RPR.07 Genel Performans Raporu", SiraNo = 147, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Tutanaklar (TUT)
            new DokumanTipi { TipAdi = "YGG Toplantı Duyuru Tutanağı", Aciklama = "TUT.01 YGG Toplantı Duyuru Tutanağı", SiraNo = 148, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "YGG Toplantı Tutanağı", Aciklama = "TUT.02 YGG Toplantı Tutanağı", SiraNo = 149, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kazalının İfade Tutanağı", Aciklama = "TUT.03 Kazalının İfade Tutanağı", SiraNo = 150, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İş Kazası (Olay) Tutanak ve Formu", Aciklama = "TUT.04 İş Kazası (Olay) Tutanak ve Formu", SiraNo = 151, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kaza Tanığı İfade Tutanağı", Aciklama = "TUT.05 Kaza Tanığı İfade Tutanağı", SiraNo = 152, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Öğrenci Seçim Tutanakları", Aciklama = "TUT.06 Öğrenci Seçim Tutanakları", SiraNo = 153, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Ramak Kala Olay Tutanakları", Aciklama = "TUT.07 Ramak Kala Olay Tutanakları", SiraNo = 154, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İş Güvenliği Talimatı ve Tutanağı", Aciklama = "TUT.08 İş Güvenliği Talimatı ve Tutanağı", SiraNo = 155, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Kaza Tespit Tutanağı", Aciklama = "TUT.09 Kaza Tespit Tutanağı", SiraNo = 156, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Disiplin Tutanağı", Aciklama = "TUT.10 Disiplin Tutanağı", SiraNo = 157, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Çalışan Temsilcisi Seçim Tutanağı", Aciklama = "TUT.11 Çalışan Temsilcisi Seçim Tutanağı", SiraNo = 158, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Zümreler (ZÜM)
            new DokumanTipi { TipAdi = "Ana Sınıfı Zümre Toplantısı", Aciklama = "ZÜM.01 Ana Sınıfı Zümre Toplantısı", SiraNo = 159, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Listeler (LST)
            new DokumanTipi { TipAdi = "İhtiyaç ve Beklenti Listesi", Aciklama = "LST.01 İhtiyaç ve Beklenti Listesi", SiraNo = 160, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Dış Kaynaklı Doküman Listesi", Aciklama = "LST.02 Dış Kaynaklı Doküman Listesi", SiraNo = 161, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "E-mail Listesi", Aciklama = "LST.03 E-mail Listesi", SiraNo = 162, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Doküman Listesi", Aciklama = "LST.04 Doküman Listesi", SiraNo = 163, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İzleme ve Ölçme Listesi", Aciklama = "LST.05 İzleme ve Ölçme Listesi", SiraNo = 164, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Öğretmen (İmza) Personel Listesi", Aciklama = "LST.06 Öğretmen (İmza) Personel Listesi", SiraNo = 165, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Acil Durum Ekip Listesi", Aciklama = "LST.07 Acil Durum Ekip Listesi", SiraNo = 166, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Çalışma Ortamı Riskini Azaltma Listesi", Aciklama = "LST.08 Çalışma Ortamı Riskini Azaltma Listesi", SiraNo = 167, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "DÖF Düzeltici Faaliyet Listesi", Aciklama = "LST.09 DÖF Düzeltici Faaliyet Listesi", SiraNo = 168, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yasal ve Diğer Şartlar Listesi", Aciklama = "LST.10 Yasal ve Diğer Şartlar Listesi", SiraNo = 169, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Görev Tebliğ (GRT)
            new DokumanTipi { TipAdi = "Acil Durum Ekibi Görev Tebliği", Aciklama = "GRT.01 Acil Durum Ekibi Görev Tebliği", SiraNo = 170, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Entegre Yönetim Sistemi Görev Tebliği", Aciklama = "GRT.02 Entegre Yönetim Sistemi Görev Tebliği", SiraNo = 171, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Risk Ekibi Görev Tebliği", Aciklama = "GRT.03 Risk Ekibi Görev Tebliği", SiraNo = 172, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Duyurular (DUY)
            new DokumanTipi { TipAdi = "Entegre Politika Duyurusu", Aciklama = "DUY.01 Entegre Politika Duyurusu", SiraNo = 173, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Başvuru Yapıldığı Duyuru", Aciklama = "DUY.02 Başvuru Yapıldığı Duyuru", SiraNo = 174, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İç Tetkik Denetim Toplantısı Duyurusu", Aciklama = "DUY.03 İç Tetkik Denetim Toplantısı Duyurusu", SiraNo = 175, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İç Tetkik Planı Duyurusu", Aciklama = "DUY.04 İç Tetkik Planı Duyurusu", SiraNo = 176, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Çalışan Temsilcisi Seçim Duyurusu", Aciklama = "DUY.05 Çalışan Temsilcisi Seçim Duyurusu", SiraNo = 177, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Okul Genel Toplantılar (OGT)
            new DokumanTipi { TipAdi = "Okul Genel Kurulu", Aciklama = "OGT.01 Okul Genel Kurulu", SiraNo = 178, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Entegre Genel Toplantıları", Aciklama = "OGT.02 Entegre Genel Toplantıları", SiraNo = 179, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Sosyal Etkinlik Toplantısı", Aciklama = "OGT.03 Sosyal Etkinlik Toplantısı", SiraNo = 180, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Disiplin Kurul Toplantısı", Aciklama = "OGT.04 Disiplin Kurul Toplantısı", SiraNo = 181, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Okul Aile Birliği Toplantısı", Aciklama = "OGT.05 Okul Aile Birliği Toplantısı", SiraNo = 182, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Onur Kurulu Toplantısı", Aciklama = "OGT.06 Onur Kurulu Toplantısı", SiraNo = 183, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Fiyat Belirleme Komisyonu Toplantısı", Aciklama = "OGT.07 Fiyat Belirleme Komisyonu Toplantısı", SiraNo = 184, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Krize Müdahale Toplantısı", Aciklama = "OGT.08 Krize Müdahale Toplantısı", SiraNo = 185, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Belgeler (BLG)
            new DokumanTipi { TipAdi = "Tebliğ-Tebellüğ", Aciklama = "BLG.01 Tebliğ-Tebellüğ", SiraNo = 186, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Mebbis Şifre", Aciklama = "BLG.02 Mebbis Şifre", SiraNo = 187, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İçtetkik Gizlilik ve Tarafsızlık Sözleşmesi Belgesi", Aciklama = "BLG.03 İçtetkik Gizlilik ve Tarafsızlık Sözleşmesi Belgesi", SiraNo = 188, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Revizyon Tablosu", Aciklama = "BLG.04 Revizyon Tablosu", SiraNo = 189, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Yüklenici ile Yapılan İSG Sözleşmesi", Aciklama = "BLG.05 Yüklenici ile Yapılan İSG Sözleşmesi", SiraNo = 190, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Tutanak Belgesi", Aciklama = "BLG.06 Tutanak Belgesi", SiraNo = 191, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Entegre Sorumluluk Belgesi", Aciklama = "BLG.07 Entegre Sorumluluk Belgesi", SiraNo = 192, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Gelişim Gözlem Formu", Aciklama = "BLG.08 Gelişim Gözlem Formu", SiraNo = 193, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Dilekçeler (DLK)
            new DokumanTipi { TipAdi = "Veli İzin Dilekçesi", Aciklama = "DLK.01 Veli İzin Dilekçesi", SiraNo = 194, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Nakil Dilekçesi", Aciklama = "DLK.02 Nakil Dilekçesi", SiraNo = 195, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Genel Amaçlı Dilekçe", Aciklama = "DLK.03 Genel Amaçlı Dilekçe", SiraNo = 196, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Çizelgeler (ÇZG)
            new DokumanTipi { TipAdi = "Toplantı İmza Çizelgeleri", Aciklama = "ÇZG.01 Toplantı İmza Çizelgeleri", SiraNo = 197, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Belirli Gün ve Haftalar", Aciklama = "ÇZG.02 Belirli Gün ve Haftalar", SiraNo = 198, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Devamsızlık Nedenleri Anketi Çizelgesi", Aciklama = "ÇZG.03 Devamsızlık Nedenleri Anketi Çizelgesi", SiraNo = 199, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Öğretmen Nöbet Çizelgesi", Aciklama = "ÇZG.04 Öğretmen Nöbet Çizelgesi", SiraNo = 200, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Aylık Temizlik Çizelgesi", Aciklama = "ÇZG.05 Aylık Temizlik Çizelgesi", SiraNo = 201, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Anketler (ANK)
            new DokumanTipi { TipAdi = "Personele Yönelik Entegre Farkındalık Anketi", Aciklama = "ANK.01 Personele Yönelik Entegre Farkındalık Anketi", SiraNo = 202, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Personele Yönelik Entegre Farkındalık Değerlendirme Anketi", Aciklama = "ANK.02 Personele Yönelik Entegre Farkındalık Değerlendirme Anketi", SiraNo = 203, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Öğretmen Beklenti Anketi", Aciklama = "ANK.03 Öğretmen Beklenti Anketi", SiraNo = 204, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Öğretmen Beklenti Sonuç", Aciklama = "ANK.04 Öğretmen Beklenti Sonuç", SiraNo = 205, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Eğitimler (EĞT)
            new DokumanTipi { TipAdi = "Risk Değerlendirme Ekibi Eğitimi Katılım", Aciklama = "EĞT.01 Risk Değerlendirme Ekibi Eğitimi Katılım", SiraNo = 206, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Risk Eğitim Katılım Belgesi", Aciklama = "EĞT.02 Risk Eğitim Katılım Belgesi", SiraNo = 207, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "İş Başı (Oryantasyon) Eğitimi", Aciklama = "EĞT.03 İş Başı (Oryantasyon) Eğitimi", SiraNo = 208, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            // Diğer
            new DokumanTipi { TipAdi = "Resmi Yazı", Aciklama = "Resmi yazışmalar", SiraNo = 4, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Rapor", Aciklama = "Rapor dokümanları", SiraNo = 5, AktifMi = true, OlusturmaTarihi = DateTime.Now },
            new DokumanTipi { TipAdi = "Talimat", Aciklama = "Talimat dokümanları", SiraNo = 6, AktifMi = true, OlusturmaTarihi = DateTime.Now }
        };

        foreach (var tip in gerekliTipler)
        {
            // Eğer bu tip adı ile kayıt yoksa ekle
            if (!mevcutTipler.Any(t => t.TipAdi == tip.TipAdi))
            {
                dokumanTipiService.Add(tip);
            }
        }
        */
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Seed kullanıcıları oluşturulurken hata oluştu.");
    }
}

app.Run();
