using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IIcTetkikGorevlisiAtamaDal : IGenericRepository<IcTetkikGorevlisiAtama>
    {
        List<IcTetkikGorevlisiAtama> GetByOkulId(int okulId);
        List<IcTetkikGorevlisiAtama> GetByIcTetkikGorevlisiId(int icTetkikGorevlisiId);
        IcTetkikGorevlisiAtama? GetActiveByOkulId(int okulId);
    }
}

