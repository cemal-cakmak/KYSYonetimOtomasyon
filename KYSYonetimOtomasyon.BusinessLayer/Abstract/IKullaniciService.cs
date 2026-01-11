using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IKullaniciService
    {
        void Add(Kullanici kullanici);
        void Delete(Kullanici kullanici);
        void Update(Kullanici kullanici);
        Kullanici? GetById(int id);
        List<Kullanici> GetAll();
        Kullanici? GetByKullaniciAdi(string kullaniciAdi);
        Kullanici? GetByEmail(string email);
        List<Kullanici> GetAllWithOkul();
        List<Kullanici> GetByOkulId(int okulId);
        Kullanici? Login(string kullaniciAdi, string sifre);
    }
}

