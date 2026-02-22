namespace KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisiAtama
{
    public class IcTetkikGorevlisiAtamaGetDto
    {
        public int AtamaId { get; set; }
        public int OkulId { get; set; }
        public string? OkulAdi { get; set; }
        public string? KurumKodu { get; set; }
        public string? IlceAdi { get; set; }
        public int IcTetkikGorevlisiId { get; set; }
        public string? GorevlisiAdi { get; set; }
        public string? GorevlisiSoyadi { get; set; }
        public DateTime AtamaTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public string Durum { get; set; }
        public string? Aciklama { get; set; }
        public int? AtayanKullaniciId { get; set; }
        public string? AtayanKullaniciAdi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
    }
}

