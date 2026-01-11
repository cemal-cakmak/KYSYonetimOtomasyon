using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFBasvuruDurumLogDal : GenericRepository<BasvuruDurumLog>, IBasvuruDurumLogDal
    {
        public EFBasvuruDurumLogDal(Context context) : base(context)
        {
        }
    }
}

