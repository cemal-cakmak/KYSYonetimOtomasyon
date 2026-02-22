using KYSYonetim.DtoLayer.Dtos.IcTetkikBelgesi;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IcTetkikBelgesiController : ControllerBase
    {
        private readonly IIcTetkikBelgesiService _belgeService;

        public IcTetkikBelgesiController(IIcTetkikBelgesiService belgeService)
        {
            _belgeService = belgeService;
        }

        /// <summary>
        /// Tüm iç tetkik belgelerini listele
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            var belgeler = _belgeService.GetAll().OrderBy(b => b.SiraNo).ToList();
            var result = belgeler.Select(b => new
            {
                BelgeId = b.BelgeId,
                BelgeAdi = b.BelgeAdi,
                Aciklama = b.Aciklama,
                SiraNo = b.SiraNo,
                AktifMi = b.AktifMi,
                OlusturmaTarihi = b.OlusturmaTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Belirli bir iç tetkik belgesini getir
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var belge = _belgeService.GetById(id);
            if (belge == null)
                return NotFound(ApiResponse<object>.ErrorResponse("İç tetkik belgesi bulunamadı"));

            var result = new
            {
                BelgeId = belge.BelgeId,
                BelgeAdi = belge.BelgeAdi,
                Aciklama = belge.Aciklama,
                SiraNo = belge.SiraNo,
                AktifMi = belge.AktifMi,
                OlusturmaTarihi = belge.OlusturmaTarihi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Yeni iç tetkik belgesi oluştur
        /// </summary>
        [HttpPost]
        public IActionResult Create([FromBody] IcTetkikBelgesi belge)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<IcTetkikBelgesiGetDto>.ErrorResponse("Geçersiz veri", 
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            // Aynı Belge Adı kontrolü
            var mevcutBelge = _belgeService.GetAll().FirstOrDefault(b => b.BelgeAdi == belge.BelgeAdi);
            if (mevcutBelge != null)
                return BadRequest(ApiResponse<IcTetkikBelgesiGetDto>.ErrorResponse("Bu belge adı zaten mevcut"));

            // SiraNo otomatik atama
            if (belge.SiraNo == 0)
            {
                belge.SiraNo = _belgeService.GetAll().Any() ? _belgeService.GetAll().Max(b => b.SiraNo) + 1 : 1;
            }

            belge.OlusturmaTarihi = DateTime.Now;
            _belgeService.Add(belge);
            var dto = new IcTetkikBelgesiGetDto { BelgeId = belge.BelgeId, BelgeAdi = belge.BelgeAdi, Aciklama = belge.Aciklama, SiraNo = belge.SiraNo, AktifMi = belge.AktifMi, OlusturmaTarihi = belge.OlusturmaTarihi };
            return CreatedAtAction(nameof(GetById), new { id = belge.BelgeId }, 
                ApiResponse<IcTetkikBelgesiGetDto>.SuccessResponse(dto, "İç tetkik belgesi başarıyla oluşturuldu"));
        }

        /// <summary>
        /// İç tetkik belgesini güncelle
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] IcTetkikBelgesi belge)
        {
            if (id != belge.BelgeId)
                return BadRequest(ApiResponse<IcTetkikBelgesiGetDto>.ErrorResponse("ID uyuşmazlığı"));

            var mevcutBelge = _belgeService.GetById(id);
            if (mevcutBelge == null)
                return NotFound(ApiResponse<IcTetkikBelgesiGetDto>.ErrorResponse("İç tetkik belgesi bulunamadı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<IcTetkikBelgesiGetDto>.ErrorResponse("Geçersiz veri", 
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            // Aynı Belge Adı kontrolü (kendisi hariç)
            var ayniBelgeAdi = _belgeService.GetAll().FirstOrDefault(b => b.BelgeAdi == belge.BelgeAdi && b.BelgeId != id);
            if (ayniBelgeAdi != null)
                return BadRequest(ApiResponse<IcTetkikBelgesiGetDto>.ErrorResponse("Bu belge adı zaten mevcut"));

            // Mevcut entity'yi güncelle
            mevcutBelge.BelgeAdi = belge.BelgeAdi;
            mevcutBelge.Aciklama = belge.Aciklama;
            mevcutBelge.SiraNo = belge.SiraNo;
            mevcutBelge.AktifMi = belge.AktifMi;

            _belgeService.Update(mevcutBelge);
            var dto = new IcTetkikBelgesiGetDto { BelgeId = mevcutBelge.BelgeId, BelgeAdi = mevcutBelge.BelgeAdi, Aciklama = mevcutBelge.Aciklama, SiraNo = mevcutBelge.SiraNo, AktifMi = mevcutBelge.AktifMi, OlusturmaTarihi = mevcutBelge.OlusturmaTarihi };
            return Ok(ApiResponse<IcTetkikBelgesiGetDto>.SuccessResponse(dto, "İç tetkik belgesi başarıyla güncellendi"));
        }

        /// <summary>
        /// İç tetkik belgesini sil
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var belge = _belgeService.GetById(id);
            if (belge == null)
                return NotFound(ApiResponse<object>.ErrorResponse("İç tetkik belgesi bulunamadı"));

            try
            {
                _belgeService.Delete(belge);
                return Ok(ApiResponse<object>.SuccessResponse(null, "İç tetkik belgesi başarıyla silindi"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse($"Silme işlemi başarısız: {ex.Message}"));
            }
        }

        /// <summary>
        /// Aktif iç tetkik belgelerini getir
        /// </summary>
        [HttpGet("aktif")]
        public IActionResult GetAktif()
        {
            var belgeler = _belgeService.GetAll()
                .Where(b => b.AktifMi)
                .OrderBy(b => b.SiraNo)
                .ToList();

            var result = belgeler.Select(b => new
            {
                BelgeId = b.BelgeId,
                BelgeAdi = b.BelgeAdi,
                Aciklama = b.Aciklama,
                SiraNo = b.SiraNo
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }
    }
}

