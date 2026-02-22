using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.EntityFrameWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace KYSYonetimOtomasyon.Infrastructure;

/// <summary>
/// DataAccess katmanı DI kayıtları (DbContext ve Repository'ler).
/// WebUI ve API bu extension'ı kullanır; doğrudan DataAccessLayer tiplerine bağımlı olmaz.
/// </summary>
public static class DataAccessServiceCollectionExtensions
{
    /// <summary>
    /// DbContext ve tüm IXxxDal repository kayıtlarını ekler.
    /// </summary>
    public static IServiceCollection AddKYSDataAccess(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<Context>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        // Repository'ler
        services.AddScoped<IOkulDal, EFOkulDal>();
        services.AddScoped<IBasvuruDal, EFBasvuruDal>();
        services.AddScoped<ISablonDal, EFSablonDal>();
        services.AddScoped<IDinamikAlanDal, EFDinamikAlanDal>();
        services.AddScoped<IOlusturulanDokumanDal, EFOlusturulanDokumanDal>();
        services.AddScoped<IKlasorYapisiDal, EFKlasorYapisiDal>();
        services.AddScoped<IBasvuruDurumLogDal, EFBasvuruDurumLogDal>();
        services.AddScoped<IKullaniciDal, EFKullaniciDal>();
        services.AddScoped<IIlceDal, EFIlceDal>();
        services.AddScoped<IBildirimDal, EFBildirimDal>();
        services.AddScoped<IOtomatikAlanDal, EFOtomatikAlanDal>();
        services.AddScoped<IDokumanTipiDal, EFDokumanTipiDal>();
        services.AddScoped<IDokumanDal, EFDokumanDal>();
        services.AddScoped<IDokumanOnayGecmisiDal, EFDokumanOnayGecmisiDal>();
        services.AddScoped<IDokumanSablonDal, EFDokumanSablonDal>();
        services.AddScoped<ISistemLogDal, EFSistemLogDal>();
        services.AddScoped<IMesajDal, EFMesajDal>();
        services.AddScoped<IIcTetkikBelgesiDal, EFIcTetkikBelgesiDal>();
        services.AddScoped<IIcTetkikGorevlisiDal, EFIcTetkikGorevlisiDal>();
        services.AddScoped<IIcTetkikGorevlisiAtamaDal, EFIcTetkikGorevlisiAtamaDal>();
        services.AddScoped<IDokumanDegerlendirmeDal, EFDokumanDegerlendirmeDal>();
        services.AddScoped<IOkulFizikiYapiDal, EFOkulFizikiYapiDal>();
        services.AddScoped<IOkulPersonelBilgisiDal, EFOkulPersonelBilgisiDal>();
        services.AddScoped<IOkulIcPaydasDal, EFOkulIcPaydasDal>();
        services.AddScoped<IOkulIcPaydasAnketDal, EFOkulIcPaydasAnketDal>();
        services.AddScoped<IOkulDisPaydasAnketDal, EFOkulDisPaydasAnketDal>();
        services.AddScoped<IOkulIlgiliTarafAnaliziDal, EFOkulIlgiliTarafAnaliziDal>();
        services.AddScoped<IOkulRiskDegerlendirmeDal, EFOkulRiskDegerlendirmeDal>();
        services.AddScoped<IOkulDegisiklikDegerlendirmeDal, EFOkulDegisiklikDegerlendirmeDal>();
        services.AddScoped<IOkulKaynakPlanlamaDal, EFOkulKaynakPlanlamaDal>();
        services.AddScoped<IOkulEkipmanEnvanteriDal, EFOkulEkipmanEnvanteriDal>();
        services.AddScoped<IOkulEgitimIhtiyacDal, EFOkulEgitimIhtiyacDal>();
        services.AddScoped<IOkulIletisimDal, EFOkulIletisimDal>();
        services.AddScoped<IOkulDokumanKayitListesiDal, EFOkulDokumanKayitListesiDal>();
        services.AddScoped<IOkulTatbikatDal, EFOkulTatbikatDal>();
        services.AddScoped<IOkulUygunsuzlukDal, EFOkulUygunsuzlukDal>();
        services.AddScoped<IOkulDisPaydasDal, EFOkulDisPaydasDal>();
        services.AddScoped<IOkulİSGAlanDal, EFOkulİSGAlanDal>();
        services.AddScoped<IOkulYasalSartlarDal, EFOkulYasalSartlarDal>();
        services.AddScoped<IOkulIcDisHususIzlemeDal, EFOkulIcDisHususIzlemeDal>();
        services.AddScoped<IOkulIcDisHususDegerlendirmeDal, EFOkulIcDisHususDegerlendirmeDal>();
        services.AddScoped<IKurulumRehberiDal, EFKurulumRehberiDal>();
        services.AddScoped<IMenuAciklamaDal, EFMenuAciklamaDal>();

        return services;
    }
}
