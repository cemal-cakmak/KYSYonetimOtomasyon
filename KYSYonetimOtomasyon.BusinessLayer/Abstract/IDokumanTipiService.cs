using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IDokumanTipiService
    {
        void Add(DokumanTipi dokumanTipi);
        void Delete(DokumanTipi dokumanTipi);
        void Update(DokumanTipi dokumanTipi);
        DokumanTipi? GetById(int id);
        List<DokumanTipi> GetAll();
        List<DokumanTipi> GetAllActive();
    }
}

