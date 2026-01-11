using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulEkipmanEnvanteriService
    {
        void AddOrUpdate(OkulEkipmanEnvanteri envanter, List<OkulEkipmanEnvanteriDetay> detaylar);
        OkulEkipmanEnvanteri? GetByOkulIdWithDetaylar(int okulId);
    }
}

