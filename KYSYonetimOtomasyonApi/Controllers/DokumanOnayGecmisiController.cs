using KYSYonetim.DtoLayer.Dtos.DokumanOnayGecmisi;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DokumanOnayGecmisiController : ControllerBase
    {
        private readonly IDokumanOnayGecmisiService _onayGecmisiService;

        public DokumanOnayGecmisiController(IDokumanOnayGecmisiService onayGecmisiService)
        {
            _onayGecmisiService = onayGecmisiService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var gecmisler = _onayGecmisiService.GetAll();
            var result = gecmisler.Select(g => new
            {
                LogId = g.LogId,
                DokumanId = g.DokumanId,
                EskiDurum = g.EskiDurum,
                YeniDurum = g.YeniDurum,
                KullaniciId = g.KullaniciId,
                IslemTipi = g.IslemTipi,
                Aciklama = g.Aciklama,
                DegisiklikTarihi = g.DegisiklikTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("dokuman/{dokumanId}")]
        public IActionResult GetByDokumanId(int dokumanId)
        {
            var gecmisler = _onayGecmisiService.GetByDokumanId(dokumanId);
            var result = gecmisler.Select(g => new
            {
                LogId = g.LogId,
                DokumanId = g.DokumanId,
                EskiDurum = g.EskiDurum,
                YeniDurum = g.YeniDurum,
                KullaniciId = g.KullaniciId,
                IslemTipi = g.IslemTipi,
                Aciklama = g.Aciklama,
                DegisiklikTarihi = g.DegisiklikTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var gecmis = _onayGecmisiService.GetById(id);
            if (gecmis == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Onay geçmişi bulunamadı"));

            var result = new
            {
                LogId = gecmis.LogId,
                DokumanId = gecmis.DokumanId,
                EskiDurum = gecmis.EskiDurum,
                YeniDurum = gecmis.YeniDurum,
                KullaniciId = gecmis.KullaniciId,
                IslemTipi = gecmis.IslemTipi,
                Aciklama = gecmis.Aciklama,
                DegisiklikTarihi = gecmis.DegisiklikTarihi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] DokumanOnayGecmisi gecmis)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DokumanOnayGecmisiGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            gecmis.DegisiklikTarihi = DateTime.Now;
            _onayGecmisiService.Add(gecmis);
            var dto = new DokumanOnayGecmisiGetDto
            {
                LogId = gecmis.LogId,
                DokumanId = gecmis.DokumanId,
                EskiDurum = gecmis.EskiDurum,
                YeniDurum = gecmis.YeniDurum,
                DegisiklikTarihi = gecmis.DegisiklikTarihi,
                KullaniciId = gecmis.KullaniciId,
                Aciklama = gecmis.Aciklama,
                IslemTipi = gecmis.IslemTipi
            };
            return CreatedAtAction(nameof(GetById), new { id = gecmis.LogId }, 
                ApiResponse<DokumanOnayGecmisiGetDto>.SuccessResponse(dto, "Onay geçmişi başarıyla oluşturuldu"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var gecmis = _onayGecmisiService.GetById(id);
            if (gecmis == null)
                return NotFound(ApiResponse.ErrorResponse("Onay geçmişi bulunamadı"));

            _onayGecmisiService.Delete(gecmis);
            return Ok(ApiResponse.SuccessResponse("Onay geçmişi başarıyla silindi"));
        }
    }
}

