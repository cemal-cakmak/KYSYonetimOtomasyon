using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class DokumanDegerlendirmeManager : IDokumanDegerlendirmeService
    {
        private readonly IDokumanDegerlendirmeDal _degerlendirmeDal;

        public DokumanDegerlendirmeManager(IDokumanDegerlendirmeDal degerlendirmeDal)
        {
            _degerlendirmeDal = degerlendirmeDal;
        }

        public void Add(DokumanDegerlendirme degerlendirme)
        {
            degerlendirme.OlusturmaTarihi = DateTime.Now;
            _degerlendirmeDal.Add(degerlendirme);
            _degerlendirmeDal.SaveChanges();
        }

        public void Update(DokumanDegerlendirme degerlendirme)
        {
            degerlendirme.GuncellemeTarihi = DateTime.Now;
            _degerlendirmeDal.Update(degerlendirme);
            _degerlendirmeDal.SaveChanges();
        }

        public void Delete(DokumanDegerlendirme degerlendirme)
        {
            _degerlendirmeDal.Delete(degerlendirme);
            _degerlendirmeDal.SaveChanges();
        }

        public DokumanDegerlendirme? GetById(int id)
        {
            return _degerlendirmeDal.GetById(id);
        }

        public DokumanDegerlendirme? GetByDokumanIdAndGorevlisiId(int dokumanId, int icTetkikGorevlisiId)
        {
            return _degerlendirmeDal.GetByDokumanIdAndGorevlisiId(dokumanId, icTetkikGorevlisiId);
        }

        public List<DokumanDegerlendirme> GetByDokumanId(int dokumanId)
        {
            return _degerlendirmeDal.GetByDokumanId(dokumanId);
        }

        public List<DokumanDegerlendirme> GetByIcTetkikGorevlisiId(int icTetkikGorevlisiId)
        {
            return _degerlendirmeDal.GetByIcTetkikGorevlisiId(icTetkikGorevlisiId);
        }

        public List<DokumanDegerlendirme> GetAll()
        {
            return _degerlendirmeDal.GetAll();
        }
    }
}

