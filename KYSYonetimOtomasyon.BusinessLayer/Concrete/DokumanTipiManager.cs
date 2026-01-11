using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class DokumanTipiManager : IDokumanTipiService
    {
        private readonly IDokumanTipiDal _dokumanTipiDal;

        public DokumanTipiManager(IDokumanTipiDal dokumanTipiDal)
        {
            _dokumanTipiDal = dokumanTipiDal;
        }

        public void Add(DokumanTipi dokumanTipi)
        {
            dokumanTipi.OlusturmaTarihi = DateTime.Now;
            _dokumanTipiDal.Add(dokumanTipi);
            _dokumanTipiDal.SaveChanges();
        }

        public void Delete(DokumanTipi dokumanTipi)
        {
            _dokumanTipiDal.Delete(dokumanTipi);
            _dokumanTipiDal.SaveChanges();
        }

        public void Update(DokumanTipi dokumanTipi)
        {
            _dokumanTipiDal.Update(dokumanTipi);
            _dokumanTipiDal.SaveChanges();
        }

        public DokumanTipi? GetById(int id)
        {
            return _dokumanTipiDal.GetById(id);
        }

        public List<DokumanTipi> GetAll()
        {
            return _dokumanTipiDal.GetAll();
        }

        public List<DokumanTipi> GetAllActive()
        {
            return _dokumanTipiDal.GetAllActive();
        }
    }
}

