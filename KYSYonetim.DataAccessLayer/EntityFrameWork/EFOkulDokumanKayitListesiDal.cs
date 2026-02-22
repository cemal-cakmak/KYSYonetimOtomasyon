using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulDokumanKayitListesiDal : GenericRepository<OkulDokumanKayitListesi>, IOkulDokumanKayitListesiDal
    {
        private readonly Context _context;

        public EFOkulDokumanKayitListesiDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulDokumanKayitListesi? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulDokumanKayitListeleri
                .Include(o => o.OkulDokumanKayitListesiDetaylar.OrderBy(x => x.OkulDokumanKayitListesiDetayId))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncDetaylar(int okulDokumanKayitListesiId, IEnumerable<OkulDokumanKayitListesiDetay> detaylar)
        {
            var mevcut = _context.OkulDokumanKayitListesiDetaylari.Where(d => d.OkulDokumanKayitListesiId == okulDokumanKayitListesiId).ToList();
            _context.OkulDokumanKayitListesiDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulDokumanKayitListesiDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

