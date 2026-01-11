using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IBildirimDal : IGenericRepository<Bildirim>
    {
        List<Bildirim> GetByKullaniciId(int kullaniciId);
        List<Bildirim> GetUnreadByKullaniciId(int kullaniciId);
        int GetUnreadCountByKullaniciId(int kullaniciId);
        void MarkAsRead(int bildirimId);
        void MarkAllAsRead(int kullaniciId);
    }
}

