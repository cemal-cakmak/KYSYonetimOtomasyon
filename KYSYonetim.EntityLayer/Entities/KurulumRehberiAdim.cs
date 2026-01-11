using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("KurulumRehberiAdimlar")]
    public class KurulumRehberiAdim
    {
        [Key]
        public int KurulumRehberiAdimId { get; set; }

        [Required]
        public int KurulumRehberiId { get; set; }

        [Required]
        public int SiraNo { get; set; }

        [Required]
        [StringLength(200)]
        public string Baslik { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [Column(TypeName = "ntext")]
        public string? Icerik { get; set; }

        [StringLength(100)]
        public string? Icon { get; set; } // Bootstrap icon class name

        [StringLength(50)]
        public string? Renk { get; set; } // Bootstrap color class

        // Tamamlanma kuralları için JSON formatında saklanabilir
        [Column(TypeName = "ntext")]
        public string? TamamlanmaKurallari { get; set; }

        public int Sira { get; set; } // Sıralama için

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("KurulumRehberiId")]
        public virtual KurulumRehberi? KurulumRehberi { get; set; }
    }
}

