using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OlusturulanDokumanManager : IOlusturulanDokumanService
    {
        private readonly IOlusturulanDokumanDal _dokumanDal;

        public OlusturulanDokumanManager(IOlusturulanDokumanDal dokumanDal)
        {
            _dokumanDal = dokumanDal;
        }

        public void Add(OlusturulanDokuman dokuman)
        {
            _dokumanDal.Add(dokuman);
            _dokumanDal.SaveChanges();
        }

        public void Delete(OlusturulanDokuman dokuman)
        {
            _dokumanDal.Delete(dokuman);
            _dokumanDal.SaveChanges();
        }

        public void Update(OlusturulanDokuman dokuman)
        {
            _dokumanDal.Update(dokuman);
            _dokumanDal.SaveChanges();
        }

        public OlusturulanDokuman? GetById(int id)
        {
            return _dokumanDal.GetById(id);
        }

        public List<OlusturulanDokuman> GetAll()
        {
            return _dokumanDal.GetAll();
        }
    }
}

