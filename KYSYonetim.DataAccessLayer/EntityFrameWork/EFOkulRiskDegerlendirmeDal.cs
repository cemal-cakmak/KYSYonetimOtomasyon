using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulRiskDegerlendirmeDal : GenericRepository<OkulRiskDegerlendirme>, IOkulRiskDegerlendirmeDal
    {
        private readonly Context _context;

        public EFOkulRiskDegerlendirmeDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulRiskDegerlendirme? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulRiskDegerlendirmeleri
                .Include(o => o.OkulRiskDegerlendirmeDetaylar.OrderBy(x => x.RiskNo))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncDetaylar(int okulRiskDegerlendirmeId, IEnumerable<OkulRiskDegerlendirmeDetay> detaylar)
        {
            var mevcut = _context.OkulRiskDegerlendirmeDetaylari.Where(d => d.OkulRiskDegerlendirmeId == okulRiskDegerlendirmeId).ToList();
            _context.OkulRiskDegerlendirmeDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulRiskDegerlendirmeDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

