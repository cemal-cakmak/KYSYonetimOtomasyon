using System.Net;
using System.Text.Json;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyonWebUI.Middleware
{
    /// <summary>
    /// Merkezi exception handling middleware
    /// Tüm hataları yakalar ve kullanıcıya anlamlı mesaj gösterir
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly ISistemLogService? _sistemLogService;

        public ExceptionHandlingMiddleware(
            RequestDelegate next, 
            ILogger<ExceptionHandlingMiddleware> logger,
            ISistemLogService? sistemLogService = null)
        {
            _next = next;
            _logger = logger;
            _sistemLogService = sistemLogService;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            var response = context.Response;

            // Hata tipine göre status code belirle
            var statusCode = exception switch
            {
                ArgumentNullException => HttpStatusCode.BadRequest,
                ArgumentException => HttpStatusCode.BadRequest,
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                KeyNotFoundException => HttpStatusCode.NotFound,
                _ => HttpStatusCode.InternalServerError
            };

            response.StatusCode = (int)statusCode;

            // Kullanıcı ID'sini al (varsa)
            var kullaniciIdStr = context.Session?.GetString(SessionKeys.KullaniciId);
            int kullaniciId = 0;
            if (!string.IsNullOrEmpty(kullaniciIdStr) && int.TryParse(kullaniciIdStr, out int parsedId))
            {
                kullaniciId = parsedId;
            }

            // Loglama
            _logger.LogError(exception, 
                "Hata oluştu. Path: {Path}, Method: {Method}, StatusCode: {StatusCode}, KullaniciId: {KullaniciId}",
                context.Request.Path, context.Request.Method, statusCode, kullaniciId);

            // Sistem loguna kaydet (eğer servis mevcut ise)
            try
            {
                if (_sistemLogService != null && kullaniciId > 0)
                {
                    _sistemLogService.AddLog(
                        kullaniciId,
                        "SistemHatasi",
                        $"Hata: {exception.Message}",
                        $"Path: {context.Request.Path}, Method: {context.Request.Method}",
                        "Sistem",
                        "Exception",
                        null,
                        "Hata"
                    );
                }
            }
            catch
            {
                // Sistem log kaydı başarısız olursa sessizce devam et
            }

            // Kullanıcıya gösterilecek mesaj
            var errorMessage = statusCode == HttpStatusCode.InternalServerError
                ? "Bir hata oluştu. Lütfen daha sonra tekrar deneyin."
                : exception.Message;

            // AJAX istekleri için JSON response
            if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || 
                context.Request.Path.StartsWithSegments("/api"))
            {
                var jsonResponse = JsonSerializer.Serialize(new
                {
                    success = false,
                    message = errorMessage,
                    error = exception.GetType().Name
                });

                await context.Response.WriteAsync(jsonResponse);
            }
            else
            {
                // Normal istekler için session'a hata mesajı ekle ve yönlendir
                context.Session?.SetString(SessionKeys.ErrorMessage, errorMessage);
                
                // Home sayfasına yönlendir
                context.Response.Redirect("/Home/Index");
            }
        }
    }

    /// <summary>
    /// Middleware extension method
    /// </summary>
    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}

