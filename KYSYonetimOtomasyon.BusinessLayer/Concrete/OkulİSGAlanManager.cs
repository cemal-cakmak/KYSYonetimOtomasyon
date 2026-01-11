using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulİSGAlanManager : IOkulİSGAlanService
    {
        private readonly IOkulİSGAlanDal _isgAlanDal;
        private readonly Context _context;

        public OkulİSGAlanManager(IOkulİSGAlanDal isgAlanDal, Context context)
        {
            _isgAlanDal = isgAlanDal;
            _context = context;
        }

        public void AddOrUpdate(OkulİSGAlan isgAlan, 
            List<OkulİSGAlanRiskliAlan> riskliAlanlar,
            List<OkulİSGAlanAcilDurum> acilDurumlar,
            List<OkulİSGAlanIlkyardimci> ilkyardimcilar)
        {
            var mevcut = _isgAlanDal.GetByOkulIdWithDetaylar(isgAlan.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulİSGAlanRiskliAlanlar.RemoveRange(mevcut.RiskliAlanlar);
                _context.OkulİSGAlanAcilDurumlar.RemoveRange(mevcut.AcilDurumlar);
                _context.OkulİSGAlanIlkyardimcilar.RemoveRange(mevcut.Ilkyardimcilar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                _isgAlanDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var riskliAlan in riskliAlanlar)
                {
                    riskliAlan.OkulİSGAlanId = mevcut.OkulİSGAlanId;
                    _context.OkulİSGAlanRiskliAlanlar.Add(riskliAlan);
                }
                foreach (var acilDurum in acilDurumlar)
                {
                    acilDurum.OkulİSGAlanId = mevcut.OkulİSGAlanId;
                    _context.OkulİSGAlanAcilDurumlar.Add(acilDurum);
                }
                foreach (var ilkyardimci in ilkyardimcilar)
                {
                    ilkyardimci.OkulİSGAlanId = mevcut.OkulİSGAlanId;
                    _context.OkulİSGAlanIlkyardimcilar.Add(ilkyardimci);
                }
            }
            else
            {
                // Yeni ekle
                _isgAlanDal.Add(isgAlan);
                _isgAlanDal.SaveChanges();

                // Detayları ekle
                foreach (var riskliAlan in riskliAlanlar)
                {
                    riskliAlan.OkulİSGAlanId = isgAlan.OkulİSGAlanId;
                    _context.OkulİSGAlanRiskliAlanlar.Add(riskliAlan);
                }
                foreach (var acilDurum in acilDurumlar)
                {
                    acilDurum.OkulİSGAlanId = isgAlan.OkulİSGAlanId;
                    _context.OkulİSGAlanAcilDurumlar.Add(acilDurum);
                }
                foreach (var ilkyardimci in ilkyardimcilar)
                {
                    ilkyardimci.OkulİSGAlanId = isgAlan.OkulİSGAlanId;
                    _context.OkulİSGAlanIlkyardimcilar.Add(ilkyardimci);
                }
            }
            _context.SaveChanges();
        }

        public OkulİSGAlan? GetByOkulIdWithDetaylar(int okulId)
        {
            return _isgAlanDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

