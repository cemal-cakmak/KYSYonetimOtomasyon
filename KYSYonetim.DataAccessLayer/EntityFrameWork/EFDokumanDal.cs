using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFDokumanDal : GenericRepository<Dokuman>, IDokumanDal
    {
        private readonly Context _context;

        public EFDokumanDal(Context context) : base(context)
        {
            _context = context;
        }

        public List<Dokuman> GetByOkulId(int okulId)
        {
            return _context.Dokumanlar
                .Include(d => d.Okul)
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Where(d => d.OkulId == okulId && !d.SilindiMi)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }

        public List<Dokuman> GetAllWithRelations()
        {
            return _context.Dokumanlar
                .Include(d => d.Okul)
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .Where(d => !d.SilindiMi)
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToList();
        }

        public Dokuman? GetByIdWithRelations(int id)
        {
            return _context.Dokumanlar
                .Include(d => d.Okul)
                .Include(d => d.DokumanTipi)
                .Include(d => d.OlusturanKullanici)
                .FirstOrDefault(d => d.DokumanId == id && !d.SilindiMi);
        }
    }
}

