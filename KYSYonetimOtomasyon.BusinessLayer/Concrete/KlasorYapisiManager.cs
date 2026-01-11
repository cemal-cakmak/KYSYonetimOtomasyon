using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class KlasorYapisiManager : IKlasorYapisiService
    {
        private readonly IKlasorYapisiDal _klasorYapisiDal;

        public KlasorYapisiManager(IKlasorYapisiDal klasorYapisiDal)
        {
            _klasorYapisiDal = klasorYapisiDal;
        }

        public void Add(KlasorYapisi klasorYapisi)
        {
            _klasorYapisiDal.Add(klasorYapisi);
            _klasorYapisiDal.SaveChanges();
        }

        public void Delete(KlasorYapisi klasorYapisi)
        {
            _klasorYapisiDal.Delete(klasorYapisi);
            _klasorYapisiDal.SaveChanges();
        }

        public void Update(KlasorYapisi klasorYapisi)
        {
            _klasorYapisiDal.Update(klasorYapisi);
            _klasorYapisiDal.SaveChanges();
        }

        public KlasorYapisi? GetById(int id)
        {
            return _klasorYapisiDal.GetById(id);
        }

        public List<KlasorYapisi> GetAll()
        {
            return _klasorYapisiDal.GetAll();
        }
    }
}

