using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOtomatikAlanService
    {
        void Add(OtomatikAlan otomatikAlan);
        void Delete(OtomatikAlan otomatikAlan);
        void Update(OtomatikAlan otomatikAlan);
        OtomatikAlan? GetById(int id);
        List<OtomatikAlan> GetAll();
        OtomatikAlan? GetByOkulId(int okulId);
        List<OtomatikAlan> GetAllWithOkul();
        
        // Özel metodlar
        Dictionary<string, string> GetDictionaryForOkul(int okulId);
        OtomatikAlan? GetOrCreateForOkul(int okulId);
    }
}

