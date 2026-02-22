using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFKurulumRehberiDal : GenericRepository<KurulumRehberi>, IKurulumRehberiDal
    {
        public EFKurulumRehberiDal(Context context) : base(context)
        {
        }

        public KurulumRehberi? GetActiveWithAdimlar()
        {
            return _context.KurulumRehberi
                .Include(k => k.Adimlar.OrderBy(a => a.Sira))
                .FirstOrDefault(k => k.Aktif);
        }

        public KurulumRehberi? GetByIdWithAdimlar(int id)
        {
            return _context.KurulumRehberi
                .Include(k => k.Adimlar.OrderBy(a => a.Sira))
                .FirstOrDefault(k => k.KurulumRehberiId == id);
        }

        public void SyncAdimlar(int kurulumRehberiId, IEnumerable<KurulumRehberiAdim> adimlar)
        {
            var mevcut = _context.KurulumRehberiAdimlar
                .Where(a => a.KurulumRehberiId == kurulumRehberiId)
                .ToList();
            _context.KurulumRehberiAdimlar.RemoveRange(mevcut);
            if (adimlar != null)
            {
                foreach (var a in adimlar)
                    _context.KurulumRehberiAdimlar.Add(a);
            }
            _context.SaveChanges();
        }
    }
}

