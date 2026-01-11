using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulDegisiklikDegerlendirmeDal : GenericRepository<OkulDegisiklikDegerlendirme>, IOkulDegisiklikDegerlendirmeDal
    {
        private readonly Context _context;

        public EFOkulDegisiklikDegerlendirmeDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulDegisiklikDegerlendirme? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulDegisiklikDegerlendirmeleri
                .Include(o => o.OkulDegisiklikDegerlendirmeDetaylar.OrderBy(x => x.TalepTarihi))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }
    }
}

