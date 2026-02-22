using KYSYonetim.DtoLayer.Dtos.SistemLog;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class AktiviteLogController : BaseController
    {
        private readonly ISistemLogService _sistemLogService;
        private readonly IKullaniciService _kullaniciService;

        public AktiviteLogController(ISistemLogService sistemLogService, IKullaniciService kullaniciService)
        {
            _sistemLogService = sistemLogService;
            _kullaniciService = kullaniciService;
        }

        /// <summary>
        /// Aktivite loglarını listele
        /// </summary>
        [HttpGet]
        public IActionResult Index(string? modul = null, string? islemTipi = null, int? kullaniciId = null, DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null, int page = 1, int pageSize = 20)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            int mevcutKullaniciId = 0;
            int.TryParse(kullaniciIdStr, out mevcutKullaniciId);

            // Okul Yetkilisi sadece kendi loglarını görebilir
            if (rol == Roles.OkulYetkilisi)
            {
                kullaniciId = mevcutKullaniciId;
            }

            var loglar = _sistemLogService.GetAll();

            // Filtreleme
            if (!string.IsNullOrWhiteSpace(modul))
            {
                loglar = loglar.Where(l => l.Modul == modul).ToList();
            }

            if (!string.IsNullOrWhiteSpace(islemTipi))
            {
                loglar = loglar.Where(l => l.IslemTipi == islemTipi).ToList();
            }

            if (kullaniciId.HasValue && kullaniciId.Value > 0)
            {
                loglar = loglar.Where(l => l.KullaniciId == kullaniciId.Value).ToList();
            }

            if (baslangicTarihi.HasValue)
            {
                loglar = loglar.Where(l => l.IslemTarihi >= baslangicTarihi.Value).ToList();
            }

            if (bitisTarihi.HasValue)
            {
                loglar = loglar.Where(l => l.IslemTarihi <= bitisTarihi.Value.AddDays(1).AddSeconds(-1)).ToList();
            }

            // Sıralama ve pagination
            loglar = loglar.OrderByDescending(l => l.IslemTarihi).ToList();
            var totalCount = loglar.Count;
            var pagedItems = loglar
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var dtoItems = pagedItems.Select(l => new SistemLogGetDto
            {
                LogId = l.LogId,
                KullaniciId = l.KullaniciId,
                KullaniciAdi = l.Kullanici?.KullaniciAdi,
                KullaniciAdSoyad = l.Kullanici != null ? $"{l.Kullanici.Ad} {l.Kullanici.Soyad}".Trim() : null,
                IslemTipi = l.IslemTipi,
                IslemAdi = l.IslemAdi,
                Aciklama = l.Aciklama,
                Modul = l.Modul,
                EntityTipi = l.EntityTipi,
                EntityId = l.EntityId,
                IpAdresi = l.IpAdresi,
                IslemTarihi = l.IslemTarihi,
                Durum = l.Durum,
                HataMesaji = l.HataMesaji
            }).ToList();

            var pagedResult = new Models.PagedResult<SistemLogGetDto>
            {
                Items = dtoItems,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            // Filtre değerlerini ViewBag'e ekle
            ViewBag.Modul = modul;
            ViewBag.IslemTipi = islemTipi;
            ViewBag.KullaniciId = kullaniciId;
            ViewBag.BaslangicTarihi = baslangicTarihi;
            ViewBag.BitisTarihi = bitisTarihi;
            ViewBag.PageSize = pageSize;

            // Kullanıcı listesi (Sadece Admin için)
            if (rol == Roles.Admin)
            {
                ViewBag.Kullanicilar = _kullaniciService.GetAll();
            }

            return View(pagedResult);
        }

        /// <summary>
        /// Belirli bir entity'nin loglarını göster
        /// </summary>
        [HttpGet]
        public IActionResult EntityLog(string entityTipi, int entityId)
        {
            var loglar = _sistemLogService.GetByEntityTipiAndId(entityTipi, entityId);
            var dtoList = loglar.Select(l => new SistemLogGetDto
            {
                LogId = l.LogId,
                KullaniciId = l.KullaniciId,
                KullaniciAdi = l.Kullanici?.KullaniciAdi,
                KullaniciAdSoyad = l.Kullanici != null ? $"{l.Kullanici.Ad} {l.Kullanici.Soyad}".Trim() : null,
                IslemTipi = l.IslemTipi,
                IslemAdi = l.IslemAdi,
                Aciklama = l.Aciklama,
                Modul = l.Modul,
                EntityTipi = l.EntityTipi,
                EntityId = l.EntityId,
                IpAdresi = l.IpAdresi,
                IslemTarihi = l.IslemTarihi,
                Durum = l.Durum,
                HataMesaji = l.HataMesaji
            }).ToList();
            var pagedResult = new Models.PagedResult<SistemLogGetDto>
            {
                Items = dtoList,
                TotalCount = dtoList.Count,
                PageNumber = 1,
                PageSize = dtoList.Count
            };
            ViewBag.EntityTipi = entityTipi;
            ViewBag.EntityId = entityId;
            return View("Index", pagedResult);
        }
    }
}

