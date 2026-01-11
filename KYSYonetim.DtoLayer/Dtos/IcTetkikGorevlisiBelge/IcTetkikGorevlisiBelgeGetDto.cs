namespace KYSYonetim.DtoLayer.Dtos.IcTetkikGorevlisiBelge
{
    public class IcTetkikGorevlisiBelgeGetDto
    {
        public int Id { get; set; }
        public int IcTetkikGorevlisiId { get; set; }
        public string? GorevlisiAdi { get; set; }
        public string? GorevlisiSoyadi { get; set; }
        public int BelgeId { get; set; }
        public string? BelgeAdi { get; set; }
        public string? BelgeNo { get; set; }
        public DateTime? BelgeTarihi { get; set; }
        public string? BelgeVerenKurum { get; set; }
        public string? Notlar { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }
}

