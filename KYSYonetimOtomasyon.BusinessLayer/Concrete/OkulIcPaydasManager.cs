using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIcPaydasManager : IOkulIcPaydasService
    {
        private readonly IOkulIcPaydasDal _icPaydasDal;

        public OkulIcPaydasManager(IOkulIcPaydasDal icPaydasDal)
        {
            _icPaydasDal = icPaydasDal;
        }

        public void AddOrUpdate(OkulIcPaydas icPaydas, List<OkulIcPaydasDetay> detaylar)
        {
            var mevcut = _icPaydasDal.GetByOkulIdWithDetaylar(icPaydas.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                _icPaydasDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulIcPaydasId = mevcut.OkulIcPaydasId;
                _icPaydasDal.SyncDetaylar(mevcut.OkulIcPaydasId, detaylar);
            }
            else
            {
                _icPaydasDal.Add(icPaydas);
                _icPaydasDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulIcPaydasId = icPaydas.OkulIcPaydasId;
                _icPaydasDal.SyncDetaylar(icPaydas.OkulIcPaydasId, detaylar);
            }
        }

        public OkulIcPaydas? GetByOkulIdWithDetaylar(int okulId)
        {
            return _icPaydasDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

