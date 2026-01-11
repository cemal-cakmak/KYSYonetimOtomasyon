using KYSYonetim.DataAccessLayer.Abstract;
using KYSYonetim.EntityLayer.Entities;
using KYSYonetimOtomasyon.BusinessLayer.Abstract;

namespace KYSYonetimOtomasyon.BusinessLayer.Concrete
{
    public class OtomatikAlanManager : IOtomatikAlanService
    {
        private readonly IOtomatikAlanDal _otomatikAlanDal;
        private readonly IOkulDal _okulDal;

        public OtomatikAlanManager(
            IOtomatikAlanDal otomatikAlanDal,
            IOkulDal okulDal)
        {
            _otomatikAlanDal = otomatikAlanDal;
            _okulDal = okulDal;
        }

        public void Add(OtomatikAlan otomatikAlan)
        {
            otomatikAlan.OlusturmaTarihi = DateTime.Now;
            _otomatikAlanDal.Add(otomatikAlan);
            _otomatikAlanDal.SaveChanges();
        }

        public void Delete(OtomatikAlan otomatikAlan)
        {
            _otomatikAlanDal.Delete(otomatikAlan);
            _otomatikAlanDal.SaveChanges();
        }

        public void Update(OtomatikAlan otomatikAlan)
        {
            otomatikAlan.GuncellemeTarihi = DateTime.Now;
            _otomatikAlanDal.Update(otomatikAlan);
            _otomatikAlanDal.SaveChanges();
        }

        public OtomatikAlan? GetById(int id)
        {
            return _otomatikAlanDal.GetById(id);
        }

        public List<OtomatikAlan> GetAll()
        {
            return _otomatikAlanDal.GetAll();
        }

        public OtomatikAlan? GetByOkulId(int okulId)
        {
            return _otomatikAlanDal.GetByOkulId(okulId);
        }

        public List<OtomatikAlan> GetAllWithOkul()
        {
            return _otomatikAlanDal.GetAllWithOkul();
        }

        /// <summary>
        /// Okul bilgilerine göre {Etiket: Deger} sözlüğü oluşturur
        /// </summary>
        public Dictionary<string, string> GetDictionaryForOkul(int okulId)
        {
            var dictionary = new Dictionary<string, string>();
            var otomatikAlan = GetByOkulId(okulId);

            if (otomatikAlan == null)
            {
                // Eğer kayıt yoksa, okul bilgilerinden otomatik oluştur
                otomatikAlan = GetOrCreateForOkul(okulId);
            }

            if (otomatikAlan == null)
                return dictionary;

            // Tüm alanları dictionary'ye ekle
            if (!string.IsNullOrEmpty(otomatikAlan.OkulAdi))
                dictionary["{OkulAdi}"] = otomatikAlan.OkulAdi;

            if (!string.IsNullOrEmpty(otomatikAlan.MudurAdi))
                dictionary["{MudurAdi}"] = otomatikAlan.MudurAdi;

            if (!string.IsNullOrEmpty(otomatikAlan.MudurSoyadi))
                dictionary["{MudurSoyadi}"] = otomatikAlan.MudurSoyadi;

            if (!string.IsNullOrEmpty(otomatikAlan.IlceAdi))
                dictionary["{IlceAdi}"] = otomatikAlan.IlceAdi;

            if (!string.IsNullOrEmpty(otomatikAlan.Kaymakamlik))
                dictionary["{Kaymakamlik}"] = otomatikAlan.Kaymakamlik;

            if (!string.IsNullOrEmpty(otomatikAlan.KurumKodu))
                dictionary["{KurumKodu}"] = otomatikAlan.KurumKodu;

            if (!string.IsNullOrEmpty(otomatikAlan.OkulAdres))
                dictionary["{OkulAdres}"] = otomatikAlan.OkulAdres;

            if (!string.IsNullOrEmpty(otomatikAlan.Telefon))
                dictionary["{Telefon}"] = otomatikAlan.Telefon;

            if (!string.IsNullOrEmpty(otomatikAlan.Email))
                dictionary["{Email}"] = otomatikAlan.Email;

            if (!string.IsNullOrEmpty(otomatikAlan.DokumanAdi))
                dictionary["{DokumanAdi}"] = otomatikAlan.DokumanAdi;

            if (!string.IsNullOrEmpty(otomatikAlan.KYSTemsilcisi))
                dictionary["{KYSTemsilcisi}"] = otomatikAlan.KYSTemsilcisi;

            // Tarih her zaman bugünün tarihi
            dictionary["{Tarih}"] = otomatikAlan.Tarih ?? DateTime.Now.ToString("dd.MM.yyyy");

            return dictionary;
        }

        /// <summary>
        /// Okul için otomatik alan kaydı yoksa oluşturur (okul bilgilerinden otomatik doldurur)
        /// </summary>
        public OtomatikAlan? GetOrCreateForOkul(int okulId)
        {
            var mevcut = GetByOkulId(okulId);
            if (mevcut != null)
                return mevcut;

            var okul = _okulDal.GetByIdWithIlce(okulId);
            if (okul == null)
                return null;

            // Yeni kayıt oluştur ve okul bilgilerinden doldur
            var yeni = new OtomatikAlan
            {
                OkulId = okulId,
                OkulAdi = okul.OkulAdi,
                MudurAdi = okul.MudurAdi,
                MudurSoyadi = okul.MudurSoyadi,
                IlceAdi = okul.Ilce?.IlceAdi,
                Kaymakamlik = okul.Ilce != null ? $"{okul.Ilce.IlceAdi} KAYMAKAMLIĞI" : null,
                KurumKodu = okul.KurumKodu,
                OkulAdres = okul.Adres,
                Telefon = okul.Telefon,
                Email = okul.Email,
                Tarih = DateTime.Now.ToString("dd.MM.yyyy"),
                OlusturmaTarihi = DateTime.Now
            };

            Add(yeni);
            return yeni;
        }
    }
}
