using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulİSGAlanDal : GenericRepository<OkulİSGAlan>, IOkulİSGAlanDal
    {
        private readonly Context _context;

        public EFOkulİSGAlanDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulİSGAlan? GetByOkulIdWithDetaylar(int okulId)
        {
            return _context.OkulİSGAlanlari
                .Include(o => o.RiskliAlanlar.OrderBy(r => r.SiraNo))
                .Include(o => o.AcilDurumlar.OrderBy(a => a.SiraNo))
                .Include(o => o.Ilkyardimcilar.OrderBy(i => i.SiraNo))
                .FirstOrDefault(o => o.OkulId == okulId);
        }

        public void SyncAltKoleksiyonlar(int okulIsgAlanId,
            IEnumerable<OkulİSGAlanRiskliAlan> riskliAlanlar,
            IEnumerable<OkulİSGAlanAcilDurum> acilDurumlar,
            IEnumerable<OkulİSGAlanIlkyardimci> ilkyardimcilar)
        {
            var mevcutRisk = _context.OkulİSGAlanRiskliAlanlar.Where(r => r.OkulİSGAlanId == okulIsgAlanId).ToList();
            var mevcutAcil = _context.OkulİSGAlanAcilDurumlar.Where(a => a.OkulİSGAlanId == okulIsgAlanId).ToList();
            var mevcutIlk = _context.OkulİSGAlanIlkyardimcilar.Where(i => i.OkulİSGAlanId == okulIsgAlanId).ToList();
            _context.OkulİSGAlanRiskliAlanlar.RemoveRange(mevcutRisk);
            _context.OkulİSGAlanAcilDurumlar.RemoveRange(mevcutAcil);
            _context.OkulİSGAlanIlkyardimcilar.RemoveRange(mevcutIlk);
            if (riskliAlanlar != null) foreach (var r in riskliAlanlar) _context.OkulİSGAlanRiskliAlanlar.Add(r);
            if (acilDurumlar != null) foreach (var a in acilDurumlar) _context.OkulİSGAlanAcilDurumlar.Add(a);
            if (ilkyardimcilar != null) foreach (var i in ilkyardimcilar) _context.OkulİSGAlanIlkyardimcilar.Add(i);
            _context.SaveChanges();
        }
    }
}

