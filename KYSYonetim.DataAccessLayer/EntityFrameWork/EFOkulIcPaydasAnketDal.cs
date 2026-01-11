using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulIcPaydasAnketDal : GenericRepository<OkulIcPaydasAnket>, IOkulIcPaydasAnketDal
    {
        private readonly Context _context;

        public EFOkulIcPaydasAnketDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulIcPaydasAnket? GetByOkulIdWithSorular(int okulId)
        {
            var result = _context.OkulIcPaydasAnketler
                .Include(o => o.OkulIcPaydasAnketSorular.OrderBy(x => x.SiraNo))
                    .ThenInclude(s => s.OkulIcPaydasAnketCevaplar)
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

