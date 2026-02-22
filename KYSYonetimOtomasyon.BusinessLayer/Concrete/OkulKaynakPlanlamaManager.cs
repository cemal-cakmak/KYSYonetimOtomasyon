using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulKaynakPlanlamaManager : IOkulKaynakPlanlamaService
    {
        private readonly IOkulKaynakPlanlamaDal _planlamaDal;

        public OkulKaynakPlanlamaManager(IOkulKaynakPlanlamaDal planlamaDal)
        {
            _planlamaDal = planlamaDal;
        }

        public void AddOrUpdate(OkulKaynakPlanlama planlama, List<OkulKaynakPlanlamaDetay> detaylar)
        {
            var mevcut = _planlamaDal.GetByOkulIdWithDetaylar(planlama.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = planlama.Hazirlayan;
                mevcut.Onaylayan = planlama.Onaylayan;
                mevcut.Durum = planlama.Durum;
                _planlamaDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulKaynakPlanlamaId = mevcut.OkulKaynakPlanlamaId;
                _planlamaDal.SyncDetaylar(mevcut.OkulKaynakPlanlamaId, detaylar);
            }
            else
            {
                _planlamaDal.Add(planlama);
                _planlamaDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulKaynakPlanlamaId = planlama.OkulKaynakPlanlamaId;
                _planlamaDal.SyncDetaylar(planlama.OkulKaynakPlanlamaId, detaylar);
            }
        }

        public OkulKaynakPlanlama? GetByOkulIdWithDetaylar(int okulId)
        {
            return _planlamaDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

