using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOtomatikAlanDal : GenericRepository<OtomatikAlan>, IOtomatikAlanDal
    {
        private readonly Context _context;

        public EFOtomatikAlanDal(Context context) : base(context)
        {
            _context = context;
        }

        public OtomatikAlan? GetByOkulId(int okulId)
        {
            return _context.OTOMATIKALANLAR
                .Include(o => o.Okul)
                .ThenInclude(ok => ok!.Ilce)
                .FirstOrDefault(o => o.OkulId == okulId);
        }

        public List<OtomatikAlan> GetAllWithOkul()
        {
            return _context.OTOMATIKALANLAR
                .Include(o => o.Okul)
                .ThenInclude(ok => ok!.Ilce)
                .OrderBy(o => o.Okul!.OkulAdi)
                .ToList();
        }
    }
}

