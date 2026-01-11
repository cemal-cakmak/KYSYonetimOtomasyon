using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulDal : IGenericRepository<Okul>
    {
        List<Okul> GetAllWithIlce();
        Okul? GetByIdWithIlce(int id);
    }
}

