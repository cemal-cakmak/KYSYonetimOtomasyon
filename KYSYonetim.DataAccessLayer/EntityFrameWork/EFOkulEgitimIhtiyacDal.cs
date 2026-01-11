using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulEgitimIhtiyacDal : GenericRepository<OkulEgitimIhtiyac>, IOkulEgitimIhtiyacDal
    {
        private readonly Context _context;

        public EFOkulEgitimIhtiyacDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulEgitimIhtiyac? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulEgitimIhtiyaclari
                .Include(o => o.OkulEgitimIhtiyacDetaylar.OrderBy(x => x.OkulEgitimIhtiyacDetayId))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

