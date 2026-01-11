namespace KYSYonetim.DtoLayer.Dtos.Basvuru
{
    public class BasvuruGetDto
    {
        public int BasvuruId { get; set; }
        public int OkulId { get; set; }
        public string? BasvuruNo { get; set; }
        public DateTime BasvuruTarihi { get; set; }
        public string Durum { get; set; }
        public string? Notlar { get; set; }
    }
}

