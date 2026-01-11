using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOlusturulanDokumanService
    {
        void Add(OlusturulanDokuman dokuman);
        void Delete(OlusturulanDokuman dokuman);
        void Update(OlusturulanDokuman dokuman);
        OlusturulanDokuman? GetById(int id);
        List<OlusturulanDokuman> GetAll();
    }
}

