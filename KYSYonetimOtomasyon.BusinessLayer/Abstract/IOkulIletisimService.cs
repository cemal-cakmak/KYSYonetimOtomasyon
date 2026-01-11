using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulIletisimService
    {
        void AddOrUpdate(OkulIletisim iletisim, List<OkulIletisimDetay> detaylar);
        OkulIletisim? GetByOkulIdWithDetaylar(int okulId);
    }
}

