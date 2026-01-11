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
    }
}

