using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulİSGAlanDal : IGenericRepository<OkulİSGAlan>
    {
        OkulİSGAlan? GetByOkulIdWithDetaylar(int okulId);
        void SyncAltKoleksiyonlar(int okulIsgAlanId,
            IEnumerable<OkulİSGAlanRiskliAlan> riskliAlanlar,
            IEnumerable<OkulİSGAlanAcilDurum> acilDurumlar,
            IEnumerable<OkulİSGAlanIlkyardimci> ilkyardimcilar);
    }
}

