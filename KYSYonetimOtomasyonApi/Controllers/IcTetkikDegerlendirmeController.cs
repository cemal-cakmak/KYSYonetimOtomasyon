using KYSYonetim.DtoLayer.Dtos.DokumanDegerlendirme;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IcTetkikDegerlendirmeController : ControllerBase
    {
        private readonly IDokumanDegerlendirmeService _degerlendirmeService;
        private readonly IDokumanService _dokumanService;
        private readonly IIcTetkikGorevlisiService _gorevlisiService;

        public IcTetkikDegerlendirmeController(
            IDokumanDegerlendirmeService degerlendirmeService,
            IDokumanService dokumanService,
            IIcTetkikGorevlisiService gorevlisiService)
        {
            _degerlendirmeService = degerlendirmeService;
            _dokumanService = dokumanService;
            _gorevlisiService = gorevlisiService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var degerlendirmeler = _degerlendirmeService.GetAll();
            var result = degerlendirmeler.Select(d => new
            {
                d.DegerlendirmeId,
                d.DokumanId,
                d.IcTetkikGorevlisiId,
                d.Durum,
                d.Notlar,
                d.DuzeltmeNotlari,
                d.IncelemeTarihi,
                d.OnayTarihi,
                d.RedTarihi,
                d.OlusturmaTarihi,
                d.GuncellemeTarihi,
                DokumanAdi = d.Dokuman?.DokumanAdi,
                GorevlisiAdi = $"{d.IcTetkikGorevlisi?.Ad} {d.IcTetkikGorevlisi?.Soyad}"
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var degerlendirme = _degerlendirmeService.GetById(id);
            if (degerlendirme == null)
                return NotFound(ApiResponse<DokumanDegerlendirmeGetDto>.ErrorResponse("Değerlendirme bulunamadı"));

            var result = new
            {
                degerlendirme.DegerlendirmeId,
                degerlendirme.DokumanId,
                degerlendirme.IcTetkikGorevlisiId,
                degerlendirme.Durum,
                degerlendirme.Notlar,
                degerlendirme.DuzeltmeNotlari,
                degerlendirme.IncelemeTarihi,
                degerlendirme.OnayTarihi,
                degerlendirme.RedTarihi,
                degerlendirme.OlusturmaTarihi,
                degerlendirme.GuncellemeTarihi,
                DokumanAdi = degerlendirme.Dokuman?.DokumanAdi,
                GorevlisiAdi = $"{degerlendirme.IcTetkikGorevlisi?.Ad} {degerlendirme.IcTetkikGorevlisi?.Soyad}"
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("dokuman/{dokumanId}")]
        public IActionResult GetByDokumanId(int dokumanId)
        {
            var degerlendirmeler = _degerlendirmeService.GetByDokumanId(dokumanId);
            var result = degerlendirmeler.Select(d => new
            {
                d.DegerlendirmeId,
                d.DokumanId,
                d.IcTetkikGorevlisiId,
                d.Durum,
                d.Notlar,
                d.DuzeltmeNotlari,
                d.IncelemeTarihi,
                d.OnayTarihi,
                d.RedTarihi,
                d.OlusturmaTarihi,
                d.GuncellemeTarihi,
                GorevlisiAdi = $"{d.IcTetkikGorevlisi?.Ad} {d.IcTetkikGorevlisi?.Soyad}"
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("gorevlisi/{gorevlisiId}")]
        public IActionResult GetByGorevlisiId(int gorevlisiId)
        {
            var degerlendirmeler = _degerlendirmeService.GetByIcTetkikGorevlisiId(gorevlisiId);
            var result = degerlendirmeler.Select(d => new
            {
                d.DegerlendirmeId,
                d.DokumanId,
                d.IcTetkikGorevlisiId,
                d.Durum,
                d.Notlar,
                d.DuzeltmeNotlari,
                d.IncelemeTarihi,
                d.OnayTarihi,
                d.RedTarihi,
                d.OlusturmaTarihi,
                d.GuncellemeTarihi,
                DokumanAdi = d.Dokuman?.DokumanAdi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] DokumanDegerlendirme degerlendirme)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DokumanDegerlendirmeGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            // Doküman kontrolü
            var dokuman = _dokumanService.GetById(degerlendirme.DokumanId);
            if (dokuman == null)
                return BadRequest(ApiResponse<DokumanDegerlendirmeGetDto>.ErrorResponse("Doküman bulunamadı"));

            // İç Tetkik Görevlisi kontrolü
            var gorevlisi = _gorevlisiService.GetById(degerlendirme.IcTetkikGorevlisiId);
            if (gorevlisi == null)
                return BadRequest(ApiResponse<DokumanDegerlendirmeGetDto>.ErrorResponse("İç tetkik görevlisi bulunamadı"));

            degerlendirme.OlusturmaTarihi = DateTime.Now;
            if (string.IsNullOrEmpty(degerlendirme.Durum))
                degerlendirme.Durum = "Beklemede";

            _degerlendirmeService.Add(degerlendirme);
            var dto = new DokumanDegerlendirmeGetDto { DegerlendirmeId = degerlendirme.DegerlendirmeId, DokumanId = degerlendirme.DokumanId, DokumanAdi = dokuman.DokumanAdi, IcTetkikGorevlisiId = degerlendirme.IcTetkikGorevlisiId, GorevlisiAdi = gorevlisi.Ad, GorevlisiSoyadi = gorevlisi.Soyad, Durum = degerlendirme.Durum ?? "Beklemede", Notlar = degerlendirme.Notlar, DuzeltmeNotlari = degerlendirme.DuzeltmeNotlari, IncelemeTarihi = degerlendirme.IncelemeTarihi, OnayTarihi = degerlendirme.OnayTarihi, RedTarihi = degerlendirme.RedTarihi, OlusturmaTarihi = degerlendirme.OlusturmaTarihi, GuncellemeTarihi = degerlendirme.GuncellemeTarihi };
            return CreatedAtAction(nameof(GetById), new { id = degerlendirme.DegerlendirmeId }, 
                ApiResponse<DokumanDegerlendirmeGetDto>.SuccessResponse(dto, "Değerlendirme başarıyla oluşturuldu"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] DokumanDegerlendirme degerlendirme)
        {
            if (id != degerlendirme.DegerlendirmeId)
                return BadRequest(ApiResponse<DokumanDegerlendirmeGetDto>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<DokumanDegerlendirmeGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var existingDegerlendirme = _degerlendirmeService.GetById(id);
            if (existingDegerlendirme == null)
                return NotFound(ApiResponse<DokumanDegerlendirmeGetDto>.ErrorResponse("Değerlendirme bulunamadı"));

            existingDegerlendirme.Durum = degerlendirme.Durum;
            existingDegerlendirme.Notlar = degerlendirme.Notlar;
            existingDegerlendirme.DuzeltmeNotlari = degerlendirme.DuzeltmeNotlari;
            existingDegerlendirme.GuncellemeTarihi = DateTime.Now;

            // Durum'a göre tarihleri güncelle
            if (degerlendirme.Durum == "İncelendi" && !existingDegerlendirme.IncelemeTarihi.HasValue)
            {
                existingDegerlendirme.IncelemeTarihi = DateTime.Now;
            }
            else if (degerlendirme.Durum == "Onaylandi")
            {
                if (!existingDegerlendirme.OnayTarihi.HasValue)
                    existingDegerlendirme.OnayTarihi = DateTime.Now;
                if (!existingDegerlendirme.IncelemeTarihi.HasValue)
                    existingDegerlendirme.IncelemeTarihi = DateTime.Now;
                existingDegerlendirme.RedTarihi = null;
            }
            else if (degerlendirme.Durum == "Reddedildi" || degerlendirme.Durum == "DuzeltmeGerekiyor")
            {
                if (!existingDegerlendirme.RedTarihi.HasValue)
                    existingDegerlendirme.RedTarihi = DateTime.Now;
                if (!existingDegerlendirme.IncelemeTarihi.HasValue)
                    existingDegerlendirme.IncelemeTarihi = DateTime.Now;
                existingDegerlendirme.OnayTarihi = null;
            }

            _degerlendirmeService.Update(existingDegerlendirme);
            var dok = _dokumanService.GetById(existingDegerlendirme.DokumanId);
            var gor = _gorevlisiService.GetById(existingDegerlendirme.IcTetkikGorevlisiId);
            var updatedDto = new DokumanDegerlendirmeGetDto { DegerlendirmeId = existingDegerlendirme.DegerlendirmeId, DokumanId = existingDegerlendirme.DokumanId, DokumanAdi = dok?.DokumanAdi, IcTetkikGorevlisiId = existingDegerlendirme.IcTetkikGorevlisiId, GorevlisiAdi = gor?.Ad, GorevlisiSoyadi = gor?.Soyad, Durum = existingDegerlendirme.Durum ?? "", Notlar = existingDegerlendirme.Notlar, DuzeltmeNotlari = existingDegerlendirme.DuzeltmeNotlari, IncelemeTarihi = existingDegerlendirme.IncelemeTarihi, OnayTarihi = existingDegerlendirme.OnayTarihi, RedTarihi = existingDegerlendirme.RedTarihi, OlusturmaTarihi = existingDegerlendirme.OlusturmaTarihi, GuncellemeTarihi = existingDegerlendirme.GuncellemeTarihi };
            return Ok(ApiResponse<DokumanDegerlendirmeGetDto>.SuccessResponse(updatedDto, "Değerlendirme başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var degerlendirme = _degerlendirmeService.GetById(id);
            if (degerlendirme == null)
                return NotFound(ApiResponse.ErrorResponse("Değerlendirme bulunamadı"));

            _degerlendirmeService.Delete(degerlendirme);
            return Ok(ApiResponse.SuccessResponse("Değerlendirme başarıyla silindi"));
        }
    }
}

