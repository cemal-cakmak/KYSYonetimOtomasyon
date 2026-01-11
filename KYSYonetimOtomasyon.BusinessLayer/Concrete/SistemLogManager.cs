using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class SistemLogManager : ISistemLogService
    {
        private readonly ISistemLogDal _sistemLogDal;

        public SistemLogManager(ISistemLogDal sistemLogDal)
        {
            _sistemLogDal = sistemLogDal;
        }

        public void Add(SistemLog log)
        {
            _sistemLogDal.Add(log);
            _sistemLogDal.SaveChanges();
        }

        public void AddLog(int kullaniciId, string islemTipi, string islemAdi, string? aciklama = null, string? modul = null, string? entityTipi = null, int? entityId = null, string? durum = "Basarili")
        {
            var log = new SistemLog
            {
                KullaniciId = kullaniciId,
                IslemTipi = islemTipi,
                IslemAdi = islemAdi,
                Aciklama = aciklama,
                Modul = modul,
                EntityTipi = entityTipi,
                EntityId = entityId,
                Durum = durum,
                IslemTarihi = DateTime.Now
            };

            _sistemLogDal.Add(log);
            _sistemLogDal.SaveChanges();
        }

        public List<SistemLog> GetAll()
        {
            return _sistemLogDal.GetAll();
        }

        public List<SistemLog> GetByKullaniciId(int kullaniciId)
        {
            return _sistemLogDal.GetByKullaniciId(kullaniciId);
        }

        public List<SistemLog> GetByModul(string modul)
        {
            return _sistemLogDal.GetByModul(modul);
        }

        public List<SistemLog> GetByIslemTipi(string islemTipi)
        {
            return _sistemLogDal.GetByIslemTipi(islemTipi);
        }

        public List<SistemLog> GetByEntityTipiAndId(string entityTipi, int entityId)
        {
            return _sistemLogDal.GetByEntityTipiAndId(entityTipi, entityId);
        }

        public List<SistemLog> GetByDateRange(DateTime baslangicTarihi, DateTime bitisTarihi)
        {
            return _sistemLogDal.GetByDateRange(baslangicTarihi, bitisTarihi);
        }
    }
}

