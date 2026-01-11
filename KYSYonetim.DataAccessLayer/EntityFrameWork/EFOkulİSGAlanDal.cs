using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulİSGAlanDal : GenericRepository<OkulİSGAlan>, IOkulİSGAlanDal
    {
        private readonly Context _context;

        public EFOkulİSGAlanDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulİSGAlan? GetByOkulIdWithDetaylar(int okulId)
        {
            return _context.OkulİSGAlanlari
                .Include(o => o.RiskliAlanlar.OrderBy(r => r.SiraNo))
                .Include(o => o.AcilDurumlar.OrderBy(a => a.SiraNo))
                .Include(o => o.Ilkyardimcilar.OrderBy(i => i.SiraNo))
                .FirstOrDefault(o => o.OkulId == okulId);
        }
    }
}

