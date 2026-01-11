using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulIcPaydasDal : IGenericRepository<OkulIcPaydas>
    {
        OkulIcPaydas? GetByOkulIdWithDetaylar(int okulId);
    }
}

