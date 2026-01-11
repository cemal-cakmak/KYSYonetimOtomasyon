namespace KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisi
{
    public class IcTetkikGorevlisiGetDto
    {
        public int IcTetkikGorevlisiId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Email { get; set; }
        public string? Telefon { get; set; }
        public string? Adres { get; set; }
        public string? Unvan { get; set; }
        public string? Notlar { get; set; }
        public bool AktifMi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
        public int? BelgeSayisi { get; set; }
        public int? AktifAtamaSayisi { get; set; }
    }
}

