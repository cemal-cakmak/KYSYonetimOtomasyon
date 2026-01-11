using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulDisPaydasManager : IOkulDisPaydasService
    {
        private readonly IOkulDisPaydasDal _disPaydasDal;
        private readonly Context _context;

        public OkulDisPaydasManager(IOkulDisPaydasDal disPaydasDal, Context context)
        {
            _disPaydasDal = disPaydasDal;
            _context = context;
        }

        public void AddOrUpdate(OkulDisPaydas disPaydas, List<OkulDisPaydasDetay> detaylar)
        {
            var mevcut = _disPaydasDal.GetByOkulIdWithDetaylar(disPaydas.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulDisPaydasDetaylari.RemoveRange(mevcut.OkulDisPaydasDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                _disPaydasDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulDisPaydasId = mevcut.OkulDisPaydasId;
                    _context.OkulDisPaydasDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _disPaydasDal.Add(disPaydas);
                _disPaydasDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulDisPaydasId = disPaydas.OkulDisPaydasId;
                    _context.OkulDisPaydasDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulDisPaydas? GetByOkulIdWithDetaylar(int okulId)
        {
            return _disPaydasDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

