using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIcPaydasManager : IOkulIcPaydasService
    {
        private readonly IOkulIcPaydasDal _icPaydasDal;
        private readonly Context _context;

        public OkulIcPaydasManager(IOkulIcPaydasDal icPaydasDal, Context context)
        {
            _icPaydasDal = icPaydasDal;
            _context = context;
        }

        public void AddOrUpdate(OkulIcPaydas icPaydas, List<OkulIcPaydasDetay> detaylar)
        {
            var mevcut = _icPaydasDal.GetByOkulIdWithDetaylar(icPaydas.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulIcPaydasDetaylari.RemoveRange(mevcut.OkulIcPaydasDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                _icPaydasDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulIcPaydasId = mevcut.OkulIcPaydasId;
                    _context.OkulIcPaydasDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _icPaydasDal.Add(icPaydas);
                _icPaydasDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulIcPaydasId = icPaydas.OkulIcPaydasId;
                    _context.OkulIcPaydasDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulIcPaydas? GetByOkulIdWithDetaylar(int okulId)
        {
            return _icPaydasDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

