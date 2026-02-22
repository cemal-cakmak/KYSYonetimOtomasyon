using KYSYonetim.DtoLayer.Dtos.SistemLog;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SistemLogController : ControllerBase
    {
        private readonly ISistemLogService _sistemLogService;

        public SistemLogController(ISistemLogService sistemLogService)
        {
            _sistemLogService = sistemLogService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var loglar = _sistemLogService.GetAll();
            var result = loglar.Select(l => new
            {
                LogId = l.LogId,
                KullaniciId = l.KullaniciId,
                IslemTipi = l.IslemTipi,
                IslemAdi = l.IslemAdi,
                Aciklama = l.Aciklama,
                Modul = l.Modul,
                EntityTipi = l.EntityTipi,
                EntityId = l.EntityId,
                IslemTarihi = l.IslemTarihi,
                Durum = l.Durum
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("kullanici/{kullaniciId}")]
        public IActionResult GetByKullaniciId(int kullaniciId)
        {
            var loglar = _sistemLogService.GetByKullaniciId(kullaniciId);
            var result = loglar.Select(l => new
            {
                LogId = l.LogId,
                KullaniciId = l.KullaniciId,
                IslemTipi = l.IslemTipi,
                IslemAdi = l.IslemAdi,
                Aciklama = l.Aciklama,
                Modul = l.Modul,
                EntityTipi = l.EntityTipi,
                EntityId = l.EntityId,
                IslemTarihi = l.IslemTarihi,
                Durum = l.Durum
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("modul/{modul}")]
        public IActionResult GetByModul(string modul)
        {
            var loglar = _sistemLogService.GetByModul(modul);
            var result = loglar.Select(l => new
            {
                LogId = l.LogId,
                KullaniciId = l.KullaniciId,
                IslemTipi = l.IslemTipi,
                IslemAdi = l.IslemAdi,
                Aciklama = l.Aciklama,
                Modul = l.Modul,
                EntityTipi = l.EntityTipi,
                EntityId = l.EntityId,
                IslemTarihi = l.IslemTarihi,
                Durum = l.Durum
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("tarih-araligi")]
        public IActionResult GetByDateRange([FromQuery] DateTime baslangicTarihi, [FromQuery] DateTime bitisTarihi)
        {
            var loglar = _sistemLogService.GetByDateRange(baslangicTarihi, bitisTarihi);
            var result = loglar.Select(l => new
            {
                LogId = l.LogId,
                KullaniciId = l.KullaniciId,
                IslemTipi = l.IslemTipi,
                IslemAdi = l.IslemAdi,
                Aciklama = l.Aciklama,
                Modul = l.Modul,
                EntityTipi = l.EntityTipi,
                EntityId = l.EntityId,
                IslemTarihi = l.IslemTarihi,
                Durum = l.Durum
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var log = _sistemLogService.GetAll().FirstOrDefault(l => l.LogId == id);
            if (log == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Log bulunamadı"));

            var result = new
            {
                LogId = log.LogId,
                KullaniciId = log.KullaniciId,
                IslemTipi = log.IslemTipi,
                IslemAdi = log.IslemAdi,
                Aciklama = log.Aciklama,
                Modul = log.Modul,
                EntityTipi = log.EntityTipi,
                EntityId = log.EntityId,
                IslemTarihi = log.IslemTarihi,
                Durum = log.Durum,
                HataMesaji = log.HataMesaji
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] SistemLog log)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<SistemLogGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            log.IslemTarihi = DateTime.Now;
            if (string.IsNullOrEmpty(log.Durum))
                log.Durum = "Basarili";

            _sistemLogService.Add(log);
            var dto = new SistemLogGetDto
            {
                LogId = log.LogId,
                KullaniciId = log.KullaniciId,
                IslemTipi = log.IslemTipi,
                IslemAdi = log.IslemAdi,
                Aciklama = log.Aciklama,
                Modul = log.Modul,
                EntityTipi = log.EntityTipi,
                EntityId = log.EntityId,
                IpAdresi = log.IpAdresi,
                IslemTarihi = log.IslemTarihi,
                Durum = log.Durum,
                HataMesaji = log.HataMesaji
            };
            return CreatedAtAction(nameof(GetById), new { id = log.LogId }, 
                ApiResponse<SistemLogGetDto>.SuccessResponse(dto, "Log başarıyla oluşturuldu"));
        }
    }
}

