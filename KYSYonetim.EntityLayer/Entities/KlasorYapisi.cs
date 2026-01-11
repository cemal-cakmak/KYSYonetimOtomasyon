using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("KlasorYapilari")]
    public class KlasorYapisi
    {
        [Key]
        public int KlasorId { get; set; }

        [Required]
        [StringLength(200)]
        public string KlasorAdi { get; set; } // 001.Prosedürler, 002.Dokümanlar, vb.

        public int SiraNo { get; set; }

        public int? UstKlasorId { get; set; } // Hierarchical yapı için

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;

        // Navigation Properties
        [ForeignKey("UstKlasorId")]
        public virtual KlasorYapisi? UstKlasor { get; set; }

        public virtual ICollection<KlasorYapisi> AltKlasorler { get; set; } = new List<KlasorYapisi>();
    }
}

