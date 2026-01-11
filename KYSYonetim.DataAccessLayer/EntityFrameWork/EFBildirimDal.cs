using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFBildirimDal : GenericRepository<Bildirim>, IBildirimDal
    {
        private readonly Context _context;

        public EFBildirimDal(Context context) : base(context)
        {
            _context = context;
        }

        public List<Bildirim> GetByKullaniciId(int kullaniciId)
        {
            return _context.Bildirimler
                .Where(b => b.KullaniciId == kullaniciId)
                .OrderByDescending(b => b.OlusturmaTarihi)
                .ToList();
        }

        public List<Bildirim> GetUnreadByKullaniciId(int kullaniciId)
        {
            return _context.Bildirimler
                .Where(b => b.KullaniciId == kullaniciId && !b.OkunduMu)
                .OrderByDescending(b => b.OlusturmaTarihi)
                .ToList();
        }

        public int GetUnreadCountByKullaniciId(int kullaniciId)
        {
            return _context.Bildirimler
                .Count(b => b.KullaniciId == kullaniciId && !b.OkunduMu);
        }

        public void MarkAsRead(int bildirimId)
        {
            var bildirim = _context.Bildirimler.Find(bildirimId);
            if (bildirim != null)
            {
                bildirim.OkunduMu = true;
                _context.SaveChanges();
            }
        }

        public void MarkAllAsRead(int kullaniciId)
        {
            var bildirimler = _context.Bildirimler
                .Where(b => b.KullaniciId == kullaniciId && !b.OkunduMu)
                .ToList();

            foreach (var bildirim in bildirimler)
            {
                bildirim.OkunduMu = true;
            }

            _context.SaveChanges();
        }
    }
}

