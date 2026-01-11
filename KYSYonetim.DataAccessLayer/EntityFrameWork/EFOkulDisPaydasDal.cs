using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulDisPaydasDal : GenericRepository<OkulDisPaydas>, IOkulDisPaydasDal
    {
        private readonly Context _context;

        public EFOkulDisPaydasDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulDisPaydas? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulDisPaydaslar
                .Include(o => o.OkulDisPaydasDetaylar.OrderBy(x => x.SiraNo))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

