using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulDokumanKayitListesiDal : IGenericRepository<OkulDokumanKayitListesi>
    {
        OkulDokumanKayitListesi? GetByOkulIdWithDetaylar(int okulId);
    }
}

