using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOtomatikAlanDal : IGenericRepository<OtomatikAlan>
    {
        OtomatikAlan? GetByOkulId(int okulId);
        List<OtomatikAlan> GetAllWithOkul();
    }
}

