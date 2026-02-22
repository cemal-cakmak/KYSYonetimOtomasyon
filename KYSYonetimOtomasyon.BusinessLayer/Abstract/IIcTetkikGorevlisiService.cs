using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IIcTetkikGorevlisiService
    {
        void Add(IcTetkikGorevlisi gorevlisi);
        void Update(IcTetkikGorevlisi gorevlisi);
        void Delete(IcTetkikGorevlisi gorevlisi);
        IcTetkikGorevlisi? GetById(int id);
        IcTetkikGorevlisi? GetByIdWithBelgeler(int id);
        IcTetkikGorevlisi? GetByEmail(string email);
        List<IcTetkikGorevlisi> GetAll();
        List<IcTetkikGorevlisi> GetAllWithBelgeler();
        List<IcTetkikGorevlisi> GetActiveGorevliler();
        IcTetkikGorevlisi? Login(string email, string sifre);
        void UpdateWithBelgeler(IcTetkikGorevlisi gorevlisi, List<IcTetkikGorevlisiBelge> belgeler);
    }
}

