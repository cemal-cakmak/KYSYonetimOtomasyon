using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulKaynakPlanlamaDal : IGenericRepository<OkulKaynakPlanlama>
    {
        OkulKaynakPlanlama? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulKaynakPlanlamaId, IEnumerable<OkulKaynakPlanlamaDetay> detaylar);
    }
}

