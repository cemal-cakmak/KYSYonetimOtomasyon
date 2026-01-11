using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class IlceManager : IIlceService
    {
        private readonly IIlceDal _ilceDal;

        public IlceManager(IIlceDal ilceDal)
        {
            _ilceDal = ilceDal;
        }

        public void Add(Ilce ilce)
        {
            _ilceDal.Add(ilce);
            _ilceDal.SaveChanges();
        }

        public void Delete(Ilce ilce)
        {
            _ilceDal.Delete(ilce);
            _ilceDal.SaveChanges();
        }

        public void Update(Ilce ilce)
        {
            _ilceDal.Update(ilce);
            _ilceDal.SaveChanges();
        }

        public Ilce? GetById(int id)
        {
            return _ilceDal.GetById(id);
        }

        public List<Ilce> GetAll()
        {
            return _ilceDal.GetAll();
        }

        public List<Ilce> GetAllWithOkullar()
        {
            return _ilceDal.GetAllWithOkullar();
        }
    }
}

