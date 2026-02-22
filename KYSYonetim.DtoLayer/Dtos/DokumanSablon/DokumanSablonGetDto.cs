namespace KYSYonetim.DtoLayer.Dtos.DokumanSablon
{
    public class DokumanSablonGetDto
    {
        public int SablonId { get; set; }
        public string SablonAdi { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public int DokumanTipiId { get; set; }
        public string? Icerik { get; set; }
        public string? VarsayilanDokumanNo { get; set; }
        public string? VarsayilanYayinNo { get; set; }
        public string? VarsayilanKurumKodu { get; set; }
        public int? OlusturanKullaniciId { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
        public bool AktifMi { get; set; }
        public string? DokumanTipiAdi { get; set; }
    }
}
