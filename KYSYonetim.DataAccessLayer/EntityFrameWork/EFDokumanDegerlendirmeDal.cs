using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFDokumanDegerlendirmeDal : GenericRepository<DokumanDegerlendirme>, IDokumanDegerlendirmeDal
    {
        private readonly Context _context;

        public EFDokumanDegerlendirmeDal(Context context) : base(context)
        {
            _context = context;
        }

        public DokumanDegerlendirme? GetByDokumanIdAndGorevlisiId(int dokumanId, int icTetkikGorevlisiId)
        {
            return _context.DokumanDegerlendirmeleri
                .Include(d => d.Dokuman)
                    .ThenInclude(d => d.Okul)
                .Include(d => d.Dokuman)
                    .ThenInclude(d => d.DokumanTipi)
                .Include(d => d.IcTetkikGorevlisi)
                .FirstOrDefault(d => d.DokumanId == dokumanId && d.IcTetkikGorevlisiId == icTetkikGorevlisiId);
        }

        public List<DokumanDegerlendirme> GetByDokumanId(int dokumanId)
        {
            return _context.DokumanDegerlendirmeleri
                .Include(d => d.IcTetkikGorevlisi)
                .Where(d => d.DokumanId == dokumanId)
                .ToList();
        }

        public List<DokumanDegerlendirme> GetByIcTetkikGorevlisiId(int icTetkikGorevlisiId)
        {
            return _context.DokumanDegerlendirmeleri
                .Include(d => d.Dokuman)
                    .ThenInclude(d => d.Okul)
                .Include(d => d.Dokuman)
                    .ThenInclude(d => d.DokumanTipi)
                .Where(d => d.IcTetkikGorevlisiId == icTetkikGorevlisiId)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }

        public List<DokumanDegerlendirme> GetAllWithDetails()
        {
            return _context.DokumanDegerlendirmeleri
                .Include(d => d.Dokuman)
                    .ThenInclude(d => d.Okul)
                .Include(d => d.Dokuman)
                    .ThenInclude(d => d.DokumanTipi)
                .Include(d => d.IcTetkikGorevlisi)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }
    }
}

