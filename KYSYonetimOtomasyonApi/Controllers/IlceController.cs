using KYSYonetim.DtoLayer.Dtos.Ilce;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IlceController : ControllerBase
    {
        private readonly IIlceService _ilceService;

        public IlceController(IIlceService ilceService)
        {
            _ilceService = ilceService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var ilceler = _ilceService.GetAll();
            var result = ilceler.Select(i => new
            {
                IlceId = i.IlceId,
                IlceAdi = i.IlceAdi,
                AktifMi = i.AktifMi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var ilce = _ilceService.GetById(id);
            if (ilce == null)
                return NotFound(ApiResponse<object>.ErrorResponse("İlçe bulunamadı"));

            var result = new
            {
                IlceId = ilce.IlceId,
                IlceAdi = ilce.IlceAdi,
                AktifMi = ilce.AktifMi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] Ilce ilce)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<IlceGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            _ilceService.Add(ilce);
            var dto = new IlceGetDto { IlceId = ilce.IlceId, IlceAdi = ilce.IlceAdi, AktifMi = ilce.AktifMi };
            return CreatedAtAction(nameof(GetById), new { id = ilce.IlceId }, 
                ApiResponse<IlceGetDto>.SuccessResponse(dto, "İlçe başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Ilce ilce)
        {
            if (id != ilce.IlceId)
                return BadRequest(ApiResponse<IlceGetDto>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<IlceGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var existingIlce = _ilceService.GetById(id);
            if (existingIlce == null)
                return NotFound(ApiResponse<IlceGetDto>.ErrorResponse("İlçe bulunamadı"));

            existingIlce.IlceAdi = ilce.IlceAdi;
            existingIlce.AktifMi = ilce.AktifMi;

            _ilceService.Update(existingIlce);
            var dto = new IlceGetDto { IlceId = existingIlce.IlceId, IlceAdi = existingIlce.IlceAdi, AktifMi = existingIlce.AktifMi };
            return Ok(ApiResponse<IlceGetDto>.SuccessResponse(dto, "İlçe başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var ilce = _ilceService.GetById(id);
            if (ilce == null)
                return NotFound(ApiResponse.ErrorResponse("İlçe bulunamadı"));

            _ilceService.Delete(ilce);
            return Ok(ApiResponse.SuccessResponse("İlçe başarıyla silindi"));
        }
    }
}

