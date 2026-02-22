using KYSYonetim.DtoLayer.Dtos.MenuAciklama;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class MenuYonetimiController : BaseController
    {
        private readonly IMenuAciklamaService _menuAciklamaService;
        private readonly IKullaniciService _kullaniciService;

        public MenuYonetimiController(
            IMenuAciklamaService menuAciklamaService,
            IKullaniciService kullaniciService)
        {
            _menuAciklamaService = menuAciklamaService;
            _kullaniciService = kullaniciService;
        }

        public IActionResult Index()
        {
            // Sadece Admin erişebilir
            var adminCheck = AdminOnly();
            if (adminCheck != null) return adminCheck;

            // Tüm menüleri ana menülere göre grupla
            var groupedMenus = MenuKeys.GetGroupedByAnaMenu();
            var menuAciklamalar = _menuAciklamaService.GetAll();

            // Her menü için açıklama var mı kontrol et
            var menuList = new List<MenuAciklamaViewModel>();
            foreach (var group in groupedMenus)
            {
                foreach (var menu in group.Value)
                {
                    var aciklama = menuAciklamalar.FirstOrDefault(m => m.MenuKey == menu.Key);
                    menuList.Add(new MenuAciklamaViewModel
                    {
                        MenuKey = menu.Key,
                        MenuAdi = menu.MenuAdi,
                        AnaMenuAdi = group.Key,
                        MenuAciklama = aciklama == null ? null : new MenuAciklamaGetDto
                        {
                            MenuAciklamaId = aciklama.MenuAciklamaId,
                            MenuKey = aciklama.MenuKey,
                            MenuAdi = aciklama.MenuAdi,
                            AnaMenuAdi = aciklama.AnaMenuAdi,
                            Aciklama = aciklama.Aciklama,
                            AktifMi = aciklama.AktifMi,
                            OlusturmaTarihi = aciklama.OlusturmaTarihi,
                            GuncellemeTarihi = aciklama.GuncellemeTarihi,
                            GuncelleyenKullaniciId = aciklama.GuncelleyenKullaniciId
                        }
                    });
                }
            }

            ViewBag.GroupedMenus = groupedMenus;
            return View(menuList);
        }

        [HttpGet]
        public IActionResult Create(string? menuKey)
        {
            // Sadece Admin erişebilir
            var adminCheck = AdminOnly();
            if (adminCheck != null) return adminCheck;

            var model = new MenuAciklamaRequest();
            
            if (!string.IsNullOrEmpty(menuKey))
            {
                var existing = _menuAciklamaService.GetByMenuKey(menuKey);
                if (existing != null)
                {
                    model.MenuAciklamaId = existing.MenuAciklamaId;
                    model.MenuKey = existing.MenuKey;
                    model.MenuAdi = existing.MenuAdi;
                    model.AnaMenuAdi = existing.AnaMenuAdi;
                    model.Aciklama = existing.Aciklama;
                    model.AktifMi = existing.AktifMi;
                }
                else
                {
                    // Yeni menü için MenuKeys'den bilgileri al
                    var allKeys = MenuKeys.GetAllKeys();
                    if (allKeys.ContainsKey(menuKey))
                    {
                        var menuInfo = allKeys[menuKey];
                        model.MenuKey = menuKey;
                        model.MenuAdi = menuInfo.MenuAdi;
                        model.AnaMenuAdi = menuInfo.AnaMenuAdi;
                    }
                }
            }
            else
            {
                // Tüm menüleri dropdown için hazırla
                ViewBag.MenuKeys = MenuKeys.GetAllKeys();
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Save(MenuAciklamaRequest request)
        {
            // Sadece Admin erişebilir
            var adminCheck = AdminOnly();
            if (adminCheck != null) return adminCheck;

            if (!ModelState.IsValid)
            {
                ViewBag.MenuKeys = MenuKeys.GetAllKeys();
                return View("Create", request);
            }

            var kullaniciId = GetKullaniciId();
            var menuAciklama = new MenuAciklama
            {
                MenuKey = request.MenuKey,
                MenuAdi = request.MenuAdi,
                AnaMenuAdi = request.AnaMenuAdi,
                Aciklama = request.Aciklama,
                AktifMi = request.AktifMi,
                GuncelleyenKullaniciId = kullaniciId
            };

            if (request.MenuAciklamaId > 0)
            {
                // Güncelleme
                menuAciklama.MenuAciklamaId = request.MenuAciklamaId;
                var existing = _menuAciklamaService.GetById(request.MenuAciklamaId);
                if (existing != null)
                {
                    existing.MenuAdi = menuAciklama.MenuAdi;
                    existing.AnaMenuAdi = menuAciklama.AnaMenuAdi;
                    existing.Aciklama = menuAciklama.Aciklama;
                    existing.AktifMi = menuAciklama.AktifMi;
                    existing.GuncelleyenKullaniciId = kullaniciId;
                    existing.GuncellemeTarihi = DateTime.Now;
                    _menuAciklamaService.Update(existing);
                }
            }
            else
            {
                // Yeni ekleme veya güncelleme (AddOrUpdate)
                _menuAciklamaService.AddOrUpdate(menuAciklama);
            }

            TempData["SuccessMessage"] = "Menü açıklaması başarıyla kaydedildi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Sadece Admin erişebilir
            var adminCheck = AdminOnly();
            if (adminCheck != null) return adminCheck;

            var menuAciklama = _menuAciklamaService.GetById(id);
            if (menuAciklama == null)
            {
                TempData["ErrorMessage"] = "Menü açıklaması bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var model = new MenuAciklamaRequest
            {
                MenuAciklamaId = menuAciklama.MenuAciklamaId,
                MenuKey = menuAciklama.MenuKey,
                MenuAdi = menuAciklama.MenuAdi,
                AnaMenuAdi = menuAciklama.AnaMenuAdi,
                Aciklama = menuAciklama.Aciklama,
                AktifMi = menuAciklama.AktifMi
            };

            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // Sadece Admin erişebilir
            var adminCheck = AdminOnly();
            if (adminCheck != null) return adminCheck;

            var menuAciklama = _menuAciklamaService.GetById(id);
            if (menuAciklama == null)
            {
                TempData["ErrorMessage"] = "Menü açıklaması bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            _menuAciklamaService.Delete(menuAciklama);
            TempData["SuccessMessage"] = "Menü açıklaması başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Preview(string menuKey)
        {
            // Sadece Admin erişebilir
            var adminCheck = AdminOnly();
            if (adminCheck != null) return adminCheck;

            var menuAciklama = _menuAciklamaService.GetByMenuKey(menuKey);
            if (menuAciklama == null)
                return NotFound();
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

    // ViewModel'ler
    public class MenuAciklamaRequest
    {
        public int MenuAciklamaId { get; set; }
        public string MenuKey { get; set; } = string.Empty;
        public string MenuAdi { get; set; } = string.Empty;
        public string AnaMenuAdi { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public bool AktifMi { get; set; } = true;
    }

    public class MenuAciklamaViewModel
    {
        public string MenuKey { get; set; } = string.Empty;
        public string MenuAdi { get; set; } = string.Empty;
        public string AnaMenuAdi { get; set; } = string.Empty;
        public MenuAciklamaGetDto? MenuAciklama { get; set; }
    }
}

