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

        public void SyncDetaylar(int okulIcDisHususDegerlendirmeId, IEnumerable<OkulIcDisHususDegerlendirmeDetay> detaylar)
        {
            var mevcut = _context.OkulIcDisHususDegerlendirmeDetaylari.Where(d => d.OkulIcDisHususDegerlendirmeId == okulIcDisHususDegerlendirmeId).ToList();
            _context.OkulIcDisHususDegerlendirmeDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulIcDisHususDegerlendirmeDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

