using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KYSYonetimOtomasyonWebUI.ViewComponents
{
    public class SonAktivitelerViewComponent : ViewComponent
    {
        private readonly IBasvuruDurumLogService _durumLogService;
        private readonly IBasvuruService _basvuruService;

        public SonAktivitelerViewComponent(
            IBasvuruDurumLogService durumLogService,
            IBasvuruService basvuruService)
        {
            _durumLogService = durumLogService;
            _basvuruService = basvuruService;
        }

        public IViewComponentResult Invoke()
        {
            var rol = HttpContext.Session.GetString(SessionKeys.Rol);
            var aktiviteler = _durumLogService.GetAll()
                .OrderByDescending(a => a.DegisiklikTarihi)
                .Take(10)
                .ToList();

            // Okul yetkilisi için filtreleme
            if (rol == Roles.OkulYetkilisi)
            {
                var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
                if (!string.IsNullOrEmpty(okulIdStr) && int.TryParse(okulIdStr, out int okulId))
                {
                    var basvuruIds = _basvuruService.GetAll()
                        .Where(b => b.OkulId == okulId)
                        .Select(b => b.BasvuruId)
                        .ToList();
                    
                    aktiviteler = aktiviteler
                        .Where(a => basvuruIds.Contains(a.BasvuruId))
                        .ToList();
                }
            }

            return View(aktiviteler);
        }
    }
}

