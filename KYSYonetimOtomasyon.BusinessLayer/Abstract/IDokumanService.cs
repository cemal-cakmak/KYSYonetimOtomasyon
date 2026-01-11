using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IDokumanService
    {
        void Add(Dokuman dokuman);
        void Delete(Dokuman dokuman);
        void Update(Dokuman dokuman);
        Dokuman? GetById(int id);
        Dokuman? GetByIdWithRelations(int id);
        List<Dokuman> GetAll();
        List<Dokuman> GetByOkulId(int okulId);
        List<Dokuman> GetAllWithRelations();
    }
}

