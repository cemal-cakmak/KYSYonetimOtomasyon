using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOkulFizikiYapiDal : GenericRepository<OkulFizikiYapi>, IOkulFizikiYapiDal
    {
        private readonly Context _context;

        public EFOkulFizikiYapiDal(Context context) : base(context)
        {
            _context = context;
        }

        public OkulFizikiYapi? GetByOkulId(int okulId)
        {
            return _context.OkulFizikiYapilari
                .FirstOrDefault(o => o.OkulId == okulId);
        }
    }
}

