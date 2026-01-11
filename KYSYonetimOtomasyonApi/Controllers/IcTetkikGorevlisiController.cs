using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IcTetkikGorevlisiController : ControllerBase
    {
        private readonly IIcTetkikGorevlisiService _gorevlisiService;

        public IcTetkikGorevlisiController(IIcTetkikGorevlisiService gorevlisiService)
        {
            _gorevlisiService = gorevlisiService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var gorevliler = _gorevlisiService.GetAll();
            var result = gorevliler.Select(g => new
            {
                g.IcTetkikGorevlisiId,
                g.Ad,
                g.Soyad,
                g.Email,
                g.Telefon,
                g.Adres,
                g.Unvan,
                g.Notlar,
                g.AktifMi,
                g.OlusturmaTarihi,
                g.GuncellemeTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var gorevlisi = _gorevlisiService.GetById(id);
            if (gorevlisi == null)
                return NotFound(ApiResponse<IcTetkikGorevlisi>.ErrorResponse("İç tetkik görevlisi bulunamadı"));

            var result = new
            {
                gorevlisi.IcTetkikGorevlisiId,
                gorevlisi.Ad,
                gorevlisi.Soyad,
                gorevlisi.Email,
                gorevlisi.Telefon,
                gorevlisi.Adres,
                gorevlisi.Unvan,
                gorevlisi.Notlar,
                gorevlisi.AktifMi,
                gorevlisi.OlusturmaTarihi,
                gorevlisi.GuncellemeTarihi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}/belgeler")]
        public IActionResult GetByIdWithBelgeler(int id)
        {
            var gorevlisi = _gorevlisiService.GetByIdWithBelgeler(id);
            if (gorevlisi == null)
                return NotFound(ApiResponse<IcTetkikGorevlisi>.ErrorResponse("İç tetkik görevlisi bulunamadı"));

            var result = new
            {
                gorevlisi.IcTetkikGorevlisiId,
                gorevlisi.Ad,
                gorevlisi.Soyad,
                gorevlisi.Email,
                gorevlisi.Telefon,
                gorevlisi.Adres,
                gorevlisi.Unvan,
                gorevlisi.Notlar,
                gorevlisi.AktifMi,
                gorevlisi.OlusturmaTarihi,
                gorevlisi.GuncellemeTarihi,
                Belgeler = gorevlisi.IcTetkikGorevlisiBelgeler.Select(b => new
                {
                    b.Id,
                    b.BelgeId,
                    b.BelgeNo,
                    b.BelgeTarihi,
                    b.BelgeVerenKurum,
                    b.Notlar,
                    BelgeAdi = b.Belge?.BelgeAdi
                }).ToList()
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] IcTetkikGorevlisi gorevlisi)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<IcTetkikGorevlisi>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            // Email kontrolü
            var existingGorevlisi = _gorevlisiService.GetByEmail(gorevlisi.Email);
            if (existingGorevlisi != null)
                return BadRequest(ApiResponse<IcTetkikGorevlisi>.ErrorResponse("Bu email adresi zaten kullanılıyor"));

            gorevlisi.OlusturmaTarihi = DateTime.Now;
            gorevlisi.AktifMi = true;

            _gorevlisiService.Add(gorevlisi);
            return CreatedAtAction(nameof(GetById), new { id = gorevlisi.IcTetkikGorevlisiId }, 
                ApiResponse<IcTetkikGorevlisi>.SuccessResponse(gorevlisi, "İç tetkik görevlisi başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] IcTetkikGorevlisi gorevlisi)
        {
            if (id != gorevlisi.IcTetkikGorevlisiId)
                return BadRequest(ApiResponse<IcTetkikGorevlisi>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<IcTetkikGorevlisi>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var existingGorevlisi = _gorevlisiService.GetById(id);
            if (existingGorevlisi == null)
                return NotFound(ApiResponse<IcTetkikGorevlisi>.ErrorResponse("İç tetkik görevlisi bulunamadı"));

            // Email kontrolü (kendisi hariç)
            var existingEmail = _gorevlisiService.GetByEmail(gorevlisi.Email);
            if (existingEmail != null && existingEmail.IcTetkikGorevlisiId != id)
                return BadRequest(ApiResponse<IcTetkikGorevlisi>.ErrorResponse("Bu email adresi zaten kullanılıyor"));

            existingGorevlisi.Ad = gorevlisi.Ad;
            existingGorevlisi.Soyad = gorevlisi.Soyad;
            existingGorevlisi.Email = gorevlisi.Email;
            existingGorevlisi.Telefon = gorevlisi.Telefon;
            existingGorevlisi.Adres = gorevlisi.Adres;
            existingGorevlisi.Unvan = gorevlisi.Unvan;
            existingGorevlisi.Notlar = gorevlisi.Notlar;
            existingGorevlisi.AktifMi = gorevlisi.AktifMi;
            existingGorevlisi.GuncellemeTarihi = DateTime.Now;

            // Şifre değiştirilmişse güncelle
            if (!string.IsNullOrEmpty(gorevlisi.Sifre))
            {
                existingGorevlisi.Sifre = gorevlisi.Sifre;
            }

            _gorevlisiService.Update(existingGorevlisi);
            return Ok(ApiResponse<IcTetkikGorevlisi>.SuccessResponse(existingGorevlisi, "İç tetkik görevlisi başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var gorevlisi = _gorevlisiService.GetById(id);
            if (gorevlisi == null)
                return NotFound(ApiResponse.ErrorResponse("İç tetkik görevlisi bulunamadı"));

            _gorevlisiService.Delete(gorevlisi);
            return Ok(ApiResponse.SuccessResponse("İç tetkik görevlisi başarıyla silindi"));
        }
    }
}

