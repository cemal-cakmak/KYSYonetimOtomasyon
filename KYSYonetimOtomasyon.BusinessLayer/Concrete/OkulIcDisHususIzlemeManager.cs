using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIcDisHususIzlemeManager : IOkulIcDisHususIzlemeService
    {
        private readonly IOkulIcDisHususIzlemeDal _izlemeDal;

        public OkulIcDisHususIzlemeManager(IOkulIcDisHususIzlemeDal izlemeDal)
        {
            _izlemeDal = izlemeDal;
        }

        public void AddOrUpdate(OkulIcDisHususIzleme izleme, List<OkulIcDisHususIzlemeDetay> detaylar)
        {
            var mevcut = _izlemeDal.GetByOkulIdWithDetaylar(izleme.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                _izlemeDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulIcDisHususIzlemeId = mevcut.OkulIcDisHususIzlemeId;
                _izlemeDal.SyncDetaylar(mevcut.OkulIcDisHususIzlemeId, detaylar);
            }
            else
            {
                _izlemeDal.Add(izleme);
                _izlemeDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulIcDisHususIzlemeId = izleme.OkulIcDisHususIzlemeId;
                _izlemeDal.SyncDetaylar(izleme.OkulIcDisHususIzlemeId, detaylar);
            }
        }

        public OkulIcDisHususIzleme? GetByOkulIdWithDetaylar(int okulId)
        {
            return _izlemeDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

