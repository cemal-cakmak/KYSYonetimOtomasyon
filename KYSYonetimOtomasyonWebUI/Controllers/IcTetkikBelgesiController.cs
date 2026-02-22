using KYSYonetim.DtoLayer.Dtos.IcTetkikBelgesi;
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
            var model = belgeler.Select(b => new IcTetkikBelgesiGetDto
            {
                BelgeId = b.BelgeId,
                BelgeAdi = b.BelgeAdi ?? string.Empty,
                Aciklama = b.Aciklama,
                SiraNo = b.SiraNo,
                AktifMi = b.AktifMi,
                OlusturmaTarihi = b.OlusturmaTarihi
            }).ToList();
            return View(model);
        }

        /// <summary>
        /// İç tetkik belgesi oluşturma formu
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var model = new IcTetkikBelgesiGetDto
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
        public IActionResult Create(IcTetkikBelgesiGetDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var mevcutBelge = _belgeService.GetAll().FirstOrDefault(b => b.BelgeAdi == dto.BelgeAdi);
            if (mevcutBelge != null)
            {
                ModelState.AddModelError("BelgeAdi", "Bu belge zaten mevcut.");
                return View(dto);
            }

            var belge = new IcTetkikBelgesi
            {
                BelgeAdi = dto.BelgeAdi,
                Aciklama = dto.Aciklama,
                SiraNo = dto.SiraNo,
                AktifMi = dto.AktifMi
            };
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

            var model = new IcTetkikBelgesiGetDto
            {
                BelgeId = belge.BelgeId,
                BelgeAdi = belge.BelgeAdi ?? string.Empty,
                Aciklama = belge.Aciklama,
                SiraNo = belge.SiraNo,
                AktifMi = belge.AktifMi,
                OlusturmaTarihi = belge.OlusturmaTarihi
            };
            return View(model);
        }

        /// <summary>
        /// İç tetkik belgesi güncelleme
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(IcTetkikBelgesiGetDto dto)
        {
            var mevcutBelge = _belgeService.GetById(dto.BelgeId);
            if (mevcutBelge == null)
            {
                SetErrorMessage("İç tetkik belgesi bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var ayniBelgeAdi = _belgeService.GetAll().FirstOrDefault(b => b.BelgeAdi == dto.BelgeAdi && b.BelgeId != dto.BelgeId);
            if (ayniBelgeAdi != null)
            {
                ModelState.AddModelError("BelgeAdi", "Bu belge zaten mevcut.");
                return View(dto);
            }

            mevcutBelge.BelgeAdi = dto.BelgeAdi;
            mevcutBelge.Aciklama = dto.Aciklama;
            mevcutBelge.SiraNo = dto.SiraNo;
            mevcutBelge.AktifMi = dto.AktifMi;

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

