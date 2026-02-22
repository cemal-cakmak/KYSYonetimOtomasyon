using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using KYSYonetim.EntityLayer.Constants;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    /// <summary>
    /// Tüm Controller'lar için temel sınıf
    /// Ortak metodları ve helper'ları içerir
    /// </summary>
    public abstract class BaseController : Controller
    {
        /// <summary>
        /// Kullanıcının rolünü döndürür
        /// </summary>
        protected string? GetRol()
        {
            return HttpContext.Session.GetString(SessionKeys.Rol);
        }

        /// <summary>
        /// Kullanıcı ID'sini döndürür (Okul Yetkilisi için)
        /// </summary>
        protected int? GetKullaniciId()
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                return kullaniciId;
            }
            return null;
        }

        /// <summary>
        /// İç Tetkik Görevlisi ID'sini döndürür
        /// </summary>
        protected int? GetIcTetkikGorevlisiId()
        {
            var icTetkikGorevlisiIdStr = HttpContext.Session.GetString(SessionKeys.IcTetkikGorevlisiId);
            if (int.TryParse(icTetkikGorevlisiIdStr, out int icTetkikGorevlisiId))
            {
                return icTetkikGorevlisiId;
            }
            return null;
        }

        /// <summary>
        /// Okul ID'sini döndürür (Okul Yetkilisi için)
        /// </summary>
        protected int? GetOkulId()
        {
            var okulIdStr = HttpContext.Session.GetString(SessionKeys.OkulId);
            if (int.TryParse(okulIdStr, out int okulId))
            {
                return okulId;
            }
            return null;
        }

        /// <summary>
        /// Admin'in seçtiği okul ID'sini döndürür
        /// </summary>
        protected int? GetSeciliOkulId()
        {
            var seciliOkulIdStr = HttpContext.Session.GetString(SessionKeys.SeciliOkulId);
            if (int.TryParse(seciliOkulIdStr, out int seciliOkulId))
            {
                return seciliOkulId;
            }
            return null;
        }

        /// <summary>
        /// Kullanıcının Admin olup olmadığını kontrol eder
        /// </summary>
        protected bool IsAdmin()
        {
            return GetRol() == Roles.Admin;
        }

        /// <summary>
        /// Kullanıcının Okul Yetkilisi olup olmadığını kontrol eder
        /// </summary>
        protected bool IsOkulYetkilisi()
        {
            return GetRol() == Roles.OkulYetkilisi;
        }

        /// <summary>
        /// Kullanıcının İç Tetkik Görevlisi olup olmadığını kontrol eder
        /// </summary>
        protected bool IsIcTetkikGorevlisi()
        {
            return GetRol() == Roles.IcTetkikGorevlisi;
        }

        /// <summary>
        /// Sadece Admin erişebilir, değilse Unauthorized döner
        /// </summary>
        protected IActionResult? AdminOnly()
        {
            if (!IsAdmin())
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }
            return null;
        }

        /// <summary>
        /// Sadece Okul Yetkilisi erişebilir, değilse Unauthorized döner
        /// </summary>
        protected IActionResult? OkulYetkilisiOnly()
        {
            if (!IsOkulYetkilisi())
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }
            return null;
        }

        /// <summary>
        /// Sadece İç Tetkik Görevlisi erişebilir, değilse Unauthorized döner
        /// </summary>
        protected IActionResult? IcTetkikGorevlisiOnly()
        {
            if (!IsIcTetkikGorevlisi())
            {
                TempData["ErrorMessage"] = "Bu işlem için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Index", "Home");
            }
            return null;
        }

        /// <summary>
        /// Başarı mesajı gösterir
        /// </summary>
        protected void SetSuccessMessage(string message)
        {
            TempData["SuccessMessage"] = message;
        }

        /// <summary>
        /// Hata mesajı gösterir
        /// </summary>
        protected void SetErrorMessage(string message)
        {
            TempData["ErrorMessage"] = message;
        }

        /// <summary>
        /// Bilgi mesajı gösterir
        /// </summary>
        protected void SetInfoMessage(string message)
        {
            TempData["InfoMessage"] = message;
        }
    }
}

