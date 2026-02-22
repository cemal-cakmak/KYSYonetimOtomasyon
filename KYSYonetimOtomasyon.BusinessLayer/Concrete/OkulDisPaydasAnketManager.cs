using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulDisPaydasAnketManager : IOkulDisPaydasAnketService
    {
        private readonly IOkulDisPaydasAnketDal _anketDal;

        public OkulDisPaydasAnketManager(IOkulDisPaydasAnketDal anketDal)
        {
            _anketDal = anketDal;
        }

        public void AddOrUpdate(OkulDisPaydasAnket anket, List<OkulDisPaydasAnketSoru> sorular)
        {
            var mevcut = _anketDal.GetByOkulIdWithSorular(anket.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                _anketDal.Update(mevcut);
                foreach (var soru in sorular)
                    soru.OkulDisPaydasAnketId = mevcut.OkulDisPaydasAnketId;
                _anketDal.SyncSorular(mevcut.OkulDisPaydasAnketId, sorular);
            }
            else
            {
                _anketDal.Add(anket);
                _anketDal.SaveChanges();
                foreach (var soru in sorular)
                    soru.OkulDisPaydasAnketId = anket.OkulDisPaydasAnketId;
                _anketDal.SyncSorular(anket.OkulDisPaydasAnketId, sorular);
            }
        }

        public OkulDisPaydasAnket? GetByOkulIdWithSorular(int okulId)
        {
            return _anketDal.GetByOkulIdWithSorular(okulId);
        }

        public void AddCevap(int soruId, int cevapDegeri, string? cevaplayanAdi = null, string? cevaplayanTipi = null)
        {
            var cevap = new OkulDisPaydasAnketCevap
            {
                OkulDisPaydasAnketSoruId = soruId,
                CevapDegeri = cevapDegeri,
                CevaplayanAdi = cevaplayanAdi,
                CevaplayanTipi = cevaplayanTipi,
                OlusturmaTarihi = DateTime.Now
            };
            _anketDal.AddCevap(cevap);
        }
    }
}

