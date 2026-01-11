namespace KYSYonetim.DtoLayer.Dtos.Kullanici
{
    public class KullaniciGetDto
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public string? Ad { get; set; }
        public string? Soyad { get; set; }
        public int? OkulId { get; set; }
        public string? OkulAdi { get; set; }
        public bool AktifMi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? SonGirisTarihi { get; set; }
    }
}

