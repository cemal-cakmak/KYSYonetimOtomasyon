namespace KYSYonetimOtomasyonWebUI.ViewModels
{
    public class OtomatikAlanViewModel
    {
        public int Id { get; set; }
        public int OkulId { get; set; }
        public string? OkulAdi { get; set; }
        public string? MudurAdi { get; set; }
        public string? MudurSoyadi { get; set; }
        public string? IlceAdi { get; set; }
        public string? Kaymakamlik { get; set; }
        public string? KurumKodu { get; set; }
        public string? OkulAdres { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public string? DokumanAdi { get; set; }
        public string? KYSTemsilcisi { get; set; }
        public string? LogoYolu { get; set; }
        public string? Tarih { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
    }
}
