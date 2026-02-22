using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulEkipmanEnvanteriDal : IGenericRepository<OkulEkipmanEnvanteri>
    {
        OkulEkipmanEnvanteri? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulEkipmanEnvanteriId, IEnumerable<OkulEkipmanEnvanteriDetay> detaylar);
    }
}

