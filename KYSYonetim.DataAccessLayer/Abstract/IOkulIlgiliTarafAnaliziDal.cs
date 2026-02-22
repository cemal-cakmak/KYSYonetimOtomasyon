using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulIlgiliTarafAnaliziDal : IGenericRepository<OkulIlgiliTarafAnalizi>
    {
        OkulIlgiliTarafAnalizi? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulIlgiliTarafAnaliziId, IEnumerable<OkulIlgiliTarafAnaliziDetay> detaylar);
    }
}

