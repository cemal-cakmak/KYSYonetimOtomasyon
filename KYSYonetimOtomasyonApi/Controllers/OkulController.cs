using KYSYonetim.DtoLayer.Dtos.Okul;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OkulController : ControllerBase
    {
        private readonly IOkulService _okulService;

        public OkulController(IOkulService okulService)
        {
            _okulService = okulService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var okullar = _okulService.GetAll();
            var result = okullar.Select(o => new OkulGetDto
            {
                OkulId = o.OkulId,
                OkulAdi = o.OkulAdi,
                Adres = o.Adres,
                Telefon = o.Telefon,
                Email = o.Email,
                CalisanSayisi = o.CalisanSayisi,
                MudurAdi = o.MudurAdi,
                MudurSoyadi = o.MudurSoyadi,
                OlusturmaTarihi = o.OlusturmaTarihi,
                Durum = o.Durum
            }).ToList();

            return Ok(ApiResponse<List<OkulGetDto>>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var okul = _okulService.GetById(id);
            if (okul == null)
                return NotFound(ApiResponse<OkulGetDto>.ErrorResponse("Okul bulunamadı"));

            var result = new OkulGetDto
            {
                OkulId = okul.OkulId,
                OkulAdi = okul.OkulAdi,
                Adres = okul.Adres,
                Telefon = okul.Telefon,
                Email = okul.Email,
                CalisanSayisi = okul.CalisanSayisi,
                MudurAdi = okul.MudurAdi,
                MudurSoyadi = okul.MudurSoyadi,
                OlusturmaTarihi = okul.OlusturmaTarihi,
                Durum = okul.Durum
            };

            return Ok(ApiResponse<OkulGetDto>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] OkulCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<Okul>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var okul = new Okul
            {
                OkulAdi = dto.OkulAdi,
                Adres = dto.Adres,
                Telefon = dto.Telefon,
                Email = dto.Email,
                CalisanSayisi = dto.CalisanSayisi,
                MudurAdi = dto.MudurAdi,
                MudurSoyadi = dto.MudurSoyadi,
                OlusturmaTarihi = DateTime.Now,
                Durum = true
            };

            _okulService.Add(okul);
            return CreatedAtAction(nameof(GetById), new { id = okul.OkulId }, 
                ApiResponse<Okul>.SuccessResponse(okul, "Okul başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] OkulUpdateDto dto)
        {
            if (id != dto.OkulId)
                return BadRequest(ApiResponse<Okul>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<Okul>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var okul = _okulService.GetById(id);
            if (okul == null)
                return NotFound(ApiResponse<Okul>.ErrorResponse("Okul bulunamadı"));

            okul.OkulAdi = dto.OkulAdi;
            okul.Adres = dto.Adres;
            okul.Telefon = dto.Telefon;
            okul.Email = dto.Email;
            okul.CalisanSayisi = dto.CalisanSayisi;
            okul.MudurAdi = dto.MudurAdi;
            okul.MudurSoyadi = dto.MudurSoyadi;
            okul.Durum = dto.Durum;

            _okulService.Update(okul);
            return Ok(ApiResponse<Okul>.SuccessResponse(okul, "Okul başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var okul = _okulService.GetById(id);
            if (okul == null)
                return NotFound(ApiResponse.ErrorResponse("Okul bulunamadı"));

            _okulService.Delete(okul);
            return Ok(ApiResponse.SuccessResponse("Okul başarıyla silindi"));
        }
    }
}

