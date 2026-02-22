namespace KYSYonetim.DtoLayer.Dtos.Bildirim
{
    public class BildirimGetDto
    {
        public int BildirimId { get; set; }
        public int KullaniciId { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Mesaj { get; set; } = string.Empty;
        public string Tip { get; set; } = "Bilgi";
        public bool OkunduMu { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public string? Link { get; set; }
    }
}
