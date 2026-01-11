using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.ViewComponents
{
    public class ProsedurMenuViewComponent : ViewComponent
    {
        private readonly IDokumanTipiService _dokumanTipiService;

        public ProsedurMenuViewComponent(IDokumanTipiService dokumanTipiService)
        {
            _dokumanTipiService = dokumanTipiService;
        }

        public IViewComponentResult Invoke()
        {
            // "Prosedürü" içeren tüm aktif doküman tiplerini getir
            var prosedurTipleri = _dokumanTipiService.GetAllActive()
                .Where(dt => dt.TipAdi.Contains("Prosedürü"))
                .OrderBy(dt => dt.SiraNo)
                .ToList();

            return View(prosedurTipleri);
        }
    }
}

