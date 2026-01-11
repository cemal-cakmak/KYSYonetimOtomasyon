using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IOkulDisPaydasAnketService
    {
        void AddOrUpdate(OkulDisPaydasAnket anket, List<OkulDisPaydasAnketSoru> sorular);
        OkulDisPaydasAnket? GetByOkulIdWithSorular(int okulId);
        void AddCevap(int soruId, int cevapDegeri, string? cevaplayanAdi = null, string? cevaplayanTipi = null);
    }
}

