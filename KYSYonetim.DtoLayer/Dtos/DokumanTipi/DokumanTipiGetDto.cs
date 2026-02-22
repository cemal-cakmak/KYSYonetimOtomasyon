namespace KYSYonetim.DtoLayer.Dtos.DokumanTipi
{
    public class DokumanTipiGetDto
    {
        public int DokumanTipiId { get; set; }
        public string TipAdi { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public int SiraNo { get; set; }
        public bool AktifMi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }
}
