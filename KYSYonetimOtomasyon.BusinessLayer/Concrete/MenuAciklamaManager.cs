using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class MenuAciklamaManager : IMenuAciklamaService
    {
        private readonly IMenuAciklamaDal _menuAciklamaDal;

        public MenuAciklamaManager(IMenuAciklamaDal menuAciklamaDal)
        {
            _menuAciklamaDal = menuAciklamaDal;
        }

        public void Add(MenuAciklama menuAciklama)
        {
            menuAciklama.OlusturmaTarihi = DateTime.Now;
            menuAciklama.GuncellemeTarihi = DateTime.Now;
            _menuAciklamaDal.Add(menuAciklama);
            _menuAciklamaDal.SaveChanges();
        }

        public void Update(MenuAciklama menuAciklama)
        {
            menuAciklama.GuncellemeTarihi = DateTime.Now;
            _menuAciklamaDal.Update(menuAciklama);
            _menuAciklamaDal.SaveChanges();
        }

        public void Delete(MenuAciklama menuAciklama)
        {
            _menuAciklamaDal.Delete(menuAciklama);
            _menuAciklamaDal.SaveChanges();
        }

        public MenuAciklama? GetById(int id)
        {
            return _menuAciklamaDal.GetById(id);
        }

        public List<MenuAciklama> GetAll()
        {
            return _menuAciklamaDal.GetAll();
        }

        public MenuAciklama? GetByMenuKey(string menuKey)
        {
            return _menuAciklamaDal.GetByMenuKey(menuKey);
        }

        public List<MenuAciklama> GetAllActive()
        {
            return _menuAciklamaDal.GetAllActive();
        }

        public List<MenuAciklama> GetByAnaMenu(string anaMenuAdi)
        {
            return _menuAciklamaDal.GetByAnaMenu(anaMenuAdi);
        }

        public void AddOrUpdate(MenuAciklama menuAciklama)
        {
            var existing = _menuAciklamaDal.GetByMenuKey(menuAciklama.MenuKey);
            
            if (existing != null)
            {
                // Güncelleme
                existing.MenuAdi = menuAciklama.MenuAdi;
                existing.AnaMenuAdi = menuAciklama.AnaMenuAdi;
                existing.Aciklama = menuAciklama.Aciklama;
                existing.AktifMi = menuAciklama.AktifMi;
                existing.GuncelleyenKullaniciId = menuAciklama.GuncelleyenKullaniciId;
                existing.GuncellemeTarihi = DateTime.Now;
                Update(existing);
            }
            else
            {
                // Yeni ekleme
                Add(menuAciklama);
            }
        }
    }
}

