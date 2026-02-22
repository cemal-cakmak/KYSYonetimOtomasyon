using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulIcPaydasAnketDal : GenericRepository<OkulIcPaydasAnket>, IOkulIcPaydasAnketDal
    {
        private readonly Context _context;

        public EFOkulIcPaydasAnketDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulIcPaydasAnket? GetByOkulIdWithSorular(int okulId)
        {
            var result = _context.OkulIcPaydasAnketler
                .Include(o => o.OkulIcPaydasAnketSorular.OrderBy(x => x.SiraNo))
                    .ThenInclude(s => s.OkulIcPaydasAnketCevaplar)
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncSorular(int okulIcPaydasAnketId, IEnumerable<OkulIcPaydasAnketSoru> sorular)
        {
            var mevcut = _context.OkulIcPaydasAnketSorular.Where(s => s.OkulIcPaydasAnketId == okulIcPaydasAnketId).ToList();
            _context.OkulIcPaydasAnketSorular.RemoveRange(mevcut);
            if (sorular != null)
                foreach (var s in sorular) _context.OkulIcPaydasAnketSorular.Add(s);
            _context.SaveChanges();
        }

        public void AddCevap(OkulIcPaydasAnketCevap cevap)
        {
            _context.OkulIcPaydasAnketCevaplar.Add(cevap);
            _context.SaveChanges();
        }
    }
}

