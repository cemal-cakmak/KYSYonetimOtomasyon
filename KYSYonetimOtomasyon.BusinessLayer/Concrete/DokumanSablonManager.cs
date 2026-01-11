using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class DokumanSablonManager : IDokumanSablonService
    {
        private readonly IDokumanSablonDal _sablonDal;

        public DokumanSablonManager(IDokumanSablonDal sablonDal)
        {
            _sablonDal = sablonDal;
        }

        public void Add(DokumanSablon sablon)
        {
            sablon.OlusturmaTarihi = DateTime.Now;
            _sablonDal.Add(sablon);
            _sablonDal.SaveChanges();
        }

        public void Delete(DokumanSablon sablon)
        {
            sablon.SilindiMi = true;
            sablon.GuncellemeTarihi = DateTime.Now;
            _sablonDal.Update(sablon);
            _sablonDal.SaveChanges();
        }

        public void Update(DokumanSablon sablon)
        {
            sablon.GuncellemeTarihi = DateTime.Now;
            _sablonDal.Update(sablon);
            _sablonDal.SaveChanges();
        }

        public DokumanSablon? GetById(int id)
        {
            return _sablonDal.GetById(id);
        }

        public DokumanSablon? GetByIdWithRelations(int id)
        {
            return _sablonDal.GetByIdWithRelations(id);
        }

        public List<DokumanSablon> GetAll()
        {
            return _sablonDal.GetAll();
        }

        public List<DokumanSablon> GetAllWithRelations()
        {
            return _sablonDal.GetAllWithRelations();
        }

        public List<DokumanSablon> GetByDokumanTipiId(int dokumanTipiId)
        {
            return _sablonDal.GetByDokumanTipiId(dokumanTipiId);
        }

        public List<DokumanSablon> GetAllActive()
        {
            return _sablonDal.GetAllActive();
        }

        public DokumanSablon? GetActiveByDokumanTipiId(int dokumanTipiId)
        {
            return _sablonDal.GetActiveByDokumanTipiId(dokumanTipiId);
        }

        public List<DokumanSablon> GetByOkulId(int okulId)
        {
            return _sablonDal.GetByOkulId(okulId);
        }

        public List<DokumanSablon> GetByOkulIdWithRelations(int okulId)
        {
            return _sablonDal.GetByOkulIdWithRelations(okulId);
        }

        public List<DokumanSablon> GetGlobalSablonlar()
        {
            return _sablonDal.GetGlobalSablonlar();
        }

        public List<DokumanSablon> GetByOkulIdAndDokumanTipiId(int okulId, int dokumanTipiId)
        {
            return _sablonDal.GetByOkulIdAndDokumanTipiId(okulId, dokumanTipiId);
        }

        public void SetSablonOkullar(int sablonId, List<int> okulIds)
        {
            _sablonDal.SetSablonOkullar(sablonId, okulIds);
        }

        public List<int> GetSablonOkulIds(int sablonId)
        {
            return _sablonDal.GetSablonOkulIds(sablonId);
        }
    }
}

