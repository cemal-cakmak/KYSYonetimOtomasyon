using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulTatbikatDal : IGenericRepository<OkulTatbikat>
    {
        OkulTatbikat? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulTatbikatId, IEnumerable<OkulTatbikatDetay> detaylar);
    }
}

