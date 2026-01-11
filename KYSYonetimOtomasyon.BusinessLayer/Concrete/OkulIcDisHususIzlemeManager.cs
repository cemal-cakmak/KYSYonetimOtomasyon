using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIcDisHususIzlemeManager : IOkulIcDisHususIzlemeService
    {
        private readonly IOkulIcDisHususIzlemeDal _izlemeDal;
        private readonly Context _context;

        public OkulIcDisHususIzlemeManager(IOkulIcDisHususIzlemeDal izlemeDal, Context context)
        {
            _izlemeDal = izlemeDal;
            _context = context;
        }

        public void AddOrUpdate(OkulIcDisHususIzleme izleme, List<OkulIcDisHususIzlemeDetay> detaylar)
        {
            var mevcut = _izlemeDal.GetByOkulIdWithDetaylar(izleme.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulIcDisHususIzlemeDetaylari.RemoveRange(mevcut.OkulIcDisHususIzlemeDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                _izlemeDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulIcDisHususIzlemeId = mevcut.OkulIcDisHususIzlemeId;
                    _context.OkulIcDisHususIzlemeDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _izlemeDal.Add(izleme);
                _izlemeDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulIcDisHususIzlemeId = izleme.OkulIcDisHususIzlemeId;
                    _context.OkulIcDisHususIzlemeDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulIcDisHususIzleme? GetByOkulIdWithDetaylar(int okulId)
        {
            return _izlemeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

