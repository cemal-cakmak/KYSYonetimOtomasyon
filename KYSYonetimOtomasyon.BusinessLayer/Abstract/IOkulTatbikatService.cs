using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulTatbikatService
    {
        void AddOrUpdate(OkulTatbikat tatbikat, List<OkulTatbikatDetay> detaylar);
        OkulTatbikat? GetByOkulIdWithDetaylar(int okulId);
    }
}

