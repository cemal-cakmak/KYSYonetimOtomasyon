using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFDokumanSablonDal : GenericRepository<DokumanSablon>, IDokumanSablonDal
    {
        private readonly Context _context;

        public EFDokumanSablonDal(Context context) : base(context)
        {
            _context = context;
        }

        public List<DokumanSablon> GetAllWithRelations()
        {
            return _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Where(d => !d.SilindiMi)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }

        public DokumanSablon? GetByIdWithRelations(int id)
        {
            return _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .FirstOrDefault(d => d.SablonId == id && !d.SilindiMi);
        }

        public List<DokumanSablon> GetByDokumanTipiId(int dokumanTipiId)
        {
            return _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Where(d => d.DokumanTipiId == dokumanTipiId && d.AktifMi && !d.SilindiMi)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }

        public List<DokumanSablon> GetAllActive()
        {
            return _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Where(d => d.AktifMi && !d.SilindiMi)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }

        public DokumanSablon? GetActiveByDokumanTipiId(int dokumanTipiId)
        {
            return _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Where(d => d.DokumanTipiId == dokumanTipiId && d.AktifMi && !d.SilindiMi)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .FirstOrDefault();
        }

        /// <summary>
        /// Belirli bir okulun görebileceği şablonları getirir
        /// Global şablonlar (hiçbir okula atanmamış) + O okula özel şablonlar
        /// </summary>
        public List<DokumanSablon> GetByOkulId(int okulId)
        {
            // Global şablonlar (hiçbir okula atanmamış)
            var globalSablonlar = _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Include(d => d.DokumanSablonOkullar)
                .Where(d => !d.SilindiMi && d.AktifMi && !d.DokumanSablonOkullar.Any())
                .ToList();

            // O okula özel şablonlar
            var okulaOzelSablonlar = _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Include(d => d.DokumanSablonOkullar)
                .Where(d => !d.SilindiMi && d.AktifMi && d.DokumanSablonOkullar.Any(dso => dso.OkulId == okulId))
                .ToList();

            // Birleştir ve tekrarları kaldır
            return globalSablonlar.Union(okulaOzelSablonlar)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }

        /// <summary>
        /// Belirli bir okulun görebileceği şablonları ilişkilerle birlikte getirir
        /// </summary>
        public List<DokumanSablon> GetByOkulIdWithRelations(int okulId)
        {
            return GetByOkulId(okulId);
        }

        /// <summary>
        /// Global şablonları getirir (hiçbir okula atanmamış - tüm okullar için geçerli)
        /// </summary>
        public List<DokumanSablon> GetGlobalSablonlar()
        {
            return _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Include(d => d.DokumanSablonOkullar)
                .Where(d => !d.SilindiMi && d.AktifMi && !d.DokumanSablonOkullar.Any())
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }

        /// <summary>
        /// Belirli bir okul ve doküman tipi için şablonları getirir
        /// </summary>
        public List<DokumanSablon> GetByOkulIdAndDokumanTipiId(int okulId, int dokumanTipiId)
        {
            // Global şablonlar (hiçbir okula atanmamış) + belirtilen doküman tipi
            var globalSablonlar = _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Include(d => d.DokumanSablonOkullar)
                .Where(d => !d.SilindiMi && d.AktifMi && d.DokumanTipiId == dokumanTipiId && !d.DokumanSablonOkullar.Any())
                .ToList();

            // O okula özel şablonlar + belirtilen doküman tipi
            var okulaOzelSablonlar = _context.DokumanSablonlari
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Include(d => d.DokumanSablonOkullar)
                .Where(d => !d.SilindiMi && d.AktifMi && d.DokumanTipiId == dokumanTipiId && d.DokumanSablonOkullar.Any(dso => dso.OkulId == okulId))
                .ToList();

            // Birleştir ve tekrarları kaldır
            return globalSablonlar.Union(okulaOzelSablonlar)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }

        /// <summary>
        /// Şablonun atandığı okulları ayarlar
        /// Boş liste = Global şablon (tüm okullar için geçerli)
        /// </summary>
        public void SetSablonOkullar(int sablonId, List<int> okulIds)
        {
            // Mevcut ilişkileri sil
            var mevcutIliskiler = _context.DokumanSablonOkullar
                .Where(dso => dso.SablonId == sablonId)
                .ToList();
            _context.DokumanSablonOkullar.RemoveRange(mevcutIliskiler);

            // Yeni ilişkileri ekle (eğer okul seçildiyse)
            if (okulIds != null && okulIds.Any())
            {
                var yeniIliskiler = okulIds.Select(okulId => new DokumanSablonOkul
                {
                    SablonId = sablonId,
                    OkulId = okulId,
                    OlusturmaTarihi = DateTime.Now
                }).ToList();

                _context.DokumanSablonOkullar.AddRange(yeniIliskiler);
            }

            _context.SaveChanges();
        }

        /// <summary>
        /// Şablonun atandığı okul ID'lerini getirir
        /// Boş liste = Global şablon
        /// </summary>
        public List<int> GetSablonOkulIds(int sablonId)
        {
            return _context.DokumanSablonOkullar
                .Where(dso => dso.SablonId == sablonId)
                .Select(dso => dso.OkulId)
                .ToList();
        }
    }
}

