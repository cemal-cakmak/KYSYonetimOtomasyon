using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.DataAccessLayer.Concrete;
using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.EntityFrameWork
{
    public class EFIcTetkikBelgesiDal : GenericRepository<IcTetkikBelgesi>, IIcTetkikBelgesiDal
    {
        public EFIcTetkikBelgesiDal(Context context) : base(context)
        {
        }
    }
}

