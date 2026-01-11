using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulRiskDegerlendirmeManager : IOkulRiskDegerlendirmeService
    {
        private readonly IOkulRiskDegerlendirmeDal _degerlendirmeDal;
        private readonly Context _context;

        public OkulRiskDegerlendirmeManager(IOkulRiskDegerlendirmeDal degerlendirmeDal, Context context)
        {
            _degerlendirmeDal = degerlendirmeDal;
            _context = context;
        }

        public void AddOrUpdate(OkulRiskDegerlendirme degerlendirme, List<OkulRiskDegerlendirmeDetay> detaylar)
        {
            var mevcut = _degerlendirmeDal.GetByOkulIdWithDetaylar(degerlendirme.OkulId);
            if (mevcut != null)
            {
                // Mevcut detayları sil
                _context.OkulRiskDegerlendirmeDetaylari.RemoveRange(mevcut.OkulRiskDegerlendirmeDetaylar);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = degerlendirme.Hazirlayan;
                mevcut.Onaylayan = degerlendirme.Onaylayan;
                mevcut.Durum = degerlendirme.Durum;
                _degerlendirmeDal.Update(mevcut);

                // Yeni detayları ekle (RiskNo'yu otomatik numaralandır)
                int riskNo = 1;
                foreach (var detay in detaylar.OrderBy(d => d.RiskNo))
                {
                    detay.OkulRiskDegerlendirmeId = mevcut.OkulRiskDegerlendirmeId;
                    detay.RiskNo = riskNo++;
                    // Risk Puanını hesapla
                    detay.RiskPuani = detay.Olasilik * detay.Siddet;
                    _context.OkulRiskDegerlendirmeDetaylari.Add(detay);
                }
            }
            else
            {
                // Yeni ekle
                _degerlendirmeDal.Add(degerlendirme);
                _degerlendirmeDal.SaveChanges();

                // Detayları ekle (RiskNo'yu otomatik numaralandır)
                int riskNo = 1;
                foreach (var detay in detaylar.OrderBy(d => d.RiskNo))
                {
                    detay.OkulRiskDegerlendirmeId = degerlendirme.OkulRiskDegerlendirmeId;
                    detay.RiskNo = riskNo++;
                    // Risk Puanını hesapla
                    detay.RiskPuani = detay.Olasilik * detay.Siddet;
                    _context.OkulRiskDegerlendirmeDetaylari.Add(detay);
                }
            }
            _context.SaveChanges();
        }

        public OkulRiskDegerlendirme? GetByOkulIdWithDetaylar(int okulId)
        {
            return _degerlendirmeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

