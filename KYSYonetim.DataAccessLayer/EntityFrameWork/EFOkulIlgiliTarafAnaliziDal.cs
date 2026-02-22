using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulIlgiliTarafAnaliziDal : GenericRepository<OkulIlgiliTarafAnalizi>, IOkulIlgiliTarafAnaliziDal
    {
        private readonly Context _context;

        public EFOkulIlgiliTarafAnaliziDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulIlgiliTarafAnalizi? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulIlgiliTarafAnalizleri
                .Include(o => o.OkulIlgiliTarafAnaliziDetaylar.OrderBy(x => x.SiraNo))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncDetaylar(int okulIlgiliTarafAnaliziId, IEnumerable<OkulIlgiliTarafAnaliziDetay> detaylar)
        {
            var mevcut = _context.OkulIlgiliTarafAnaliziDetaylari.Where(d => d.OkulIlgiliTarafAnaliziId == okulIlgiliTarafAnaliziId).ToList();
            _context.OkulIlgiliTarafAnaliziDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulIlgiliTarafAnaliziDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

