using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IDokumanSablonService
    {
        void Add(DokumanSablon sablon);
        void Delete(DokumanSablon sablon);
        void Update(DokumanSablon sablon);
        DokumanSablon? GetById(int id);
        DokumanSablon? GetByIdWithRelations(int id);
        List<DokumanSablon> GetAll();
        List<DokumanSablon> GetAllWithRelations();
        List<DokumanSablon> GetByDokumanTipiId(int dokumanTipiId);
        List<DokumanSablon> GetAllActive();
        DokumanSablon? GetActiveByDokumanTipiId(int dokumanTipiId);
        
        // Okul bazlı şablon metodları
        List<DokumanSablon> GetByOkulId(int okulId);
        List<DokumanSablon> GetByOkulIdWithRelations(int okulId);
        List<DokumanSablon> GetGlobalSablonlar();
        List<DokumanSablon> GetByOkulIdAndDokumanTipiId(int okulId, int dokumanTipiId);
        
        // Şablon-Okul ilişkisi yönetimi
        void SetSablonOkullar(int sablonId, List<int> okulIds); // Seçili okulları ayarla (boş liste = global)
        List<int> GetSablonOkulIds(int sablonId); // Şablonun atandığı okul ID'lerini getir
    }
}

