using KYSYonetim.EntityLayer.Entities;
using System.Collections.Generic;

namespace KYSYonetimOtomasyon.BusinessLayer.Abstract
{
    public interface IDokumanDegerlendirmeService
    {
        void Add(DokumanDegerlendirme degerlendirme);
        void Update(DokumanDegerlendirme degerlendirme);
        void Delete(DokumanDegerlendirme degerlendirme);
        DokumanDegerlendirme? GetById(int id);
        DokumanDegerlendirme? GetByDokumanIdAndGorevlisiId(int dokumanId, int icTetkikGorevlisiId);
        List<DokumanDegerlendirme> GetByDokumanId(int dokumanId);
        List<DokumanDegerlendirme> GetByIcTetkikGorevlisiId(int icTetkikGorevlisiId);
        List<DokumanDegerlendirme> GetAll();
    }
}

