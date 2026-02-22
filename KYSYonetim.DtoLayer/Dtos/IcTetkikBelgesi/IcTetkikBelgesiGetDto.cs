namespace KYSYonetim.DtoLayer.Dtos.IcTetkikBelgesi
{
    public class IcTetkikBelgesiGetDto
    {
        public int BelgeId { get; set; }
        public string BelgeAdi { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public int SiraNo { get; set; }
        public bool AktifMi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }
}
