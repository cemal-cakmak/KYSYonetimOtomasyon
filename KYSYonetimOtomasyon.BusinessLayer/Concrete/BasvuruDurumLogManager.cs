using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class BasvuruDurumLogManager : IBasvuruDurumLogService
    {
        private readonly IBasvuruDurumLogDal _logDal;

        public BasvuruDurumLogManager(IBasvuruDurumLogDal logDal)
        {
            _logDal = logDal;
        }

        public void Add(BasvuruDurumLog log)
        {
            _logDal.Add(log);
            _logDal.SaveChanges();
        }

        public void Delete(BasvuruDurumLog log)
        {
            _logDal.Delete(log);
            _logDal.SaveChanges();
        }

        public void Update(BasvuruDurumLog log)
        {
            _logDal.Update(log);
            _logDal.SaveChanges();
        }

        public BasvuruDurumLog? GetById(int id)
        {
            return _logDal.GetById(id);
        }

        public List<BasvuruDurumLog> GetAll()
        {
            return _logDal.GetAll();
        }
    }
}

