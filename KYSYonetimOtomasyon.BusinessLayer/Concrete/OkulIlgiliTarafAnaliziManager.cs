using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIlgiliTarafAnaliziManager : IOkulIlgiliTarafAnaliziService
    {
        private readonly IOkulIlgiliTarafAnaliziDal _analizDal;

        public OkulIlgiliTarafAnaliziManager(IOkulIlgiliTarafAnaliziDal analizDal)
        {
            _analizDal = analizDal;
        }

        public void AddOrUpdate(OkulIlgiliTarafAnalizi analiz, List<OkulIlgiliTarafAnaliziDetay> detaylar)
        {
            var mevcut = _analizDal.GetByOkulIdWithDetaylar(analiz.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                _analizDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulIlgiliTarafAnaliziId = mevcut.OkulIlgiliTarafAnaliziId;
                _analizDal.SyncDetaylar(mevcut.OkulIlgiliTarafAnaliziId, detaylar);
            }
            else
            {
                _analizDal.Add(analiz);
                _analizDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulIlgiliTarafAnaliziId = analiz.OkulIlgiliTarafAnaliziId;
                _analizDal.SyncDetaylar(analiz.OkulIlgiliTarafAnaliziId, detaylar);
            }
        }

        public OkulIlgiliTarafAnalizi? GetByOkulIdWithDetaylar(int okulId)
        {
            return _analizDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

