namespace KYSYonetim.DtoLayer.Dtos.MenuAciklama
{
    public class MenuAciklamaGetDto
    {
        public int MenuAciklamaId { get; set; }
        public string MenuKey { get; set; } = string.Empty;
        public string MenuAdi { get; set; } = string.Empty;
        public string AnaMenuAdi { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public bool AktifMi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime GuncellemeTarihi { get; set; }
        public int? GuncelleyenKullaniciId { get; set; }
    }
}
