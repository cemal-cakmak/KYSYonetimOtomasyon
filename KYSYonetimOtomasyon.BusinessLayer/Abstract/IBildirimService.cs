using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IBildirimService
    {
        void Add(Bildirim bildirim);
        void Delete(Bildirim bildirim);
        void Update(Bildirim bildirim);
        Bildirim? GetById(int id);
        List<Bildirim> GetAll();
        List<Bildirim> GetByKullaniciId(int kullaniciId);
        List<Bildirim> GetUnreadByKullaniciId(int kullaniciId);
        int GetUnreadCountByKullaniciId(int kullaniciId);
        void MarkAsRead(int bildirimId);
        void MarkAllAsRead(int kullaniciId);
        void SendNotification(int kullaniciId, string baslik, string mesaj, string tip = "Bilgi", string? link = null);
    }
}

