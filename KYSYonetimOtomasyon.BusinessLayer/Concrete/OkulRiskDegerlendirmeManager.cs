using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulRiskDegerlendirmeManager : IOkulRiskDegerlendirmeService
    {
        private readonly IOkulRiskDegerlendirmeDal _degerlendirmeDal;

        public OkulRiskDegerlendirmeManager(IOkulRiskDegerlendirmeDal degerlendirmeDal)
        {
            _degerlendirmeDal = degerlendirmeDal;
        }

        public void AddOrUpdate(OkulRiskDegerlendirme degerlendirme, List<OkulRiskDegerlendirmeDetay> detaylar)
        {
            int riskNo = 1;
            foreach (var detay in detaylar.OrderBy(d => d.RiskNo))
            {
                detay.RiskNo = riskNo++;
                detay.RiskPuani = detay.Olasilik * detay.Siddet;
            }
            var mevcut = _degerlendirmeDal.GetByOkulIdWithDetaylar(degerlendirme.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = degerlendirme.Hazirlayan;
                mevcut.Onaylayan = degerlendirme.Onaylayan;
                mevcut.Durum = degerlendirme.Durum;
                _degerlendirmeDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulRiskDegerlendirmeId = mevcut.OkulRiskDegerlendirmeId;
                _degerlendirmeDal.SyncDetaylar(mevcut.OkulRiskDegerlendirmeId, detaylar);
            }
            else
            {
                _degerlendirmeDal.Add(degerlendirme);
                _degerlendirmeDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulRiskDegerlendirmeId = degerlendirme.OkulRiskDegerlendirmeId;
                _degerlendirmeDal.SyncDetaylar(degerlendirme.OkulRiskDegerlendirmeId, detaylar);
            }
        }

        public OkulRiskDegerlendirme? GetByOkulIdWithDetaylar(int okulId)
        {
            return _degerlendirmeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

