using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;
using KYSYonetim.DataAccessLayer.Concrete;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KurulumRehberiController : ControllerBase
    {
        private readonly IKurulumRehberiService _kurulumRehberiService;
        private readonly Context _context;

        public KurulumRehberiController(
            IKurulumRehberiService kurulumRehberiService,
            Context context)
        {
            _kurulumRehberiService = kurulumRehberiService;
            _context = context;
        }

        /// <summary>
        /// Tüm kurulum rehberlerini listele
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            var rehberler = _kurulumRehberiService.GetAll();
            var result = rehberler.Select(r => new
            {
                KurulumRehberiId = r.KurulumRehberiId,
                Baslik = r.Baslik,
                AltAciklama = r.AltAciklama,
                HeroIcerik = r.HeroIcerik,
                Aktif = r.Aktif,
                OlusturmaTarihi = r.OlusturmaTarihi,
                GuncellemeTarihi = r.GuncellemeTarihi,
                OlusturanKullaniciId = r.OlusturanKullaniciId,
                AdimSayisi = r.Adimlar != null ? r.Adimlar.Count : 0
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Aktif kurulum rehberini adımlarıyla birlikte getir
        /// </summary>
        [HttpGet("aktif")]
        public IActionResult GetActive()
        {
            var rehber = _kurulumRehberiService.GetActiveWithAdimlar();
            if (rehber == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Aktif kurulum rehberi bulunamadı"));

            var adimlarList = rehber.Adimlar != null && rehber.Adimlar.Any()
                ? rehber.Adimlar.OrderBy(a => a.Sira).Select(a => (object)new
                {
                    KurulumRehberiAdimId = a.KurulumRehberiAdimId,
                    KurulumRehberiId = a.KurulumRehberiId,
                    SiraNo = a.SiraNo,
                    Baslik = a.Baslik,
                    Aciklama = a.Aciklama,
                    Icerik = a.Icerik,
                    Icon = a.Icon,
                    Renk = a.Renk,
                    TamamlanmaKurallari = a.TamamlanmaKurallari,
                    Sira = a.Sira
                }).ToList()
                : new List<object>();

            var result = new
            {
                KurulumRehberiId = rehber.KurulumRehberiId,
                Baslik = rehber.Baslik,
                AltAciklama = rehber.AltAciklama,
                HeroIcerik = rehber.HeroIcerik,
                Aktif = rehber.Aktif,
                OlusturmaTarihi = rehber.OlusturmaTarihi,
                GuncellemeTarihi = rehber.GuncellemeTarihi,
                Adimlar = adimlarList
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Belirli bir kurulum rehberini adımlarıyla birlikte getir
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var rehber = _kurulumRehberiService.GetByIdWithAdimlar(id);
            if (rehber == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Kurulum rehberi bulunamadı"));

            var adimlarList = rehber.Adimlar != null && rehber.Adimlar.Any()
                ? rehber.Adimlar.OrderBy(a => a.Sira).Select(a => (object)new
                {
                    KurulumRehberiAdimId = a.KurulumRehberiAdimId,
                    KurulumRehberiId = a.KurulumRehberiId,
                    SiraNo = a.SiraNo,
                    Baslik = a.Baslik,
                    Aciklama = a.Aciklama,
                    Icerik = a.Icerik,
                    Icon = a.Icon,
                    Renk = a.Renk,
                    TamamlanmaKurallari = a.TamamlanmaKurallari,
                    Sira = a.Sira
                }).ToList()
                : new List<object>();

            var result = new
            {
                KurulumRehberiId = rehber.KurulumRehberiId,
                Baslik = rehber.Baslik,
                AltAciklama = rehber.AltAciklama,
                HeroIcerik = rehber.HeroIcerik,
                Aktif = rehber.Aktif,
                OlusturmaTarihi = rehber.OlusturmaTarihi,
                GuncellemeTarihi = rehber.GuncellemeTarihi,
                OlusturanKullaniciId = rehber.OlusturanKullaniciId,
                Adimlar = adimlarList
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Yeni kurulum rehberi oluştur
        /// </summary>
        [HttpPost]
        public IActionResult Create([FromBody] KurulumRehberiRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResponse("Geçersiz veri", 
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var rehber = new KurulumRehberi
            {
                Baslik = request.Baslik,
                AltAciklama = request.AltAciklama,
                HeroIcerik = request.HeroIcerik,
                Aktif = request.Aktif,
                OlusturanKullaniciId = request.OlusturanKullaniciId
            };

            _kurulumRehberiService.Add(rehber);
            _kurulumRehberiService.SaveChanges();

            // Adımları ekle
            if (request.Adimlar != null && request.Adimlar.Any())
            {
                foreach (var adimDto in request.Adimlar)
                {
                    var adim = new KurulumRehberiAdim
                    {
                        KurulumRehberiId = rehber.KurulumRehberiId,
                        SiraNo = adimDto.SiraNo,
                        Baslik = adimDto.Baslik,
                        Aciklama = adimDto.Aciklama,
                        Icerik = adimDto.Icerik,
                        Icon = adimDto.Icon,
                        Renk = adimDto.Renk,
                        TamamlanmaKurallari = adimDto.TamamlanmaKurallari,
                        Sira = adimDto.Sira
                    };
                    _context.KurulumRehberiAdimlar.Add(adim);
                }
                _context.SaveChanges();
            }

            var createdRehber = _kurulumRehberiService.GetByIdWithAdimlar(rehber.KurulumRehberiId);
            return CreatedAtAction(nameof(GetById), new { id = rehber.KurulumRehberiId }, 
                ApiResponse<object>.SuccessResponse(createdRehber, "Kurulum rehberi başarıyla oluşturuldu"));
        }

        /// <summary>
        /// Kurulum rehberini güncelle
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] KurulumRehberiRequest request)
        {
            var mevcut = _kurulumRehberiService.GetByIdWithAdimlar(id);
            if (mevcut == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Kurulum rehberi bulunamadı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResponse("Geçersiz veri", 
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            mevcut.Baslik = request.Baslik;
            mevcut.AltAciklama = request.AltAciklama;
            mevcut.HeroIcerik = request.HeroIcerik;
            mevcut.Aktif = request.Aktif;

            // Mevcut adımları sil
            if (mevcut.Adimlar != null && mevcut.Adimlar.Any())
            {
                _context.KurulumRehberiAdimlar.RemoveRange(mevcut.Adimlar);
                _context.SaveChanges();
            }

            // Yeni adımları ekle
            if (request.Adimlar != null && request.Adimlar.Any())
            {
                foreach (var adimDto in request.Adimlar)
                {
                    var adim = new KurulumRehberiAdim
                    {
                        KurulumRehberiId = mevcut.KurulumRehberiId,
                        SiraNo = adimDto.SiraNo,
                        Baslik = adimDto.Baslik,
                        Aciklama = adimDto.Aciklama,
                        Icerik = adimDto.Icerik,
                        Icon = adimDto.Icon,
                        Renk = adimDto.Renk,
                        TamamlanmaKurallari = adimDto.TamamlanmaKurallari,
                        Sira = adimDto.Sira
                    };
                    _context.KurulumRehberiAdimlar.Add(adim);
                }
            }

            _kurulumRehberiService.Update(mevcut);
            _context.SaveChanges();

            var updatedRehber = _kurulumRehberiService.GetByIdWithAdimlar(id);
            return Ok(ApiResponse<object>.SuccessResponse(updatedRehber, "Kurulum rehberi başarıyla güncellendi"));
        }

        /// <summary>
        /// Kurulum rehberini sil
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _kurulumRehberiService.Delete(id);
                _kurulumRehberiService.SaveChanges();
                return Ok(ApiResponse<object>.SuccessResponse(null, "Kurulum rehberi başarıyla silindi"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse($"Silme işlemi başarısız: {ex.Message}"));
            }
        }
    }

    // Request Models
    public class KurulumRehberiRequest
    {
        public string Baslik { get; set; } = "Entegre Yönetim Sistemi Kurulum Yolculuğu";
        public string? AltAciklama { get; set; }
        public string? HeroIcerik { get; set; }
        public bool Aktif { get; set; } = true;
        public int OlusturanKullaniciId { get; set; }
        public List<KurulumRehberiAdimRequest>? Adimlar { get; set; }
    }

    public class KurulumRehberiAdimRequest
    {
        public int SiraNo { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public string? Icerik { get; set; }
        public string? Icon { get; set; }
        public string? Renk { get; set; }
        public string? TamamlanmaKurallari { get; set; }
        public int Sira { get; set; }
    }
}

