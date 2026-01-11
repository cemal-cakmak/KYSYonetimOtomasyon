namespace KYSYonetim.DtoLayer.Dtos.KlasorYapisi
{
    public class KlasorYapisiGetDto
    {
        public int KlasorId { get; set; }
        public string KlasorAdi { get; set; }
        public int SiraNo { get; set; }
        public int? UstKlasorId { get; set; }
        public string? Aciklama { get; set; }
        public bool AktifMi { get; set; }
    }
}

