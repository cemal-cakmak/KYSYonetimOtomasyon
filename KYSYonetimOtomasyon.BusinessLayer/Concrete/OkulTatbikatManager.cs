using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulTatbikatManager : IOkulTatbikatService
    {
        private readonly IOkulTatbikatDal _tatbikatDal;
        private readonly Context _context;

        public OkulTatbikatManager(IOkulTatbikatDal tatbikatDal, Context context)
        {
            _tatbikatDal = tatbikatDal;
            _context = context;
        }

        public void AddOrUpdate(OkulTatbikat tatbikat, List<OkulTatbikatDetay> detaylar)
        {
            var mevcut = _tatbikatDal.GetByOkulIdWithDetaylar(tatbikat.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulTatbikatDetaylari.RemoveRange(mevcut.OkulTatbikatDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = tatbikat.Hazirlayan;
                mevcut.Onaylayan = tatbikat.Onaylayan;
                mevcut.Durum = tatbikat.Durum;
                _tatbikatDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulTatbikatId = mevcut.OkulTatbikatId;
                    _context.OkulTatbikatDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _tatbikatDal.Add(tatbikat);
                _tatbikatDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulTatbikatId = tatbikat.OkulTatbikatId;
                    _context.OkulTatbikatDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulTatbikat? GetByOkulIdWithDetaylar(int okulId)
        {
            return _tatbikatDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

