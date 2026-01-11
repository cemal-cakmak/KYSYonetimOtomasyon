namespace KYSYonetim.DtoLayer.Dtos.Okul
{
    public class OkulGetDto
    {
        public int OkulId { get; set; }
        public string OkulAdi { get; set; }
        public string? Adres { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public int? CalisanSayisi { get; set; }
        public string? MudurAdi { get; set; }
        public string? MudurSoyadi { get; set; }
        public string? KurumKodu { get; set; }
        public int? IlceId { get; set; }
        public string? IlceAdi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public bool Durum { get; set; }
    }
}

