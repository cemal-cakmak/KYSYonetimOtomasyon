using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulDokumanKayitListesiManager : IOkulDokumanKayitListesiService
    {
        private readonly IOkulDokumanKayitListesiDal _listeDal;
        private readonly Context _context;

        public OkulDokumanKayitListesiManager(IOkulDokumanKayitListesiDal listeDal, Context context)
        {
            _listeDal = listeDal;
            _context = context;
        }

        public void AddOrUpdate(OkulDokumanKayitListesi liste, List<OkulDokumanKayitListesiDetay> detaylar)
        {
            var mevcut = _listeDal.GetByOkulIdWithDetaylar(liste.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulDokumanKayitListesiDetaylari.RemoveRange(mevcut.OkulDokumanKayitListesiDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = liste.Hazirlayan;
                mevcut.Onaylayan = liste.Onaylayan;
                mevcut.Durum = liste.Durum;
                _listeDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulDokumanKayitListesiId = mevcut.OkulDokumanKayitListesiId;
                    _context.OkulDokumanKayitListesiDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _listeDal.Add(liste);
                _listeDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulDokumanKayitListesiId = liste.OkulDokumanKayitListesiId;
                    _context.OkulDokumanKayitListesiDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulDokumanKayitListesi? GetByOkulIdWithDetaylar(int okulId)
        {
            return _listeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

