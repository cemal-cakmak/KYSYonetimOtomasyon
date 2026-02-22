using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulEgitimIhtiyacDal : IGenericRepository<OkulEgitimIhtiyac>
    {
        OkulEgitimIhtiyac? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulEgitimIhtiyacId, IEnumerable<OkulEgitimIhtiyacDetay> detaylar);
    }
}

