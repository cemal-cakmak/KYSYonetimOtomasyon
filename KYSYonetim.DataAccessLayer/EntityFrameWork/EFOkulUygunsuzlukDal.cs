using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulUygunsuzlukDal : GenericRepository<OkulUygunsuzluk>, IOkulUygunsuzlukDal
    {
        private readonly Context _context;

        public EFOkulUygunsuzlukDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulUygunsuzluk? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulUygunsuzluklar
                .Include(o => o.OkulUygunsuzlukDetaylar.OrderBy(x => x.OkulUygunsuzlukDetayId))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncDetaylar(int okulUygunsuzlukId, IEnumerable<OkulUygunsuzlukDetay> detaylar)
        {
            var mevcut = _context.OkulUygunsuzlukDetaylari.Where(d => d.OkulUygunsuzlukId == okulUygunsuzlukId).ToList();
            _context.OkulUygunsuzlukDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulUygunsuzlukDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

