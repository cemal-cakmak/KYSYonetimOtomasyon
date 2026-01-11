using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulIcPaydasAnketManager : IOkulIcPaydasAnketService
    {
        private readonly IOkulIcPaydasAnketDal _anketDal;
        private readonly Context _context;

        public OkulIcPaydasAnketManager(IOkulIcPaydasAnketDal anketDal, Context context)
        {
            _anketDal = anketDal;
            _context = context;
        }

        public void AddOrUpdate(OkulIcPaydasAnket anket, List<OkulIcPaydasAnketSoru> sorular)
        {
            var mevcut = _anketDal.GetByOkulIdWithSorular(anket.OkulId);
            if (mevcut != null)
            {
                // Mevcut soruları sil
                _context.OkulIcPaydasAnketSorular.RemoveRange(mevcut.OkulIcPaydasAnketSorular);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                _anketDal.Update(mevcut);

                // Yeni soruları ekle
                foreach (var soru in sorular)
                {
                    soru.OkulIcPaydasAnketId = mevcut.OkulIcPaydasAnketId;
                    _context.OkulIcPaydasAnketSorular.Add(soru);
                }
            }
            else
            {
                // Yeni ekle
                _anketDal.Add(anket);
                _anketDal.SaveChanges();

                // Soruları ekle
                foreach (var soru in sorular)
                {
                    soru.OkulIcPaydasAnketId = anket.OkulIcPaydasAnketId;
                    _context.OkulIcPaydasAnketSorular.Add(soru);
                }
            }
            _context.SaveChanges();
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

            _context.OkulIcPaydasAnketCevaplar.Add(cevap);
            _context.SaveChanges();
        }
    }
}

