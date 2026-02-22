using KYSYonetim.DtoLayer.Dtos.KlasorYapisi;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KlasorYapisiController : ControllerBase
    {
        private readonly IKlasorYapisiService _klasorYapisiService;

        public KlasorYapisiController(IKlasorYapisiService klasorYapisiService)
        {
            _klasorYapisiService = klasorYapisiService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var klasorler = _klasorYapisiService.GetAll();
            var result = klasorler.Select(k => new KlasorYapisiGetDto
            {
                KlasorId = k.KlasorId,
                KlasorAdi = k.KlasorAdi,
                SiraNo = k.SiraNo,
                UstKlasorId = k.UstKlasorId,
                Aciklama = k.Aciklama,
                AktifMi = k.AktifMi
            }).ToList();

            return Ok(ApiResponse<List<KlasorYapisiGetDto>>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var klasor = _klasorYapisiService.GetById(id);
            if (klasor == null)
                return NotFound(ApiResponse<KlasorYapisiGetDto>.ErrorResponse("Klasör bulunamadı"));

            var result = new KlasorYapisiGetDto
            {
                KlasorId = klasor.KlasorId,
                KlasorAdi = klasor.KlasorAdi,
                SiraNo = klasor.SiraNo,
                UstKlasorId = klasor.UstKlasorId,
                Aciklama = klasor.Aciklama,
                AktifMi = klasor.AktifMi
            };

            return Ok(ApiResponse<KlasorYapisiGetDto>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] KlasorYapisiCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<KlasorYapisiGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var klasor = new KlasorYapisi
            {
                KlasorAdi = dto.KlasorAdi,
                SiraNo = dto.SiraNo,
                UstKlasorId = dto.UstKlasorId,
                Aciklama = dto.Aciklama,
                AktifMi = dto.AktifMi
            };

            _klasorYapisiService.Add(klasor);
            var createdDto = new KlasorYapisiGetDto
            {
                KlasorId = klasor.KlasorId,
                KlasorAdi = klasor.KlasorAdi,
                SiraNo = klasor.SiraNo,
                UstKlasorId = klasor.UstKlasorId,
                Aciklama = klasor.Aciklama,
                AktifMi = klasor.AktifMi
            };
            return CreatedAtAction(nameof(GetById), new { id = klasor.KlasorId }, 
                ApiResponse<KlasorYapisiGetDto>.SuccessResponse(createdDto, "Klasör başarıyla oluşturuldu"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var klasor = _klasorYapisiService.GetById(id);
            if (klasor == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Klasör bulunamadı"));

            _klasorYapisiService.Delete(klasor);
            return Ok(ApiResponse.SuccessResponse("Klasör başarıyla silindi"));
        }
    }
}

