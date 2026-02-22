using KYSYonetim.DtoLayer.Dtos.Dokuman;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DokumanController : ControllerBase
    {
        private readonly IDokumanService _dokumanService;
        private readonly IDokumanTipiService _dokumanTipiService;

        public DokumanController(IDokumanService dokumanService, IDokumanTipiService dokumanTipiService)
        {
            _dokumanService = dokumanService;
            _dokumanTipiService = dokumanTipiService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var dokumanlar = _dokumanService.GetAll();
            var result = dokumanlar.Select(d => new
            {
                DokumanId = d.DokumanId,
                OkulId = d.OkulId,
                DokumanTipiId = d.DokumanTipiId,
                DokumanAdi = d.DokumanAdi,
                DokumanNo = d.DokumanNo,
                YayinNo = d.YayinNo,
                YayinTarihi = d.YayinTarihi,
                RevizyonTarihi = d.RevizyonTarihi,
                RevizyonSayisi = d.RevizyonSayisi,
                KurumKodu = d.KurumKodu,
                Durum = d.Durum,
                OlusturmaTarihi = d.OlusturmaTarihi,
                GuncellemeTarihi = d.GuncellemeTarihi,
                OnayTarihi = d.OnayTarihi,
                YayinaAlinmaTarihi = d.YayinaAlinmaTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("okul/{okulId}")]
        public IActionResult GetByOkulId(int okulId)
        {
            var dokumanlar = _dokumanService.GetByOkulId(okulId);
            var result = dokumanlar.Select(d => new
            {
                DokumanId = d.DokumanId,
                OkulId = d.OkulId,
                DokumanTipiId = d.DokumanTipiId,
                DokumanAdi = d.DokumanAdi,
                DokumanNo = d.DokumanNo,
                Durum = d.Durum,
                OlusturmaTarihi = d.OlusturmaTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var dokuman = _dokumanService.GetByIdWithRelations(id);
            if (dokuman == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Doküman bulunamadı"));

            var result = new
            {
                DokumanId = dokuman.DokumanId,
                OkulId = dokuman.OkulId,
                DokumanTipiId = dokuman.DokumanTipiId,
                DokumanAdi = dokuman.DokumanAdi,
                DokumanNo = dokuman.DokumanNo,
                YayinNo = dokuman.YayinNo,
                YayinTarihi = dokuman.YayinTarihi,
                RevizyonTarihi = dokuman.RevizyonTarihi,
                RevizyonSayisi = dokuman.RevizyonSayisi,
                KurumKodu = dokuman.KurumKodu,
                Icerik = dokuman.Icerik,
                Durum = dokuman.Durum,
                OlusturmaTarihi = dokuman.OlusturmaTarihi,
                GuncellemeTarihi = dokuman.GuncellemeTarihi,
                OnayTarihi = dokuman.OnayTarihi,
                YayinaAlinmaTarihi = dokuman.YayinaAlinmaTarihi,
                DokumanTipi = dokuman.DokumanTipi != null ? new
                {
                    DokumanTipiId = dokuman.DokumanTipi.DokumanTipiId,
                    TipAdi = dokuman.DokumanTipi.TipAdi
                } : null
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] Dokuman dokuman)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DokumanGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            // DokumanTipi kontrolü
            var dokumanTipi = _dokumanTipiService.GetById(dokuman.DokumanTipiId);
            if (dokumanTipi == null)
                return BadRequest(ApiResponse<DokumanGetDto>.ErrorResponse("Doküman tipi bulunamadı"));

            dokuman.OlusturmaTarihi = DateTime.Now;
            dokuman.Durum = "Taslak";
            _dokumanService.Add(dokuman);
            var dto = new DokumanGetDto
            {
                DokumanId = dokuman.DokumanId,
                OkulId = dokuman.OkulId,
                DokumanTipiId = dokuman.DokumanTipiId,
                DokumanAdi = dokuman.DokumanAdi,
                DokumanNo = dokuman.DokumanNo,
                YayinNo = dokuman.YayinNo,
                YayinTarihi = dokuman.YayinTarihi,
                RevizyonTarihi = dokuman.RevizyonTarihi,
                RevizyonSayisi = dokuman.RevizyonSayisi,
                KurumKodu = dokuman.KurumKodu,
                Icerik = dokuman.Icerik,
                DosyaYolu = dokuman.DosyaYolu,
                DosyaAdi = dokuman.DosyaAdi,
                OlusturanKullaniciId = dokuman.OlusturanKullaniciId,
                OlusturmaTarihi = dokuman.OlusturmaTarihi,
                GuncellemeTarihi = dokuman.GuncellemeTarihi,
                Durum = dokuman.Durum,
                OnaylayanKullaniciId = dokuman.OnaylayanKullaniciId,
                OnayTarihi = dokuman.OnayTarihi,
                YayinaAlinmaTarihi = dokuman.YayinaAlinmaTarihi,
                DokumanTipiAdi = dokumanTipi.TipAdi
            };
            return CreatedAtAction(nameof(GetById), new { id = dokuman.DokumanId }, 
                ApiResponse<DokumanGetDto>.SuccessResponse(dto, "Doküman başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Dokuman dokuman)
        {
            if (id != dokuman.DokumanId)
                return BadRequest(ApiResponse<DokumanGetDto>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DokumanGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var existingDokuman = _dokumanService.GetById(id);
            if (existingDokuman == null)
                return NotFound(ApiResponse<DokumanGetDto>.ErrorResponse("Doküman bulunamadı"));

            existingDokuman.DokumanAdi = dokuman.DokumanAdi;
            existingDokuman.DokumanNo = dokuman.DokumanNo;
            existingDokuman.YayinNo = dokuman.YayinNo;
            existingDokuman.YayinTarihi = dokuman.YayinTarihi;
            existingDokuman.RevizyonTarihi = dokuman.RevizyonTarihi;
            existingDokuman.RevizyonSayisi = dokuman.RevizyonSayisi;
            existingDokuman.KurumKodu = dokuman.KurumKodu;
            existingDokuman.Icerik = dokuman.Icerik;
            existingDokuman.DokumanTipiId = dokuman.DokumanTipiId;
            existingDokuman.GuncellemeTarihi = DateTime.Now;

            _dokumanService.Update(existingDokuman);
            var tipi = _dokumanTipiService.GetById(existingDokuman.DokumanTipiId);
            var dto = new DokumanGetDto
            {
                DokumanId = existingDokuman.DokumanId,
                OkulId = existingDokuman.OkulId,
                DokumanTipiId = existingDokuman.DokumanTipiId,
                DokumanAdi = existingDokuman.DokumanAdi,
                DokumanNo = existingDokuman.DokumanNo,
                YayinNo = existingDokuman.YayinNo,
                YayinTarihi = existingDokuman.YayinTarihi,
                RevizyonTarihi = existingDokuman.RevizyonTarihi,
                RevizyonSayisi = existingDokuman.RevizyonSayisi,
                KurumKodu = existingDokuman.KurumKodu,
                Icerik = existingDokuman.Icerik,
                DosyaYolu = existingDokuman.DosyaYolu,
                DosyaAdi = existingDokuman.DosyaAdi,
                OlusturanKullaniciId = existingDokuman.OlusturanKullaniciId,
                OlusturmaTarihi = existingDokuman.OlusturmaTarihi,
                GuncellemeTarihi = existingDokuman.GuncellemeTarihi,
                Durum = existingDokuman.Durum,
                OnaylayanKullaniciId = existingDokuman.OnaylayanKullaniciId,
                OnayTarihi = existingDokuman.OnayTarihi,
                YayinaAlinmaTarihi = existingDokuman.YayinaAlinmaTarihi,
                DokumanTipiAdi = tipi?.TipAdi
            };
            return Ok(ApiResponse<DokumanGetDto>.SuccessResponse(dto, "Doküman başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var dokuman = _dokumanService.GetById(id);
            if (dokuman == null)
                return NotFound(ApiResponse.ErrorResponse("Doküman bulunamadı"));

            _dokumanService.Delete(dokuman);
            return Ok(ApiResponse.SuccessResponse("Doküman başarıyla silindi"));
        }
    }
}

