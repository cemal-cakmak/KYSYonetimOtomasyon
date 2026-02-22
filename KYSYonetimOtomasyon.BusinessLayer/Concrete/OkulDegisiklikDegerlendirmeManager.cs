using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulDegisiklikDegerlendirmeManager : IOkulDegisiklikDegerlendirmeService
    {
        private readonly IOkulDegisiklikDegerlendirmeDal _degerlendirmeDal;

        public OkulDegisiklikDegerlendirmeManager(IOkulDegisiklikDegerlendirmeDal degerlendirmeDal)
        {
            _degerlendirmeDal = degerlendirmeDal;
        }

        public void AddOrUpdate(OkulDegisiklikDegerlendirme degerlendirme, List<OkulDegisiklikDegerlendirmeDetay> detaylar)
        {
            var mevcut = _degerlendirmeDal.GetByOkulIdWithDetaylar(degerlendirme.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = degerlendirme.Hazirlayan;
                mevcut.Onaylayan = degerlendirme.Onaylayan;
                mevcut.Durum = degerlendirme.Durum;
                _degerlendirmeDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulDegisiklikDegerlendirmeId = mevcut.OkulDegisiklikDegerlendirmeId;
                _degerlendirmeDal.SyncDetaylar(mevcut.OkulDegisiklikDegerlendirmeId, detaylar);
            }
            else
            {
                _degerlendirmeDal.Add(degerlendirme);
                _degerlendirmeDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulDegisiklikDegerlendirmeId = degerlendirme.OkulDegisiklikDegerlendirmeId;
                _degerlendirmeDal.SyncDetaylar(degerlendirme.OkulDegisiklikDegerlendirmeId, detaylar);
            }
        }

        public OkulDegisiklikDegerlendirme? GetByOkulIdWithDetaylar(int okulId)
        {
            return _degerlendirmeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

