namespace KYSYonetim.DtoLayer.Dtos.Sablon
{
    public class SablonGetDto
    {
        public int SablonId { get; set; }
        public string SablonAdi { get; set; }
        public string? SablonDosyaYolu { get; set; }
        public string? SablonTipi { get; set; }
        public string? Aciklama { get; set; }
        public bool AktifMi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }
}

