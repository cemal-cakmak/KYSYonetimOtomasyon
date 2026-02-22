using KYSYonetim.DtoLayer.Dtos.Mesaj;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MesajController : ControllerBase
    {
        private readonly IMesajService _mesajService;

        public MesajController(IMesajService mesajService)
        {
            _mesajService = mesajService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var mesajlar = _mesajService.GetAll();
            var result = mesajlar.Select(m => new
            {
                MesajId = m.MesajId,
                GondericiId = m.GondericiId,
                AliciId = m.AliciId,
                Baslik = m.Baslik,
                GonderimTarihi = m.GonderimTarihi,
                OkunduMu = m.OkunduMu,
                OkunmaTarihi = m.OkunmaTarihi,
                IlgiliDokumanId = m.IlgiliDokumanId,
                IlgiliBasvuruId = m.IlgiliBasvuruId
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("gelen/{aliciId}")]
        public IActionResult GetGelenMesajlar(int aliciId)
        {
            var mesajlar = _mesajService.GetGelenMesajlar(aliciId);
            var result = mesajlar.Select(m => new
            {
                MesajId = m.MesajId,
                GondericiId = m.GondericiId,
                AliciId = m.AliciId,
                Baslik = m.Baslik,
                Icerik = m.Icerik,
                GonderimTarihi = m.GonderimTarihi,
                OkunduMu = m.OkunduMu,
                OkunmaTarihi = m.OkunmaTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("gonderilen/{gondericiId}")]
        public IActionResult GetGonderilenMesajlar(int gondericiId)
        {
            var mesajlar = _mesajService.GetGonderilenMesajlar(gondericiId);
            var result = mesajlar.Select(m => new
            {
                MesajId = m.MesajId,
                GondericiId = m.GondericiId,
                AliciId = m.AliciId,
                Baslik = m.Baslik,
                Icerik = m.Icerik,
                GonderimTarihi = m.GonderimTarihi,
                OkunduMu = m.OkunduMu
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("okunmamis/{aliciId}")]
        public IActionResult GetOkunmamisMesajlar(int aliciId)
        {
            var mesajlar = _mesajService.GetOkunmamisMesajlar(aliciId);
            var result = mesajlar.Select(m => new
            {
                MesajId = m.MesajId,
                GondericiId = m.GondericiId,
                AliciId = m.AliciId,
                Baslik = m.Baslik,
                Icerik = m.Icerik,
                GonderimTarihi = m.GonderimTarihi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("okunmamis-sayisi/{aliciId}")]
        public IActionResult GetOkunmamisSayisi(int aliciId)
        {
            var sayi = _mesajService.GetOkunmamisMesajSayisi(aliciId);
            return Ok(ApiResponse<object>.SuccessResponse(new { OkunmamisSayisi = sayi }));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var mesaj = _mesajService.GetByIdWithRelations(id);
            if (mesaj == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Mesaj bulunamadı"));

            var result = new
            {
                MesajId = mesaj.MesajId,
                GondericiId = mesaj.GondericiId,
                AliciId = mesaj.AliciId,
                Baslik = mesaj.Baslik,
                Icerik = mesaj.Icerik,
                GonderimTarihi = mesaj.GonderimTarihi,
                OkunduMu = mesaj.OkunduMu,
                OkunmaTarihi = mesaj.OkunmaTarihi,
                IlgiliDokumanId = mesaj.IlgiliDokumanId,
                IlgiliBasvuruId = mesaj.IlgiliBasvuruId
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Create([FromBody] Mesaj mesaj)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<MesajGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            mesaj.GonderimTarihi = DateTime.Now;
            mesaj.OkunduMu = false;
            mesaj.SilindiMi = false;
            mesaj.GondericiTarafindanSilindiMi = false;
            mesaj.AliciTarafindanSilindiMi = false;

            _mesajService.Add(mesaj);
            var dto = new MesajGetDto
            {
                MesajId = mesaj.MesajId,
                GondericiId = mesaj.GondericiId,
                AliciId = mesaj.AliciId,
                Baslik = mesaj.Baslik,
                Icerik = mesaj.Icerik,
                GonderimTarihi = mesaj.GonderimTarihi,
                OkunmaTarihi = mesaj.OkunmaTarihi,
                OkunduMu = mesaj.OkunduMu,
                SilindiMi = mesaj.SilindiMi,
                IlgiliDokumanId = mesaj.IlgiliDokumanId,
                IlgiliBasvuruId = mesaj.IlgiliBasvuruId
            };
            return CreatedAtAction(nameof(GetById), new { id = mesaj.MesajId }, 
                ApiResponse<MesajGetDto>.SuccessResponse(dto, "Mesaj başarıyla gönderildi"));
        }

        [HttpPost("{id}/okundu")]
        public IActionResult MarkAsRead(int id)
        {
            var mesaj = _mesajService.GetById(id);
            if (mesaj == null)
                return NotFound(ApiResponse.ErrorResponse("Mesaj bulunamadı"));

            _mesajService.MesajiOkunduIsaretle(id);
            return Ok(ApiResponse.SuccessResponse("Mesaj okundu olarak işaretlendi"));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Mesaj mesaj)
        {
            if (id != mesaj.MesajId)
                return BadRequest(ApiResponse<MesajGetDto>.ErrorResponse("ID uyuşmazlığı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<MesajGetDto>.ErrorResponse("Geçersiz veri", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var existingMesaj = _mesajService.GetById(id);
            if (existingMesaj == null)
                return NotFound(ApiResponse<MesajGetDto>.ErrorResponse("Mesaj bulunamadı"));

            existingMesaj.Baslik = mesaj.Baslik;
            existingMesaj.Icerik = mesaj.Icerik;

            _mesajService.Update(existingMesaj);
            var dto = new MesajGetDto
            {
                MesajId = existingMesaj.MesajId,
                GondericiId = existingMesaj.GondericiId,
                AliciId = existingMesaj.AliciId,
                Baslik = existingMesaj.Baslik,
                Icerik = existingMesaj.Icerik,
                GonderimTarihi = existingMesaj.GonderimTarihi,
                OkunmaTarihi = existingMesaj.OkunmaTarihi,
                OkunduMu = existingMesaj.OkunduMu,
                SilindiMi = existingMesaj.SilindiMi,
                IlgiliDokumanId = existingMesaj.IlgiliDokumanId,
                IlgiliBasvuruId = existingMesaj.IlgiliBasvuruId
            };
            return Ok(ApiResponse<MesajGetDto>.SuccessResponse(dto, "Mesaj başarıyla güncellendi"));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var mesaj = _mesajService.GetById(id);
            if (mesaj == null)
                return NotFound(ApiResponse.ErrorResponse("Mesaj bulunamadı"));

            _mesajService.Delete(mesaj);
            return Ok(ApiResponse.SuccessResponse("Mesaj başarıyla silindi"));
        }
    }
}

