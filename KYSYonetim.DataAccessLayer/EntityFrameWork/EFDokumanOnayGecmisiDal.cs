using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFDokumanOnayGecmisiDal : GenericRepository<DokumanOnayGecmisi>, IDokumanOnayGecmisiDal
    {
        public EFDokumanOnayGecmisiDal(Context context) : base(context)
        {
        }

        public List<DokumanOnayGecmisi> GetByDokumanId(int dokumanId)
        {
            return _context.DokumanOnayGecmisleri
                .Include(x => x.Kullanici)
                .Where(x => x.DokumanId == dokumanId)
                .OrderByDescending(x => x.DegisiklikTarihi)
                .ToList();
        }
    }
}

