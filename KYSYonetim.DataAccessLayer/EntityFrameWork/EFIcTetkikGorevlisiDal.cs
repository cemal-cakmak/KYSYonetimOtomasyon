using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFIcTetkikGorevlisiDal : GenericRepository<IcTetkikGorevlisi>, IIcTetkikGorevlisiDal
    {
        private readonly Context _context;

        public EFIcTetkikGorevlisiDal(Context context) : base(context)
        {
            _context = context;
        }

        public IcTetkikGorevlisi? GetByIdWithBelgeler(int id)
        {
            return _context.IcTetkikGorevlileri
                .Include(g => g.IcTetkikGorevlisiBelgeler)
                    .ThenInclude(b => b.Belge)
                .FirstOrDefault(g => g.IcTetkikGorevlisiId == id);
        }

        public List<IcTetkikGorevlisi> GetAllWithBelgeler()
        {
            return _context.IcTetkikGorevlileri
                .Include(g => g.IcTetkikGorevlisiBelgeler)
                    .ThenInclude(b => b.Belge)
                .ToList();
        }

        public IcTetkikGorevlisi? GetByEmail(string email)
        {
            return _context.IcTetkikGorevlileri
                .FirstOrDefault(g => g.Email.ToLower() == email.ToLower());
        }
    }
}

