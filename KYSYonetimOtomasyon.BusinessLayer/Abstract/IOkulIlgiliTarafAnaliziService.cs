using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulIlgiliTarafAnaliziService
    {
        void AddOrUpdate(OkulIlgiliTarafAnalizi analiz, List<OkulIlgiliTarafAnaliziDetay> detaylar);
        OkulIlgiliTarafAnalizi? GetByOkulIdWithDetaylar(int okulId);
    }
}

