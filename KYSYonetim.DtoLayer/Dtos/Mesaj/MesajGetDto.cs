namespace KYSYonetim.DtoLayer.Dtos.Mesaj
{
    public class MesajGetDto
    {
        public int MesajId { get; set; }
        public int GondericiId { get; set; }
        public int AliciId { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public DateTime GonderimTarihi { get; set; }
        public DateTime? OkunmaTarihi { get; set; }
        public bool OkunduMu { get; set; }
        public bool SilindiMi { get; set; }
        public int? IlgiliDokumanId { get; set; }
        public int? IlgiliBasvuruId { get; set; }
    }
}
