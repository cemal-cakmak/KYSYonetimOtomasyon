using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulDal : GenericRepository<Okul>, IOkulDal
    {
        private readonly Context _context;

        public EFOkulDal(Context context) : base(context)
        {
            _context = context;
        }

        public List<Okul> GetAllWithIlce()
        {
            return _context.Okullar
                .Include(o => o.Ilce)
                .ToList();
        }

        public Okul? GetByIdWithIlce(int id)
        {
            return _context.Okullar
                .Include(o => o.Ilce)
                .FirstOrDefault(o => o.OkulId == id);
        }
    }
}

