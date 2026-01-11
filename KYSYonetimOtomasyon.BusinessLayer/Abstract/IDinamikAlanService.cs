using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IDinamikAlanService
    {
        void Add(DinamikAlan dinamikAlan);
        void Delete(DinamikAlan dinamikAlan);
        void Update(DinamikAlan dinamikAlan);
        DinamikAlan? GetById(int id);
        List<DinamikAlan> GetAll();
    }
}

