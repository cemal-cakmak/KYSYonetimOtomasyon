using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIletisimManager : IOkulIletisimService
    {
        private readonly IOkulIletisimDal _iletisimDal;
        private readonly Context _context;

        public OkulIletisimManager(IOkulIletisimDal iletisimDal, Context context)
        {
            _iletisimDal = iletisimDal;
            _context = context;
        }

        public void AddOrUpdate(OkulIletisim iletisim, List<OkulIletisimDetay> detaylar)
        {
            var mevcut = _iletisimDal.GetByOkulIdWithDetaylar(iletisim.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulIletisimDetaylari.RemoveRange(mevcut.OkulIletisimDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = iletisim.Hazirlayan;
                mevcut.Onaylayan = iletisim.Onaylayan;
                mevcut.Durum = iletisim.Durum;
                _iletisimDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulIletisimId = mevcut.OkulIletisimId;
                    _context.OkulIletisimDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _iletisimDal.Add(iletisim);
                _iletisimDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulIletisimId = iletisim.OkulIletisimId;
                    _context.OkulIletisimDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulIletisim? GetByOkulIdWithDetaylar(int okulId)
        {
            return _iletisimDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

