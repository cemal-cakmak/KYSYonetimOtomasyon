using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulDegisiklikDegerlendirmeManager : IOkulDegisiklikDegerlendirmeService
    {
        private readonly IOkulDegisiklikDegerlendirmeDal _degerlendirmeDal;
        private readonly Context _context;

        public OkulDegisiklikDegerlendirmeManager(IOkulDegisiklikDegerlendirmeDal degerlendirmeDal, Context context)
        {
            _degerlendirmeDal = degerlendirmeDal;
            _context = context;
        }

        public void AddOrUpdate(OkulDegisiklikDegerlendirme degerlendirme, List<OkulDegisiklikDegerlendirmeDetay> detaylar)
        {
            var mevcut = _degerlendirmeDal.GetByOkulIdWithDetaylar(degerlendirme.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulDegisiklikDegerlendirmeDetaylari.RemoveRange(mevcut.OkulDegisiklikDegerlendirmeDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = degerlendirme.Hazirlayan;
                mevcut.Onaylayan = degerlendirme.Onaylayan;
                mevcut.Durum = degerlendirme.Durum;
                _degerlendirmeDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulDegisiklikDegerlendirmeId = mevcut.OkulDegisiklikDegerlendirmeId;
                    _context.OkulDegisiklikDegerlendirmeDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _degerlendirmeDal.Add(degerlendirme);
                _degerlendirmeDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulDegisiklikDegerlendirmeId = degerlendirme.OkulDegisiklikDegerlendirmeId;
                    _context.OkulDegisiklikDegerlendirmeDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulDegisiklikDegerlendirme? GetByOkulIdWithDetaylar(int okulId)
        {
            return _degerlendirmeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

