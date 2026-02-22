using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulRiskDegerlendirmeDal : IGenericRepository<OkulRiskDegerlendirme>
    {
        OkulRiskDegerlendirme? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulRiskDegerlendirmeId, IEnumerable<OkulRiskDegerlendirmeDetay> detaylar);
    }
}

