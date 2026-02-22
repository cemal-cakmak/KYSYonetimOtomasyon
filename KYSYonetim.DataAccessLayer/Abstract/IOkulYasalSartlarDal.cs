using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulYasalSartlarDal : IGenericRepository<OkulYasalSartlar>
    {
        OkulYasalSartlar? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulYasalSartlarId, IEnumerable<OkulYasalSartlarDetay> detaylar);
    }
}

