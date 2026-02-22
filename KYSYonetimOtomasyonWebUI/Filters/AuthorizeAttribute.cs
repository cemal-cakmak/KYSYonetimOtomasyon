using KYSYonetim.EntityLayer.Constants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace KYSYonetimOtomasyonWebUI.Filters
{
    public class AuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var kullaniciId = session.GetString(SessionKeys.KullaniciId);
            var icTetkikGorevlisiId = session.GetString(SessionKeys.IcTetkikGorevlisiId);

            // Normal kullanıcı veya İç Tetkik Görevlisi giriş yapmış olmalı
            if (string.IsNullOrEmpty(kullaniciId) && string.IsNullOrEmpty(icTetkikGorevlisiId))
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}

