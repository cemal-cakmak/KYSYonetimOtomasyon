namespace KYSYonetim.DtoLayer.Dtos.Basvuru
{
    public class BasvuruDurumLogGetDto
    {
        public int LogId { get; set; }
        public int BasvuruId { get; set; }
        public string? EskiDurum { get; set; }
        public string? YeniDurum { get; set; }
        public DateTime DegisiklikTarihi { get; set; }
        public string? Kullanici { get; set; }
        public string? Aciklama { get; set; }
    }
}
