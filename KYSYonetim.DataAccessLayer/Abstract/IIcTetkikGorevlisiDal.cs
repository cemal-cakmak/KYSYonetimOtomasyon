using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IIcTetkikGorevlisiDal : IGenericRepository<IcTetkikGorevlisi>
    {
        IcTetkikGorevlisi? GetByIdWithBelgeler(int id);
        List<IcTetkikGorevlisi> GetAllWithBelgeler();
        IcTetkikGorevlisi? GetByEmail(string email);
        void SyncBelgeler(int icTetkikGorevlisiId, IEnumerable<IcTetkikGorevlisiBelge> belgeler);
    }
}

