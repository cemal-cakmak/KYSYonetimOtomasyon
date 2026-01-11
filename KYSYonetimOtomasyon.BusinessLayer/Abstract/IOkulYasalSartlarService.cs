using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulYasalSartlarService
    {
        void AddOrUpdate(OkulYasalSartlar yasalSartlar, List<OkulYasalSartlarDetay> detaylar);
        OkulYasalSartlar? GetByOkulIdWithDetaylar(int okulId);
    }
}

