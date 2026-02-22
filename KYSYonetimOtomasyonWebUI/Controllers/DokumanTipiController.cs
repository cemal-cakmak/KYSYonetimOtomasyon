using KYSYonetim.DtoLayer.Dtos.DokumanTipi;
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
            var model = tipler.Select(t => new DokumanTipiGetDto
            {
                DokumanTipiId = t.DokumanTipiId,
                TipAdi = t.TipAdi ?? string.Empty,
                Aciklama = t.Aciklama,
                SiraNo = t.SiraNo,
                AktifMi = t.AktifMi,
                OlusturmaTarihi = t.OlusturmaTarihi
            }).ToList();
            return View(model);
        }

        /// <summary>
        /// Doküman tipi oluşturma formu
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new DokumanTipiGetDto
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
        public IActionResult Create(DokumanTipiGetDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var mevcutTip = _dokumanTipiService.GetAll().FirstOrDefault(t => t.TipAdi == dto.TipAdi);
            if (mevcutTip != null)
            {
                ModelState.AddModelError("TipAdi", "Bu doküman tipi zaten mevcut.");
                return View(dto);
            }

            var dokumanTipi = new DokumanTipi
            {
                TipAdi = dto.TipAdi,
                Aciklama = dto.Aciklama,
                SiraNo = dto.SiraNo,
                AktifMi = dto.AktifMi
            };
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

            var model = new DokumanTipiGetDto
            {
                DokumanTipiId = dokumanTipi.DokumanTipiId,
                TipAdi = dokumanTipi.TipAdi ?? string.Empty,
                Aciklama = dokumanTipi.Aciklama,
                SiraNo = dokumanTipi.SiraNo,
                AktifMi = dokumanTipi.AktifMi,
                OlusturmaTarihi = dokumanTipi.OlusturmaTarihi
            };
            return View(model);
        }

        /// <summary>
        /// Doküman tipi güncelleme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DokumanTipiGetDto dto)
        {
            var mevcutTip = _dokumanTipiService.GetById(dto.DokumanTipiId);
            if (mevcutTip == null)
            {
                SetErrorMessage("Doküman tipi bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var ayniTipAdi = _dokumanTipiService.GetAll().FirstOrDefault(t => t.TipAdi == dto.TipAdi && t.DokumanTipiId != dto.DokumanTipiId);
            if (ayniTipAdi != null)
            {
                ModelState.AddModelError("TipAdi", "Bu doküman tipi zaten mevcut.");
                return View(dto);
            }

            mevcutTip.TipAdi = dto.TipAdi;
            mevcutTip.Aciklama = dto.Aciklama;
            mevcutTip.SiraNo = dto.SiraNo;
            mevcutTip.AktifMi = dto.AktifMi;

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

