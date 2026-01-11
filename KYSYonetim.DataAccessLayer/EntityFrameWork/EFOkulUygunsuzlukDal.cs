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
    }
}

