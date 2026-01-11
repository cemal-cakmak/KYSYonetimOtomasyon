using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class IlceController : BaseController
    {
        private readonly IIlceService _ilceService;

        public IlceController(IIlceService ilceService)
        {
            _ilceService = ilceService;
        }

        /// <summary>
        /// İlçeleri listele
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var ilceler = _ilceService.GetAllWithOkullar().OrderBy(i => i.IlceAdi).ToList();
            return View(ilceler);
        }

        /// <summary>
        /// İlçe oluşturma formu
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new Ilce
            {
                AktifMi = true
            };

            return View(model);
        }

        /// <summary>
        /// İlçe kaydetme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Ilce ilce)
        {
            if (!ModelState.IsValid)
            {
                return View(ilce);
            }

            // Aynı İlçe Adı kontrolü
            var mevcutIlce = _ilceService.GetAll().FirstOrDefault(i => i.IlceAdi == ilce.IlceAdi);
            if (mevcutIlce != null)
            {
                ModelState.AddModelError("IlceAdi", "Bu ilçe zaten mevcut.");
                return View(ilce);
            }

            _ilceService.Add(ilce);
            SetSuccessMessage("İlçe başarıyla oluşturuldu.");

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// İlçe düzenleme formu
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var ilce = _ilceService.GetById(id);
            if (ilce == null)
            {
                SetErrorMessage("İlçe bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            return View(ilce);
        }

        /// <summary>
        /// İlçe güncelleme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Ilce ilce)
        {
            var mevcutIlce = _ilceService.GetById(ilce.IlceId);
            if (mevcutIlce == null)
            {
                SetErrorMessage("İlçe bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(ilce);
            }

            // Aynı İlçe Adı kontrolü (kendisi hariç)
            var ayniIlceAdi = _ilceService.GetAll().FirstOrDefault(i => i.IlceAdi == ilce.IlceAdi && i.IlceId != ilce.IlceId);
            if (ayniIlceAdi != null)
            {
                ModelState.AddModelError("IlceAdi", "Bu ilçe zaten mevcut.");
                return View(ilce);
            }

            // Mevcut track edilmiş entity'yi güncelle
            mevcutIlce.IlceAdi = ilce.IlceAdi;
            mevcutIlce.AktifMi = ilce.AktifMi;

            _ilceService.Update(mevcutIlce);
            SetSuccessMessage("İlçe başarıyla güncellendi.");

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// İlçe silme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ilce = _ilceService.GetById(id);
            if (ilce == null)
            {
                SetErrorMessage("İlçe bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            // Bu ilçeye ait okul var mı kontrol et
            var ilceWithOkullar = _ilceService.GetAllWithOkullar().FirstOrDefault(i => i.IlceId == id);
            if (ilceWithOkullar != null && ilceWithOkullar.Okullar != null && ilceWithOkullar.Okullar.Any())
            {
                SetErrorMessage("Bu ilçeye ait okullar bulunduğu için silinemez.");
                return RedirectToAction(nameof(Index));
            }

            _ilceService.Delete(ilce);
            SetSuccessMessage("İlçe başarıyla silindi.");

            return RedirectToAction(nameof(Index));
        }
    }
}

