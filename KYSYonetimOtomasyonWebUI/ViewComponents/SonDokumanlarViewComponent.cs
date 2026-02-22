using KYSYonetim.DtoLayer.Dtos.Dokuman;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KYSYonetimOtomasyonWebUI.ViewComponents
{
    public class SonDokumanlarViewComponent : ViewComponent
    {
        private readonly IDokumanService _dokumanService;

        public SonDokumanlarViewComponent(IDokumanService dokumanService)
        {
            _dokumanService = dokumanService;
        }

        public IViewComponentResult Invoke()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var dokumanlar = _dokumanService.GetAll().ToList();
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                    dokumanlar = dokumanlar.Where(d => d.OkulId == okulId).ToList();
            }
            else if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (!string.IsNullOrEmpty(seciliOkulIdStr) && int.TryParse(seciliOkulIdStr, out int seciliOkulId) && seciliOkulId > 0)
                    dokumanlar = dokumanlar.Where(d => d.OkulId == seciliOkulId).ToList();
            }

            var sonDokumanlar = dokumanlar
                .OrderByDescending(d => d.OlusturmaTarihi)
                .Take(5)
                .Select(d => new DokumanGetDto
                {
                    DokumanId = d.DokumanId,
                    OkulId = d.OkulId,
                    DokumanTipiId = d.DokumanTipiId,
                    DokumanAdi = d.DokumanAdi ?? string.Empty,
                    DokumanNo = d.DokumanNo,
                    YayinNo = d.YayinNo,
                    YayinTarihi = d.YayinTarihi,
                    RevizyonTarihi = d.RevizyonTarihi,
                    RevizyonSayisi = d.RevizyonSayisi,
                    KurumKodu = d.KurumKodu,
                    Icerik = d.Icerik,
                    DosyaYolu = d.DosyaYolu,
                    DosyaAdi = d.DosyaAdi,
                    OlusturanKullaniciId = d.OlusturanKullaniciId,
                    OlusturmaTarihi = d.OlusturmaTarihi,
                    GuncellemeTarihi = d.GuncellemeTarihi,
                    Durum = d.Durum ?? "Taslak",
                    OnaylayanKullaniciId = d.OnaylayanKullaniciId,
                    OnayTarihi = d.OnayTarihi,
                    YayinaAlinmaTarihi = d.YayinaAlinmaTarihi,
                    DokumanTipiAdi = d.DokumanTipi?.TipAdi
                })
                .ToList();

            return View(sonDokumanlar);
        }
    }
}

