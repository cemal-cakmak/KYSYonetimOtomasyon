using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulIcDisHususIzlemeDal : GenericRepository<OkulIcDisHususIzleme>, IOkulIcDisHususIzlemeDal
    {
        private readonly Context _context;

        public EFOkulIcDisHususIzlemeDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulIcDisHususIzleme? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulIcDisHususIzlemeler
                .Include(o => o.OkulIcDisHususIzlemeDetaylar.OrderBy(x => x.SiraNo))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

