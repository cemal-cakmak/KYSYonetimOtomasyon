using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class BildirimManager : IBildirimService
    {
        private readonly IBildirimDal _bildirimDal;

        public BildirimManager(IBildirimDal bildirimDal)
        {
            _bildirimDal = bildirimDal;
        }

        public void Add(Bildirim bildirim)
        {
            _bildirimDal.Add(bildirim);
            _bildirimDal.SaveChanges();
        }

        public void Delete(Bildirim bildirim)
        {
            _bildirimDal.Delete(bildirim);
            _bildirimDal.SaveChanges();
        }

        public void Update(Bildirim bildirim)
        {
            _bildirimDal.Update(bildirim);
            _bildirimDal.SaveChanges();
        }

        public Bildirim? GetById(int id)
        {
            return _bildirimDal.GetById(id);
        }

        public List<Bildirim> GetAll()
        {
            return _bildirimDal.GetAll();
        }

        public List<Bildirim> GetByKullaniciId(int kullaniciId)
        {
            return _bildirimDal.GetByKullaniciId(kullaniciId);
        }

        public List<Bildirim> GetUnreadByKullaniciId(int kullaniciId)
        {
            return _bildirimDal.GetUnreadByKullaniciId(kullaniciId);
        }

        public int GetUnreadCountByKullaniciId(int kullaniciId)
        {
            return _bildirimDal.GetUnreadCountByKullaniciId(kullaniciId);
        }

        public void MarkAsRead(int bildirimId)
        {
            _bildirimDal.MarkAsRead(bildirimId);
        }

        public void MarkAllAsRead(int kullaniciId)
        {
            _bildirimDal.MarkAllAsRead(kullaniciId);
        }

        public void SendNotification(int kullaniciId, string baslik, string mesaj, string tip = "Bilgi", string? link = null)
        {
            var bildirim = new Bildirim
            {
                KullaniciId = kullaniciId,
                Baslik = baslik,
                Mesaj = mesaj,
                Tip = tip,
                Link = link,
                OkunduMu = false,
                OlusturmaTarihi = DateTime.Now
            };

            Add(bildirim);
        }
    }
}

