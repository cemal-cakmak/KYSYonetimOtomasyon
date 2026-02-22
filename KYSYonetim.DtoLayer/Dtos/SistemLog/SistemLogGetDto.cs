namespace KYSYonetim.DtoLayer.Dtos.SistemLog
{
    public class SistemLogGetDto
    {
        public int LogId { get; set; }
        public int KullaniciId { get; set; }
        public string? KullaniciAdi { get; set; }
        public string? KullaniciAdSoyad { get; set; }
        public string? IslemTipi { get; set; }
        public string? IslemAdi { get; set; }
        public string? Aciklama { get; set; }
        public string? Modul { get; set; }
        public string? EntityTipi { get; set; }
        public int? EntityId { get; set; }
        public string? IpAdresi { get; set; }
        public DateTime IslemTarihi { get; set; }
        public string? Durum { get; set; }
        public string? HataMesaji { get; set; }
    }
}
