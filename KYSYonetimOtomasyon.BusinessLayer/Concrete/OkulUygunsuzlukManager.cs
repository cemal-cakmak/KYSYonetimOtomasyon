using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulUygunsuzlukManager : IOkulUygunsuzlukService
    {
        private readonly IOkulUygunsuzlukDal _uygunsuzlukDal;

        public OkulUygunsuzlukManager(IOkulUygunsuzlukDal uygunsuzlukDal)
        {
            _uygunsuzlukDal = uygunsuzlukDal;
        }

        public void AddOrUpdate(OkulUygunsuzluk uygunsuzluk, List<OkulUygunsuzlukDetay> detaylar)
        {
            var mevcut = _uygunsuzlukDal.GetByOkulIdWithDetaylar(uygunsuzluk.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = uygunsuzluk.Hazirlayan;
                mevcut.Onaylayan = uygunsuzluk.Onaylayan;
                mevcut.Durum = uygunsuzluk.Durum;
                _uygunsuzlukDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulUygunsuzlukId = mevcut.OkulUygunsuzlukId;
                _uygunsuzlukDal.SyncDetaylar(mevcut.OkulUygunsuzlukId, detaylar);
            }
            else
            {
                _uygunsuzlukDal.Add(uygunsuzluk);
                _uygunsuzlukDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulUygunsuzlukId = uygunsuzluk.OkulUygunsuzlukId;
                _uygunsuzlukDal.SyncDetaylar(uygunsuzluk.OkulUygunsuzlukId, detaylar);
            }
        }

        public OkulUygunsuzluk? GetByOkulIdWithDetaylar(int okulId)
        {
            return _uygunsuzlukDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

