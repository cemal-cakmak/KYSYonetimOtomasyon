using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulDisPaydasDal : IGenericRepository<OkulDisPaydas>
    {
        OkulDisPaydas? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulDisPaydasId, IEnumerable<OkulDisPaydasDetay> detaylar);
    }
}

