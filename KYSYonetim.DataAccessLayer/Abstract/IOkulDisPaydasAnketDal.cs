using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulDisPaydasAnketDal : IGenericRepository<OkulDisPaydasAnket>
    {
        OkulDisPaydasAnket? GetByOkulIdWithSorular(int okulId);
        void SyncSorular(int okulDisPaydasAnketId, IEnumerable<OkulDisPaydasAnketSoru> sorular);
        void AddCevap(OkulDisPaydasAnketCevap cevap);
    }
}

