using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulKaynakPlanlamaService
    {
        void AddOrUpdate(OkulKaynakPlanlama planlama, List<OkulKaynakPlanlamaDetay> detaylar);
        OkulKaynakPlanlama? GetByOkulIdWithDetaylar(int okulId);
    }
}

