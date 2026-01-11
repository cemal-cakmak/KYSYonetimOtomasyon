using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class BasvuruManager : IBasvuruService
    {
        private readonly IBasvuruDal _basvuruDal;

        public BasvuruManager(IBasvuruDal basvuruDal)
        {
            _basvuruDal = basvuruDal;
        }

        public void Add(Basvuru basvuru)
        {
            _basvuruDal.Add(basvuru);
            _basvuruDal.SaveChanges();
        }

        public void Delete(Basvuru basvuru)
        {
            _basvuruDal.Delete(basvuru);
            _basvuruDal.SaveChanges();
        }

        public void Update(Basvuru basvuru)
        {
            _basvuruDal.Update(basvuru);
            _basvuruDal.SaveChanges();
        }

        public Basvuru? GetById(int id)
        {
            return _basvuruDal.GetById(id);
        }

        public List<Basvuru> GetAll()
        {
            return _basvuruDal.GetAll();
        }
    }
}

