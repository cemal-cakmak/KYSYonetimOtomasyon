using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class MesajManager : IMesajService
    {
        private readonly IMesajDal _mesajDal;

        public MesajManager(IMesajDal mesajDal)
        {
            _mesajDal = mesajDal;
        }

        public void Add(Mesaj mesaj)
        {
            try
            {
                mesaj.GonderimTarihi = DateTime.Now;
                _mesajDal.Add(mesaj);
                
                // SaveChanges'i try-catch ile sarmalayalım
                int savedCount = 0;
                try
                {
                    _mesajDal.SaveChanges();
                    savedCount = 1;
                }
                catch (Exception ex)
                {
                    throw new Exception($"SaveChanges hatası: {ex.Message}. Inner Exception: {ex.InnerException?.Message}", ex);
                }
                
                // SaveChanges sonrası EF Core otomatik olarak MesajId'yi set eder
                // Eğer hala 0 ise bir sorun var demektir
                if (mesaj.MesajId <= 0)
                {
                    throw new Exception($"Mesaj kaydedildi ancak MesajId set edilmedi. Mesaj: {mesaj.Baslik}, Gönderen: {mesaj.GondericiId}, Alıcı: {mesaj.AliciId}, SavedCount: {savedCount}");
                }
            }
            catch (Exception ex)
            {
                // Hata mesajını daha detaylı yapalım
                throw new Exception($"Mesaj ekleme hatası: {ex.Message}. StackTrace: {ex.StackTrace}", ex);
            }
        }

        public void Update(Mesaj mesaj)
        {
            _mesajDal.Update(mesaj);
            _mesajDal.SaveChanges();
        }

        public void Delete(Mesaj mesaj)
        {
            mesaj.SilindiMi = true;
            _mesajDal.Update(mesaj);
            _mesajDal.SaveChanges();
        }

        public Mesaj? GetById(int id)
        {
            return _mesajDal.GetById(id);
        }

        public Mesaj? GetByIdWithRelations(int id)
        {
            return _mesajDal.GetByIdWithRelations(id);
        }

        public List<Mesaj> GetAll()
        {
            return _mesajDal.GetAll();
        }

        public List<Mesaj> GetGelenMesajlar(int aliciId)
        {
            return _mesajDal.GetGelenMesajlar(aliciId);
        }

        public List<Mesaj> GetGonderilenMesajlar(int gondericiId)
        {
            return _mesajDal.GetGonderilenMesajlar(gondericiId);
        }

        public List<Mesaj> GetOkunmamisMesajlar(int aliciId)
        {
            return _mesajDal.GetOkunmamisMesajlar(aliciId);
        }

        public int GetOkunmamisMesajSayisi(int aliciId)
        {
            return _mesajDal.GetOkunmamisMesajSayisi(aliciId);
        }

        public void MesajiOkunduIsaretle(int mesajId)
        {
            var mesaj = _mesajDal.GetById(mesajId);
            if (mesaj != null && !mesaj.OkunduMu)
            {
                mesaj.OkunduMu = true;
                mesaj.OkunmaTarihi = DateTime.Now;
                _mesajDal.Update(mesaj);
                _mesajDal.SaveChanges();
            }
        }
    }
}

