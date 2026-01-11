using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class SablonManager : ISablonService
    {
        private readonly ISablonDal _sablonDal;

        public SablonManager(ISablonDal sablonDal)
        {
            _sablonDal = sablonDal;
        }

        public void Add(Sablon sablon)
        {
            _sablonDal.Add(sablon);
            _sablonDal.SaveChanges();
        }

        public void Delete(Sablon sablon)
        {
            _sablonDal.Delete(sablon);
            _sablonDal.SaveChanges();
        }

        public void Update(Sablon sablon)
        {
            _sablonDal.Update(sablon);
            _sablonDal.SaveChanges();
        }

        public Sablon? GetById(int id)
        {
            return _sablonDal.GetById(id);
        }

        public List<Sablon> GetAll()
        {
            return _sablonDal.GetAll();
        }
    }
}

