using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulYasalSartlarDal : GenericRepository<OkulYasalSartlar>, IOkulYasalSartlarDal
    {
        private readonly Context _context;

        public EFOkulYasalSartlarDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulYasalSartlar? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulYasalSartlar
                .Include(o => o.OkulYasalSartlarDetaylar.OrderBy(x => x.SiraNo))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

