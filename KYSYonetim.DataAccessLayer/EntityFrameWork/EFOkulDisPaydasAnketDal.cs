using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulDisPaydasAnketDal : GenericRepository<OkulDisPaydasAnket>, IOkulDisPaydasAnketDal
    {
        private readonly Context _context;

        public EFOkulDisPaydasAnketDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulDisPaydasAnket? GetByOkulIdWithSorular(int okulId)
        {
            var result = _context.OkulDisPaydasAnketler
                .Include(o => o.OkulDisPaydasAnketSorular.OrderBy(x => x.SiraNo))
                    .ThenInclude(s => s.OkulDisPaydasAnketCevaplar)
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

