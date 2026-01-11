using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulDokumanKayitListesiService
    {
        void AddOrUpdate(OkulDokumanKayitListesi liste, List<OkulDokumanKayitListesiDetay> detaylar);
        OkulDokumanKayitListesi? GetByOkulIdWithDetaylar(int okulId);
    }
}

