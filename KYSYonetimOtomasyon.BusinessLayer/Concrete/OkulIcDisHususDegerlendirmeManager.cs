using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIcDisHususDegerlendirmeManager : IOkulIcDisHususDegerlendirmeService
    {
        private readonly IOkulIcDisHususDegerlendirmeDal _degerlendirmeDal;
        private readonly Context _context;

        public OkulIcDisHususDegerlendirmeManager(IOkulIcDisHususDegerlendirmeDal degerlendirmeDal, Context context)
        {
            _degerlendirmeDal = degerlendirmeDal;
            _context = context;
        }

        public void AddOrUpdate(OkulIcDisHususDegerlendirme degerlendirme, List<OkulIcDisHususDegerlendirmeDetay> detaylar)
        {
            var mevcut = _degerlendirmeDal.GetByOkulIdWithDetaylar(degerlendirme.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulIcDisHususDegerlendirmeDetaylari.RemoveRange(mevcut.OkulIcDisHususDegerlendirmeDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                _degerlendirmeDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulIcDisHususDegerlendirmeId = mevcut.OkulIcDisHususDegerlendirmeId;
                    _context.OkulIcDisHususDegerlendirmeDetaylari.Add(detay);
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
                    detay.OkulIcDisHususDegerlendirmeId = degerlendirme.OkulIcDisHususDegerlendirmeId;
                    _context.OkulIcDisHususDegerlendirmeDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulIcDisHususDegerlendirme? GetByOkulIdWithDetaylar(int okulId)
        {
            return _degerlendirmeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

