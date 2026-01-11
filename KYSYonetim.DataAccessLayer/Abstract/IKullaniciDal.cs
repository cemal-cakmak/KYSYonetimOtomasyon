using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IKullaniciDal : IGenericRepository<Kullanici>
    {
        Kullanici? GetByKullaniciAdi(string kullaniciAdi);
        Kullanici? GetByEmail(string email);
        List<Kullanici> GetAllWithOkul();
        List<Kullanici> GetByOkulId(int okulId);
    }
}

