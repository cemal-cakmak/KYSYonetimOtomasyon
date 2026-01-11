using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulPersonelBilgisiManager : IOkulPersonelBilgisiService
    {
        private readonly IOkulPersonelBilgisiDal _personelBilgisiDal;

        public OkulPersonelBilgisiManager(IOkulPersonelBilgisiDal personelBilgisiDal)
        {
            _personelBilgisiDal = personelBilgisiDal;
        }

        public void AddOrUpdate(OkulPersonelBilgisi personelBilgisi)
        {
            var mevcut = _personelBilgisiDal.GetByOkulId(personelBilgisi.OkulId);
            if (mevcut != null)
            {
                // Güncelle
                mevcut.OgretmenSayisi = personelBilgisi.OgretmenSayisi;
                mevcut.IdareciSayisi = personelBilgisi.IdareciSayisi;
                mevcut.HizmetliSayisi = personelBilgisi.HizmetliSayisi;
                mevcut.MemurSayisi = personelBilgisi.MemurSayisi;
                mevcut.GuvenlikGorevlisiSayisi = personelBilgisi.GuvenlikGorevlisiSayisi;
                mevcut.PsikologSayisi = personelBilgisi.PsikologSayisi;
                mevcut.RehberOgretmenSayisi = personelBilgisi.RehberOgretmenSayisi;
                mevcut.GuncellemeTarihi = DateTime.Now;
                _personelBilgisiDal.Update(mevcut);
            }
            else
            {
                // Yeni ekle
                _personelBilgisiDal.Add(personelBilgisi);
            }
            _personelBilgisiDal.SaveChanges();
        }

        public OkulPersonelBilgisi? GetByOkulId(int okulId)
        {
            return _personelBilgisiDal.GetByOkulId(okulId);
        }
    }
}

