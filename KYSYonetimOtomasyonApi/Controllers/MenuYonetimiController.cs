using KYSYonetim.DtoLayer.Dtos.MenuAciklama;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.EntityLayer.Constants;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuYonetimiController : ControllerBase
    {
        private readonly IMenuAciklamaService _menuAciklamaService;

        public MenuYonetimiController(IMenuAciklamaService menuAciklamaService)
        {
            _menuAciklamaService = menuAciklamaService;
        }

        /// <summary>
        /// Tüm menü açıklamalarını listele (gruplanmış)
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            var groupedMenus = MenuKeys.GetGroupedByAnaMenu();
            var menuAciklamalar = _menuAciklamaService.GetAll();

            var menuList = new List<object>();
            foreach (var group in groupedMenus)
            {
                foreach (var menu in group.Value)
                {
                    var aciklama = menuAciklamalar.FirstOrDefault(m => m.MenuKey == menu.Key);
                    menuList.Add(new
                    {
                        MenuKey = menu.Key,
                        MenuAdi = menu.MenuAdi,
                        AnaMenuAdi = group.Key,
                        MenuAciklama = aciklama != null ? new
                        {
                            MenuAciklamaId = aciklama.MenuAciklamaId,
                            MenuKey = aciklama.MenuKey,
                            MenuAdi = aciklama.MenuAdi,
                            AnaMenuAdi = aciklama.AnaMenuAdi,
                            Aciklama = aciklama.Aciklama,
                            AktifMi = aciklama.AktifMi,
                            OlusturmaTarihi = aciklama.OlusturmaTarihi,
                            GuncellemeTarihi = aciklama.GuncellemeTarihi
                        } : null
                    });
                }
            }

            return Ok(ApiResponse<object>.SuccessResponse(menuList));
        }

        /// <summary>
        /// Belirli bir menü açıklamasını getir
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var menuAciklama = _menuAciklamaService.GetById(id);
            if (menuAciklama == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Menü açıklaması bulunamadı"));

            var result = new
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

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// MenuKey'e göre menü açıklamasını getir
        /// </summary>
        [HttpGet("key/{menuKey}")]
        public IActionResult GetByMenuKey(string menuKey)
        {
            var menuAciklama = _menuAciklamaService.GetByMenuKey(menuKey);
            if (menuAciklama == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Menü açıklaması bulunamadı"));

            var result = new
            {
                MenuAciklamaId = menuAciklama.MenuAciklamaId,
                MenuKey = menuAciklama.MenuKey,
                MenuAdi = menuAciklama.MenuAdi,
                AnaMenuAdi = menuAciklama.AnaMenuAdi,
                Aciklama = menuAciklama.Aciklama,
                AktifMi = menuAciklama.AktifMi,
                OlusturmaTarihi = menuAciklama.OlusturmaTarihi,
                GuncellemeTarihi = menuAciklama.GuncellemeTarihi
            };

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        /// <summary>
        /// Yeni menü açıklaması oluştur veya güncelle
        /// </summary>
        [HttpPost]
        public IActionResult CreateOrUpdate([FromBody] MenuAciklamaRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResponse("Geçersiz veri", 
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            var menuAciklama = new MenuAciklama
            {
                MenuKey = request.MenuKey,
                MenuAdi = request.MenuAdi,
                AnaMenuAdi = request.AnaMenuAdi,
                Aciklama = request.Aciklama,
                AktifMi = request.AktifMi
            };

            if (request.MenuAciklamaId > 0)
            {
                // Güncelleme
                menuAciklama.MenuAciklamaId = request.MenuAciklamaId;
                var existing = _menuAciklamaService.GetById(request.MenuAciklamaId);
                if (existing == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Menü açıklaması bulunamadı"));

                existing.MenuAdi = menuAciklama.MenuAdi;
                existing.AnaMenuAdi = menuAciklama.AnaMenuAdi;
                existing.Aciklama = menuAciklama.Aciklama;
                existing.AktifMi = menuAciklama.AktifMi;
                existing.GuncellemeTarihi = DateTime.Now;
                _menuAciklamaService.Update(existing);

                var updateDto = new MenuAciklamaGetDto
                {
                    MenuAciklamaId = existing.MenuAciklamaId,
                    MenuKey = existing.MenuKey,
                    MenuAdi = existing.MenuAdi,
                    AnaMenuAdi = existing.AnaMenuAdi,
                    Aciklama = existing.Aciklama,
                    AktifMi = existing.AktifMi,
                    OlusturmaTarihi = existing.OlusturmaTarihi,
                    GuncellemeTarihi = existing.GuncellemeTarihi,
                    GuncelleyenKullaniciId = existing.GuncelleyenKullaniciId
                };
                return Ok(ApiResponse<MenuAciklamaGetDto>.SuccessResponse(updateDto, "Menü açıklaması başarıyla güncellendi"));
            }
            else
            {
                // Yeni ekleme veya güncelleme (AddOrUpdate)
                _menuAciklamaService.AddOrUpdate(menuAciklama);
                var createDto = new MenuAciklamaGetDto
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
                return CreatedAtAction(nameof(GetById), new { id = menuAciklama.MenuAciklamaId }, 
                    ApiResponse<MenuAciklamaGetDto>.SuccessResponse(createDto, "Menü açıklaması başarıyla oluşturuldu"));
            }
        }

        /// <summary>
        /// Menü açıklamasını güncelle
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] MenuAciklamaRequest request)
        {
            if (id != request.MenuAciklamaId)
                return BadRequest(ApiResponse<object>.ErrorResponse("ID uyuşmazlığı"));

            var existing = _menuAciklamaService.GetById(id);
            if (existing == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Menü açıklaması bulunamadı"));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.ErrorResponse("Geçersiz veri", 
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

            existing.MenuAdi = request.MenuAdi;
            existing.AnaMenuAdi = request.AnaMenuAdi;
            existing.Aciklama = request.Aciklama;
            existing.AktifMi = request.AktifMi;
            existing.GuncellemeTarihi = DateTime.Now;

            _menuAciklamaService.Update(existing);

            return Ok(ApiResponse<object>.SuccessResponse(existing, "Menü açıklaması başarıyla güncellendi"));
        }

        /// <summary>
        /// Menü açıklamasını sil
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var menuAciklama = _menuAciklamaService.GetById(id);
            if (menuAciklama == null)
                return NotFound(ApiResponse<object>.ErrorResponse("Menü açıklaması bulunamadı"));

            try
            {
                _menuAciklamaService.Delete(menuAciklama);
                return Ok(ApiResponse<object>.SuccessResponse(null, "Menü açıklaması başarıyla silindi"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse($"Silme işlemi başarısız: {ex.Message}"));
            }
        }

        /// <summary>
        /// Tüm menü key'lerini getir
        /// </summary>
        [HttpGet("keys")]
        public IActionResult GetMenuKeys()
        {
            var allKeys = MenuKeys.GetAllKeys();
            var result = allKeys.Select(kvp => new
            {
                Key = kvp.Key,
                MenuAdi = kvp.Value.MenuAdi,
                AnaMenuAdi = kvp.Value.AnaMenuAdi
            }).ToList();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }
    }

    // Request Model
    public class MenuAciklamaRequest
    {
        public int MenuAciklamaId { get; set; }
        public string MenuKey { get; set; } = string.Empty;
        public string MenuAdi { get; set; } = string.Empty;
        public string AnaMenuAdi { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public bool AktifMi { get; set; } = true;
    }
}

