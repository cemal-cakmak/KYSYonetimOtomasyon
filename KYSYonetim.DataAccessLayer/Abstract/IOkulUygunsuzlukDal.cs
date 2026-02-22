using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulUygunsuzlukDal : IGenericRepository<OkulUygunsuzluk>
    {
        OkulUygunsuzluk? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulUygunsuzlukId, IEnumerable<OkulUygunsuzlukDetay> detaylar);
    }
}

