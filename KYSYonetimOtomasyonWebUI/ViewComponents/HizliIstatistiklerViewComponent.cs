using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KYSYonetimOtomasyonWebUI.ViewComponents
{
    public class HizliIstatistiklerViewComponent : ViewComponent
    {
        private readonly IBasvuruService _basvuruService;
        private readonly IOkulService _okulService;

        public HizliIstatistiklerViewComponent(
            IBasvuruService basvuruService,
            IOkulService okulService)
        {
            _basvuruService = basvuruService;
            _okulService = okulService;
        }

        public IViewComponentResult Invoke()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var basvurular = _basvuruService.GetAll().ToList();
            var okullar = _okulService.GetAll().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                {
                    basvurular = basvurular.Where(b => b.OkulId == okulId).ToList();
                    okullar = okullar.Where(o => o.OkulId == okulId).ToList();
                }
            }

            // Son 7 gün içindeki başvurular
            var son7GunBasvurular = basvurular
                .Where(b => b.BasvuruTarihi >= DateTime.Now.AddDays(-7))
                .Count();

            // Bu ay içindeki başvurular
            var buAyBasvurular = basvurular
                .Where(b => b.BasvuruTarihi.Month == DateTime.Now.Month && 
                           b.BasvuruTarihi.Year == DateTime.Now.Year)
                .Count();

            // Onay bekleyen başvurular
            var onayBekleyen = basvurular
                .Count(b => b.Durum == "Beklemede" || b.Durum == "Kontrol Bekliyor");

            // Aktif okul sayısı
            var aktifOkulSayisi = okullar.Count(o => o.Durum);

            ViewBag.Son7GunBasvuru = son7GunBasvurular;
            ViewBag.BuAyBasvuru = buAyBasvurular;
            ViewBag.OnayBekleyen = onayBekleyen;
            ViewBag.AktifOkulSayisi = aktifOkulSayisi;

            return View();
        }
    }
}

