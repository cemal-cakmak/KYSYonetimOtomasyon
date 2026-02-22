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

        public void SyncDetaylar(int okulDegisiklikDegerlendirmeId, IEnumerable<OkulDegisiklikDegerlendirmeDetay> detaylar)
        {
            var mevcut = _context.OkulDegisiklikDegerlendirmeDetaylari.Where(d => d.OkulDegisiklikDegerlendirmeId == okulDegisiklikDegerlendirmeId).ToList();
            _context.OkulDegisiklikDegerlendirmeDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulDegisiklikDegerlendirmeDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

