using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IBasvuruDurumLogService
    {
        void Add(BasvuruDurumLog log);
        void Delete(BasvuruDurumLog log);
        void Update(BasvuruDurumLog log);
        BasvuruDurumLog? GetById(int id);
        List<BasvuruDurumLog> GetAll();
    }
}

