using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulEgitimIhtiyacManager : IOkulEgitimIhtiyacService
    {
        private readonly IOkulEgitimIhtiyacDal _egitimIhtiyacDal;

        public OkulEgitimIhtiyacManager(IOkulEgitimIhtiyacDal egitimIhtiyacDal)
        {
            _egitimIhtiyacDal = egitimIhtiyacDal;
        }

        public void AddOrUpdate(OkulEgitimIhtiyac egitimIhtiyac, List<OkulEgitimIhtiyacDetay> detaylar)
        {
            var mevcut = _egitimIhtiyacDal.GetByOkulIdWithDetaylar(egitimIhtiyac.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = egitimIhtiyac.Hazirlayan;
                mevcut.Onaylayan = egitimIhtiyac.Onaylayan;
                mevcut.Durum = egitimIhtiyac.Durum;
                _egitimIhtiyacDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulEgitimIhtiyacId = mevcut.OkulEgitimIhtiyacId;
                _egitimIhtiyacDal.SyncDetaylar(mevcut.OkulEgitimIhtiyacId, detaylar);
            }
            else
            {
                _egitimIhtiyacDal.Add(egitimIhtiyac);
                _egitimIhtiyacDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulEgitimIhtiyacId = egitimIhtiyac.OkulEgitimIhtiyacId;
                _egitimIhtiyacDal.SyncDetaylar(egitimIhtiyac.OkulEgitimIhtiyacId, detaylar);
            }
        }

        public OkulEgitimIhtiyac? GetByOkulIdWithDetaylar(int okulId)
        {
            return _egitimIhtiyacDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

