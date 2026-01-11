using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IDokumanOnayGecmisiDal : IGenericRepository<DokumanOnayGecmisi>
    {
        List<DokumanOnayGecmisi> GetByDokumanId(int dokumanId);
    }
}

