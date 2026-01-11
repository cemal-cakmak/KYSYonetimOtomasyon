using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.ViewComponents
{
    public class MenuAciklamaViewComponent : ViewComponent
    {
        private readonly IMenuAciklamaService _menuAciklamaService;

        public MenuAciklamaViewComponent(IMenuAciklamaService menuAciklamaService)
        {
            _menuAciklamaService = menuAciklamaService;
        }

        public IViewComponentResult Invoke(string menuKey)
        {
            if (string.IsNullOrEmpty(menuKey))
            {
                return View((object?)null);
            }

            var menuAciklama = _menuAciklamaService.GetByMenuKey(menuKey);
            
            // Eğer açıklama yoksa veya aktif değilse null döndür
            if (menuAciklama == null || !menuAciklama.AktifMi)
            {
                return View((object?)null);
            }

            return View(menuAciklama);
        }
    }
}

