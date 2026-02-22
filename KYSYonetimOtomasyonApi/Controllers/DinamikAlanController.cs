using KYSYonetim.DtoLayer.Dtos.DinamikAlan;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DinamikAlanController : ControllerBase
    {
        private readonly IDinamikAlanService _dinamikAlanService;

        public DinamikAlanController(IDinamikAlanService dinamikAlanService)
        {
            _dinamikAlanService = dinamikAlanService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var dinamikAlanlar = _dinamikAlanService.GetAll();
            var result = dinamikAlanlar.Select(d => new DinamikAlanGetDto
            {
                DinamikAlanId = d.DinamikAlanId,
                SablonId = d.SablonId,
                AlanAdi = d.AlanAdi,
                AlanTipi = d.AlanTipi,
                Aciklama = d.Aciklama
            }).ToList();

            return Ok(ApiResponse<List<DinamikAlanGetDto>>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var dinamikAlan = _dinamikAlanService.GetById(id);
            if (dinamikAlan == null)
                return NotFound(ApiResponse<DinamikAlanGetDto>.ErrorResponse("Dinamik alan bulunamadı"));

            var result = new DinamikAlanGetDto
            {
                DinamikAlanId = dinamikAlan.DinamikAlanId,
                SablonId = dinamikAlan.SablonId,
                AlanAdi = dinamikAlan.AlanAdi,
                AlanTipi = dinamikAlan.AlanTipi,
                Aciklama = dinamikAlan.Aciklama
            };

            return Ok(ApiResponse<DinamikAlanGetDto>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] DinamikAlanCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DinamikAlanGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var dinamikAlan = new DinamikAlan
            {
                SablonId = dto.SablonId,
                AlanAdi = dto.AlanAdi,
                AlanTipi = dto.AlanTipi,
                Aciklama = dto.Aciklama
            };

            _dinamikAlanService.Add(dinamikAlan);
            var createdDto = new DinamikAlanGetDto
            {
                DinamikAlanId = dinamikAlan.DinamikAlanId,
                SablonId = dinamikAlan.SablonId,
                AlanAdi = dinamikAlan.AlanAdi,
                AlanTipi = dinamikAlan.AlanTipi,
                Aciklama = dinamikAlan.Aciklama
            };
            return CreatedAtAction(nameof(GetById), new { id = dinamikAlan.DinamikAlanId }, 
                ApiResponse<DinamikAlanGetDto>.SuccessResponse(createdDto, "Dinamik alan başarıyla oluşturuldu"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var dinamikAlan = _dinamikAlanService.GetById(id);
            if (dinamikAlan == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Dinamik alan bulunamadı"));

            _dinamikAlanService.Delete(dinamikAlan);
            return Ok(ApiResponse.SuccessResponse("Dinamik alan başarıyla silindi"));
        }
    }
}

