using KYSYonetim.DtoLayer.Dtos.MenuAciklama;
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
            
            if (menuAciklama == null || !menuAciklama.AktifMi)
            {
                return View((object?)null);
            }

            var dto = new MenuAciklamaGetDto
            {
                MenuAciklamaId = menuAciklama.MenuAciklamaId,
                MenuKey = menuAciklama.MenuKey,
                MenuAdi = menuAciklama.MenuAdi,
                AnaMenuAdi = menuAciklama.AnaMenuAdi,
                Aciklama = menuAciklama.Aciklama,
                AktifMi = menuAciklama.AktifMi,
                OlusturmaTarihi = menuAciklama.OlusturmaTarihi,
                GuncellemeTarihi = menuAciklama.GuncellemeTarihi,
                GuncelleyenKullaniciId = menuAciklama.GuncelleyenKullaniciId
            };
            return View(dto);
        }
    }
}

