using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulDegisiklikDegerlendirmeDal : IGenericRepository<OkulDegisiklikDegerlendirme>
    {
        OkulDegisiklikDegerlendirme? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulDegisiklikDegerlendirmeId, IEnumerable<OkulDegisiklikDegerlendirmeDetay> detaylar);
    }
}

