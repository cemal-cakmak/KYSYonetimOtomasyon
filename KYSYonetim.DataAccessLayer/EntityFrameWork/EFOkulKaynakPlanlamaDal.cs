using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulKaynakPlanlamaDal : GenericRepository<OkulKaynakPlanlama>, IOkulKaynakPlanlamaDal
    {
        private readonly Context _context;

        public EFOkulKaynakPlanlamaDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulKaynakPlanlama? GetByOkulIdWithDetaylar(int okulId)
        {
            var result = _context.OkulKaynakPlanlamalari
                .Include(o => o.OkulKaynakPlanlamaDetaylar.OrderBy(x => x.OkulKaynakPlanlamaDetayId))
                .FirstOrDefault(o => o.OkulId == okulId);
            return result;
        }

        public void SyncDetaylar(int okulKaynakPlanlamaId, IEnumerable<OkulKaynakPlanlamaDetay> detaylar)
        {
            var mevcut = _context.OkulKaynakPlanlamaDetaylari.Where(d => d.OkulKaynakPlanlamaId == okulKaynakPlanlamaId).ToList();
            _context.OkulKaynakPlanlamaDetaylari.RemoveRange(mevcut);
            if (detaylar != null)
                foreach (var d in detaylar) _context.OkulKaynakPlanlamaDetaylari.Add(d);
            _context.SaveChanges();
        }
    }
}

