using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class IcTetkikGorevlisiManager : IIcTetkikGorevlisiService
    {
        private readonly IIcTetkikGorevlisiDal _gorevlisiDal;

        public IcTetkikGorevlisiManager(IIcTetkikGorevlisiDal gorevlisiDal)
        {
            _gorevlisiDal = gorevlisiDal;
        }

        public void Add(IcTetkikGorevlisi gorevlisi)
        {
            gorevlisi.OlusturmaTarihi = DateTime.Now;
            _gorevlisiDal.Add(gorevlisi);
            _gorevlisiDal.SaveChanges();
        }

        public void Update(IcTetkikGorevlisi gorevlisi)
        {
            gorevlisi.GuncellemeTarihi = DateTime.Now;
            _gorevlisiDal.Update(gorevlisi);
            _gorevlisiDal.SaveChanges();
        }

        public void Delete(IcTetkikGorevlisi gorevlisi)
        {
            _gorevlisiDal.Delete(gorevlisi);
            _gorevlisiDal.SaveChanges();
        }

        public IcTetkikGorevlisi? GetById(int id)
        {
            return _gorevlisiDal.GetById(id);
        }

        public IcTetkikGorevlisi? GetByIdWithBelgeler(int id)
        {
            return _gorevlisiDal.GetByIdWithBelgeler(id);
        }

        public List<IcTetkikGorevlisi> GetAll()
        {
            return _gorevlisiDal.GetAll();
        }

        public List<IcTetkikGorevlisi> GetAllWithBelgeler()
        {
            return _gorevlisiDal.GetAllWithBelgeler();
        }

        public List<IcTetkikGorevlisi> GetActiveGorevliler()
        {
            return _gorevlisiDal.GetByFilter(g => g.AktifMi);
        }

        public IcTetkikGorevlisi? GetByEmail(string email)
        {
            return _gorevlisiDal.GetByEmail(email);
        }

        public void UpdateWithBelgeler(IcTetkikGorevlisi gorevlisi, List<IcTetkikGorevlisiBelge> belgeler)
        {
            gorevlisi.GuncellemeTarihi = DateTime.Now;
            _gorevlisiDal.Update(gorevlisi);
            _gorevlisiDal.SyncBelgeler(gorevlisi.IcTetkikGorevlisiId, belgeler ?? new List<IcTetkikGorevlisiBelge>());
        }

        public IcTetkikGorevlisi? Login(string email, string sifre)
        {
            try
            {
                var gorevlisi = _gorevlisiDal.GetByEmail(email);
                if (gorevlisi == null || !gorevlisi.AktifMi)
                    return null;

                // Şifre kontrolü (hashleme yok - direkt karşılaştırma)
                if (string.IsNullOrEmpty(gorevlisi.Sifre) || gorevlisi.Sifre != sifre)
                    return null;

                return gorevlisi;
            }
            catch (Exception)
            {
                // Hata durumunda null döndür (login başarısız)
                return null;
            }
        }
    }
}

