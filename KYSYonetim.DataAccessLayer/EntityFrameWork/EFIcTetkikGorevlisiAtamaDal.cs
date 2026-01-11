using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFIcTetkikGorevlisiAtamaDal : GenericRepository<IcTetkikGorevlisiAtama>, IIcTetkikGorevlisiAtamaDal
    {
        private readonly Context _context;

        public EFIcTetkikGorevlisiAtamaDal(Context context) : base(context)
        {
            _context = context;
        }

        public List<IcTetkikGorevlisiAtama> GetByOkulId(int okulId)
        {
            return _context.IcTetkikGorevlisiAtamalari
                .Include(a => a.IcTetkikGorevlisi)
                .Include(a => a.Okul)
                .Include(a => a.AtayanKullanici)
                .Where(a => a.OkulId == okulId)
                .OrderByDescending(a => a.AtamaTarihi)
                .ToList();
        }

        public List<IcTetkikGorevlisiAtama> GetByIcTetkikGorevlisiId(int icTetkikGorevlisiId)
        {
            return _context.IcTetkikGorevlisiAtamalari
                .Include(a => a.Okul)
                .Include(a => a.AtayanKullanici)
                .Where(a => a.IcTetkikGorevlisiId == icTetkikGorevlisiId)
                .OrderByDescending(a => a.AtamaTarihi)
                .ToList();
        }

        public IcTetkikGorevlisiAtama? GetActiveByOkulId(int okulId)
        {
            return _context.IcTetkikGorevlisiAtamalari
                .Include(a => a.IcTetkikGorevlisi)
                .Include(a => a.Okul)
                .FirstOrDefault(a => a.OkulId == okulId && a.Durum == "Aktif");
        }
    }
}

