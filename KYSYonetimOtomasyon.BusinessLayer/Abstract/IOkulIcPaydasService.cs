using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulIcPaydasService
    {
        void AddOrUpdate(OkulIcPaydas icPaydas, List<OkulIcPaydasDetay> detaylar);
        OkulIcPaydas? GetByOkulIdWithDetaylar(int okulId);
    }
}

