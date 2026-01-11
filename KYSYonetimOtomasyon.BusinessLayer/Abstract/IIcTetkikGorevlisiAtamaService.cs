using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IIcTetkikGorevlisiAtamaService
    {
        void Add(IcTetkikGorevlisiAtama atama);
        void Update(IcTetkikGorevlisiAtama atama);
        void Delete(IcTetkikGorevlisiAtama atama);
        IcTetkikGorevlisiAtama? GetById(int id);
        List<IcTetkikGorevlisiAtama> GetByOkulId(int okulId);
        List<IcTetkikGorevlisiAtama> GetByIcTetkikGorevlisiId(int icTetkikGorevlisiId);
        IcTetkikGorevlisiAtama? GetActiveByOkulId(int okulId);
    }
}

