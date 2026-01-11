using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulUygunsuzlukManager : IOkulUygunsuzlukService
    {
        private readonly IOkulUygunsuzlukDal _uygunsuzlukDal;
        private readonly Context _context;

        public OkulUygunsuzlukManager(IOkulUygunsuzlukDal uygunsuzlukDal, Context context)
        {
            _uygunsuzlukDal = uygunsuzlukDal;
            _context = context;
        }

        public void AddOrUpdate(OkulUygunsuzluk uygunsuzluk, List<OkulUygunsuzlukDetay> detaylar)
        {
            var mevcut = _uygunsuzlukDal.GetByOkulIdWithDetaylar(uygunsuzluk.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulUygunsuzlukDetaylari.RemoveRange(mevcut.OkulUygunsuzlukDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = uygunsuzluk.Hazirlayan;
                mevcut.Onaylayan = uygunsuzluk.Onaylayan;
                mevcut.Durum = uygunsuzluk.Durum;
                _uygunsuzlukDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulUygunsuzlukId = mevcut.OkulUygunsuzlukId;
                    _context.OkulUygunsuzlukDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _uygunsuzlukDal.Add(uygunsuzluk);
                _uygunsuzlukDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulUygunsuzlukId = uygunsuzluk.OkulUygunsuzlukId;
                    _context.OkulUygunsuzlukDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulUygunsuzluk? GetByOkulIdWithDetaylar(int okulId)
        {
            return _uygunsuzlukDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

