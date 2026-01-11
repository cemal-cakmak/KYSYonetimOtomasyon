using KYSYonetim.DtoLayer.Dtos.Basvuru;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KYSYonetimOtomasyonWebUI.ViewComponents
{
    public class SonBasvurularViewComponent : ViewComponent
    {
        private readonly IBasvuruService _basvuruService;

        public SonBasvurularViewComponent(IBasvuruService basvuruService)
        {
            _basvuruService = basvuruService;
        }

        public IViewComponentResult Invoke()
        {
            var basvurular = _basvuruService.GetAll()
                .OrderByDescending(b => b.BasvuruTarihi)
                .Take(5)
                .Select(b => new BasvuruGetDto
                {
                    BasvuruId = b.BasvuruId,
                    OkulId = b.OkulId,
                    BasvuruNo = b.BasvuruNo,
                    BasvuruTarihi = b.BasvuruTarihi,
                    Durum = b.Durum,
                    Notlar = b.Notlar
                })
                .ToList();

            return View(basvurular);
        }
    }
}

