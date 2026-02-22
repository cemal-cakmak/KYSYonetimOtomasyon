using KYSYonetim.DtoLayer.Dtos.Sablon;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SablonController : ControllerBase
    {
        private readonly ISablonService _sablonService;

        public SablonController(ISablonService sablonService)
        {
            _sablonService = sablonService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var sablonlar = _sablonService.GetAll();
            var result = sablonlar.Select(s => new SablonGetDto
            {
                SablonId = s.SablonId,
                SablonAdi = s.SablonAdi,
                SablonDosyaYolu = s.SablonDosyaYolu,
                SablonTipi = s.SablonTipi,
                Aciklama = s.Aciklama,
                AktifMi = s.AktifMi,
                OlusturmaTarihi = s.OlusturmaTarihi
            }).ToList();

            return Ok(ApiResponse<List<SablonGetDto>>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var sablon = _sablonService.GetById(id);
            if (sablon == null)
                return NotFound(ApiResponse<SablonGetDto>.ErrorResponse("Şablon bulunamadı"));

            var result = new SablonGetDto
            {
                SablonId = sablon.SablonId,
                SablonAdi = sablon.SablonAdi,
                SablonDosyaYolu = sablon.SablonDosyaYolu,
                SablonTipi = sablon.SablonTipi,
                Aciklama = sablon.Aciklama,
                AktifMi = sablon.AktifMi,
                OlusturmaTarihi = sablon.OlusturmaTarihi
            };

            return Ok(ApiResponse<SablonGetDto>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] SablonCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<SablonGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var sablon = new Sablon
            {
                SablonAdi = dto.SablonAdi,
                SablonDosyaYolu = dto.SablonDosyaYolu,
                SablonTipi = dto.SablonTipi,
                Aciklama = dto.Aciklama,
                AktifMi = dto.AktifMi,
                OlusturmaTarihi = DateTime.Now
            };

            _sablonService.Add(sablon);
            var createdDto = new SablonGetDto
            {
                SablonId = sablon.SablonId,
                SablonAdi = sablon.SablonAdi,
                SablonDosyaYolu = sablon.SablonDosyaYolu,
                SablonTipi = sablon.SablonTipi,
                Aciklama = sablon.Aciklama,
                AktifMi = sablon.AktifMi,
                OlusturmaTarihi = sablon.OlusturmaTarihi
            };
            return CreatedAtAction(nameof(GetById), new { id = sablon.SablonId }, 
                ApiResponse<SablonGetDto>.SuccessResponse(createdDto, "Şablon başarıyla oluşturuldu"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var sablon = _sablonService.GetById(id);
            if (sablon == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Şablon bulunamadı"));

            _sablonService.Delete(sablon);
            return Ok(ApiResponse.SuccessResponse("Şablon başarıyla silindi"));
        }
    }
}

