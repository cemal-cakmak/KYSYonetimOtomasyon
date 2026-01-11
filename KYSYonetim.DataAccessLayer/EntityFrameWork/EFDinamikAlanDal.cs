using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFDinamikAlanDal : GenericRepository<DinamikAlan>, IDinamikAlanDal
    {
        public EFDinamikAlanDal(Context context) : base(context)
        {
        }
    }
}

