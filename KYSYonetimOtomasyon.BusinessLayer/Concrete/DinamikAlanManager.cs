using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class DinamikAlanManager : IDinamikAlanService
    {
        private readonly IDinamikAlanDal _dinamikAlanDal;

        public DinamikAlanManager(IDinamikAlanDal dinamikAlanDal)
        {
            _dinamikAlanDal = dinamikAlanDal;
        }

        public void Add(DinamikAlan dinamikAlan)
        {
            _dinamikAlanDal.Add(dinamikAlan);
            _dinamikAlanDal.SaveChanges();
        }

        public void Delete(DinamikAlan dinamikAlan)
        {
            _dinamikAlanDal.Delete(dinamikAlan);
            _dinamikAlanDal.SaveChanges();
        }

        public void Update(DinamikAlan dinamikAlan)
        {
            _dinamikAlanDal.Update(dinamikAlan);
            _dinamikAlanDal.SaveChanges();
        }

        public DinamikAlan? GetById(int id)
        {
            return _dinamikAlanDal.GetById(id);
        }

        public List<DinamikAlan> GetAll()
        {
            return _dinamikAlanDal.GetAll();
        }
    }
}

