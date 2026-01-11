using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IKlasorYapisiService
    {
        void Add(KlasorYapisi klasorYapisi);
        void Delete(KlasorYapisi klasorYapisi);
        void Update(KlasorYapisi klasorYapisi);
        KlasorYapisi? GetById(int id);
        List<KlasorYapisi> GetAll();
    }
}

