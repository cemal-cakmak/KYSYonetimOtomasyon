using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulIletisimDal : GenericRepository<OkulIletisim>, IOkulIletisimDal
    {
        private readonly Context _context;

        public EFOkulIletisimDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulIletisim? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulIletisimleri
                .Include(o => o.OkulIletisimDetaylar.OrderBy(x => x.OkulIletisimDetayId))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

