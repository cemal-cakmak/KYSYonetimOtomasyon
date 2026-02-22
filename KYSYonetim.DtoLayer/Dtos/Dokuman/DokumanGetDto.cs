namespace KYSYonetim.DtoLayer.Dtos.Dokuman
{
    public class DokumanGetDto
    {
        public int DokumanId { get; set; }
        public int OkulId { get; set; }
        public int DokumanTipiId { get; set; }
        public string DokumanAdi { get; set; } = string.Empty;
        public string? DokumanNo { get; set; }
        public string? YayinNo { get; set; }
        public DateTime? YayinTarihi { get; set; }
        public DateTime? RevizyonTarihi { get; set; }
        public string? RevizyonSayisi { get; set; }
        public string? KurumKodu { get; set; }
        public string? Icerik { get; set; }
        public string? DosyaYolu { get; set; }
        public string? DosyaAdi { get; set; }
        public int? OlusturanKullaniciId { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
        public string Durum { get; set; } = "Taslak";
        public int? OnaylayanKullaniciId { get; set; }
        public DateTime? OnayTarihi { get; set; }
        public DateTime? YayinaAlinmaTarihi { get; set; }
        public string? DokumanTipiAdi { get; set; }
    }
}
