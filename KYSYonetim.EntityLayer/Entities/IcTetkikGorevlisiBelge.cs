using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("IcTetkikGorevlisiBelgeleri")]
    public class IcTetkikGorevlisiBelge
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IcTetkikGorevlisiId { get; set; }

        [Required]
        public int BelgeId { get; set; }

        [StringLength(200)]
        public string? BelgeNo { get; set; } // Belge numarası (varsa)

        public DateTime? BelgeTarihi { get; set; } // Belge alınma tarihi

        [StringLength(200)]
        public string? BelgeVerenKurum { get; set; } // Belgeyi veren kurum

        [StringLength(500)]
        public string? Notlar { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("IcTetkikGorevlisiId")]
        public virtual IcTetkikGorevlisi? IcTetkikGorevlisi { get; set; }

        [ForeignKey("BelgeId")]
        public virtual IcTetkikBelgesi? Belge { get; set; }
    }
}

