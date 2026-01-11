using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulKaynakPlanlamaManager : IOkulKaynakPlanlamaService
    {
        private readonly IOkulKaynakPlanlamaDal _planlamaDal;
        private readonly Context _context;

        public OkulKaynakPlanlamaManager(IOkulKaynakPlanlamaDal planlamaDal, Context context)
        {
            _planlamaDal = planlamaDal;
            _context = context;
        }

        public void AddOrUpdate(OkulKaynakPlanlama planlama, List<OkulKaynakPlanlamaDetay> detaylar)
        {
            var mevcut = _planlamaDal.GetByOkulIdWithDetaylar(planlama.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulKaynakPlanlamaDetaylari.RemoveRange(mevcut.OkulKaynakPlanlamaDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = planlama.Hazirlayan;
                mevcut.Onaylayan = planlama.Onaylayan;
                mevcut.Durum = planlama.Durum;
                _planlamaDal.Update(mevcut);

                // Yeni detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulKaynakPlanlamaId = mevcut.OkulKaynakPlanlamaId;
                    _context.OkulKaynakPlanlamaDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _planlamaDal.Add(planlama);
                _planlamaDal.SaveChanges();

                // Detayları ekle
                foreach (var detay in detaylar)
                {
                    detay.OkulKaynakPlanlamaId = planlama.OkulKaynakPlanlamaId;
                    _context.OkulKaynakPlanlamaDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulKaynakPlanlama? GetByOkulIdWithDetaylar(int okulId)
        {
            return _planlamaDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

