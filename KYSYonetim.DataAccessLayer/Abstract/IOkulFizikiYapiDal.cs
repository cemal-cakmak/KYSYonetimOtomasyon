using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulFizikiYapiDal : IGenericRepository<OkulFizikiYapi>
    {
        OkulFizikiYapi? GetByOkulId(int okulId);
    }
}

