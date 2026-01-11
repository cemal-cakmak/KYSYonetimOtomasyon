using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulEgitimIhtiyacService
    {
        void AddOrUpdate(OkulEgitimIhtiyac egitimIhtiyac, List<OkulEgitimIhtiyacDetay> detaylar);
        OkulEgitimIhtiyac? GetByOkulIdWithDetaylar(int okulId);
    }
}

