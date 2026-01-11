using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulIlgiliTarafAnaliziDal : GenericRepository<OkulIlgiliTarafAnalizi>, IOkulIlgiliTarafAnaliziDal
    {
        private readonly Context _context;

        public EFOkulIlgiliTarafAnaliziDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulIlgiliTarafAnalizi? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulIlgiliTarafAnalizleri
                .Include(o => o.OkulIlgiliTarafAnaliziDetaylar.OrderBy(x => x.SiraNo))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

