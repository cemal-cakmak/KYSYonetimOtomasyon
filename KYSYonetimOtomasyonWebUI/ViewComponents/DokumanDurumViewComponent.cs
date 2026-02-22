using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace KYSYonetimOtomasyonWebUI.ViewComponents
{
    public class DokumanDurumViewComponent : ViewComponent
    {
        private readonly IDokumanService _dokumanService;
        private readonly IDokumanTipiService _dokumanTipiService;

        public DokumanDurumViewComponent(IDokumanService dokumanService, IDokumanTipiService dokumanTipiService)
        {
            _dokumanService = dokumanService;
            _dokumanTipiService = dokumanTipiService;
        }

        public IViewComponentResult Invoke(string tipAdi)
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            int okulId = 0;

            if (rol == Roles.Admin)
            {
                var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
                if (string.IsNullOrEmpty(seciliOkulIdStr) || !int.TryParse(seciliOkulIdStr, out okulId) || okulId == 0)
                {
                    return View(new DokumanDurumModel { TipAdi = tipAdi, Olusturuldu = false, Tamamlandi = false });
                }
            }
            else if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (string.IsNullOrEmpty(okulIdStr) || !int.TryParse(okulIdStr, out okulId))
                {
                    return View(new DokumanDurumModel { TipAdi = tipAdi, Olusturuldu = false, Tamamlandi = false });
                }
            }
            else
            {
                return View(new DokumanDurumModel { TipAdi = tipAdi, Olusturuldu = false, Tamamlandi = false });
            }

            // Doküman tipini bul
            var dokumanTipi = _dokumanTipiService.GetAll().FirstOrDefault(dt => dt.TipAdi == tipAdi);
            if (dokumanTipi == null)
            {
                return View(new DokumanDurumModel { TipAdi = tipAdi, Olusturuldu = false, Tamamlandi = false });
            }

            // Bu okulda bu tipten dokümanları getir
            var dokumanlar = _dokumanService.GetByOkulId(okulId)
                .Where(d => d.DokumanTipiId == dokumanTipi.DokumanTipiId && !d.SilindiMi)
                .ToList();

            var model = new DokumanDurumModel
            {
                TipAdi = tipAdi,
                Olusturuldu = dokumanlar.Any(),
                Tamamlandi = dokumanlar.Any(d => d.Durum == "Yayinda")
            };

            return View(model);
        }
    }

    public class DokumanDurumModel
    {
        public string TipAdi { get; set; } = string.Empty;
        public bool Olusturuldu { get; set; }
        public bool Tamamlandi { get; set; }
    }
}

