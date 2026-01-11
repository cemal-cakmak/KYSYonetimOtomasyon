using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IMenuAciklamaService
    {
        void Add(MenuAciklama menuAciklama);
        void Update(MenuAciklama menuAciklama);
        void Delete(MenuAciklama menuAciklama);
        MenuAciklama? GetById(int id);
        List<MenuAciklama> GetAll();
        MenuAciklama? GetByMenuKey(string menuKey);
        List<MenuAciklama> GetAllActive();
        List<MenuAciklama> GetByAnaMenu(string anaMenuAdi);
        void AddOrUpdate(MenuAciklama menuAciklama);
    }
}

