using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class IcTetkikBelgesiController : BaseController
    {
        private readonly IIcTetkikBelgesiService _belgeService;

        public IcTetkikBelgesiController(IIcTetkikBelgesiService belgeService)
        {
            _belgeService = belgeService;
        }

        /// <summary>
        /// İç tetkik belgelerini listele
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var belgeler = _belgeService.GetAll().OrderBy(b => b.SiraNo).ToList();
            return View(belgeler);
        }

        /// <summary>
        /// İç tetkik belgesi oluşturma formu
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new IcTetkikBelgesi
            {
                AktifMi = true,
                SiraNo = _belgeService.GetAll().Any() ? _belgeService.GetAll().Max(b => b.SiraNo) + 1 : 1
            };

            return View(model);
        }

        /// <summary>
        /// İç tetkik belgesi kaydetme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(IcTetkikBelgesi belge)
        {
            if (!ModelState.IsValid)
            {
                return View(belge);
            }

            // Aynı Belge Adı kontrolü
            var mevcutBelge = _belgeService.GetAll().FirstOrDefault(b => b.BelgeAdi == belge.BelgeAdi);
            if (mevcutBelge != null)
            {
                ModelState.AddModelError("BelgeAdi", "Bu belge zaten mevcut.");
                return View(belge);
            }

            _belgeService.Add(belge);
            SetSuccessMessage("İç tetkik belgesi başarıyla oluşturuldu.");

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// İç tetkik belgesi düzenleme formu
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var belge = _belgeService.GetById(id);
            if (belge == null)
            {
                SetErrorMessage("İç tetkik belgesi bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            return View(belge);
        }

        /// <summary>
        /// İç tetkik belgesi güncelleme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(IcTetkikBelgesi belge)
        {
            var mevcutBelge = _belgeService.GetById(belge.BelgeId);
            if (mevcutBelge == null)
            {
                SetErrorMessage("İç tetkik belgesi bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(belge);
            }

            // Aynı Belge Adı kontrolü (kendisi hariç)
            var ayniBelgeAdi = _belgeService.GetAll().FirstOrDefault(b => b.BelgeAdi == belge.BelgeAdi && b.BelgeId != belge.BelgeId);
            if (ayniBelgeAdi != null)
            {
                ModelState.AddModelError("BelgeAdi", "Bu belge zaten mevcut.");
                return View(belge);
            }

            // Mevcut track edilmiş entity'yi güncelle
            mevcutBelge.BelgeAdi = belge.BelgeAdi;
            mevcutBelge.Aciklama = belge.Aciklama;
            mevcutBelge.SiraNo = belge.SiraNo;
            mevcutBelge.AktifMi = belge.AktifMi;

            _belgeService.Update(mevcutBelge);
            SetSuccessMessage("İç tetkik belgesi başarıyla güncellendi.");

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// İç tetkik belgesi silme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var belge = _belgeService.GetById(id);
            if (belge == null)
            {
                SetErrorMessage("İç tetkik belgesi bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            // Bu belgeye ait iç tetkik görevlisi belgesi var mı kontrol et
            // Not: Navigation property yüklenmesi gerekebilir, şimdilik sadece silme işlemini yapıyoruz
            // Eğer belge kullanılıyorsa, silme işlemi foreign key constraint nedeniyle hata verecektir

            _belgeService.Delete(belge);
            SetSuccessMessage("İç tetkik belgesi başarıyla silindi.");

            return RedirectToAction(nameof(Index));
        }
    }
}

