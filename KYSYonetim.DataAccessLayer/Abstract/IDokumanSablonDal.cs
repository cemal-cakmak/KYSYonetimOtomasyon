using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IDokumanSablonDal : IGenericRepository<DokumanSablon>
    {
        List<DokumanSablon> GetAllWithRelations();
        DokumanSablon? GetByIdWithRelations(int id);
        List<DokumanSablon> GetByDokumanTipiId(int dokumanTipiId);
        List<DokumanSablon> GetAllActive();
        DokumanSablon? GetActiveByDokumanTipiId(int dokumanTipiId);
        
        // Okul bazlı şablon sorguları
        List<DokumanSablon> GetByOkulId(int okulId);
        List<DokumanSablon> GetByOkulIdWithRelations(int okulId);
        List<DokumanSablon> GetGlobalSablonlar(); // Hiçbir okula atanmamış (tüm okullar için geçerli)
        List<DokumanSablon> GetByOkulIdAndDokumanTipiId(int okulId, int dokumanTipiId);
        
        // Şablon-Okul ilişki yönetimi
        void SetSablonOkullar(int sablonId, List<int> okulIds); // Seçili okulları ayarla (boş liste = global)
        List<int> GetSablonOkulIds(int sablonId); // Şablonun atandığı okul ID'lerini getir
    }
}
