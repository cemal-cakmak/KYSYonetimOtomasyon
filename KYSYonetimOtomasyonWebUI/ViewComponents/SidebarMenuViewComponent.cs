using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KYSYonetimOtomasyonWebUI.ViewComponents
{
    public class SidebarMenuViewComponent : ViewComponent
    {
        private readonly IKlasorYapisiService _klasorYapisiService;

        public SidebarMenuViewComponent(IKlasorYapisiService klasorYapisiService)
        {
            _klasorYapisiService = klasorYapisiService;
        }

        public IViewComponentResult Invoke()
        {
            var klasorler = _klasorYapisiService.GetAll()
                .Where(k => k.AktifMi)
                .OrderBy(k => k.SiraNo)
                .ToList();

            // Ana klasörler (UstKlasorId null olanlar)
            var anaKlasorler = klasorler.Where(k => k.UstKlasorId == null).ToList();
            
            // Alt klasörler (UstKlasorId olanlar)
            var altKlasorler = klasorler.Where(k => k.UstKlasorId.HasValue)
                .GroupBy(k => k.UstKlasorId!.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            ViewBag.AnaKlasorler = anaKlasorler;
            ViewBag.AltKlasorler = altKlasorler;

            return View();
        }
    }
}

