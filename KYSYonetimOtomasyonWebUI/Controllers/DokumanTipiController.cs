using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class DokumanTipiController : BaseController
    {
        private readonly IDokumanTipiService _dokumanTipiService;

        public DokumanTipiController(IDokumanTipiService dokumanTipiService)
        {
            _dokumanTipiService = dokumanTipiService;
        }

        /// <summary>
        /// Doküman tiplerini listele
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var tipler = _dokumanTipiService.GetAll().OrderBy(t => t.SiraNo).ToList();
            return View(tipler);
        }

        /// <summary>
        /// Doküman tipi oluşturma formu
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new DokumanTipi
            {
                AktifMi = true,
                SiraNo = _dokumanTipiService.GetAll().Any() ? _dokumanTipiService.GetAll().Max(t => t.SiraNo) + 1 : 1
            };

            return View(model);
        }

        /// <summary>
        /// Doküman tipi kaydetme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DokumanTipi dokumanTipi)
        {
            if (!ModelState.IsValid)
            {
                return View(dokumanTipi);
            }

            // Aynı TipAdi kontrolü
            var mevcutTip = _dokumanTipiService.GetAll().FirstOrDefault(t => t.TipAdi == dokumanTipi.TipAdi);
            if (mevcutTip != null)
            {
                ModelState.AddModelError("TipAdi", "Bu doküman tipi zaten mevcut.");
                return View(dokumanTipi);
            }

            _dokumanTipiService.Add(dokumanTipi);
            SetSuccessMessage("Doküman tipi başarıyla oluşturuldu.");

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Doküman tipi düzenleme formu
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dokumanTipi = _dokumanTipiService.GetById(id);
            if (dokumanTipi == null)
            {
                SetErrorMessage("Doküman tipi bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            return View(dokumanTipi);
        }

        /// <summary>
        /// Doküman tipi güncelleme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DokumanTipi dokumanTipi)
        {
            var mevcutTip = _dokumanTipiService.GetById(dokumanTipi.DokumanTipiId);
            if (mevcutTip == null)
            {
                SetErrorMessage("Doküman tipi bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(dokumanTipi);
            }

            // Aynı TipAdi kontrolü (kendisi hariç)
            var ayniTipAdi = _dokumanTipiService.GetAll().FirstOrDefault(t => t.TipAdi == dokumanTipi.TipAdi && t.DokumanTipiId != dokumanTipi.DokumanTipiId);
            if (ayniTipAdi != null)
            {
                ModelState.AddModelError("TipAdi", "Bu doküman tipi zaten mevcut.");
                return View(dokumanTipi);
            }

            // Mevcut track edilmiş entity'yi güncelle
            mevcutTip.TipAdi = dokumanTipi.TipAdi;
            mevcutTip.Aciklama = dokumanTipi.Aciklama;
            mevcutTip.SiraNo = dokumanTipi.SiraNo;
            mevcutTip.AktifMi = dokumanTipi.AktifMi;

            _dokumanTipiService.Update(mevcutTip);
            SetSuccessMessage("Doküman tipi başarıyla güncellendi.");

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Doküman tipi silme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var dokumanTipi = _dokumanTipiService.GetById(id);
            if (dokumanTipi == null)
            {
                SetErrorMessage("Doküman tipi bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            // Bu doküman tipine ait doküman var mı kontrol et
            // Not: DokumanService'e dokuman sayısını kontrol eden bir metod eklenebilir
            // Şimdilik sadece silme işlemini yapıyoruz

            _dokumanTipiService.Delete(dokumanTipi);
            SetSuccessMessage("Doküman tipi başarıyla silindi.");

            return RedirectToAction(nameof(Index));
        }
    }
}

