using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulManager : IOkulService
    {
        private readonly IOkulDal _okulDal;

        public OkulManager(IOkulDal okulDal)
        {
            _okulDal = okulDal;
        }

        public void Add(Okul okul)
        {
            _okulDal.Add(okul);
            _okulDal.SaveChanges();
        }

        public void Delete(Okul okul)
        {
            _okulDal.Delete(okul);
            _okulDal.SaveChanges();
        }

        public void Update(Okul okul)
        {
            _okulDal.Update(okul);
            _okulDal.SaveChanges();
        }

        public Okul? GetById(int id)
        {
            return _okulDal.GetById(id);
        }

        public List<Okul> GetAll()
        {
            return _okulDal.GetAll();
        }

        public List<Okul> GetAllWithIlce()
        {
            return _okulDal.GetAllWithIlce();
        }

        public Okul? GetByIdWithIlce(int id)
        {
            return _okulDal.GetByIdWithIlce(id);
        }
    }
}

