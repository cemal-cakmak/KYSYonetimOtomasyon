using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulTatbikatDal : GenericRepository<OkulTatbikat>, IOkulTatbikatDal
    {
        private readonly Context _context;

        public EFOkulTatbikatDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulTatbikat? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulTatbikatlar
                .Include(o => o.OkulTatbikatDetaylar.OrderBy(x => x.OkulTatbikatDetayId))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncDetaylar(int okulTatbikatId, IEnumerable<OkulTatbikatDetay> detaylar)
        {
            var mevcut = _context.OkulTatbikatDetaylari.Where(d => d.OkulTatbikatId == okulTatbikatId).ToList();
            _context.OkulTatbikatDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulTatbikatDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

