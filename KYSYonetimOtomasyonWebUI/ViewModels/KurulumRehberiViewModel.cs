namespace KYSYonetimOtomasyonWebUI.ViewModels
{
    public class KurulumRehberiViewModel
    {
        public int KurulumRehberiId { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string? AltAciklama { get; set; }
        public string? HeroIcerik { get; set; }
        public bool Aktif { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
        public int OlusturanKullaniciId { get; set; }
        public List<KurulumRehberiAdimViewModel> Adimlar { get; set; } = new();
        /// <summary>Liste görünümünde adım sayısı (AdminIndex).</summary>
        public int AdimSayisi { get; set; }
    }

    public class KurulumRehberiAdimViewModel
    {
        public int KurulumRehberiAdimId { get; set; }
        public int KurulumRehberiId { get; set; }
        public int SiraNo { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public string? Icerik { get; set; }
        public string? Icon { get; set; }
        public string? Renk { get; set; }
        public string? TamamlanmaKurallari { get; set; }
        public int Sira { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }
}
