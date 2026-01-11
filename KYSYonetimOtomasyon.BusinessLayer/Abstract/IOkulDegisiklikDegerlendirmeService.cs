using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulDegisiklikDegerlendirmeService
    {
        void AddOrUpdate(OkulDegisiklikDegerlendirme degerlendirme, List<OkulDegisiklikDegerlendirmeDetay> detaylar);
        OkulDegisiklikDegerlendirme? GetByOkulIdWithDetaylar(int okulId);
    }
}

