using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface ISistemLogService
    {
        void Add(SistemLog log);
        void AddLog(int kullaniciId, string islemTipi, string islemAdi, string? aciklama = null, string? modul = null, string? entityTipi = null, int? entityId = null, string? durum = "Basarili");
        List<SistemLog> GetAll();
        List<SistemLog> GetByKullaniciId(int kullaniciId);
        List<SistemLog> GetByModul(string modul);
        List<SistemLog> GetByIslemTipi(string islemTipi);
        List<SistemLog> GetByEntityTipiAndId(string entityTipi, int entityId);
        List<SistemLog> GetByDateRange(DateTime baslangicTarihi, DateTime bitisTarihi);
    }
}

