using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulEkipmanEnvanteriManager : IOkulEkipmanEnvanteriService
    {
        private readonly IOkulEkipmanEnvanteriDal _envanterDal;
        private readonly Context _context;

        public OkulEkipmanEnvanteriManager(IOkulEkipmanEnvanteriDal envanterDal, Context context)
        {
            _envanterDal = envanterDal;
            _context = context;
        }

        public void AddOrUpdate(OkulEkipmanEnvanteri envanter, List<OkulEkipmanEnvanteriDetay> detaylar)
        {
            var mevcut = _envanterDal.GetByOkulIdWithDetaylar(envanter.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulEkipmanEnvanteriDetaylari.RemoveRange(mevcut.OkulEkipmanEnvanteriDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = envanter.Hazirlayan;
                mevcut.Onaylayan = envanter.Onaylayan;
                mevcut.Durum = envanter.Durum;
                _envanterDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulEkipmanEnvanteriId = mevcut.OkulEkipmanEnvanteriId;
                    _context.OkulEkipmanEnvanteriDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _envanterDal.Add(envanter);
                _envanterDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulEkipmanEnvanteriId = envanter.OkulEkipmanEnvanteriId;
                    _context.OkulEkipmanEnvanteriDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulEkipmanEnvanteri? GetByOkulIdWithDetaylar(int okulId)
        {
            return _envanterDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

