using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IOkulIcPaydasAnketDal : IGenericRepository<OkulIcPaydasAnket>
    {
        OkulIcPaydasAnket? GetByOkulIdWithSorular(int okulId);
        void SyncSorular(int okulIcPaydasAnketId, IEnumerable<OkulIcPaydasAnketSoru> sorular);
        void AddCevap(OkulIcPaydasAnketCevap cevap);
    }
}

