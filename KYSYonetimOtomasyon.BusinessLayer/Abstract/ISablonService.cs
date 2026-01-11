using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface ISablonService
    {
        void Add(Sablon sablon);
        void Delete(Sablon sablon);
        void Update(Sablon sablon);
        Sablon? GetById(int id);
        List<Sablon> GetAll();
    }
}

