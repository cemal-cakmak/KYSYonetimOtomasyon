using KYSYonetim.DtoLayer.Dtos.DokumanSablon;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DokumanSablonController : ControllerBase
    {
        private readonly IDokumanSablonService _sablonService;

        public DokumanSablonController(IDokumanSablonService sablonService)
        {
            _sablonService = sablonService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var sablonlar = _sablonService.GetAllWithRelations();
            var result = sablonlar.Select(s => new
            {
                SablonId = s.SablonId,
                SablonAdi = s.SablonAdi,
                Aciklama = s.Aciklama,
                DokumanTipiId = s.DokumanTipiId,
                DokumanTipi = s.DokumanTipi != null ? new
                {
                    DokumanTipiId = s.DokumanTipi.DokumanTipiId,
                    TipAdi = s.DokumanTipi.TipAdi
                } : null,
                VarsayilanDokumanNo = s.VarsayilanDokumanNo,
                VarsayilanYayinNo = s.VarsayilanYayinNo,
                VarsayilanKurumKodu = s.VarsayilanKurumKodu,
                AktifMi = s.AktifMi,
                OlusturmaTarihi = s.OlusturmaTarihi,
                GuncellemeTarihi = s.GuncellemeTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("aktif")]
        public IActionResult GetAllActive()
        {
            var sablonlar = _sablonService.GetAllActive();
            var result = sablonlar.Select(s => new
            {
                SablonId = s.SablonId,
                SablonAdi = s.SablonAdi,
                Aciklama = s.Aciklama,
                DokumanTipiId = s.DokumanTipiId,
                AktifMi = s.AktifMi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("tip/{dokumanTipiId}")]
        public IActionResult GetByDokumanTipiId(int dokumanTipiId)
        {
            var sablonlar = _sablonService.GetByDokumanTipiId(dokumanTipiId);
            var result = sablonlar.Select(s => new
            {
                SablonId = s.SablonId,
                SablonAdi = s.SablonAdi,
                Aciklama = s.Aciklama,
                DokumanTipiId = s.DokumanTipiId,
                AktifMi = s.AktifMi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var sablon = _sablonService.GetByIdWithRelations(id);
            if (sablon == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Şablon bulunamadı"));

            var result = new
            {
                SablonId = sablon.SablonId,
                SablonAdi = sablon.SablonAdi,
                Aciklama = sablon.Aciklama,
                DokumanTipiId = sablon.DokumanTipiId,
                DokumanTipi = sablon.DokumanTipi != null ? new
                {
                    DokumanTipiId = sablon.DokumanTipi.DokumanTipiId,
                    TipAdi = sablon.DokumanTipi.TipAdi
                } : null,
                Icerik = sablon.Icerik,
                VarsayilanDokumanNo = sablon.VarsayilanDokumanNo,
                VarsayilanYayinNo = sablon.VarsayilanYayinNo,
                VarsayilanKurumKodu = sablon.VarsayilanKurumKodu,
                AktifMi = sablon.AktifMi,
                OlusturmaTarihi = sablon.OlusturmaTarihi,
                GuncellemeTarihi = sablon.GuncellemeTarihi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] DokumanSablon sablon)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DokumanSablonGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            sablon.OlusturmaTarihi = DateTime.Now;
            sablon.AktifMi = true;
            sablon.SilindiMi = false;
            _sablonService.Add(sablon);
            var sablonWithTip = _sablonService.GetByIdWithRelations(sablon.SablonId);
            var dto = new DokumanSablonGetDto
            {
                SablonId = sablon.SablonId,
                SablonAdi = sablon.SablonAdi,
                Aciklama = sablon.Aciklama,
                DokumanTipiId = sablon.DokumanTipiId,
                Icerik = sablon.Icerik,
                VarsayilanDokumanNo = sablon.VarsayilanDokumanNo,
                VarsayilanYayinNo = sablon.VarsayilanYayinNo,
                VarsayilanKurumKodu = sablon.VarsayilanKurumKodu,
                OlusturanKullaniciId = sablon.OlusturanKullaniciId,
                OlusturmaTarihi = sablon.OlusturmaTarihi,
                GuncellemeTarihi = sablon.GuncellemeTarihi,
                AktifMi = sablon.AktifMi,
                DokumanTipiAdi = sablonWithTip?.DokumanTipi?.TipAdi
            };
            return CreatedAtAction(nameof(GetById), new { id = sablon.SablonId }, 
                ApiResponse<DokumanSablonGetDto>.SuccessResponse(dto, "Şablon başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] DokumanSablon sablon)
        {
            if (id != sablon.SablonId)
                return BadRequest(ApiResponse<DokumanSablonGetDto>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DokumanSablonGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var existingSablon = _sablonService.GetById(id);
            if (existingSablon == null)
                return NotFound(ApiResponse<DokumanSablonGetDto>.ErrorResponse("Şablon bulunamadı"));

            existingSablon.SablonAdi = sablon.SablonAdi;
            existingSablon.Aciklama = sablon.Aciklama;
            existingSablon.DokumanTipiId = sablon.DokumanTipiId;
            existingSablon.Icerik = sablon.Icerik;
            existingSablon.VarsayilanDokumanNo = sablon.VarsayilanDokumanNo;
            existingSablon.VarsayilanYayinNo = sablon.VarsayilanYayinNo;
            existingSablon.VarsayilanKurumKodu = sablon.VarsayilanKurumKodu;
            existingSablon.AktifMi = sablon.AktifMi;
            existingSablon.GuncellemeTarihi = DateTime.Now;

            _sablonService.Update(existingSablon);
            var updatedWithRelations = _sablonService.GetByIdWithRelations(id);
            var dto = new DokumanSablonGetDto
            {
                SablonId = existingSablon.SablonId,
                SablonAdi = existingSablon.SablonAdi,
                Aciklama = existingSablon.Aciklama,
                DokumanTipiId = existingSablon.DokumanTipiId,
                Icerik = existingSablon.Icerik,
                VarsayilanDokumanNo = existingSablon.VarsayilanDokumanNo,
                VarsayilanYayinNo = existingSablon.VarsayilanYayinNo,
                VarsayilanKurumKodu = existingSablon.VarsayilanKurumKodu,
                OlusturanKullaniciId = existingSablon.OlusturanKullaniciId,
                OlusturmaTarihi = existingSablon.OlusturmaTarihi,
                GuncellemeTarihi = existingSablon.GuncellemeTarihi,
                AktifMi = existingSablon.AktifMi,
                DokumanTipiAdi = updatedWithRelations?.DokumanTipi?.TipAdi
            };
            return Ok(ApiResponse<DokumanSablonGetDto>.SuccessResponse(dto, "Şablon başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var sablon = _sablonService.GetById(id);
            if (sablon == null)
                return NotFound(ApiResponse.ErrorResponse("Şablon bulunamadı"));

            _sablonService.Delete(sablon);
            return Ok(ApiResponse.SuccessResponse("Şablon başarıyla silindi"));
        }
    }
}

