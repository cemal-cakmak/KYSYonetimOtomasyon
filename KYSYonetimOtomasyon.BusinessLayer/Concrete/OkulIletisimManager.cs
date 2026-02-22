using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIletisimManager : IOkulIletisimService
    {
        private readonly IOkulIletisimDal _iletisimDal;

        public OkulIletisimManager(IOkulIletisimDal iletisimDal)
        {
            _iletisimDal = iletisimDal;
        }

        public void AddOrUpdate(OkulIletisim iletisim, List<OkulIletisimDetay> detaylar)
        {
            var mevcut = _iletisimDal.GetByOkulIdWithDetaylar(iletisim.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                mevcut.Hazirlayan = iletisim.Hazirlayan;
                mevcut.Onaylayan = iletisim.Onaylayan;
                mevcut.Durum = iletisim.Durum;
                _iletisimDal.Update(mevcut);
                foreach (var detay in detaylar)
                    detay.OkulIletisimId = mevcut.OkulIletisimId;
                _iletisimDal.SyncDetaylar(mevcut.OkulIletisimId, detaylar);
            }
            else
            {
                _iletisimDal.Add(iletisim);
                _iletisimDal.SaveChanges();
                foreach (var detay in detaylar)
                    detay.OkulIletisimId = iletisim.OkulIletisimId;
                _iletisimDal.SyncDetaylar(iletisim.OkulIletisimId, detaylar);
            }
        }

        public OkulIletisim? GetByOkulIdWithDetaylar(int okulId)
        {
            return _iletisimDal.GetByOkulIdWithDetaylar(okulId);
        }
    }
}

