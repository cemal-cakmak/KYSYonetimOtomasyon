using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulPersonelBilgisiDal : GenericRepository<OkulPersonelBilgisi>, IOkulPersonelBilgisiDal
    {
        private readonly Context _context;

        public EFOkulPersonelBilgisiDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulPersonelBilgisi? GetByOkulId(int okulId)
        {
            return _context.OkulPersonelBilgileri
                .FirstOrDefault(o => o.OkulId == okulId);
        }
    }
}

