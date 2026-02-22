using KYSYonetim.DtoLayer.Dtos.Ilce;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using KYSYonetimOtomasyonWebUI.ViewModels;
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
            var model = ilceler.Select(i => new IlceListViewModel
            {
                IlceId = i.IlceId,
                IlceAdi = i.IlceAdi,
                AktifMi = i.AktifMi,
                OkulCount = i.Okullar?.Count ?? 0
            }).ToList();
            return View(model);
        }

        /// <summary>
        /// İlçe oluşturma formu
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new IlceGetDto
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
        public IActionResult Create(IlceGetDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // Aynı İlçe Adı kontrolü
            var mevcutIlce = _ilceService.GetAll().FirstOrDefault(i => i.IlceAdi == dto.IlceAdi);
            if (mevcutIlce != null)
            {
                ModelState.AddModelError("IlceAdi", "Bu ilçe zaten mevcut.");
                return View(dto);
            }

            var ilce = new Ilce { IlceAdi = dto.IlceAdi, AktifMi = dto.AktifMi };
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

            var model = new IlceGetDto { IlceId = ilce.IlceId, IlceAdi = ilce.IlceAdi, AktifMi = ilce.AktifMi };
            return View(model);
        }

        /// <summary>
        /// İlçe güncelleme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(IlceGetDto dto)
        {
            var mevcutIlce = _ilceService.GetById(dto.IlceId);
            if (mevcutIlce == null)
            {
                SetErrorMessage("İlçe bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // Aynı İlçe Adı kontrolü (kendisi hariç)
            var ayniIlceAdi = _ilceService.GetAll().FirstOrDefault(i => i.IlceAdi == dto.IlceAdi && i.IlceId != dto.IlceId);
            if (ayniIlceAdi != null)
            {
                ModelState.AddModelError("IlceAdi", "Bu ilçe zaten mevcut.");
                return View(dto);
            }

            mevcutIlce.IlceAdi = dto.IlceAdi;
            mevcutIlce.AktifMi = dto.AktifMi;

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

