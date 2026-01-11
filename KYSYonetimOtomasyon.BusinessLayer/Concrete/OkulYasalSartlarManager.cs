using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulYasalSartlarManager : IOkulYasalSartlarService
    {
        private readonly IOkulYasalSartlarDal _yasalSartlarDal;
        private readonly Context _context;

        public OkulYasalSartlarManager(IOkulYasalSartlarDal yasalSartlarDal, Context context)
        {
            _yasalSartlarDal = yasalSartlarDal;
            _context = context;
        }

        public void AddOrUpdate(OkulYasalSartlar yasalSartlar, List<OkulYasalSartlarDetay> detaylar)
        {
            var mevcut = _yasalSartlarDal.GetByOkulIdWithDetaylar(yasalSartlar.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulYasalSartlarDetaylari.RemoveRange(mevcut.OkulYasalSartlarDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                _yasalSartlarDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulYasalSartlarId = mevcut.OkulYasalSartlarId;
                    _context.OkulYasalSartlarDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _yasalSartlarDal.Add(yasalSartlar);
                _yasalSartlarDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulYasalSartlarId = yasalSartlar.OkulYasalSartlarId;
                    _context.OkulYasalSartlarDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulYasalSartlar? GetByOkulIdWithDetaylar(int okulId)
        {
            return _yasalSartlarDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

