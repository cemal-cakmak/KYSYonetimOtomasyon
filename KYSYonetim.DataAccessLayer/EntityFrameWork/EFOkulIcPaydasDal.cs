using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulIcPaydasDal : GenericRepository<OkulIcPaydas>, IOkulIcPaydasDal
    {
        private readonly Context _context;

        public EFOkulIcPaydasDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulIcPaydas? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulIcPaydaslar
                .Include(o => o.OkulIcPaydasDetaylar.OrderBy(x => x.SiraNo))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncDetaylar(int okulIcPaydasId, IEnumerable<OkulIcPaydasDetay> detaylar)
        {
            var mevcut = _context.OkulIcPaydasDetaylari.Where(d => d.OkulIcPaydasId == okulIcPaydasId).ToList();
            _context.OkulIcPaydasDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulIcPaydasDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

