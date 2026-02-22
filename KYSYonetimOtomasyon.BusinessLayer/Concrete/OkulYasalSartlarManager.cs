using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulYasalSartlarManager : IOkulYasalSartlarService
    {
        private readonly IOkulYasalSartlarDal _yasalSartlarDal;

        public OkulYasalSartlarManager(IOkulYasalSartlarDal yasalSartlarDal)
        {
            _yasalSartlarDal = yasalSartlarDal;
        }

        public void AddOrUpdate(OkulYasalSartlar yasalSartlar, List<OkulYasalSartlarDetay> detaylar)
        {
            var mevcut = _yasalSartlarDal.GetByOkulIdWithDetaylar(yasalSartlar.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                _yasalSartlarDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulYasalSartlarId = mevcut.OkulYasalSartlarId;
                _yasalSartlarDal.SyncDetaylar(mevcut.OkulYasalSartlarId, detaylar);
            }
            else
            {
                _yasalSartlarDal.Add(yasalSartlar);
                _yasalSartlarDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulYasalSartlarId = yasalSartlar.OkulYasalSartlarId;
                _yasalSartlarDal.SyncDetaylar(yasalSartlar.OkulYasalSartlarId, detaylar);
            }
        }

        public OkulYasalSartlar? GetByOkulIdWithDetaylar(int okulId)
        {
            return _yasalSartlarDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

