using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KYSYonetimOtomasyonWebUI.ViewComponents
{
    public class DashboardStatsViewComponent : ViewComponent
    {
        private readonly IOkulService _okulService;
        private readonly IBasvuruService _basvuruService;
        private readonly IDokumanService _dokumanService;

        public DashboardStatsViewComponent(
            IOkulService okulService,
            IBasvuruService basvuruService,
            IDokumanService dokumanService)
        {
            _okulService = okulService;
            _basvuruService = basvuruService;
            _dokumanService = dokumanService;
        }

        public IViewComponentResult Invoke()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulSayisi;
            int basvuruSayisi;
            int onaylananBasvuruSayisi;
            int bekleyenBasvuruSayisi;
            int reddedilenBasvuruSayisi;

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out int okulId))
                {
                    okulSayisi = 0;
                    basvuruSayisi = 0;
                    onaylananBasvuruSayisi = 0;
                    bekleyenBasvuruSayisi = 0;
                    reddedilenBasvuruSayisi = 0;
                }
                else
                {
                    okulSayisi = 1; // Sadece kendi okulu
                    var basvurular = _basvuruService.GetAll().Where(b => b.OkulId == okulId).ToList();
                    basvuruSayisi = basvurular.Count;
                    onaylananBasvuruSayisi = basvurular.Count(b => b.Durum == "Onaylandı");
                    bekleyenBasvuruSayisi = basvurular.Count(b => b.Durum == "Beklemede" || b.Durum == "Kontrol Bekliyor");
                    reddedilenBasvuruSayisi = basvurular.Count(b => b.Durum == "Reddedildi");
                }
            }
            else
            {
                // Admin için tüm veriler
                okulSayisi = _okulService.GetAll().Count;
                var basvurular = _basvuruService.GetAll().ToList();
                basvuruSayisi = basvurular.Count;
                onaylananBasvuruSayisi = basvurular.Count(b => b.Durum == "Onaylandı");
                bekleyenBasvuruSayisi = basvurular.Count(b => b.Durum == "Beklemede" || b.Durum == "Kontrol Bekliyor");
                reddedilenBasvuruSayisi = basvurular.Count(b => b.Durum == "Reddedildi");
            }

            // Doküman istatistikleri
            var dokumanlar = _dokumanService.GetAll().ToList();
            
            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                {
                    dokumanlar = dokumanlar.Where(d => d.OkulId == okulId).ToList();
                }
            }
            // Admin için seçili okul filtresi
            else if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (!string.IsNullOrEmpty(seciliOkulIdStr) && int.TryParse(seciliOkulIdStr, out int seciliOkulId) && seciliOkulId > 0)
                {
                    dokumanlar = dokumanlar.Where(d => d.OkulId == seciliOkulId).ToList();
                }
            }

            var toplamDokuman = dokumanlar.Count;
            var onayBekleyenDokuman = dokumanlar.Count(d => d.Durum == "OnayBekliyor");
            var taslakDokuman = dokumanlar.Count(d => d.Durum == "Taslak");
            var onaylananDokuman = dokumanlar.Count(d => d.Durum == "Onaylandi");
            var yayindakiDokuman = dokumanlar.Count(d => d.Durum == "Yayinda");

            ViewBag.OkulSayisi = okulSayisi;
            ViewBag.BasvuruSayisi = basvuruSayisi;
            ViewBag.OnaylananBasvuruSayisi = onaylananBasvuruSayisi;
            ViewBag.BekleyenBasvuruSayisi = bekleyenBasvuruSayisi;
            ViewBag.ReddedilenBasvuruSayisi = reddedilenBasvuruSayisi;
            
            // Doküman istatistikleri
            ViewBag.ToplamDokuman = toplamDokuman;
            ViewBag.OnayBekleyenDokuman = onayBekleyenDokuman;
            ViewBag.TaslakDokuman = taslakDokuman;
            ViewBag.OnaylananDokuman = onaylananDokuman;
            ViewBag.YayindakiDokuman = yayindakiDokuman;

            return View();
        }
    }
}

