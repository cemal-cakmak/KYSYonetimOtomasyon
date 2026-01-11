using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class DokumanOnayGecmisiManager : IDokumanOnayGecmisiService
    {
        private readonly IDokumanOnayGecmisiDal _onayGecmisiDal;

        public DokumanOnayGecmisiManager(IDokumanOnayGecmisiDal onayGecmisiDal)
        {
            _onayGecmisiDal = onayGecmisiDal;
        }

        public void Add(DokumanOnayGecmisi log)
        {
            _onayGecmisiDal.Add(log);
            _onayGecmisiDal.SaveChanges();
        }

        public void Delete(DokumanOnayGecmisi log)
        {
            _onayGecmisiDal.Delete(log);
            _onayGecmisiDal.SaveChanges();
        }

        public void Update(DokumanOnayGecmisi log)
        {
            _onayGecmisiDal.Update(log);
            _onayGecmisiDal.SaveChanges();
        }

        public DokumanOnayGecmisi? GetById(int id)
        {
            return _onayGecmisiDal.GetById(id);
        }

        public List<DokumanOnayGecmisi> GetAll()
        {
            return _onayGecmisiDal.GetAll();
        }

        public List<DokumanOnayGecmisi> GetByDokumanId(int dokumanId)
        {
            return _onayGecmisiDal.GetByDokumanId(dokumanId);
        }
    }
}

