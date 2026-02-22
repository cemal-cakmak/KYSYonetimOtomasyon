using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIcPaydasAnketManager : IOkulIcPaydasAnketService
    {
        private readonly IOkulIcPaydasAnketDal _anketDal;

        public OkulIcPaydasAnketManager(IOkulIcPaydasAnketDal anketDal)
        {
            _anketDal = anketDal;
        }

        public void AddOrUpdate(OkulIcPaydasAnket anket, List<OkulIcPaydasAnketSoru> sorular)
        {
            var mevcut = _anketDal.GetByOkulIdWithSorular(anket.OkulId);
            if (mevcut != null)
            {
                mevcut.GuncellemeTarihi = DateTime.Now;
                _anketDal.Update(mevcut);
                foreach (var soru in sorular)
                    soru.OkulIcPaydasAnketId = mevcut.OkulIcPaydasAnketId;
                _anketDal.SyncSorular(mevcut.OkulIcPaydasAnketId, sorular);
            }
            else
            {
                _anketDal.Add(anket);
                _anketDal.SaveChanges();
                foreach (var soru in sorular)
                    soru.OkulIcPaydasAnketId = anket.OkulIcPaydasAnketId;
                _anketDal.SyncSorular(anket.OkulIcPaydasAnketId, sorular);
            }
        }

        public OkulIcPaydasAnket? GetByOkulIdWithSorular(int okulId)
        {
            return _anketDal.GetByOkulIdWithSorular(okulId);
        }

        public void AddCevap(int soruId, int cevapDegeri, string? cevaplayanAdi = null, string? cevaplayanTipi = null)
        {
            var cevap = new OkulIcPaydasAnketCevap
            {
                OkulIcPaydasAnketSoruId = soruId,
                CevapDegeri = cevapDegeri,
                CevaplayanAdi = cevaplayanAdi,
                CevaplayanTipi = cevaplayanTipi,
                OlusturmaTarihi = DateTime.Now
            };
            _anketDal.AddCevap(cevap);
        }
    }
}

