using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulFizikiYapiService
    {
        void AddOrUpdate(OkulFizikiYapi fizikiYapi);
        OkulFizikiYapi? GetByOkulId(int okulId);
    }
}

