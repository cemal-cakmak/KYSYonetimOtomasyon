using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulEgitimIhtiyacManager : IOkulEgitimIhtiyacService
    {
        private readonly IOkulEgitimIhtiyacDal _egitimIhtiyacDal;
        private readonly Context _context;

        public OkulEgitimIhtiyacManager(IOkulEgitimIhtiyacDal egitimIhtiyacDal, Context context)
        {
            _egitimIhtiyacDal = egitimIhtiyacDal;
            _context = context;
        }

        public void AddOrUpdate(OkulEgitimIhtiyac egitimIhtiyac, List<OkulEgitimIhtiyacDetay> detaylar)
        {
            var mevcut = _egitimIhtiyacDal.GetByOkulIdWithDetaylar(egitimIhtiyac.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulEgitimIhtiyacDetaylari.RemoveRange(mevcut.OkulEgitimIhtiyacDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = egitimIhtiyac.Hazirlayan;
                mevcut.Onaylayan = egitimIhtiyac.Onaylayan;
                mevcut.Durum = egitimIhtiyac.Durum;
                _egitimIhtiyacDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulEgitimIhtiyacId = mevcut.OkulEgitimIhtiyacId;
                    _context.OkulEgitimIhtiyacDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _egitimIhtiyacDal.Add(egitimIhtiyac);
                _egitimIhtiyacDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulEgitimIhtiyacId = egitimIhtiyac.OkulEgitimIhtiyacId;
                    _context.OkulEgitimIhtiyacDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulEgitimIhtiyac? GetByOkulIdWithDetaylar(int okulId)
        {
            return _egitimIhtiyacDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

