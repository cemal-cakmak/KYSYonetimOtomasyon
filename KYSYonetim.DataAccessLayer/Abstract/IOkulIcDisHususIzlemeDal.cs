using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulIcDisHususIzlemeDal : IGenericRepository<OkulIcDisHususIzleme>
    {
        OkulIcDisHususIzleme? GetByOkulIdWithDetaylar(int okulId);
        void SyncDetaylar(int okulIcDisHususIzlemeId, IEnumerable<OkulIcDisHususIzlemeDetay> detaylar);
    }
}

