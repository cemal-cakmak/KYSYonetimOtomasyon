using KYSYonetim.EntityLayer.Constants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using KYSYonetimOtomasyonWebUI.Hubs;
using KYSYonetimOtomasyonWebUI.Filters;

namespace KYSYonetimOtomasyonWebUI.Controllers
{
    [Authorize]
    public class BildirimController : BaseController
    {
        private readonly IBildirimService _bildirimService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public BildirimController(IBildirimService bildirimService, IHubContext<NotificationHub> hubContext)
        {
            _bildirimService = bildirimService;
            _hubContext = hubContext;
        }

        [HttpGet]
        public IActionResult GetUnreadCount()
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                return Json(new { count = 0 });
            }

            var count = _bildirimService.GetUnreadCountByKullaniciId(kullaniciId);
            return Json(new { count });
        }

        [HttpGet]
        public IActionResult GetNotifications(int? count = null)
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                return Json(new List<object>());
            }

            var bildirimler = count.HasValue
                ? _bildirimService.GetByKullaniciId(kullaniciId).Take(count.Value).ToList()
                : _bildirimService.GetByKullaniciId(kullaniciId);

            var result = bildirimler.Select(b => new
            {
                id = b.BildirimId,
                baslik = b.Baslik,
                mesaj = b.Mesaj,
                tip = b.Tip,
                okunduMu = b.OkunduMu,
                tarih = b.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"),
                link = b.Link
            }).ToList();

            return Json(result);
        }

        [HttpPost]
        public IActionResult MarkAsRead(int id)
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });
            }

            var bildirim = _bildirimService.GetById(id);
            if (bildirim == null || bildirim.KullaniciId != kullaniciId)
            {
                return Json(new { success = false, message = "Bildirim bulunamadı." });
            }

            _bildirimService.MarkAsRead(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult MarkAllAsRead()
        {
            var kullaniciIdStr = HttpContext.Session.GetString(SessionKeys.KullaniciId);
            if (string.IsNullOrEmpty(kullaniciIdStr) || !int.TryParse(kullaniciIdStr, out int kullaniciId))
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });
            }

            _bildirimService.MarkAllAsRead(kullaniciId);
            return Json(new { success = true });
        }
    }
}

