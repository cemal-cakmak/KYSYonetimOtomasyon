using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulIcPaydasAnketService
    {
        void AddOrUpdate(OkulIcPaydasAnket anket, List<OkulIcPaydasAnketSoru> sorular);
        OkulIcPaydasAnket? GetByOkulIdWithSorular(int okulId);
        void AddCevap(int soruId, int cevapDegeri, string? cevaplayanAdi = null, string? cevaplayanTipi = null);
    }
}

