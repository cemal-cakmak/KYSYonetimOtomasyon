using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AktiviteLogController : ControllerBase
    {
        private readonly ISistemLogService _sistemLogService;
        private readonly IKullaniciService _kullaniciService;

        public AktiviteLogController(
            ISistemLogService sistemLogService,
            IKullaniciService kullaniciService)
        {
            _sistemLogService = sistemLogService;
            _kullaniciService = kullaniciService;
        }

        /// <summary>
        /// Aktivite loglarını listele (filtreleme ve pagination ile)
        /// </summary>
        [HttpGet]
        public IActionResult GetAll(
            [FromQuery] string? modul = null,
            [FromQuery] string? islemTipi = null,
            [FromQuery] int? kullaniciId = null,
            [FromQuery] DateTime? baslangicTarihi = null,
            [FromQuery] DateTime? bitisTarihi = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var loglar = _sistemLogService.GetAll().AsQueryable();

            // Filtreleme
            if (!string.IsNullOrWhiteSpace(modul))
            {
                loglar = loglar.Where(l => l.Modul == modul);
            }

            if (!string.IsNullOrWhiteSpace(islemTipi))
            {
                loglar = loglar.Where(l => l.IslemTipi == islemTipi);
            }

            if (kullaniciId.HasValue && kullaniciId.Value > 0)
            {
                loglar = loglar.Where(l => l.KullaniciId == kullaniciId.Value);
            }

            if (baslangicTarihi.HasValue)
            {
                loglar = loglar.Where(l => l.IslemTarihi >= baslangicTarihi.Value);
            }

            if (bitisTarihi.HasValue)
            {
                loglar = loglar.Where(l => l.IslemTarihi <= bitisTarihi.Value.AddDays(1).AddSeconds(-1));
            }

            // Sıralama ve pagination
            var totalCount = loglar.Count();
            var pagedItems = loglar
                .OrderByDescending(l => l.IslemTarihi)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new
                {
                    LogId = l.LogId,
                    KullaniciId = l.KullaniciId,
                    KullaniciAdi = l.Kullanici != null ? $"{l.Kullanici.Ad} {l.Kullanici.Soyad}" : null,
                    IslemTipi = l.IslemTipi,
                    IslemAdi = l.IslemAdi,
                    Aciklama = l.Aciklama,
                    Modul = l.Modul,
                    EntityTipi = l.EntityTipi,
                    EntityId = l.EntityId,
                    IslemTarihi = l.IslemTarihi,
                    Durum = l.Durum,
                    HataMesaji = l.HataMesaji
                })
                .ToList();

            var result = new
            {
                Items = pagedItems,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Belirli bir entity'nin loglarını getir
        /// </summary>
        [HttpGet("entity/{entityTipi}/{entityId}")]
        public IActionResult GetByEntity(string entityTipi, int entityId)
        {
            var loglar = _sistemLogService.GetByEntityTipiAndId(entityTipi, entityId);
            var result = loglar.Select(l => new
            {
                LogId = l.LogId,
                KullaniciId = l.KullaniciId,
                KullaniciAdi = l.Kullanici != null ? $"{l.Kullanici.Ad} {l.Kullanici.Soyad}" : null,
                IslemTipi = l.IslemTipi,
                IslemAdi = l.IslemAdi,
                Aciklama = l.Aciklama,
                Modul = l.Modul,
                EntityTipi = l.EntityTipi,
                EntityId = l.EntityId,
                IslemTarihi = l.IslemTarihi,
                Durum = l.Durum,
                HataMesaji = l.HataMesaji
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }
    }
}

