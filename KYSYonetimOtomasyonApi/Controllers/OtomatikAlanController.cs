using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OtomatikAlanController : ControllerBase
    {
        private readonly IOtomatikAlanService _otomatikAlanService;

        public OtomatikAlanController(IOtomatikAlanService otomatikAlanService)
        {
            _otomatikAlanService = otomatikAlanService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var alanlar = _otomatikAlanService.GetAllWithOkul();
            var result = alanlar.Select(a => new
            {
                Id = a.Id,
                OkulId = a.OkulId,
                OkulAdi = a.OkulAdi,
                MudurAdi = a.MudurAdi,
                MudurSoyadi = a.MudurSoyadi,
                IlceAdi = a.IlceAdi,
                Kaymakamlik = a.Kaymakamlik,
                KurumKodu = a.KurumKodu,
                LogoYolu = a.LogoYolu,
                OlusturmaTarihi = a.OlusturmaTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("okul/{okulId}")]
        public IActionResult GetByOkulId(int okulId)
        {
            var alan = _otomatikAlanService.GetByOkulId(okulId);
            if (alan == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Otomatik alan bulunamadı"));

            var result = new
            {
                Id = alan.Id,
                OkulId = alan.OkulId,
                OkulAdi = alan.OkulAdi,
                MudurAdi = alan.MudurAdi,
                MudurSoyadi = alan.MudurSoyadi,
                IlceAdi = alan.IlceAdi,
                Kaymakamlik = alan.Kaymakamlik,
                KurumKodu = alan.KurumKodu,
                OkulAdres = alan.OkulAdres,
                Telefon = alan.Telefon,
                Email = alan.Email,
                KYSTemsilcisi = alan.KYSTemsilcisi,
                LogoYolu = alan.LogoYolu,
                Tarih = alan.Tarih,
                OlusturmaTarihi = alan.OlusturmaTarihi,
                GuncellemeTarihi = alan.GuncellemeTarihi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var alan = _otomatikAlanService.GetById(id);
            if (alan == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Otomatik alan bulunamadı"));

            var result = new
            {
                Id = alan.Id,
                OkulId = alan.OkulId,
                OkulAdi = alan.OkulAdi,
                MudurAdi = alan.MudurAdi,
                MudurSoyadi = alan.MudurSoyadi,
                IlceAdi = alan.IlceAdi,
                Kaymakamlik = alan.Kaymakamlik,
                KurumKodu = alan.KurumKodu,
                LogoYolu = alan.LogoYolu
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] OtomatikAlan alan)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<OtomatikAlan>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            alan.OlusturmaTarihi = DateTime.Now;
            _otomatikAlanService.Add(alan);
            return CreatedAtAction(nameof(GetById), new { id = alan.Id }, 
                ApiResponse<OtomatikAlan>.SuccessResponse(alan, "Otomatik alan başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] OtomatikAlan alan)
        {
            if (id != alan.Id)
                return BadRequest(ApiResponse<OtomatikAlan>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<OtomatikAlan>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var existingAlan = _otomatikAlanService.GetById(id);
            if (existingAlan == null)
                return NotFound(ApiResponse<OtomatikAlan>.ErrorResponse("Otomatik alan bulunamadı"));

            existingAlan.OkulAdi = alan.OkulAdi;
            existingAlan.MudurAdi = alan.MudurAdi;
            existingAlan.MudurSoyadi = alan.MudurSoyadi;
            existingAlan.IlceAdi = alan.IlceAdi;
            existingAlan.Kaymakamlik = alan.Kaymakamlik;
            existingAlan.KurumKodu = alan.KurumKodu;
            existingAlan.OkulAdres = alan.OkulAdres;
            existingAlan.Telefon = alan.Telefon;
            existingAlan.Email = alan.Email;
            existingAlan.KYSTemsilcisi = alan.KYSTemsilcisi;
            existingAlan.LogoYolu = alan.LogoYolu;
            existingAlan.Tarih = alan.Tarih;
            existingAlan.GuncellemeTarihi = DateTime.Now;

            _otomatikAlanService.Update(existingAlan);
            return Ok(ApiResponse<OtomatikAlan>.SuccessResponse(existingAlan, "Otomatik alan başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var alan = _otomatikAlanService.GetById(id);
            if (alan == null)
                return NotFound(ApiResponse.ErrorResponse("Otomatik alan bulunamadı"));

            _otomatikAlanService.Delete(alan);
            return Ok(ApiResponse.SuccessResponse("Otomatik alan başarıyla silindi"));
        }
    }
}

