using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IIlceDal : IGenericRepository<Ilce>
    {
        List<Ilce> GetAllWithOkullar();
    }
}

