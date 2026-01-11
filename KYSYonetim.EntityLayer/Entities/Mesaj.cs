using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("Mesajlar")]
    public class Mesaj
    {
        [Key]
        public int MesajId { get; set; }

        [Required]
        public int GondericiId { get; set; } // Mesajı gönderen kullanıcı

        [Required]
        public int AliciId { get; set; } // Mesajı alan kullanıcı

        [Required]
        [StringLength(200)]
        public string Baslik { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(MAX)")]
        public string Icerik { get; set; }

        public DateTime GonderimTarihi { get; set; } = DateTime.Now;

        public DateTime? OkunmaTarihi { get; set; }

        public bool OkunduMu { get; set; } = false;

        public bool SilindiMi { get; set; } = false;

        public bool GondericiTarafindanSilindiMi { get; set; } = false; // Gönderen tarafından silindi mi?

        public bool AliciTarafindanSilindiMi { get; set; } = false; // Alan tarafından silindi mi?

        // İlgili doküman veya başvuru (opsiyonel)
        public int? IlgiliDokumanId { get; set; }

        public int? IlgiliBasvuruId { get; set; }

        // Navigation Properties
        [ForeignKey("GondericiId")]
        public virtual Kullanici Gonderici { get; set; }

        [ForeignKey("AliciId")]
        public virtual Kullanici Alici { get; set; }

        [ForeignKey("IlgiliDokumanId")]
        public virtual Dokuman? IlgiliDokuman { get; set; }

        [ForeignKey("IlgiliBasvuruId")]
        public virtual Basvuru? IlgiliBasvuru { get; set; }
    }
}

