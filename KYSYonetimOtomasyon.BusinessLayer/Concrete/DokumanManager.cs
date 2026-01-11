using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class DokumanManager : IDokumanService
    {
        private readonly IDokumanDal _dokumanDal;

        public DokumanManager(IDokumanDal dokumanDal)
        {
            _dokumanDal = dokumanDal;
        }

        public void Add(Dokuman dokuman)
        {
            dokuman.OlusturmaTarihi = DateTime.Now;
            _dokumanDal.Add(dokuman);
            _dokumanDal.SaveChanges();
        }

        public void Delete(Dokuman dokuman)
        {
            dokuman.SilindiMi = true;
            dokuman.GuncellemeTarihi = DateTime.Now;
            _dokumanDal.Update(dokuman);
            _dokumanDal.SaveChanges();
        }

        public void Update(Dokuman dokuman)
        {
            dokuman.GuncellemeTarihi = DateTime.Now;
            _dokumanDal.Update(dokuman);
            _dokumanDal.SaveChanges();
        }

        public Dokuman? GetById(int id)
        {
            return _dokumanDal.GetById(id);
        }

        public Dokuman? GetByIdWithRelations(int id)
        {
            return _dokumanDal.GetByIdWithRelations(id);
        }

        public List<Dokuman> GetAll()
        {
            return _dokumanDal.GetAll();
        }

        public List<Dokuman> GetByOkulId(int okulId)
        {
            return _dokumanDal.GetByOkulId(okulId);
        }

        public List<Dokuman> GetAllWithRelations()
        {
            return _dokumanDal.GetAllWithRelations();
        }
    }
}

