namespace KYSYonetim.DtoLayer.Dtos.DokumanDegerlendirme
{
    public class DokumanDegerlendirmeGetDto
    {
        public int DegerlendirmeId { get; set; }
        public int DokumanId { get; set; }
        public string? DokumanAdi { get; set; }
        public string? DokumanTipiAdi { get; set; }
        public string? OkulAdi { get; set; }
        public int IcTetkikGorevlisiId { get; set; }
        public string? GorevlisiAdi { get; set; }
        public string? GorevlisiSoyadi { get; set; }
        public string Durum { get; set; }
        public string? Notlar { get; set; }
        public string? DuzeltmeNotlari { get; set; }
        public DateTime? IncelemeTarihi { get; set; }
        public DateTime? OnayTarihi { get; set; }
        public DateTime? RedTarihi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
    }
}

