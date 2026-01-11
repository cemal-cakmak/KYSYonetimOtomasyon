using KYSYonetim.DtoLayer.Dtos.Kullanici;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IKullaniciService _kullaniciService;

        public AuthController(IKullaniciService kullaniciService)
        {
            _kullaniciService = kullaniciService;
        }

        /// <summary>
        /// Kullanıcı girişi yapar
        /// </summary>
        /// <param name="loginDto">Kullanıcı adı ve şifre</param>
        /// <returns>Kullanıcı bilgileri</returns>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var kullanici = _kullaniciService.Login(loginDto.KullaniciAdi, loginDto.Sifre);
            if (kullanici == null)
                return Unauthorized(ApiResponse<object>.ErrorResponse("Kullanıcı adı veya şifre hatalı"));

            // Son giriş tarihini güncelle
            kullanici.SonGirisTarihi = DateTime.Now;
            _kullaniciService.Update(kullanici);

            var result = new
            {
                KullaniciId = kullanici.KullaniciId,
                KullaniciAdi = kullanici.KullaniciAdi,
                Email = kullanici.Email,
                Rol = kullanici.Rol,
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                OkulId = kullanici.OkulId,
                IlkGirisMi = kullanici.IlkGirisMi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result, "Giriş başarılı"));
        }

        /// <summary>
        /// Kullanıcı bilgilerini doğrular (token yerine basit kontrol)
        /// </summary>
        /// <param name="kullaniciId">Kullanıcı ID</param>
        /// <returns>Kullanıcı bilgileri</returns>
        [HttpGet("validate/{kullaniciId}")]
        public IActionResult Validate(int kullaniciId)
        {
            var kullanici = _kullaniciService.GetById(kullaniciId);
            if (kullanici == null || !kullanici.AktifMi)
                return Unauthorized(ApiResponse<object>.ErrorResponse("Kullanıcı bulunamadı veya aktif değil"));

            var result = new
            {
                KullaniciId = kullanici.KullaniciId,
                KullaniciAdi = kullanici.KullaniciAdi,
                Email = kullanici.Email,
                Rol = kullanici.Rol,
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                OkulId = kullanici.OkulId,
                AktifMi = kullanici.AktifMi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }
    }
}

