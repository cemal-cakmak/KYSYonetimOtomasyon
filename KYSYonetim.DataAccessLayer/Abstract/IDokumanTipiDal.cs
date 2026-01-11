using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IDokumanTipiDal : IGenericRepository<DokumanTipi>
    {
        List<DokumanTipi> GetAllActive();
    }
}

