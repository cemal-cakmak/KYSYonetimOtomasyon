using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulPersonelBilgisiDal : IGenericRepository<OkulPersonelBilgisi>
    {
        OkulPersonelBilgisi? GetByOkulId(int okulId);
    }
}

