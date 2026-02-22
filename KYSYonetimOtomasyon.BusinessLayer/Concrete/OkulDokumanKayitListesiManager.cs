using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulDokumanKayitListesiManager : IOkulDokumanKayitListesiService
    {
        private readonly IOkulDokumanKayitListesiDal _listeDal;

        public OkulDokumanKayitListesiManager(IOkulDokumanKayitListesiDal listeDal)
        {
            _listeDal = listeDal;
        }

        public void AddOrUpdate(OkulDokumanKayitListesi liste, List<OkulDokumanKayitListesiDetay> detaylar)
        {
            var mevcut = _listeDal.GetByOkulIdWithDetaylar(liste.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = liste.Hazirlayan;
                mevcut.Onaylayan = liste.Onaylayan;
                mevcut.Durum = liste.Durum;
                _listeDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulDokumanKayitListesiId = mevcut.OkulDokumanKayitListesiId;
                _listeDal.SyncDetaylar(mevcut.OkulDokumanKayitListesiId, detaylar);
            }
            else
            {
                _listeDal.Add(liste);
                _listeDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulDokumanKayitListesiId = liste.OkulDokumanKayitListesiId;
                _listeDal.SyncDetaylar(liste.OkulDokumanKayitListesiId, detaylar);
            }
        }

        public OkulDokumanKayitListesi? GetByOkulIdWithDetaylar(int okulId)
        {
            return _listeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

