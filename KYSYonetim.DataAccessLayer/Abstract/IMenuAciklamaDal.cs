using KYSYonetim.EntityLayer.Entities;
using KYSYonetim.DataAccessLayer.Respositories;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IMenuAciklamaDal : IGenericRepository<MenuAciklama>
    {
        MenuAciklama? GetByMenuKey(string menuKey);
        List<MenuAciklama> GetAllActive();
        List<MenuAciklama> GetByAnaMenu(string anaMenuAdi);
    }
}

