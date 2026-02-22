using KYSYonetim.EntityLayer.Constants;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.Extensions.Logging;

namespace KYSYonetimOtomasyonWebUI.Extensions;

/// <summary>
/// Uygulama başlangıcında gerekli ilk verilerin (örn. admin kullanıcı) oluşturulması.
/// </summary>
public static class DataSeedExtensions
{
    /// <summary>
    /// İlk admin kullanıcısı yoksa oluşturur; varsa şifresini günceller.
    /// </summary>
    public static void SeedInitialAdminUser(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        try
        {
            var kullaniciService = services.GetRequiredService<IKullaniciService>();

            var adminKullanici = kullaniciService.GetByKullaniciAdi("admin");
            if (adminKullanici == null)
            {
                var admin = new Kullanici
                {
                    KullaniciAdi = "admin",
                    Email = "admin@tse.gov.tr",
                    SifreHash = "Admin123!",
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
                adminKullanici.SifreHash = "Admin123!";
                kullaniciService.Update(adminKullanici);
            }
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<WebApplication>>();
            logger.LogError(ex, "Seed: ilk admin kullanıcısı oluşturulurken hata.");
        }
    }
}
