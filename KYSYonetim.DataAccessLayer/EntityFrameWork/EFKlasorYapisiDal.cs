using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFKlasorYapisiDal : GenericRepository<KlasorYapisi>, IKlasorYapisiDal
    {
        public EFKlasorYapisiDal(Context context) : base(context)
        {
        }
    }
}

