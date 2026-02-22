using KYSYonetim.DtoLayer.Dtos.Bildirim;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BildirimController : ControllerBase
    {
        private readonly IBildirimService _bildirimService;

        public BildirimController(IBildirimService bildirimService)
        {
            _bildirimService = bildirimService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var bildirimler = _bildirimService.GetAll();
            var result = bildirimler.Select(b => new
            {
                BildirimId = b.BildirimId,
                KullaniciId = b.KullaniciId,
                Baslik = b.Baslik,
                Mesaj = b.Mesaj,
                Tip = b.Tip,
                OkunduMu = b.OkunduMu,
                OlusturmaTarihi = b.OlusturmaTarihi,
                Link = b.Link
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("kullanici/{kullaniciId}")]
        public IActionResult GetByKullaniciId(int kullaniciId)
        {
            var bildirimler = _bildirimService.GetByKullaniciId(kullaniciId);
            var result = bildirimler.Select(b => new
            {
                BildirimId = b.BildirimId,
                KullaniciId = b.KullaniciId,
                Baslik = b.Baslik,
                Mesaj = b.Mesaj,
                Tip = b.Tip,
                OkunduMu = b.OkunduMu,
                OlusturmaTarihi = b.OlusturmaTarihi,
                Link = b.Link
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("kullanici/{kullaniciId}/okunmamis")]
        public IActionResult GetUnreadByKullaniciId(int kullaniciId)
        {
            var bildirimler = _bildirimService.GetUnreadByKullaniciId(kullaniciId);
            var result = bildirimler.Select(b => new
            {
                BildirimId = b.BildirimId,
                KullaniciId = b.KullaniciId,
                Baslik = b.Baslik,
                Mesaj = b.Mesaj,
                Tip = b.Tip,
                OkunduMu = b.OkunduMu,
                OlusturmaTarihi = b.OlusturmaTarihi,
                Link = b.Link
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("kullanici/{kullaniciId}/okunmamis-sayisi")]
        public IActionResult GetUnreadCount(int kullaniciId)
        {
            var sayi = _bildirimService.GetUnreadCountByKullaniciId(kullaniciId);
            return Ok(ApiResponse<object>.SuccessResponse(new { OkunmamisSayisi = sayi }));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var bildirim = _bildirimService.GetById(id);
            if (bildirim == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Bildirim bulunamadı"));

            var result = new
            {
                BildirimId = bildirim.BildirimId,
                KullaniciId = bildirim.KullaniciId,
                Baslik = bildirim.Baslik,
                Mesaj = bildirim.Mesaj,
                Tip = bildirim.Tip,
                OkunduMu = bildirim.OkunduMu,
                OlusturmaTarihi = bildirim.OlusturmaTarihi,
                Link = bildirim.Link
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] Bildirim bildirim)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<BildirimGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            bildirim.OlusturmaTarihi = DateTime.Now;
            bildirim.OkunduMu = false;
            _bildirimService.Add(bildirim);
            var dto = new BildirimGetDto { BildirimId = bildirim.BildirimId, KullaniciId = bildirim.KullaniciId, Baslik = bildirim.Baslik, Mesaj = bildirim.Mesaj, Tip = bildirim.Tip, OkunduMu = bildirim.OkunduMu, OlusturmaTarihi = bildirim.OlusturmaTarihi, Link = bildirim.Link };
            return CreatedAtAction(nameof(GetById), new { id = bildirim.BildirimId }, 
                ApiResponse<BildirimGetDto>.SuccessResponse(dto, "Bildirim başarıyla oluşturuldu"));
        }

        [HttpPost("{id}/okundu")]
        public IActionResult MarkAsRead(int id)
        {
            var bildirim = _bildirimService.GetById(id);
            if (bildirim == null)
                return NotFound(ApiResponse.ErrorResponse("Bildirim bulunamadı"));

            _bildirimService.MarkAsRead(id);
            return Ok(ApiResponse.SuccessResponse("Bildirim okundu olarak işaretlendi"));
        }

        [HttpPost("kullanici/{kullaniciId}/tumunu-okundu")]
        public IActionResult MarkAllAsRead(int kullaniciId)
        {
            _bildirimService.MarkAllAsRead(kullaniciId);
            return Ok(ApiResponse.SuccessResponse("Tüm bildirimler okundu olarak işaretlendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var bildirim = _bildirimService.GetById(id);
            if (bildirim == null)
                return NotFound(ApiResponse.ErrorResponse("Bildirim bulunamadı"));

            _bildirimService.Delete(bildirim);
            return Ok(ApiResponse.SuccessResponse("Bildirim başarıyla silindi"));
        }
    }
}

