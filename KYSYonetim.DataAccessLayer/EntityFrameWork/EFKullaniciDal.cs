using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFKullaniciDal : GenericRepository<Kullanici>, IKullaniciDal
    {
        private readonly Context _context;

        public EFKullaniciDal(Context context) : base(context)
        {
            _context = context;
        }

        public Kullanici? GetByKullaniciAdi(string kullaniciAdi)
        {
            return _context.Kullanicilar
                .FirstOrDefault(k => k.KullaniciAdi == kullaniciAdi && k.AktifMi);
        }

        public Kullanici? GetByEmail(string email)
        {
            return _context.Kullanicilar
                .FirstOrDefault(k => k.Email == email && k.AktifMi);
        }

        public List<Kullanici> GetAllWithOkul()
        {
            return _context.Kullanicilar
                .Include(k => k.Okul)
                .ToList();
        }

        public List<Kullanici> GetByOkulId(int okulId)
        {
            return _context.Kullanicilar
                .Where(k => k.OkulId == okulId)
                .ToList();
        }
    }
}

