using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulIcDisHususDegerlendirmeDal : IGenericRepository<OkulIcDisHususDegerlendirme>
    {
        OkulIcDisHususDegerlendirme? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulIcDisHususDegerlendirmeId, IEnumerable<OkulIcDisHususDegerlendirmeDetay> detaylar);
    }
}

