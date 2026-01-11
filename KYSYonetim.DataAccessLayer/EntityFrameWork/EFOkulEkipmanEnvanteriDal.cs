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
    }
}

