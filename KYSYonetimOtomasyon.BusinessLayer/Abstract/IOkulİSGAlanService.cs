using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulİSGAlanService
    {
        void AddOrUpdate(OkulİSGAlan isgAlan, 
            List<OkulİSGAlanRiskliAlan> riskliAlanlar,
            List<OkulİSGAlanAcilDurum> acilDurumlar,
            List<OkulİSGAlanIlkyardimci> ilkyardimcilar);
        OkulİSGAlan? GetByOkulIdWithDetaylar(int okulId);
    }
}

