using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OkulDisPaydasAnketManager : IOkulDisPaydasAnketService
    {
        private readonly IOkulDisPaydasAnketDal _anketDal;
        private readonly Context _context;

        public OkulDisPaydasAnketManager(IOkulDisPaydasAnketDal anketDal, Context context)
        {
            _anketDal = anketDal;
            _context = context;
        }

        public void AddOrUpdate(OkulDisPaydasAnket anket, List<OkulDisPaydasAnketSoru> sorular)
        {
            var mevcut = _anketDal.GetByOkulIdWithSorular(anket.OkulId);
            if (mevcut != null)
            {
                // Mevcut soruları sil
                _context.OkulDisPaydasAnketSorular.RemoveRange(mevcut.OkulDisPaydasAnketSorular);
                _context.SaveChanges();

                // Ana kaydı güncelle
                mevcut.GuncellemeTarihi = DateTime.Now;
                _anketDal.Update(mevcut);

                // Yeni soruları ekle
                foreach (var soru in sorular)
                {
                    soru.OkulDisPaydasAnketId = mevcut.OkulDisPaydasAnketId;
                    _context.OkulDisPaydasAnketSorular.Add(soru);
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
                    soru.OkulDisPaydasAnketId = anket.OkulDisPaydasAnketId;
                    _context.OkulDisPaydasAnketSorular.Add(soru);
                }
            }
            _context.SaveChanges();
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

            _context.OkulDisPaydasAnketCevaplar.Add(cevap);
            _context.SaveChanges();
        }
    }
}

