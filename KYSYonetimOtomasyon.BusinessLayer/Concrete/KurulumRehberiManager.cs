using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class KurulumRehberiManager : IKurulumRehberiService
    {
        private readonly IKurulumRehberiDal _kurulumRehberiDal;

        public KurulumRehberiManager(IKurulumRehberiDal kurulumRehberiDal)
        {
            _kurulumRehberiDal = kurulumRehberiDal;
        }

        public KurulumRehberi? GetActiveWithAdimlar()
        {
            return _kurulumRehberiDal.GetActiveWithAdimlar();
        }

        public KurulumRehberi? GetByIdWithAdimlar(int id)
        {
            return _kurulumRehberiDal.GetByIdWithAdimlar(id);
        }

        public List<KurulumRehberi> GetAll()
        {
            return _kurulumRehberiDal.GetAll();
        }

        public void Add(KurulumRehberi rehber)
        {
            _kurulumRehberiDal.Add(rehber);
        }

        public void Update(KurulumRehberi rehber)
        {
            rehber.GuncellemeTarihi = DateTime.Now;
            _kurulumRehberiDal.Update(rehber);
        }

        public void Delete(int id)
        {
            var rehber = _kurulumRehberiDal.GetById(id);
            if (rehber != null)
            {
                _kurulumRehberiDal.Delete(rehber);
            }
        }

        public void SaveChanges()
        {
            _kurulumRehberiDal.SaveChanges();
        }
    }
}

