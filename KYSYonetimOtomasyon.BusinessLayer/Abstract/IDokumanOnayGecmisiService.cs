using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IDokumanOnayGecmisiService
    {
        void Add(DokumanOnayGecmisi log);
        void Delete(DokumanOnayGecmisi log);
        void Update(DokumanOnayGecmisi log);
        DokumanOnayGecmisi? GetById(int id);
        List<DokumanOnayGecmisi> GetAll();
        List<DokumanOnayGecmisi> GetByDokumanId(int dokumanId);
    }
}

