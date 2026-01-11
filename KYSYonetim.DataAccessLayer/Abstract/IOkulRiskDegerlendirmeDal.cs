using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulRiskDegerlendirmeDal : IGenericRepository<OkulRiskDegerlendirme>
    {
        OkulRiskDegerlendirme? GetByOkulIdWithDetaylar(int okulId);
    }
}

