namespace KYSYonetim.DtoLayer.Dtos.OkulPersonelBilgisi
{
    public class OkulPersonelBilgisiGetDto
    {
        public int OkulPersonelBilgisiId { get; set; }
        public int OkulId { get; set; }
        public int? OgretmenSayisi { get; set; }
        public int? IdareciSayisi { get; set; }
        public int? HizmetliSayisi { get; set; }
        public int? MemurSayisi { get; set; }
        public int? GuvenlikGorevlisiSayisi { get; set; }
        public int? PsikologSayisi { get; set; }
        public int? RehberOgretmenSayisi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
    }
}
