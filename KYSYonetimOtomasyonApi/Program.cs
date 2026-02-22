using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyon.BusinessLayer.Concrete;
using KYSYonetimOtomasyon.Infrastructure;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
    { 
        Title = "KYS Yönetim Otomasyonu API", 
        Version = "v1",
        Description = "KYS (Kalite Yönetim Sistemi) Yönetim Otomasyonu REST API",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "KYS Yönetim Otomasyonu",
            Email = "info@kysotomasyon.com"
        }
    });
    
    // XML dokümantasyon desteği (opsiyonel)
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
    
    // IFormFile için Swagger desteği
    c.OperationFilter<KYSYonetimOtomasyonApi.Filters.FileUploadOperationFilter>();
});

// CORS yapılandırması
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
    ?? new[] { "http://localhost:5000", "https://localhost:5001" };
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// DataAccess (DbContext + Repository'ler) Infrastructure üzerinden
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
}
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
builder.Services.AddScoped<IIcTetkikGorevlisiService, IcTetkikGorevlisiManager>();
builder.Services.AddScoped<IIcTetkikBelgesiService, IcTetkikBelgesiManager>();
builder.Services.AddScoped<IIcTetkikGorevlisiAtamaService, IcTetkikGorevlisiAtamaManager>();
builder.Services.AddScoped<IDokumanDegerlendirmeService, DokumanDegerlendirmeManager>();
builder.Services.AddScoped<IMenuAciklamaService, MenuAciklamaManager>();
builder.Services.AddScoped<IKurulumRehberiService, KurulumRehberiManager>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS
app.UseCors("AllowSpecificOrigins");

// Exception handling middleware (basit versiyon - ileride geliştirilebilir)
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new
        {
            success = false,
            message = "Bir hata oluştu",
            error = ex.Message
        }));
    }
});

app.UseAuthorization();

app.MapControllers();

app.Run();
