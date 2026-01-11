using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IDokumanDegerlendirmeDal : IGenericRepository<DokumanDegerlendirme>
    {
        DokumanDegerlendirme? GetByDokumanIdAndGorevlisiId(int dokumanId, int icTetkikGorevlisiId);
        List<DokumanDegerlendirme> GetByDokumanId(int dokumanId);
        List<DokumanDegerlendirme> GetByIcTetkikGorevlisiId(int icTetkikGorevlisiId);
        List<DokumanDegerlendirme> GetAllWithDetails();
    }
}

