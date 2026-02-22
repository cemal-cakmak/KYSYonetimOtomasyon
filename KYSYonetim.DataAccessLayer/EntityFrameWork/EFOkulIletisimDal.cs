using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulIletisimDal : GenericRepository<OkulIletisim>, IOkulIletisimDal
    {
        private readonly Context _context;

        public EFOkulIletisimDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulIletisim? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulIletisimleri
                .Include(o => o.OkulIletisimDetaylar.OrderBy(x => x.OkulIletisimDetayId))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncDetaylar(int okulIletisimId, IEnumerable<OkulIletisimDetay> detaylar)
        {
            var mevcut = _context.OkulIletisimDetaylari.Where(d => d.OkulIletisimId == okulIletisimId).ToList();
            _context.OkulIletisimDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulIletisimDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

