using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFMesajDal : GenericRepository<Mesaj>, IMesajDal
    {
        public EFMesajDal(Context context) : base(context)
        {
        }

        public List<Mesaj> GetGelenMesajlar(int aliciId)
        {
            return _context.Set<Mesaj>()
                .Include(x => x.Gonderici)
                .Include(x => x.Alici)
                .Include(x => x.IlgiliDokuman)
                .Include(x => x.IlgiliBasvuru)
                .Where(x => x.AliciId == aliciId && !x.AliciTarafindanSilindiMi && !x.SilindiMi)
                .OrderByDescending(x => x.GonderimTarihi)
                .ToList();
        }

        public List<Mesaj> GetGonderilenMesajlar(int gondericiId)
        {
            return _context.Set<Mesaj>()
                .Include(x => x.Gonderici)
                .Include(x => x.Alici)
                .Include(x => x.IlgiliDokuman)
                .Include(x => x.IlgiliBasvuru)
                .Where(x => x.GondericiId == gondericiId && !x.GondericiTarafindanSilindiMi && !x.SilindiMi)
                .OrderByDescending(x => x.GonderimTarihi)
                .ToList();
        }

        public List<Mesaj> GetOkunmamisMesajlar(int aliciId)
        {
            return _context.Set<Mesaj>()
                .Include(x => x.Gonderici)
                .Include(x => x.Alici)
                .Where(x => x.AliciId == aliciId && !x.OkunduMu && !x.AliciTarafindanSilindiMi && !x.SilindiMi)
                .OrderByDescending(x => x.GonderimTarihi)
                .ToList();
        }

        public int GetOkunmamisMesajSayisi(int aliciId)
        {
            return _context.Set<Mesaj>()
                .Count(x => x.AliciId == aliciId && !x.OkunduMu && !x.AliciTarafindanSilindiMi && !x.SilindiMi);
        }

        public Mesaj? GetByIdWithRelations(int mesajId)
        {
            return _context.Set<Mesaj>()
                .Include(x => x.Gonderici)
                .Include(x => x.Alici)
                .Include(x => x.IlgiliDokuman)
                .Include(x => x.IlgiliBasvuru)
                .FirstOrDefault(x => x.MesajId == mesajId);
        }
    }
}

