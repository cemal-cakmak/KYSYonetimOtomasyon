using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFSablonDal : GenericRepository<Sablon>, ISablonDal
    {
        public EFSablonDal(Context context) : base(context)
        {
        }
    }
}

