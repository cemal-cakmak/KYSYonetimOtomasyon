using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface ISistemLogDal : IGenericRepository<SistemLog>
    {
        List<SistemLog> GetByKullaniciId(int kullaniciId);
        List<SistemLog> GetByModul(string modul);
        List<SistemLog> GetByIslemTipi(string islemTipi);
        List<SistemLog> GetByEntityTipiAndId(string entityTipi, int entityId);
        List<SistemLog> GetByDateRange(DateTime baslangicTarihi, DateTime bitisTarihi);
    }
}

