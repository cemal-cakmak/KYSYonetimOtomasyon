using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KYSYonetim.EntityLayer.Entities
{
    [Table("OkulIcPaydasAnketCevaplar")]
    public class OkulIcPaydasAnketCevap
    {
        [Key]
        public int OkulIcPaydasAnketCevapId { get; set; }

        [Required]
        public int OkulIcPaydasAnketSoruId { get; set; }

        [Required]
        [Range(1, 5)]
        public int CevapDegeri { get; set; } // 1-5 arası Likert ölçeği

        [StringLength(200)]
        public string? CevaplayanAdi { get; set; }

        [StringLength(100)]
        public string? CevaplayanTipi { get; set; } // Öğretmen, Öğrenci, Veli, İdareci, vb.

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("OkulIcPaydasAnketSoruId")]
        public virtual OkulIcPaydasAnketSoru? OkulIcPaydasAnketSoru { get; set; }
    }
}

