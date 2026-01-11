using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFMenuAciklamaDal : GenericRepository<MenuAciklama>, IMenuAciklamaDal
    {
        private readonly Context _context;

        public EFMenuAciklamaDal(Context context) : base(context)
        {
            _context = context;
        }

        public MenuAciklama? GetByMenuKey(string menuKey)
        {
            return _context.MenuAciklamalar
                .FirstOrDefault(m => m.MenuKey == menuKey && m.AktifMi);
        }

        public List<MenuAciklama> GetAllActive()
        {
            return _context.MenuAciklamalar
                .Where(m => m.AktifMi)
                .OrderBy(m => m.AnaMenuAdi)
                .ThenBy(m => m.MenuAdi)
                .ToList();
        }

        public List<MenuAciklama> GetByAnaMenu(string anaMenuAdi)
        {
            return _context.MenuAciklamalar
                .Where(m => m.AnaMenuAdi == anaMenuAdi && m.AktifMi)
                .OrderBy(m => m.MenuAdi)
                .ToList();
        }
    }
}

