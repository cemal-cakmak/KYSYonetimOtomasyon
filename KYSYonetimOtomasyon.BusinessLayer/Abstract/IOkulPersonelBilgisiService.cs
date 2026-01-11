using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulPersonelBilgisiService
    {
        void AddOrUpdate(OkulPersonelBilgisi personelBilgisi);
        OkulPersonelBilgisi? GetByOkulId(int okulId);
    }
}

