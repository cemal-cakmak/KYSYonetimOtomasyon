using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFSistemLogDal : GenericRepository<SistemLog>, ISistemLogDal
    {
        public EFSistemLogDal(Context context) : base(context)
        {
        }

        public List<SistemLog> GetByKullaniciId(int kullaniciId)
        {
            return _context.Set<SistemLog>()
                .Include(x => x.Kullanici)
                .Where(x => x.KullaniciId == kullaniciId)
                .OrderByDescending(x => x.IslemTarihi)
                .ToList();
        }

        public List<SistemLog> GetByModul(string modul)
        {
            return _context.Set<SistemLog>()
                .Include(x => x.Kullanici)
                .Where(x => x.Modul == modul)
                .OrderByDescending(x => x.IslemTarihi)
                .ToList();
        }

        public List<SistemLog> GetByIslemTipi(string islemTipi)
        {
            return _context.Set<SistemLog>()
                .Include(x => x.Kullanici)
                .Where(x => x.IslemTipi == islemTipi)
                .OrderByDescending(x => x.IslemTarihi)
                .ToList();
        }

        public List<SistemLog> GetByEntityTipiAndId(string entityTipi, int entityId)
        {
            return _context.Set<SistemLog>()
                .Include(x => x.Kullanici)
                .Where(x => x.EntityTipi == entityTipi && x.EntityId == entityId)
                .OrderByDescending(x => x.IslemTarihi)
                .ToList();
        }

        public List<SistemLog> GetByDateRange(DateTime baslangicTarihi, DateTime bitisTarihi)
        {
            return _context.Set<SistemLog>()
                .Include(x => x.Kullanici)
                .Where(x => x.IslemTarihi >= baslangicTarihi && x.IslemTarihi <= bitisTarihi)
                .OrderByDescending(x => x.IslemTarihi)
                .ToList();
        }
    }
}

