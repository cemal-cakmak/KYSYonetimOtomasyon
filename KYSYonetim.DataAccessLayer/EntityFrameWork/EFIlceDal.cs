using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFIlceDal : GenericRepository<Ilce>, IIlceDal
    {
        private readonly Context _context;

        public EFIlceDal(Context context) : base(context)
        {
            _context = context;
        }

        public List<Ilce> GetAllWithOkullar()
        {
            return _context.Ilceler
                .Include(i => i.Okullar)
                .ToList();
        }
    }
}

