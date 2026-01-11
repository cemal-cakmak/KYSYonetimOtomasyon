using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulİSGAlanDal : IGenericRepository<OkulİSGAlan>
    {
        OkulİSGAlan? GetByOkulIdWithDetaylar(int okulId);
    }
}

