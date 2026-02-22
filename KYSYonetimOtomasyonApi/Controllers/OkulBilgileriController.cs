using KYSYonetim.DtoLayer.Dtos.OkulFizikiYapi;
using KYSYonetim.DtoLayer.Dtos.OkulPersonelBilgisi;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OkulBilgileriController : ControllerBase
    {
        private readonly IOkulService _okulService;
        private readonly IOkulFizikiYapiService _fizikiYapiService;
        private readonly IOkulPersonelBilgisiService _personelBilgisiService;
        private readonly IOkulIcPaydasService _icPaydasService;
        private readonly IOkulDisPaydasService _disPaydasService;
        private readonly IOkulİSGAlanService _isgAlanService;
        private readonly IOkulYasalSartlarService _yasalSartlarService;
        private readonly IOkulIcDisHususIzlemeService _icDisHususIzlemeService;
        private readonly IOkulIcDisHususDegerlendirmeService _icDisHususDegerlendirmeService;
        private readonly IOkulIcPaydasAnketService _icPaydasAnketService;
        private readonly IOkulDisPaydasAnketService _disPaydasAnketService;
        private readonly IOkulIlgiliTarafAnaliziService _ilgiliTarafAnaliziService;
        private readonly IOkulRiskDegerlendirmeService _riskDegerlendirmeService;
        private readonly IOkulDegisiklikDegerlendirmeService _degisiklikDegerlendirmeService;
        private readonly IOkulKaynakPlanlamaService _kaynakPlanlamaService;
        private readonly IOkulEkipmanEnvanteriService _ekipmanEnvanteriService;
        private readonly IOkulEgitimIhtiyacService _egitimIhtiyacService;
        private readonly IOkulIletisimService _iletisimService;
        private readonly IOkulDokumanKayitListesiService _dokumanKayitListesiService;
        private readonly IOkulTatbikatService _tatbikatService;
        private readonly IOkulUygunsuzlukService _uygunsuzlukService;

        public OkulBilgileriController(
            IOkulService okulService,
            IOkulFizikiYapiService fizikiYapiService,
            IOkulPersonelBilgisiService personelBilgisiService,
            IOkulIcPaydasService icPaydasService,
            IOkulDisPaydasService disPaydasService,
            IOkulİSGAlanService isgAlanService,
            IOkulYasalSartlarService yasalSartlarService,
            IOkulIcDisHususIzlemeService icDisHususIzlemeService,
            IOkulIcDisHususDegerlendirmeService icDisHususDegerlendirmeService,
            IOkulIcPaydasAnketService icPaydasAnketService,
            IOkulDisPaydasAnketService disPaydasAnketService,
            IOkulIlgiliTarafAnaliziService ilgiliTarafAnaliziService,
            IOkulRiskDegerlendirmeService riskDegerlendirmeService,
            IOkulDegisiklikDegerlendirmeService degisiklikDegerlendirmeService,
            IOkulKaynakPlanlamaService kaynakPlanlamaService,
            IOkulEkipmanEnvanteriService ekipmanEnvanteriService,
            IOkulEgitimIhtiyacService egitimIhtiyacService,
            IOkulIletisimService iletisimService,
            IOkulDokumanKayitListesiService dokumanKayitListesiService,
            IOkulTatbikatService tatbikatService,
            IOkulUygunsuzlukService uygunsuzlukService)
        {
            _okulService = okulService;
            _fizikiYapiService = fizikiYapiService;
            _personelBilgisiService = personelBilgisiService;
            _icPaydasService = icPaydasService;
            _disPaydasService = disPaydasService;
            _isgAlanService = isgAlanService;
            _yasalSartlarService = yasalSartlarService;
            _icDisHususIzlemeService = icDisHususIzlemeService;
            _icDisHususDegerlendirmeService = icDisHususDegerlendirmeService;
            _icPaydasAnketService = icPaydasAnketService;
            _disPaydasAnketService = disPaydasAnketService;
            _ilgiliTarafAnaliziService = ilgiliTarafAnaliziService;
            _riskDegerlendirmeService = riskDegerlendirmeService;
            _degisiklikDegerlendirmeService = degisiklikDegerlendirmeService;
            _kaynakPlanlamaService = kaynakPlanlamaService;
            _ekipmanEnvanteriService = ekipmanEnvanteriService;
            _egitimIhtiyacService = egitimIhtiyacService;
            _iletisimService = iletisimService;
            _dokumanKayitListesiService = dokumanKayitListesiService;
            _tatbikatService = tatbikatService;
            _uygunsuzlukService = uygunsuzlukService;
        }

        #region FizikiYapi

        [HttpGet("fiziki-yapi/{okulId}")]
        public IActionResult GetFizikiYapi(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var fizikiYapi = _fizikiYapiService.GetByOkulId(okulId);
            var dto = fizikiYapi == null ? null : new OkulFizikiYapiGetDto
            {
                OkulFizikiYapiId = fizikiYapi.OkulFizikiYapiId,
                OkulId = fizikiYapi.OkulId,
                BinaSayisi = fizikiYapi.BinaSayisi,
                KatSayisi = fizikiYapi.KatSayisi,
                SinifSayisi = fizikiYapi.SinifSayisi,
                YemekhaneVarMi = fizikiYapi.YemekhaneVarMi,
                KantinVarMi = fizikiYapi.KantinVarMi,
                SporSalonuVarMi = fizikiYapi.SporSalonuVarMi,
                OtoparkKapasitesi = fizikiYapi.OtoparkKapasitesi,
                BahceAlani = fizikiYapi.BahceAlani,
                LaboratuvarSayisi = fizikiYapi.LaboratuvarSayisi,
                KutuphaneSayisi = fizikiYapi.KutuphaneSayisi,
                OlusturmaTarihi = fizikiYapi.OlusturmaTarihi,
                GuncellemeTarihi = fizikiYapi.GuncellemeTarihi
            };
            return Ok(ApiResponse<OkulFizikiYapiGetDto?>.SuccessResponse(dto));
        }

        [HttpPost("fiziki-yapi")]
        public IActionResult SaveFizikiYapi([FromBody] OkulFizikiYapi fizikiYapi, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            fizikiYapi.OkulId = kullaniciOkulId.Value;
            _fizikiYapiService.AddOrUpdate(fizikiYapi);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Fiziki yapı bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region PersonelBilgisi

        [HttpGet("personel-bilgisi/{okulId}")]
        public IActionResult GetPersonelBilgisi(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var personelBilgisi = _personelBilgisiService.GetByOkulId(okulId);
            var dto = personelBilgisi == null ? null : new OkulPersonelBilgisiGetDto
            {
                OkulPersonelBilgisiId = personelBilgisi.OkulPersonelBilgisiId,
                OkulId = personelBilgisi.OkulId,
                OgretmenSayisi = personelBilgisi.OgretmenSayisi,
                IdareciSayisi = personelBilgisi.IdareciSayisi,
                HizmetliSayisi = personelBilgisi.HizmetliSayisi,
                MemurSayisi = personelBilgisi.MemurSayisi,
                GuvenlikGorevlisiSayisi = personelBilgisi.GuvenlikGorevlisiSayisi,
                PsikologSayisi = personelBilgisi.PsikologSayisi,
                RehberOgretmenSayisi = personelBilgisi.RehberOgretmenSayisi,
                OlusturmaTarihi = personelBilgisi.OlusturmaTarihi,
                GuncellemeTarihi = personelBilgisi.GuncellemeTarihi
            };
            return Ok(ApiResponse<OkulPersonelBilgisiGetDto?>.SuccessResponse(dto));
        }

        [HttpPost("personel-bilgisi")]
        public IActionResult SavePersonelBilgisi([FromBody] OkulPersonelBilgisi personelBilgisi, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            personelBilgisi.OkulId = kullaniciOkulId.Value;
            _personelBilgisiService.AddOrUpdate(personelBilgisi);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Personel bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region IcPaydas

        [HttpGet("ic-paydas/{okulId}")]
        public IActionResult GetIcPaydas(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var icPaydas = _icPaydasService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(icPaydas));
        }

        [HttpPost("ic-paydas")]
        public IActionResult SaveIcPaydas([FromBody] OkulIcPaydasRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.icPaydas.OkulId = kullaniciOkulId.Value;
            _icPaydasService.AddOrUpdate(request.icPaydas, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "İç paydaş bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region DisPaydas

        [HttpGet("dis-paydas/{okulId}")]
        public IActionResult GetDisPaydas(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var disPaydas = _disPaydasService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(disPaydas));
        }

        [HttpPost("dis-paydas")]
        public IActionResult SaveDisPaydas([FromBody] OkulDisPaydasRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.disPaydas.OkulId = kullaniciOkulId.Value;
            _disPaydasService.AddOrUpdate(request.disPaydas, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Dış paydaş bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region İSGAlan

        [HttpGet("isg-alan/{okulId}")]
        public IActionResult GetİSGAlan(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var isgAlan = _isgAlanService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(isgAlan));
        }

        [HttpPost("isg-alan")]
        public IActionResult SaveİSGAlan([FromBody] OkulİSGAlanRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.isgAlan.OkulId = kullaniciOkulId.Value;
            _isgAlanService.AddOrUpdate(request.isgAlan, request.riskliAlanlar, request.acilDurumlar, request.ilkyardimcilar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "İSG Alan bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region YasalSartlar

        [HttpGet("yasal-sartlar/{okulId}")]
        public IActionResult GetYasalSartlar(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var yasalSartlar = _yasalSartlarService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(yasalSartlar));
        }

        [HttpPost("yasal-sartlar")]
        public IActionResult SaveYasalSartlar([FromBody] OkulYasalSartlarRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.yasalSartlar.OkulId = kullaniciOkulId.Value;
            _yasalSartlarService.AddOrUpdate(request.yasalSartlar, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Yasal şartlar bilgileri başarıyla kaydedildi."));
        }

        #endregion

        // Diğer modüller için benzer pattern devam eder...
        // Kısalık için sadece temel modülleri ekledim, diğerleri de aynı pattern ile eklenebilir

        #region IcDisHususIzleme

        [HttpGet("ic-dis-husus-izleme/{okulId}")]
        public IActionResult GetIcDisHususIzleme(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var izleme = _icDisHususIzlemeService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(izleme));
        }

        [HttpPost("ic-dis-husus-izleme")]
        public IActionResult SaveIcDisHususIzleme([FromBody] OkulIcDisHususIzlemeRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.izleme.OkulId = kullaniciOkulId.Value;
            _icDisHususIzlemeService.AddOrUpdate(request.izleme, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "İç/Dış husus izleme bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region IcDisHususDegerlendirme

        [HttpGet("ic-dis-husus-degerlendirme/{okulId}")]
        public IActionResult GetIcDisHususDegerlendirme(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var degerlendirme = _icDisHususDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(degerlendirme));
        }

        [HttpPost("ic-dis-husus-degerlendirme")]
        public IActionResult SaveIcDisHususDegerlendirme([FromBody] OkulIcDisHususDegerlendirmeRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.degerlendirme.OkulId = kullaniciOkulId.Value;
            _icDisHususDegerlendirmeService.AddOrUpdate(request.degerlendirme, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "İç/Dış husus değerlendirme bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region IcPaydasAnket

        [HttpGet("ic-paydas-anket/{okulId}")]
        public IActionResult GetIcPaydasAnket(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var anket = _icPaydasAnketService.GetByOkulIdWithSorular(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(anket));
        }

        [HttpPost("ic-paydas-anket")]
        public IActionResult SaveIcPaydasAnket([FromBody] OkulIcPaydasAnketRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.anket.OkulId = kullaniciOkulId.Value;
            _icPaydasAnketService.AddOrUpdate(request.anket, request.sorular);
            return Ok(ApiResponse<object>.SuccessResponse(null, "İç paydaş anket bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region DisPaydasAnket

        [HttpGet("dis-paydas-anket/{okulId}")]
        public IActionResult GetDisPaydasAnket(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var anket = _disPaydasAnketService.GetByOkulIdWithSorular(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(anket));
        }

        [HttpPost("dis-paydas-anket")]
        public IActionResult SaveDisPaydasAnket([FromBody] OkulDisPaydasAnketRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.anket.OkulId = kullaniciOkulId.Value;
            _disPaydasAnketService.AddOrUpdate(request.anket, request.sorular);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Dış paydaş anket bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region IlgiliTarafAnalizi

        [HttpGet("ilgili-taraf-analizi/{okulId}")]
        public IActionResult GetIlgiliTarafAnalizi(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var analiz = _ilgiliTarafAnaliziService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(analiz));
        }

        [HttpPost("ilgili-taraf-analizi")]
        public IActionResult SaveIlgiliTarafAnalizi([FromBody] OkulIlgiliTarafAnaliziRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.analiz.OkulId = kullaniciOkulId.Value;
            _ilgiliTarafAnaliziService.AddOrUpdate(request.analiz, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "İlgili taraf analizi bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region RiskDegerlendirme

        [HttpGet("risk-degerlendirme/{okulId}")]
        public IActionResult GetRiskDegerlendirme(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var degerlendirme = _riskDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(degerlendirme));
        }

        [HttpPost("risk-degerlendirme")]
        public IActionResult SaveRiskDegerlendirme([FromBody] OkulRiskDegerlendirmeRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.degerlendirme.OkulId = kullaniciOkulId.Value;
            _riskDegerlendirmeService.AddOrUpdate(request.degerlendirme, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Risk değerlendirme bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region DegisiklikDegerlendirme

        [HttpGet("degisiklik-degerlendirme/{okulId}")]
        public IActionResult GetDegisiklikDegerlendirme(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var degerlendirme = _degisiklikDegerlendirmeService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(degerlendirme));
        }

        [HttpPost("degisiklik-degerlendirme")]
        public IActionResult SaveDegisiklikDegerlendirme([FromBody] OkulDegisiklikDegerlendirmeRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.degerlendirme.OkulId = kullaniciOkulId.Value;
            _degisiklikDegerlendirmeService.AddOrUpdate(request.degerlendirme, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Değişiklik değerlendirme bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region KaynakPlanlama

        [HttpGet("kaynak-planlama/{okulId}")]
        public IActionResult GetKaynakPlanlama(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var planlama = _kaynakPlanlamaService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(planlama));
        }

        [HttpPost("kaynak-planlama")]
        public IActionResult SaveKaynakPlanlama([FromBody] OkulKaynakPlanlamaRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.planlama.OkulId = kullaniciOkulId.Value;
            _kaynakPlanlamaService.AddOrUpdate(request.planlama, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Kaynak planlama bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region EkipmanEnvanteri

        [HttpGet("ekipman-envanteri/{okulId}")]
        public IActionResult GetEkipmanEnvanteri(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var envanter = _ekipmanEnvanteriService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(envanter));
        }

        [HttpPost("ekipman-envanteri")]
        public IActionResult SaveEkipmanEnvanteri([FromBody] OkulEkipmanEnvanteriRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.envanter.OkulId = kullaniciOkulId.Value;
            _ekipmanEnvanteriService.AddOrUpdate(request.envanter, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Ekipman envanteri bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region EgitimIhtiyac

        [HttpGet("egitim-ihtiyac/{okulId}")]
        public IActionResult GetEgitimIhtiyac(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var egitimIhtiyac = _egitimIhtiyacService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(egitimIhtiyac));
        }

        [HttpPost("egitim-ihtiyac")]
        public IActionResult SaveEgitimIhtiyac([FromBody] OkulEgitimIhtiyacRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.egitimIhtiyac.OkulId = kullaniciOkulId.Value;
            _egitimIhtiyacService.AddOrUpdate(request.egitimIhtiyac, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Eğitim ihtiyacı bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region Iletisim

        [HttpGet("iletisim/{okulId}")]
        public IActionResult GetIletisim(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var iletisim = _iletisimService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(iletisim));
        }

        [HttpPost("iletisim")]
        public IActionResult SaveIletisim([FromBody] OkulIletisimRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.iletisim.OkulId = kullaniciOkulId.Value;
            _iletisimService.AddOrUpdate(request.iletisim, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "İletişim bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region DokumanKayitListesi

        [HttpGet("dokuman-kayit-listesi/{okulId}")]
        public IActionResult GetDokumanKayitListesi(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var liste = _dokumanKayitListesiService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(liste));
        }

        [HttpPost("dokuman-kayit-listesi")]
        public IActionResult SaveDokumanKayitListesi([FromBody] OkulDokumanKayitListesiRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.liste.OkulId = kullaniciOkulId.Value;
            _dokumanKayitListesiService.AddOrUpdate(request.liste, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Doküman kayıt listesi bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region Tatbikat

        [HttpGet("tatbikat/{okulId}")]
        public IActionResult GetTatbikat(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var tatbikat = _tatbikatService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(tatbikat));
        }

        [HttpPost("tatbikat")]
        public IActionResult SaveTatbikat([FromBody] OkulTatbikatRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.tatbikat.OkulId = kullaniciOkulId.Value;
            _tatbikatService.AddOrUpdate(request.tatbikat, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Tatbikat bilgileri başarıyla kaydedildi."));
        }

        #endregion

        #region Uygunsuzluk

        [HttpGet("uygunsuzluk/{okulId}")]
        public IActionResult GetUygunsuzluk(int okulId, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol == Roles.OkulYetkilisi && kullaniciOkulId.HasValue && kullaniciOkulId.Value != okulId)
            {
                return Forbid();
            }

            var uygunsuzluk = _uygunsuzlukService.GetByOkulIdWithDetaylar(okulId);
            return Ok(ApiResponse<object>.SuccessResponse(uygunsuzluk));
        }

        [HttpPost("uygunsuzluk")]
        public IActionResult SaveUygunsuzluk([FromBody] OkulUygunsuzlukRequest request, string? rol = null, int? kullaniciOkulId = null)
        {
            if (rol != Roles.OkulYetkilisi)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Yetkiniz yok."));
            }

            if (!kullaniciOkulId.HasValue)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Okul bilgisi bulunamadı."));
            }

            request.uygunsuzluk.OkulId = kullaniciOkulId.Value;
            _uygunsuzlukService.AddOrUpdate(request.uygunsuzluk, request.detaylar);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Uygunsuzluk bilgileri başarıyla kaydedildi."));
        }

        #endregion
    }

    // Request DTO'ları
    public class OkulIcPaydasRequest
    {
        public OkulIcPaydas icPaydas { get; set; } = new OkulIcPaydas();
        public List<OkulIcPaydasDetay> detaylar { get; set; } = new List<OkulIcPaydasDetay>();
    }

    public class OkulDisPaydasRequest
    {
        public OkulDisPaydas disPaydas { get; set; } = new OkulDisPaydas();
        public List<OkulDisPaydasDetay> detaylar { get; set; } = new List<OkulDisPaydasDetay>();
    }

    public class OkulİSGAlanRequest
    {
        public OkulİSGAlan isgAlan { get; set; } = new OkulİSGAlan();
        public List<OkulİSGAlanRiskliAlan> riskliAlanlar { get; set; } = new List<OkulİSGAlanRiskliAlan>();
        public List<OkulİSGAlanAcilDurum> acilDurumlar { get; set; } = new List<OkulİSGAlanAcilDurum>();
        public List<OkulİSGAlanIlkyardimci> ilkyardimcilar { get; set; } = new List<OkulİSGAlanIlkyardimci>();
    }

    public class OkulYasalSartlarRequest
    {
        public OkulYasalSartlar yasalSartlar { get; set; } = new OkulYasalSartlar();
        public List<OkulYasalSartlarDetay> detaylar { get; set; } = new List<OkulYasalSartlarDetay>();
    }

    public class OkulIcDisHususIzlemeRequest
    {
        public OkulIcDisHususIzleme izleme { get; set; } = new OkulIcDisHususIzleme();
        public List<OkulIcDisHususIzlemeDetay> detaylar { get; set; } = new List<OkulIcDisHususIzlemeDetay>();
    }

    public class OkulIcDisHususDegerlendirmeRequest
    {
        public OkulIcDisHususDegerlendirme degerlendirme { get; set; } = new OkulIcDisHususDegerlendirme();
        public List<OkulIcDisHususDegerlendirmeDetay> detaylar { get; set; } = new List<OkulIcDisHususDegerlendirmeDetay>();
    }

    public class OkulIcPaydasAnketRequest
    {
        public OkulIcPaydasAnket anket { get; set; } = new OkulIcPaydasAnket();
        public List<OkulIcPaydasAnketSoru> sorular { get; set; } = new List<OkulIcPaydasAnketSoru>();
    }

    public class OkulDisPaydasAnketRequest
    {
        public OkulDisPaydasAnket anket { get; set; } = new OkulDisPaydasAnket();
        public List<OkulDisPaydasAnketSoru> sorular { get; set; } = new List<OkulDisPaydasAnketSoru>();
    }

    public class OkulIlgiliTarafAnaliziRequest
    {
        public OkulIlgiliTarafAnalizi analiz { get; set; } = new OkulIlgiliTarafAnalizi();
        public List<OkulIlgiliTarafAnaliziDetay> detaylar { get; set; } = new List<OkulIlgiliTarafAnaliziDetay>();
    }

    public class OkulRiskDegerlendirmeRequest
    {
        public OkulRiskDegerlendirme degerlendirme { get; set; } = new OkulRiskDegerlendirme();
        public List<OkulRiskDegerlendirmeDetay> detaylar { get; set; } = new List<OkulRiskDegerlendirmeDetay>();
    }

    public class OkulDegisiklikDegerlendirmeRequest
    {
        public OkulDegisiklikDegerlendirme degerlendirme { get; set; } = new OkulDegisiklikDegerlendirme();
        public List<OkulDegisiklikDegerlendirmeDetay> detaylar { get; set; } = new List<OkulDegisiklikDegerlendirmeDetay>();
    }

    public class OkulKaynakPlanlamaRequest
    {
        public OkulKaynakPlanlama planlama { get; set; } = new OkulKaynakPlanlama();
        public List<OkulKaynakPlanlamaDetay> detaylar { get; set; } = new List<OkulKaynakPlanlamaDetay>();
    }

    public class OkulEkipmanEnvanteriRequest
    {
        public OkulEkipmanEnvanteri envanter { get; set; } = new OkulEkipmanEnvanteri();
        public List<OkulEkipmanEnvanteriDetay> detaylar { get; set; } = new List<OkulEkipmanEnvanteriDetay>();
    }

    public class OkulEgitimIhtiyacRequest
    {
        public OkulEgitimIhtiyac egitimIhtiyac { get; set; } = new OkulEgitimIhtiyac();
        public List<OkulEgitimIhtiyacDetay> detaylar { get; set; } = new List<OkulEgitimIhtiyacDetay>();
    }

    public class OkulIletisimRequest
    {
        public OkulIletisim iletisim { get; set; } = new OkulIletisim();
        public List<OkulIletisimDetay> detaylar { get; set; } = new List<OkulIletisimDetay>();
    }

    public class OkulDokumanKayitListesiRequest
    {
        public OkulDokumanKayitListesi liste { get; set; } = new OkulDokumanKayitListesi();
        public List<OkulDokumanKayitListesiDetay> detaylar { get; set; } = new List<OkulDokumanKayitListesiDetay>();
    }

    public class OkulTatbikatRequest
    {
        public OkulTatbikat tatbikat { get; set; } = new OkulTatbikat();
        public List<OkulTatbikatDetay> detaylar { get; set; } = new List<OkulTatbikatDetay>();
    }

    public class OkulUygunsuzlukRequest
    {
        public OkulUygunsuzluk uygunsuzluk { get; set; } = new OkulUygunsuzluk();
        public List<OkulUygunsuzlukDetay> detaylar { get; set; } = new List<OkulUygunsuzlukDetay>();
    }
}

