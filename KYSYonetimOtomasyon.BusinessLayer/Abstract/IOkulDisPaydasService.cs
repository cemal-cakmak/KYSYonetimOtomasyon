using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulDisPaydasService
    {
        void AddOrUpdate(OkulDisPaydas disPaydas, List<OkulDisPaydasDetay> detaylar);
        OkulDisPaydas? GetByOkulIdWithDetaylar(int okulId);
    }
}

