namespace KYSYonetim.DtoLayer.Dtos.DinamikAlan
{
    public class DinamikAlanGetDto
    {
        public int DinamikAlanId { get; set; }
        public int SablonId { get; set; }
        public string AlanAdi { get; set; }
        public string? AlanTipi { get; set; }
        public string? Aciklama { get; set; }
    }
}

