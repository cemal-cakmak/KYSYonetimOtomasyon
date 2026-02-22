using KYSYonetim.DtoLayer.Dtos.DokumanTipi;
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
            var prosedurTipleri = _dokumanTipiService.GetAllActive()
                .Where(dt => dt.TipAdi != null && dt.TipAdi.Contains("Prosedürü"))
                .OrderBy(dt => dt.SiraNo)
                .Select(dt => new DokumanTipiGetDto
                {
                    DokumanTipiId = dt.DokumanTipiId,
                    TipAdi = dt.TipAdi ?? string.Empty,
                    Aciklama = dt.Aciklama,
                    SiraNo = dt.SiraNo,
                    AktifMi = dt.AktifMi,
                    OlusturmaTarihi = dt.OlusturmaTarihi
                })
                .ToList();

            return View(prosedurTipleri);
        }
    }
}

