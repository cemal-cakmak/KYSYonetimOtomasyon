using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulDisPaydasAnketDal : GenericRepository<OkulDisPaydasAnket>, IOkulDisPaydasAnketDal
    {
        private readonly Context _context;

        public EFOkulDisPaydasAnketDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulDisPaydasAnket? GetByOkulIdWithSorular(int okulId)
        {
            var result = _context.OkulDisPaydasAnketler
                .Include(o => o.OkulDisPaydasAnketSorular.OrderBy(x => x.SiraNo))
                    .ThenInclude(s => s.OkulDisPaydasAnketCevaplar)
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncSorular(int okulDisPaydasAnketId, IEnumerable<OkulDisPaydasAnketSoru> sorular)
        {
            var mevcut = _context.OkulDisPaydasAnketSorular.Where(s => s.OkulDisPaydasAnketId == okulDisPaydasAnketId).ToList();
            _context.OkulDisPaydasAnketSorular.RemoveRange(mevcut);
            if (sorular != null)
                foreach (var s in sorular) _context.OkulDisPaydasAnketSorular.Add(s);
            _context.SaveChanges();
        }

        public void AddCevap(OkulDisPaydasAnketCevap cevap)
        {
            _context.OkulDisPaydasAnketCevaplar.Add(cevap);
            _context.SaveChanges();
        }
    }
}

