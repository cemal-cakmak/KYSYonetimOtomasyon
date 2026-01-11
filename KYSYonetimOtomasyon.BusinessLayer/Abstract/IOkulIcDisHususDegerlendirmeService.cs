using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulIcDisHususDegerlendirmeService
    {
        void AddOrUpdate(OkulIcDisHususDegerlendirme degerlendirme, List<OkulIcDisHususDegerlendirmeDetay> detaylar);
        OkulIcDisHususDegerlendirme? GetByOkulIdWithDetaylar(int okulId);
    }
}

