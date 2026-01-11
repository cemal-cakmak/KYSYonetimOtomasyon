using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class KullaniciManager : IKullaniciService
    {
        private readonly IKullaniciDal _kullaniciDal;

        public KullaniciManager(IKullaniciDal kullaniciDal)
        {
            _kullaniciDal = kullaniciDal;
        }

        public void Add(Kullanici kullanici)
        {
            // Şifre direkt olarak kaydedilir (hashleme yok)
            _kullaniciDal.Add(kullanici);
            _kullaniciDal.SaveChanges();
        }

        public void Delete(Kullanici kullanici)
        {
            _kullaniciDal.Delete(kullanici);
            _kullaniciDal.SaveChanges();
        }

        public void Update(Kullanici kullanici)
        {
            // Şifre direkt olarak güncellenir (hashleme yok)
            _kullaniciDal.Update(kullanici);
            _kullaniciDal.SaveChanges();
        }

        public Kullanici? GetById(int id)
        {
            return _kullaniciDal.GetById(id);
        }

        public List<Kullanici> GetAll()
        {
            return _kullaniciDal.GetAll();
        }

        public Kullanici? GetByKullaniciAdi(string kullaniciAdi)
        {
            return _kullaniciDal.GetByKullaniciAdi(kullaniciAdi);
        }

        public Kullanici? GetByEmail(string email)
        {
            return _kullaniciDal.GetByEmail(email);
        }

        public List<Kullanici> GetAllWithOkul()
        {
            return _kullaniciDal.GetAllWithOkul();
        }

        public List<Kullanici> GetByOkulId(int okulId)
        {
            return _kullaniciDal.GetByOkulId(okulId);
        }

        public Kullanici? Login(string kullaniciAdi, string sifre)
        {
            var kullanici = _kullaniciDal.GetByKullaniciAdi(kullaniciAdi);
            if (kullanici == null || !kullanici.AktifMi)
                return null;

            // Şifre boşsa giriş yapılamaz
            if (string.IsNullOrEmpty(sifre) || string.IsNullOrEmpty(kullanici.SifreHash))
                return null;

            // Şifre direkt karşılaştırılır (hashleme yok)
            // Sadece birebir karşılaştırma (== operatörü) kullanılır
            // Length kontrolü kaldırıldı - şifrelerde boşluk, kopyala-yapıştır gibi durumlar olabilir
            if (kullanici.SifreHash == sifre)
            {
                // Son giriş tarihini güncelle
                kullanici.SonGirisTarihi = DateTime.Now;
                _kullaniciDal.Update(kullanici);
                _kullaniciDal.SaveChanges();
                return kullanici;
            }

            return null;
        }
    }
}

