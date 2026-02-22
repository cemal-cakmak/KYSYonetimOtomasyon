using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIcDisHususDegerlendirmeManager : IOkulIcDisHususDegerlendirmeService
    {
        private readonly IOkulIcDisHususDegerlendirmeDal _degerlendirmeDal;

        public OkulIcDisHususDegerlendirmeManager(IOkulIcDisHususDegerlendirmeDal degerlendirmeDal)
        {
            _degerlendirmeDal = degerlendirmeDal;
        }

        public void AddOrUpdate(OkulIcDisHususDegerlendirme degerlendirme, List<OkulIcDisHususDegerlendirmeDetay> detaylar)
        {
            var mevcut = _degerlendirmeDal.GetByOkulIdWithDetaylar(degerlendirme.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                _degerlendirmeDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulIcDisHususDegerlendirmeId = mevcut.OkulIcDisHususDegerlendirmeId;
                _degerlendirmeDal.SyncDetaylar(mevcut.OkulIcDisHususDegerlendirmeId, detaylar);
            }
            else
            {
                _degerlendirmeDal.Add(degerlendirme);
                _degerlendirmeDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulIcDisHususDegerlendirmeId = degerlendirme.OkulIcDisHususDegerlendirmeId;
                _degerlendirmeDal.SyncDetaylar(degerlendirme.OkulIcDisHususDegerlendirmeId, detaylar);
            }
        }

        public OkulIcDisHususDegerlendirme? GetByOkulIdWithDetaylar(int okulId)
        {
            return _degerlendirmeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

