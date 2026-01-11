using KYSYonetim.EntityLayer.Entities;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IMesajService
    {
        void Add(Mesaj mesaj);
        void Update(Mesaj mesaj);
        void Delete(Mesaj mesaj);
        Mesaj? GetById(int id);
        Mesaj? GetByIdWithRelations(int id);
        List<Mesaj> GetAll();
        List<Mesaj> GetGelenMesajlar(int aliciId);
        List<Mesaj> GetGonderilenMesajlar(int gondericiId);
        List<Mesaj> GetOkunmamisMesajlar(int aliciId);
        int GetOkunmamisMesajSayisi(int aliciId);
        void MesajiOkunduIsaretle(int mesajId);
    }
}

