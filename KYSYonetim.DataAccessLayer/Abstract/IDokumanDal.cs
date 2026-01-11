using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IDokumanDal : IGenericRepository<Dokuman>
    {
        List<Dokuman> GetByOkulId(int okulId);
        List<Dokuman> GetAllWithRelations();
        Dokuman? GetByIdWithRelations(int id);
    }
}

