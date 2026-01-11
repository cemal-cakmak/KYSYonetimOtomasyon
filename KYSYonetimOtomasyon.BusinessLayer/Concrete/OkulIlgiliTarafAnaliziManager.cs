using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIlgiliTarafAnaliziManager : IOkulIlgiliTarafAnaliziService
    {
        private readonly IOkulIlgiliTarafAnaliziDal _analizDal;
        private readonly Context _context;

        public OkulIlgiliTarafAnaliziManager(IOkulIlgiliTarafAnaliziDal analizDal, Context context)
        {
            _analizDal = analizDal;
            _context = context;
        }

        public void AddOrUpdate(OkulIlgiliTarafAnalizi analiz, List<OkulIlgiliTarafAnaliziDetay> detaylar)
        {
            var mevcut = _analizDal.GetByOkulIdWithDetaylar(analiz.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulIlgiliTarafAnaliziDetaylari.RemoveRange(mevcut.OkulIlgiliTarafAnaliziDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                _analizDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulIlgiliTarafAnaliziId = mevcut.OkulIlgiliTarafAnaliziId;
                    _context.OkulIlgiliTarafAnaliziDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _analizDal.Add(analiz);
                _analizDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulIlgiliTarafAnaliziId = analiz.OkulIlgiliTarafAnaliziId;
                    _context.OkulIlgiliTarafAnaliziDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulIlgiliTarafAnalizi? GetByOkulIdWithDetaylar(int okulId)
        {
            return _analizDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

