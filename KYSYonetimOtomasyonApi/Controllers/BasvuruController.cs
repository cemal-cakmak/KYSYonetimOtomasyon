using KYSYonetim.DtoLayer.Dtos.Basvuru;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasvuruController : ControllerBase
    {
        private readonly IBasvuruService _basvuruService;

        public BasvuruController(IBasvuruService basvuruService)
        {
            _basvuruService = basvuruService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var basvurular = _basvuruService.GetAll();
            var result = basvurular.Select(b => new BasvuruGetDto
            {
                BasvuruId = b.BasvuruId,
                OkulId = b.OkulId,
                BasvuruNo = b.BasvuruNo,
                BasvuruTarihi = b.BasvuruTarihi,
                Durum = b.Durum,
                Notlar = b.Notlar
            }).ToList();

            return Ok(ApiResponse<List<BasvuruGetDto>>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var basvuru = _basvuruService.GetById(id);
            if (basvuru == null)
                return NotFound(ApiResponse<BasvuruGetDto>.ErrorResponse("Başvuru bulunamadı"));

            var result = new BasvuruGetDto
            {
                BasvuruId = basvuru.BasvuruId,
                OkulId = basvuru.OkulId,
                BasvuruNo = basvuru.BasvuruNo,
                BasvuruTarihi = basvuru.BasvuruTarihi,
                Durum = basvuru.Durum,
                Notlar = basvuru.Notlar
            };

            return Ok(ApiResponse<BasvuruGetDto>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] BasvuruCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<BasvuruGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var basvuru = new Basvuru
            {
                OkulId = dto.OkulId,
                BasvuruNo = dto.BasvuruNo,
                BasvuruTarihi = DateTime.Now,
                Durum = dto.Durum,
                Notlar = dto.Notlar
            };

            _basvuruService.Add(basvuru);
            var createdDto = new BasvuruGetDto
            {
                BasvuruId = basvuru.BasvuruId,
                OkulId = basvuru.OkulId,
                BasvuruNo = basvuru.BasvuruNo,
                BasvuruTarihi = basvuru.BasvuruTarihi,
                Durum = basvuru.Durum,
                Notlar = basvuru.Notlar
            };
            return CreatedAtAction(nameof(GetById), new { id = basvuru.BasvuruId }, 
                ApiResponse<BasvuruGetDto>.SuccessResponse(createdDto, "Başvuru başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] BasvuruUpdateDto dto)
        {
            if (id != dto.BasvuruId)
                return BadRequest(ApiResponse<BasvuruGetDto>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<BasvuruGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var basvuru = _basvuruService.GetById(id);
            if (basvuru == null)
                return NotFound(ApiResponse<BasvuruGetDto>.ErrorResponse("Başvuru bulunamadı"));

            basvuru.OkulId = dto.OkulId;
            basvuru.BasvuruNo = dto.BasvuruNo;
            basvuru.Durum = dto.Durum;
            basvuru.Notlar = dto.Notlar;

            _basvuruService.Update(basvuru);
            var updatedDto = new BasvuruGetDto
            {
                BasvuruId = basvuru.BasvuruId,
                OkulId = basvuru.OkulId,
                BasvuruNo = basvuru.BasvuruNo,
                BasvuruTarihi = basvuru.BasvuruTarihi,
                Durum = basvuru.Durum,
                Notlar = basvuru.Notlar
            };
            return Ok(ApiResponse<BasvuruGetDto>.SuccessResponse(updatedDto, "Başvuru başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var basvuru = _basvuruService.GetById(id);
            if (basvuru == null)
                return NotFound(ApiResponse.ErrorResponse("Başvuru bulunamadı"));

            _basvuruService.Delete(basvuru);
            return Ok(ApiResponse.SuccessResponse("Başvuru başarıyla silindi"));
        }
    }
}

