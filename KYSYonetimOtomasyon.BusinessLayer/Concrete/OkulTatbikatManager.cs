using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulTatbikatManager : IOkulTatbikatService
    {
        private readonly IOkulTatbikatDal _tatbikatDal;

        public OkulTatbikatManager(IOkulTatbikatDal tatbikatDal)
        {
            _tatbikatDal = tatbikatDal;
        }

        public void AddOrUpdate(OkulTatbikat tatbikat, List<OkulTatbikatDetay> detaylar)
        {
            var mevcut = _tatbikatDal.GetByOkulIdWithDetaylar(tatbikat.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = tatbikat.Hazirlayan;
                mevcut.Onaylayan = tatbikat.Onaylayan;
                mevcut.Durum = tatbikat.Durum;
                _tatbikatDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulTatbikatId = mevcut.OkulTatbikatId;
                _tatbikatDal.SyncDetaylar(mevcut.OkulTatbikatId, detaylar);
            }
            else
            {
                _tatbikatDal.Add(tatbikat);
                _tatbikatDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulTatbikatId = tatbikat.OkulTatbikatId;
                _tatbikatDal.SyncDetaylar(tatbikat.OkulTatbikatId, detaylar);
            }
        }

        public OkulTatbikat? GetByOkulIdWithDetaylar(int okulId)
        {
            return _tatbikatDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

