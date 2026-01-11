using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class IcTetkikBelgesiManager : IIcTetkikBelgesiService
    {
        private readonly IIcTetkikBelgesiDal _belgeDal;

        public IcTetkikBelgesiManager(IIcTetkikBelgesiDal belgeDal)
        {
            _belgeDal = belgeDal;
        }

        public void Add(IcTetkikBelgesi belge)
        {
            belge.OlusturmaTarihi = DateTime.Now;
            _belgeDal.Add(belge);
            _belgeDal.SaveChanges();
        }

        public void Update(IcTetkikBelgesi belge)
        {
            _belgeDal.Update(belge);
            _belgeDal.SaveChanges();
        }

        public void Delete(IcTetkikBelgesi belge)
        {
            _belgeDal.Delete(belge);
            _belgeDal.SaveChanges();
        }

        public IcTetkikBelgesi? GetById(int id)
        {
            return _belgeDal.GetById(id);
        }

        public List<IcTetkikBelgesi> GetAll()
        {
            return _belgeDal.GetAll();
        }

        public List<IcTetkikBelgesi> GetActiveBelgeler()
        {
            return _belgeDal.GetByFilter(b => b.AktifMi).OrderBy(b => b.SiraNo).ToList();
        }
    }
}

