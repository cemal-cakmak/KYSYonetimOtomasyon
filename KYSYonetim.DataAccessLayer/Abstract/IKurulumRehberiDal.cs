using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IKurulumRehberiDal : IGenericRepository<KurulumRehberi>
    {
        KurulumRehberi? GetActiveWithAdimlar();
        KurulumRehberi? GetByIdWithAdimlar(int id);
    }
}

