using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IBasvuruService
    {
        void Add(Basvuru basvuru);
        void Delete(Basvuru basvuru);
        void Update(Basvuru basvuru);
        Basvuru? GetById(int id);
        List<Basvuru> GetAll();
    }
}

