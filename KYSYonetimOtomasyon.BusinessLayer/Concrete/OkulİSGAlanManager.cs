using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulİSGAlanManager : IOkulİSGAlanService
    {
        private readonly IOkulİSGAlanDal _isgAlanDal;

        public OkulİSGAlanManager(IOkulİSGAlanDal isgAlanDal)
        {
            _isgAlanDal = isgAlanDal;
        }

        public void AddOrUpdate(OkulİSGAlan isgAlan, 
            List<OkulİSGAlanRiskliAlan> riskliAlanlar,
            List<OkulİSGAlanAcilDurum> acilDurumlar,
            List<OkulİSGAlanIlkyardimci> ilkyardimcilar)
        {
            var mevcut = _isgAlanDal.GetByOkulIdWithDetaylar(isgAlan.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                _isgAlanDal.Update(mevcut);
                foreach (var r in riskliAlanlar ?? new List<OkulİSGAlanRiskliAlan>())
                    r.OkulİSGAlanId = mevcut.OkulİSGAlanId;
                foreach (var a in acilDurumlar ?? new List<OkulİSGAlanAcilDurum>())
                    a.OkulİSGAlanId = mevcut.OkulİSGAlanId;
                foreach (var i in ilkyardimcilar ?? new List<OkulİSGAlanIlkyardimci>())
                    i.OkulİSGAlanId = mevcut.OkulİSGAlanId;
                _isgAlanDal.SyncAltKoleksiyonlar(mevcut.OkulİSGAlanId, riskliAlanlar ?? new List<OkulİSGAlanRiskliAlan>(), acilDurumlar ?? new List<OkulİSGAlanAcilDurum>(), ilkyardimcilar ?? new List<OkulİSGAlanIlkyardimci>());
            }
            else
            {
                _isgAlanDal.Add(isgAlan);
                _isgAlanDal.SaveChanges();
                foreach (var r in riskliAlanlar ?? new List<OkulİSGAlanRiskliAlan>())
                    r.OkulİSGAlanId = isgAlan.OkulİSGAlanId;
                foreach (var a in acilDurumlar ?? new List<OkulİSGAlanAcilDurum>())
                    a.OkulİSGAlanId = isgAlan.OkulİSGAlanId;
                foreach (var i in ilkyardimcilar ?? new List<OkulİSGAlanIlkyardimci>())
                    i.OkulİSGAlanId = isgAlan.OkulİSGAlanId;
                _isgAlanDal.SyncAltKoleksiyonlar(isgAlan.OkulİSGAlanId, riskliAlanlar ?? new List<OkulİSGAlanRiskliAlan>(), acilDurumlar ?? new List<OkulİSGAlanAcilDurum>(), ilkyardimcilar ?? new List<OkulİSGAlanIlkyardimci>());
            }
        }

        public OkulİSGAlan? GetByOkulIdWithDetaylar(int okulId)
        {
            return _isgAlanDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

