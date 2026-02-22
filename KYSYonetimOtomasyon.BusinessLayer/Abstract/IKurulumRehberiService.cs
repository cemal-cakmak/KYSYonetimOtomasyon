using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IKurulumRehberiService
    {
        KurulumRehberi? GetActiveWithAdimlar();
        KurulumRehberi? GetByIdWithAdimlar(int id);
        List<KurulumRehberi> GetAll();
        void Add(KurulumRehberi rehber);
        void Update(KurulumRehberi rehber);
        void Delete(int id);
        void SaveChanges();
        void AddWithAdimlar(KurulumRehberi rehber, List<KurulumRehberiAdim> adimlar);
        void UpdateWithAdimlar(KurulumRehberi rehber, List<KurulumRehberiAdim> adimlar);
    }
}

