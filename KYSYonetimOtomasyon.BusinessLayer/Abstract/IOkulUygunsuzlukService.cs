using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulUygunsuzlukService
    {
        void AddOrUpdate(OkulUygunsuzluk uygunsuzluk, List<OkulUygunsuzlukDetay> detaylar);
        OkulUygunsuzluk? GetByOkulIdWithDetaylar(int okulId);
    }
}

