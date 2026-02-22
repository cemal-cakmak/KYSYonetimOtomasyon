using KYSYonetim.DtoLayer.Dtos.Kullanici;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KullaniciController : ControllerBase
    {
        private readonly IKullaniciService _kullaniciService;

        public KullaniciController(IKullaniciService kullaniciService)
        {
            _kullaniciService = kullaniciService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var kullanicilar = _kullaniciService.GetAllWithOkul();
            var result = kullanicilar.Select(k => new KullaniciGetDto
            {
                KullaniciId = k.KullaniciId,
                KullaniciAdi = k.KullaniciAdi,
                Email = k.Email,
                Rol = k.Rol,
                Ad = k.Ad,
                Soyad = k.Soyad,
                OkulId = k.OkulId,
                OkulAdi = k.Okul?.OkulAdi,
                AktifMi = k.AktifMi,
                OlusturmaTarihi = k.OlusturmaTarihi,
                SonGirisTarihi = k.SonGirisTarihi
            }).ToList();

            return Ok(ApiResponse<List<KullaniciGetDto>>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var kullanici = _kullaniciService.GetById(id);
            if (kullanici == null)
                return NotFound(ApiResponse<KullaniciGetDto>.ErrorResponse("Kullanıcı bulunamadı"));

            var result = new KullaniciGetDto
            {
                KullaniciId = kullanici.KullaniciId,
                KullaniciAdi = kullanici.KullaniciAdi,
                Email = kullanici.Email,
                Rol = kullanici.Rol,
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                OkulId = kullanici.OkulId,
                OkulAdi = kullanici.Okul?.OkulAdi,
                AktifMi = kullanici.AktifMi,
                OlusturmaTarihi = kullanici.OlusturmaTarihi,
                SonGirisTarihi = kullanici.SonGirisTarihi
            };

            return Ok(ApiResponse<KullaniciGetDto>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] KullaniciCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            // Kullanıcı adı kontrolü
            var existingKullanici = _kullaniciService.GetByKullaniciAdi(dto.KullaniciAdi);
            if (existingKullanici != null)
                return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("Bu kullanıcı adı zaten kullanılıyor"));

            // Email kontrolü
            var existingEmail = _kullaniciService.GetByEmail(dto.Email);
            if (existingEmail != null)
                return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("Bu email adresi zaten kullanılıyor"));

            // OkulYetkilisi için OkulId zorunlu
            if (dto.Rol == "OkulYetkilisi" && !dto.OkulId.HasValue)
                return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("Okul yetkilisi için okul seçimi zorunludur"));

            var kullanici = new Kullanici
            {
                KullaniciAdi = dto.KullaniciAdi,
                Email = dto.Email,
                SifreHash = dto.Sifre,
                Rol = dto.Rol,
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                OkulId = dto.OkulId,
                AktifMi = dto.AktifMi,
                OlusturmaTarihi = DateTime.Now,
                IlkGirisMi = dto.Rol == "OkulYetkilisi"
            };

            _kullaniciService.Add(kullanici);
            var createdDto = new KullaniciGetDto
            {
                KullaniciId = kullanici.KullaniciId,
                KullaniciAdi = kullanici.KullaniciAdi,
                Email = kullanici.Email,
                Rol = kullanici.Rol,
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                OkulId = kullanici.OkulId,
                OkulAdi = null,
                AktifMi = kullanici.AktifMi,
                OlusturmaTarihi = kullanici.OlusturmaTarihi,
                SonGirisTarihi = kullanici.SonGirisTarihi
            };
            return CreatedAtAction(nameof(GetById), new { id = kullanici.KullaniciId }, 
                ApiResponse<KullaniciGetDto>.SuccessResponse(createdDto, "Kullanıcı başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] KullaniciUpdateDto dto)
        {
            if (id != dto.KullaniciId)
                return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var kullanici = _kullaniciService.GetById(id);
            if (kullanici == null)
                return NotFound(ApiResponse<KullaniciGetDto>.ErrorResponse("Kullanıcı bulunamadı"));

            // Kullanıcı adı kontrolü (kendisi hariç)
            var existingKullaniciAdi = _kullaniciService.GetByKullaniciAdi(dto.KullaniciAdi);
            if (existingKullaniciAdi != null && existingKullaniciAdi.KullaniciId != id)
                return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("Bu kullanıcı adı zaten kullanılıyor"));

            // Email kontrolü (kendisi hariç)
            var existingEmail = _kullaniciService.GetByEmail(dto.Email);
            if (existingEmail != null && existingEmail.KullaniciId != id)
                return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("Bu email adresi zaten kullanılıyor"));

            // OkulYetkilisi için OkulId zorunlu
            if (dto.Rol == "OkulYetkilisi" && !dto.OkulId.HasValue)
                return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("Okul yetkilisi için okul seçimi zorunludur"));

            kullanici.KullaniciAdi = dto.KullaniciAdi;
            kullanici.Email = dto.Email;
            kullanici.Rol = dto.Rol;
            kullanici.Ad = dto.Ad;
            kullanici.Soyad = dto.Soyad;
            kullanici.OkulId = dto.OkulId;
            kullanici.AktifMi = dto.AktifMi;

            // Şifre değiştirilmişse güncelle
            if (!string.IsNullOrEmpty(dto.Sifre))
            {
                if (dto.Sifre != dto.SifreTekrar)
                    return BadRequest(ApiResponse<KullaniciGetDto>.ErrorResponse("Şifreler eşleşmiyor"));
                
                kullanici.SifreHash = dto.Sifre;
            }

            _kullaniciService.Update(kullanici);
            var updatedDto = new KullaniciGetDto
            {
                KullaniciId = kullanici.KullaniciId,
                KullaniciAdi = kullanici.KullaniciAdi,
                Email = kullanici.Email,
                Rol = kullanici.Rol,
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                OkulId = kullanici.OkulId,
                OkulAdi = kullanici.Okul?.OkulAdi,
                AktifMi = kullanici.AktifMi,
                OlusturmaTarihi = kullanici.OlusturmaTarihi,
                SonGirisTarihi = kullanici.SonGirisTarihi
            };
            return Ok(ApiResponse<KullaniciGetDto>.SuccessResponse(updatedDto, "Kullanıcı başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var kullanici = _kullaniciService.GetById(id);
            if (kullanici == null)
                return NotFound(ApiResponse.ErrorResponse("Kullanıcı bulunamadı"));

            _kullaniciService.Delete(kullanici);
            return Ok(ApiResponse.SuccessResponse("Kullanıcı başarıyla silindi"));
        }
    }
}

