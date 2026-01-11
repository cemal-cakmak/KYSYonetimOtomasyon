using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class IcTetkikGorevlisiAtamaManager : IIcTetkikGorevlisiAtamaService
    {
        private readonly IIcTetkikGorevlisiAtamaDal _atamaDal;

        public IcTetkikGorevlisiAtamaManager(IIcTetkikGorevlisiAtamaDal atamaDal)
        {
            _atamaDal = atamaDal;
        }

        public void Add(IcTetkikGorevlisiAtama atama)
        {
            atama.OlusturmaTarihi = DateTime.Now;
            _atamaDal.Add(atama);
            _atamaDal.SaveChanges();
        }

        public void Update(IcTetkikGorevlisiAtama atama)
        {
            atama.GuncellemeTarihi = DateTime.Now;
            _atamaDal.Update(atama);
            _atamaDal.SaveChanges();
        }

        public void Delete(IcTetkikGorevlisiAtama atama)
        {
            _atamaDal.Delete(atama);
            _atamaDal.SaveChanges();
        }

        public IcTetkikGorevlisiAtama? GetById(int id)
        {
            return _atamaDal.GetById(id);
        }

        public List<IcTetkikGorevlisiAtama> GetByOkulId(int okulId)
        {
            return _atamaDal.GetByOkulId(okulId);
        }

        public List<IcTetkikGorevlisiAtama> GetByIcTetkikGorevlisiId(int icTetkikGorevlisiId)
        {
            return _atamaDal.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId);
        }

        public IcTetkikGorevlisiAtama? GetActiveByOkulId(int okulId)
        {
            return _atamaDal.GetActiveByOkulId(okulId);
        }
    }
}

