using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFOlusturulanDokumanDal : GenericRepository<OlusturulanDokuman>, IOlusturulanDokumanDal
    {
        public EFOlusturulanDokumanDal(Context context) : base(context)
        {
        }
    }
}

