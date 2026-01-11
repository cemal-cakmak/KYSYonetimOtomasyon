using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulIcDisHususIzlemeService
    {
        void AddOrUpdate(OkulIcDisHususIzleme izleme, List<OkulIcDisHususIzlemeDetay> detaylar);
        OkulIcDisHususIzleme? GetByOkulIdWithDetaylar(int okulId);
    }
}

