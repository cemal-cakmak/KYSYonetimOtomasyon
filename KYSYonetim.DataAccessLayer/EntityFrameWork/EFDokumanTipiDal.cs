using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFDokumanTipiDal : GenericRepository<DokumanTipi>, IDokumanTipiDal
    {
        private readonly Context _context;

        public EFDokumanTipiDal(Context context) : base(context)
        {
            _context = context;
        }

        public List<DokumanTipi> GetAllActive()
        {
            return _context.DokumanTipleri
                .Where(dt => dt.AktifMi)
                .OrderBy(dt => dt.SiraNo)
                .ToList();
        }
    }
}

