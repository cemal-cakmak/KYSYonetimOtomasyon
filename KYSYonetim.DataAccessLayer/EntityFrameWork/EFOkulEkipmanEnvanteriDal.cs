using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulEkipmanEnvanteriDal : GenericRepository<OkulEkipmanEnvanteri>, IOkulEkipmanEnvanteriDal
    {
        private readonly Context _context;

        public EFOkulEkipmanEnvanteriDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulEkipmanEnvanteri? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulEkipmanEnvanterleri
                .Include(o => o.OkulEkipmanEnvanteriDetaylar.OrderBy(x => x.OkulEkipmanEnvanteriDetayId))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncDetaylar(int okulEkipmanEnvanteriId, IEnumerable<OkulEkipmanEnvanteriDetay> detaylar)
        {
            var mevcut = _context.OkulEkipmanEnvanteriDetaylari.Where(d => d.OkulEkipmanEnvanteriId == okulEkipmanEnvanteriId).ToList();
            _context.OkulEkipmanEnvanteriDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulEkipmanEnvanteriDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

