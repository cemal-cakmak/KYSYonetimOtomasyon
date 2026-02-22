using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyon.BusinessLayer.Concrete;
using KYSYonetim.EntityLayer.Constants;
using Microsoft.Extensions.Logging;
using System.Linq;
using QuestPDF.Infrastructure;
using KYSYonetimOtomasyonWebUI.Extensions;
using KYSYonetimOtomasyonWebUI.Hubs;
using KYSYonetimOtomasyonWebUI.Middleware;
using KYSYonetimOtomasyonWebUI.Mappings;
using KYSYonetimOtomasyon.Infrastructure;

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

// DataAccess (DbContext + Repository'ler) - Infrastructure üzerinden
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddKYSDataAccess(connectionString);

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

app.SeedInitialAdminUser();

app.Run();
