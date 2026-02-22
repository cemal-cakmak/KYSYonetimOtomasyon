using KYSYonetim.DtoLayer.Dtos.DokumanTipi;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DokumanTipiController : ControllerBase
    {
        private readonly IDokumanTipiService _dokumanTipiService;

        public DokumanTipiController(IDokumanTipiService dokumanTipiService)
        {
            _dokumanTipiService = dokumanTipiService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var tipler = _dokumanTipiService.GetAll();
            var result = tipler.Select(t => new
            {
                DokumanTipiId = t.DokumanTipiId,
                TipAdi = t.TipAdi,
                Aciklama = t.Aciklama,
                SiraNo = t.SiraNo,
                AktifMi = t.AktifMi,
                OlusturmaTarihi = t.OlusturmaTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("aktif")]
        public IActionResult GetAllActive()
        {
            var tipler = _dokumanTipiService.GetAllActive();
            var result = tipler.Select(t => new
            {
                DokumanTipiId = t.DokumanTipiId,
                TipAdi = t.TipAdi,
                Aciklama = t.Aciklama,
                SiraNo = t.SiraNo,
                AktifMi = t.AktifMi,
                OlusturmaTarihi = t.OlusturmaTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var tip = _dokumanTipiService.GetById(id);
            if (tip == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Doküman tipi bulunamadı"));

            var result = new
            {
                DokumanTipiId = tip.DokumanTipiId,
                TipAdi = tip.TipAdi,
                Aciklama = tip.Aciklama,
                SiraNo = tip.SiraNo,
                AktifMi = tip.AktifMi,
                OlusturmaTarihi = tip.OlusturmaTarihi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] DokumanTipi tip)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DokumanTipiGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            tip.OlusturmaTarihi = DateTime.Now;
            _dokumanTipiService.Add(tip);
            var dto = new DokumanTipiGetDto { DokumanTipiId = tip.DokumanTipiId, TipAdi = tip.TipAdi, Aciklama = tip.Aciklama, SiraNo = tip.SiraNo, AktifMi = tip.AktifMi, OlusturmaTarihi = tip.OlusturmaTarihi };
            return CreatedAtAction(nameof(GetById), new { id = tip.DokumanTipiId }, 
                ApiResponse<DokumanTipiGetDto>.SuccessResponse(dto, "Doküman tipi başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] DokumanTipi tip)
        {
            if (id != tip.DokumanTipiId)
                return BadRequest(ApiResponse<DokumanTipiGetDto>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DokumanTipiGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var existingTip = _dokumanTipiService.GetById(id);
            if (existingTip == null)
                return NotFound(ApiResponse<DokumanTipiGetDto>.ErrorResponse("Doküman tipi bulunamadı"));

            existingTip.TipAdi = tip.TipAdi;
            existingTip.Aciklama = tip.Aciklama;
            existingTip.SiraNo = tip.SiraNo;
            existingTip.AktifMi = tip.AktifMi;

            _dokumanTipiService.Update(existingTip);
            var updatedDto = new DokumanTipiGetDto { DokumanTipiId = existingTip.DokumanTipiId, TipAdi = existingTip.TipAdi, Aciklama = existingTip.Aciklama, SiraNo = existingTip.SiraNo, AktifMi = existingTip.AktifMi, OlusturmaTarihi = existingTip.OlusturmaTarihi };
            return Ok(ApiResponse<DokumanTipiGetDto>.SuccessResponse(updatedDto, "Doküman tipi başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var tip = _dokumanTipiService.GetById(id);
            if (tip == null)
                return NotFound(ApiResponse.ErrorResponse("Doküman tipi bulunamadı"));

            _dokumanTipiService.Delete(tip);
            return Ok(ApiResponse.SuccessResponse("Doküman tipi başarıyla silindi"));
        }
    }
}

