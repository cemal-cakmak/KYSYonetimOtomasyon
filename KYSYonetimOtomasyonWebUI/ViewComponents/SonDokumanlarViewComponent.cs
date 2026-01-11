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
            var rol = HttpContext.Session.GetString("Rol");
            var dokumanlar = _dokumanService.GetAll().ToList();

            // Okul yetkilisi için filtreleme
            if (rol == "OkulYetkilisi")
            {
                var okulIdStr = HttpContext.Session.GetString("OkulId");
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                {
                    dokumanlar = dokumanlar.Where(d => d.OkulId == okulId).ToList();
                }
            }
            // Admin için seçili okul filtresi
            else if (rol == "Admin")
            {
                var seciliOkulIdStr = HttpContext.Session.GetString("SeciliOkulId");
                if (!string.IsNullOrEmpty(seciliOkulIdStr) && int.TryParse(seciliOkulIdStr, out int seciliOkulId) && seciliOkulId > 0)
                {
                    dokumanlar = dokumanlar.Where(d => d.OkulId == seciliOkulId).ToList();
                }
            }

            var sonDokumanlar = dokumanlar
                .OrderByDescending(d => d.OlusturmaTarihi)
                .Take(5)
                .ToList();

            return View(sonDokumanlar);
        }
    }
}

