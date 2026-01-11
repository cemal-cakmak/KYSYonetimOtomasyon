using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulRiskDegerlendirmeService
    {
        void AddOrUpdate(OkulRiskDegerlendirme degerlendirme, List<OkulRiskDegerlendirmeDetay> detaylar);
        OkulRiskDegerlendirme? GetByOkulIdWithDetaylar(int okulId);
    }
}

