using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IIcTetkikBelgesiService
    {
        void Add(IcTetkikBelgesi belge);
        void Update(IcTetkikBelgesi belge);
        void Delete(IcTetkikBelgesi belge);
        IcTetkikBelgesi? GetById(int id);
        List<IcTetkikBelgesi> GetAll();
        List<IcTetkikBelgesi> GetActiveBelgeler();
    }
}

