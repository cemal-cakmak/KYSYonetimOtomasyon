using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulIcDisHususDegerlendirmeDal : GenericRepository<OkulIcDisHususDegerlendirme>, IOkulIcDisHususDegerlendirmeDal
    {
        private readonly Context _context;

        public EFOkulIcDisHususDegerlendirmeDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulIcDisHususDegerlendirme? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulIcDisHususDegerlendirmeler
                .Include(o => o.OkulIcDisHususDegerlendirmeDetaylar.OrderBy(x => x.SiraNo))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

