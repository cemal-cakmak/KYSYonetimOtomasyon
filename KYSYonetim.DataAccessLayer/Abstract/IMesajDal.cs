using KYSYonetim.DataAccessLayer.Respositories;
using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetim.DataAccessLayer.Abstract
{
    public interface IMesajDal : IGenericRepository<Mesaj>
    {
        List<Mesaj> GetGelenMesajlar(int aliciId);
        List<Mesaj> GetGonderilenMesajlar(int gondericiId);
        List<Mesaj> GetOkunmamisMesajlar(int aliciId);
        int GetOkunmamisMesajSayisi(int aliciId);
        Mesaj? GetByIdWithRelations(int mesajId);
    }
}

