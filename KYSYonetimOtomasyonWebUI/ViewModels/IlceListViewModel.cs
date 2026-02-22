namespace KYSYonetimOtomasyonWebUI.ViewModels
{
    public class IlceListViewModel
    {
        public int IlceId { get; set; }
        public string IlceAdi { get; set; } = string.Empty;
        public bool AktifMi { get; set; }
        public int OkulCount { get; set; }
    }
}
