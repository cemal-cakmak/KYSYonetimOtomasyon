using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulIletisimDal : IGenericRepository<OkulIletisim>
    {
        OkulIletisim? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulIletisimId, IEnumerable<OkulIletisimDetay> detaylar);
    }
}

