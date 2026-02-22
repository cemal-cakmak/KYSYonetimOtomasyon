namespace KYSYonetim.DtoLayer.Dtos.DokumanOnayGecmisi
{
    public class DokumanOnayGecmisiGetDto
    {
        public int LogId { get; set; }
        public int DokumanId { get; set; }
        public string? EskiDurum { get; set; }
        public string? YeniDurum { get; set; }
        public DateTime DegisiklikTarihi { get; set; }
        public int KullaniciId { get; set; }
        public string? Aciklama { get; set; }
        public string? IslemTipi { get; set; }
    }
}
