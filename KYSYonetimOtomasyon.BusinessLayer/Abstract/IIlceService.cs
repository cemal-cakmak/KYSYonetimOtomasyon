using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IIlceService
    {
        void Add(Ilce ilce);
        void Delete(Ilce ilce);
        void Update(Ilce ilce);
        Ilce? GetById(int id);
        List<Ilce> GetAll();
        List<Ilce> GetAllWithOkullar();
    }
}

