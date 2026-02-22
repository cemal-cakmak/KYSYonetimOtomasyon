using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulEkipmanEnvanteriManager : IOkulEkipmanEnvanteriService
    {
        private readonly IOkulEkipmanEnvanteriDal _envanterDal;

        public OkulEkipmanEnvanteriManager(IOkulEkipmanEnvanteriDal envanterDal)
        {
            _envanterDal = envanterDal;
        }

        public void AddOrUpdate(OkulEkipmanEnvanteri envanter, List<OkulEkipmanEnvanteriDetay> detaylar)
        {
            var mevcut = _envanterDal.GetByOkulIdWithDetaylar(envanter.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = envanter.Hazirlayan;
                mevcut.Onaylayan = envanter.Onaylayan;
                mevcut.Durum = envanter.Durum;
                _envanterDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulEkipmanEnvanteriId = mevcut.OkulEkipmanEnvanteriId;
                _envanterDal.SyncDetaylar(mevcut.OkulEkipmanEnvanteriId, detaylar);
            }
            else
            {
                _envanterDal.Add(envanter);
                _envanterDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulEkipmanEnvanteriId = envanter.OkulEkipmanEnvanteriId;
                _envanterDal.SyncDetaylar(envanter.OkulEkipmanEnvanteriId, detaylar);
            }
        }

        public OkulEkipmanEnvanteri? GetByOkulIdWithDetaylar(int okulId)
        {
            return _envanterDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

