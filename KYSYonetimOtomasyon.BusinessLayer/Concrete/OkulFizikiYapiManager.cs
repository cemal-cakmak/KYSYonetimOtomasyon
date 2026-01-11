using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulFizikiYapiManager : IOkulFizikiYapiService
    {
        private readonly IOkulFizikiYapiDal _fizikiYapiDal;

        public OkulFizikiYapiManager(IOkulFizikiYapiDal fizikiYapiDal)
        {
            _fizikiYapiDal = fizikiYapiDal;
        }

        public void AddOrUpdate(OkulFizikiYapi fizikiYapi)
        {
            var mevcut = _fizikiYapiDal.GetByOkulId(fizikiYapi.OkulId);
            if (mevcut != null)
            {
                // Güncelle
                mevcut.BinaSayisi = fizikiYapi.BinaSayisi;
                mevcut.KatSayisi = fizikiYapi.KatSayisi;
                mevcut.SinifSayisi = fizikiYapi.SinifSayisi;
                mevcut.YemekhaneVarMi = fizikiYapi.YemekhaneVarMi;
                mevcut.KantinVarMi = fizikiYapi.KantinVarMi;
                mevcut.SporSalonuVarMi = fizikiYapi.SporSalonuVarMi;
                mevcut.OtoparkKapasitesi = fizikiYapi.OtoparkKapasitesi;
                mevcut.BahceAlani = fizikiYapi.BahceAlani;
                mevcut.LaboratuvarSayisi = fizikiYapi.LaboratuvarSayisi;
                mevcut.KutuphaneSayisi = fizikiYapi.KutuphaneSayisi;
                mevcut.GuncellemeTarihi = DateTime.Now;
                _fizikiYapiDal.Update(mevcut);
            }
            else
            {
                // Yeni ekle
                _fizikiYapiDal.Add(fizikiYapi);
            }
            _fizikiYapiDal.SaveChanges();
        }

        public OkulFizikiYapi? GetByOkulId(int okulId)
        {
            return _fizikiYapiDal.GetByOkulId(okulId);
        }
    }
}

