using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulDisPaydasManager : IOkulDisPaydasService
    {
        private readonly IOkulDisPaydasDal _disPaydasDal;

        public OkulDisPaydasManager(IOkulDisPaydasDal disPaydasDal)
        {
            _disPaydasDal = disPaydasDal;
        }

        public void AddOrUpdate(OkulDisPaydas disPaydas, List<OkulDisPaydasDetay> detaylar)
        {
            var mevcut = _disPaydasDal.GetByOkulIdWithDetaylar(disPaydas.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                _disPaydasDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulDisPaydasId = mevcut.OkulDisPaydasId;
                _disPaydasDal.SyncDetaylar(mevcut.OkulDisPaydasId, detaylar);
            }
            else
            {
                _disPaydasDal.Add(disPaydas);
                _disPaydasDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulDisPaydasId = disPaydas.OkulDisPaydasId;
                _disPaydasDal.SyncDetaylar(disPaydas.OkulDisPaydasId, detaylar);
            }
        }

        public OkulDisPaydas? GetByOkulIdWithDetaylar(int okulId)
        {
            return _disPaydasDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

