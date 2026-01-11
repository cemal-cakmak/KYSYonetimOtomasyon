using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulService
    {
        void Add(Okul okul);
        void Delete(Okul okul);
        void Update(Okul okul);
        Okul? GetById(int id);
        List<Okul> GetAll();
        List<Okul> GetAllWithIlce();
        Okul? GetByIdWithIlce(int id);
    }
}

