using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFBasvuruDal : GenericRepository<Basvuru>, IBasvuruDal
    {
        public EFBasvuruDal(Context context) : base(context)
        {
        }
    }
}

